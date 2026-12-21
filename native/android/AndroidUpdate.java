package app.prism.offline;

import android.app.Activity;
import android.app.DownloadManager;
import android.content.SharedPreferences;
import android.database.Cursor;
import android.net.Uri;
import android.os.Build;
import android.os.Environment;
import android.webkit.JavascriptInterface;
import android.webkit.WebView;
import java.io.*;
import java.net.*;
import java.nio.*;
import java.nio.charset.StandardCharsets;
import java.util.regex.*;

final class AndroidUpdate {
    private static final String APK="https://prismimg.cn/download/prism.apk";
    private static final int SIZE=2048;
    private final Activity activity;
    private final WebView web;
    private final SharedPreferences prefs;
    private boolean checking;
    private String available="";
    AndroidUpdate(Activity activity,WebView web){
        this.activity=activity;this.web=web;
        prefs=activity.getSharedPreferences("updates",0);
    }

    // Read only central directory entries. Never load URLs or HTML from the APK.
    static String newer(byte[] tail,int local) throws IOException {
        ByteBuffer b=ByteBuffer.wrap(tail).order(ByteOrder.LITTLE_ENDIAN);
        int end=tail.length-22;
        if(end<0||b.getInt(end)!=0x06054b50||b.getShort(end+20)!=0)throw new IOException();
        int pos=end-b.getInt(end+12);
        int count=b.getShort(end+10)&65535;
        if(pos<0||pos>=end)throw new IOException();
        for(int n=0;n<count;n++){
            if(pos+46>end||b.getInt(pos)!=0x02014b50)throw new IOException();
            int len=b.getShort(pos+28)&65535;
            int next=pos+46+len+(b.getShort(pos+30)&65535)+(b.getShort(pos+32)&65535);
            if(next>end)throw new IOException();
            String file=new String(tail,pos+46,len,StandardCharsets.US_ASCII);
            Matcher m=Pattern.compile("assets/prism-([0-9]{1,9})-([0-9]{1,5}\\.[0-9]{1,5}\\.[0-9]{1,5})\\.txt").matcher(file);
            if(m.matches())return Integer.parseInt(m.group(1))>local?m.group(2):"";
            pos=next;
        }
        throw new IOException("Legacy APK");
    }
    private String fetch(int local)throws IOException{
        HttpURLConnection c=(HttpURLConnection)new URL(APK+"?check="+System.currentTimeMillis()).openConnection();
        try{
            c.setInstanceFollowRedirects(false);c.setConnectTimeout(9000);c.setReadTimeout(12000);
            c.setRequestProperty("Accept-Encoding","identity");
            c.setRequestProperty("Range","bytes=-"+SIZE);
            if(c.getResponseCode()!=206||c.getContentLength()!=SIZE)throw new IOException();
            byte[] tail=new byte[SIZE];
            try(DataInputStream in=new DataInputStream(c.getInputStream())){in.readFully(tail);}
            return newer(tail,local);
        }finally{c.disconnect();}
    }
    private void show(String status,boolean prompt){
        if(activity.isDestroyed()||activity.isFinishing())return;
        web.evaluateJavascript("window.prismUpdate('"+status+"','"+available+"',"+prompt+")",null);
    }
    @JavascriptInterface public void check(boolean manual){
        activity.runOnUiThread(()->{
            if(checking||activity.isDestroyed())return;
            int local;
            try{local=activity.getPackageManager().getPackageInfo(activity.getPackageName(),0).versionCode;}
            catch(Exception e){return;}
            long age=System.currentTimeMillis()-prefs.getLong("last",0);
            if(!manual&&age>=0&&age<86400000L&&local==prefs.getInt("local",0)){
                String v=prefs.getString("version","");
                if(v.matches("[0-9]{1,5}\\.[0-9]{1,5}\\.[0-9]{1,5}")){available=v;show("ready",false);}
                return;
            }
            checking=true;show("checking",false);
            new Thread(()->{
                try{
                    String v=fetch(local);
                    prefs.edit().putLong("last",System.currentTimeMillis()).putInt("local",local).putString("version",v).apply();
                    activity.runOnUiThread(()->{
                        checking=false;available=v;show(v.isEmpty()?"current":"ready",!manual&&!v.isEmpty());
                    });
                }catch(Exception e){activity.runOnUiThread(()->{checking=false;show("failed",false);});}
            },"PrismVersion").start();
        });
    }
    @JavascriptInterface public void downloads(){
        activity.runOnUiThread(()->{
            if(available.isEmpty()||activity.isDestroyed())return;
            try{activity.startActivity(new android.content.Intent(DownloadManager.ACTION_VIEW_DOWNLOADS));}
            catch(Exception e){show("noViewer",false);}
        });
    }
    @JavascriptInterface public void download(){
        activity.runOnUiThread(()->{
            if(checking||available.isEmpty()||activity.isDestroyed())return;
            try{
                DownloadManager dm=activity.getSystemService(DownloadManager.class);
                long id=prefs.getLong("download",-1);
                if(id>=0&&available.equals(prefs.getString("target",""))){
                    try(Cursor c=dm.query(new DownloadManager.Query().setFilterById(id))){
                        if(c!=null&&c.moveToFirst()){
                            int state=c.getInt(c.getColumnIndexOrThrow(DownloadManager.COLUMN_STATUS));
                            if(state==DownloadManager.STATUS_SUCCESSFUL&&dm.getUriForDownloadedFile(id)!=null){
                                try(android.os.ParcelFileDescriptor fd=dm.openDownloadedFile(id)){
                                    if(fd!=null){show("saved",false);return;}
                                }catch(IOException missing){/* Deleted from Downloads. */}
                            }
                            if(state!=DownloadManager.STATUS_FAILED&&state!=DownloadManager.STATUS_SUCCESSFUL){
                                show("queued",false);return;
                            }
                        }
                    }
                }
                String name="Prism-"+available+".apk";
                DownloadManager.Request r=new DownloadManager.Request(Uri.parse(APK+"?version="+available))
                    .setTitle("折光 V"+available).setMimeType("application/vnd.android.package-archive")
                    .setNotificationVisibility(DownloadManager.Request.VISIBILITY_VISIBLE_NOTIFY_COMPLETED);
                if(Build.VERSION.SDK_INT>=29)r.setDestinationInExternalPublicDir(Environment.DIRECTORY_DOWNLOADS,name);
                else r.setDestinationInExternalFilesDir(activity,Environment.DIRECTORY_DOWNLOADS,name);
                long task=dm.enqueue(r);
                if(task<0)throw new IOException();
                prefs.edit().putLong("download",task).putString("target",available).apply();
                show("queued",false);
            }catch(Exception e){show("blocked",false);}
        });
    }
}

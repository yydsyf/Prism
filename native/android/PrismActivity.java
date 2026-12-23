package app.prism.offline;

import android.app.Activity;
import android.os.Build;
import android.os.Bundle;
import android.content.ContentValues;
import android.content.Intent;
import android.content.ClipData;
import android.graphics.BitmapFactory;
import android.widget.ImageView;
import android.net.Uri;
import android.provider.MediaStore;
import android.util.Base64;
import android.view.View;
import android.view.WindowInsets;
import android.webkit.*;
import android.widget.FrameLayout;
import android.widget.Toast;
import java.io.*;

public final class PrismActivity extends Activity {
    private static final String HOME = "https://prism.invalid/index.html";
    private static final int PICK=1, CREATE=2;
        private boolean ready;
    private String shortcut,picking,selectedRoute;
    @Override protected void onSaveInstanceState(Bundle state){
        super.onSaveInstanceState(state);
        state.putString("picking",picking);
    }
    private volatile Uri chosen;
    @Override protected void onNewIntent(Intent intent){
        super.onNewIntent(intent);
        shortcut=PrismWidget.route(intent);
        dispatchShortcut();
    }
    private void dispatchShortcut(){
        if(ready&&selectedRoute!=null){
            script("openWidgetRoute('"+selectedRoute+"')");
            selectedRoute=null;
            return;
        }
        if(!ready || shortcut==null)return;
        String route=shortcut;
        shortcut=null;
        if(fileListener!=null||picking!=null||chosen!=null)return;
        web.evaluateJavascript("canOpenWidget()",answer->{
            if(!"true".equals(answer)||isFinishing()||web==null||picking!=null)return;
            picking=route;
            Intent pick=new Intent(Intent.ACTION_OPEN_DOCUMENT).addCategory(Intent.CATEGORY_OPENABLE).setType("image/*");
            try{startActivityForResult(pick,3);}
            catch(RuntimeException ex){
                try{startActivityForResult(pick.setAction(Intent.ACTION_GET_CONTENT),3);}
                catch(RuntimeException e){picking=null;toast("没有可用的图片选择器");}
            }
        });
    }
    private synchronized WebResourceResponse selectedImage(){
        Uri uri=chosen;chosen=null;
        if(uri!=null)try{
            String mime=getContentResolver().getType(uri);
            java.util.Map<String,String> headers=new java.util.HashMap<>();
            headers.put("Cache-Control","no-store");
            try(android.database.Cursor c=getContentResolver().query(uri,new String[]{android.provider.OpenableColumns.DISPLAY_NAME},null,null,null)){
                if(c!=null&&c.moveToFirst()&&!c.isNull(0))headers.put("X-Image-Name",Uri.encode(c.getString(0)));
            }catch(RuntimeException ignored){}
            return new WebResourceResponse(mime!=null&&mime.startsWith("image/")?mime:"application/octet-stream",null,200,"OK",headers,getContentResolver().openInputStream(uri));
        }catch(Exception ignored){}
        return new WebResourceResponse("text/plain","utf-8",404,"Not found",null,new ByteArrayInputStream(new byte[0]));
    }

    private WebView web;
    private ValueCallback<Uri[]> fileListener;
    private final Export export = new Export();

    @Override public void onCreate(Bundle state) {
        super.onCreate(state);
        if(state==null)shortcut=PrismWidget.route(getIntent());else picking=state.getString("picking");
        FrameLayout frame = new FrameLayout(this);
        frame.setBackgroundColor(0xff161616);
        if (Build.VERSION.SDK_INT >= 30) {
            getWindow().setDecorFitsSystemWindows(false);
            frame.setOnApplyWindowInsetsListener((v, wi) -> {
                android.graphics.Insets area = wi.getInsets(WindowInsets.Type.systemBars() | WindowInsets.Type.displayCutout());
                v.setPadding(area.left,area.top,area.right,area.bottom);
                return WindowInsets.CONSUMED;
            });
        }
        web = new WebView(this);
        web.setBackgroundColor(export.isDark() ? 0xff151515 : 0xffededea);
        frame.addView(web, -1, -1);
        setContentView(frame);
        WebSettings opts = web.getSettings();
        opts.setJavaScriptEnabled(true);
        opts.setAllowFileAccess(false);
        opts.setAllowContentAccess(false);
        opts.setMixedContentMode(WebSettings.MIXED_CONTENT_NEVER_ALLOW);
        opts.setCacheMode(WebSettings.LOAD_NO_CACHE);
        opts.setTextZoom(100);
        opts.setSupportZoom(false);
        opts.setBlockNetworkLoads(true);
        web.addJavascriptInterface(new AndroidUpdate(this,web),"PrismUpdates");
        web.setOverScrollMode(View.OVER_SCROLL_NEVER);
        web.setWebViewClient(new WebViewClient(){
            @Override public void onPageFinished(WebView view,String url){if(HOME.equals(url)){ready=true;dispatchShortcut();}}
            @Override public boolean shouldOverrideUrlLoading(WebView view, WebResourceRequest r){return true;}
            @Override public WebResourceResponse shouldInterceptRequest(WebView view, WebResourceRequest r) {
                if(!r.isForMainFrame() && "https://prism.invalid/selected".equals(r.getUrl().toString()))return selectedImage();
                if(r.isForMainFrame() && HOME.equals(r.getUrl().toString())) {
                    try {return new WebResourceResponse("text/html","utf-8",getAssets().open("index.html"));}
                    catch(IOException ignored){}
                }
                return new WebResourceResponse("text/plain","utf-8",403,"Forbidden",null,new ByteArrayInputStream(new byte[0]));
            }
        });
        web.setWebChromeClient(new WebChromeClient(){
            @Override public boolean onShowFileChooser(WebView view, ValueCallback<Uri[]> cb, FileChooserParams params) {
                if(fileListener!=null) fileListener.onReceiveValue(null);
                fileListener=cb;
                Intent pick = new Intent(Intent.ACTION_OPEN_DOCUMENT).addCategory(Intent.CATEGORY_OPENABLE).setType("image/*");
                try {startActivityForResult(pick,PICK);}
                catch (RuntimeException e) {
                    try {startActivityForResult(pick.setAction(Intent.ACTION_GET_CONTENT),PICK);}
                    catch(RuntimeException ex){fileListener=null;cb.onReceiveValue(null);toast("未找到图片选择器");}
                }
                return true;
            }
        });
        web.addJavascriptInterface(export,"PrismExport");
        web.loadUrl(HOME);
    }

    private void toast(String msg){Toast.makeText(this,msg,Toast.LENGTH_SHORT).show();}
    private void script(String js){if(web!=null&&!isFinishing())web.evaluateJavascript(js,null);}
    @Override protected void onActivityResult(int req,int status,Intent data){
        super.onActivityResult(req,status,data);
        Uri uri = status==RESULT_OK && data!=null ? data.getData() : null;
        if(uri!=null && !"content".equals(uri.getScheme()))uri=null;
        if(req==3){
            String route=picking;picking=null;
            if(uri!=null&&route!=null){
                chosen=uri;
                selectedRoute=route;dispatchShortcut();
            }
            return;
        }
        if(req==PICK && fileListener!=null){
            fileListener.onReceiveValue(uri==null?null:new Uri[]{uri});
            fileListener=null;
        } else if(req==CREATE){
            if(uri==null){script("finishSave('已取消保存')"); return;}
            final Uri target=uri;
            new Thread(()->{
                boolean open=export.openStream(target,false);
                runOnUiThread(()->script(open?"streamImage()":"finishSave('无法写入所选位置',true)"));
            }).start();
        }
    }
    @Override public void onBackPressed(){
        web.evaluateJavascript("typeof mobileBack==='function' && mobileBack()", result->{
            if(!"true".equals(result) && !isFinishing()) finish();
        });
    }
    @Override protected void onDestroy(){
        export.shutdown();
        if(fileListener!=null)fileListener.onReceiveValue(null);
        if(web!=null){
            ((FrameLayout)web.getParent()).removeView(web);
            web.removeJavascriptInterface("PrismExport");
            web.removeJavascriptInterface("PrismUpdates");
            web.destroy();web=null;
        }
        super.onDestroy();
    }

    private void offerFile(File f, boolean drag){
        if(web==null || isFinishing())return;
        Uri uri=ImageProvider.uri(f);
        try{
            ClipData clip=ClipData.newUri(getContentResolver(),"折光",uri);
            if(drag){
                ImageView thumbnail=new ImageView(this);
                int edge=(int)(88*getResources().getDisplayMetrics().density);
                BitmapFactory.Options opt=new BitmapFactory.Options();
                opt.inJustDecodeBounds=true;
                BitmapFactory.decodeFile(f.getPath(),opt);
                opt.inJustDecodeBounds=false;
                opt.inSampleSize=Math.max(1,Math.max(opt.outWidth,opt.outHeight)/edge);
                thumbnail.setImageBitmap(BitmapFactory.decodeFile(f.getPath(),opt));
                thumbnail.setScaleType(ImageView.ScaleType.FIT_CENTER);
                thumbnail.layout(0,0,edge,edge);
                boolean ok=web.startDragAndDrop(clip,new View.DragShadowBuilder(thumbnail),null,
                    View.DRAG_FLAG_GLOBAL|View.DRAG_FLAG_GLOBAL_URI_READ);
                if(!ok)toast("请在分屏中按住拖动，或轻点分享");
            }else{
                Intent send=new Intent(Intent.ACTION_SEND).setType(getContentResolver().getType(uri))
                    .putExtra(Intent.EXTRA_STREAM,uri).addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
                send.setClipData(clip);
                startActivity(Intent.createChooser(send,"分享处理结果"));
            }
        }catch(RuntimeException ex){toast("无法传递图片，可先保存到相册");}
    }
    // The page can only append to the new image currently being saved.
    // It never receives a filesystem path, an arbitrary URI or a read API.
    private final class Export {
        @JavascriptInterface public boolean isDark(){
            return getPreferences(MODE_PRIVATE).getBoolean("darkTheme", false);
        }
        @JavascriptInterface public boolean saveDark(boolean dark){
            // The bridge runs off the UI thread. Finish writing before returning.
            return getPreferences(MODE_PRIVATE).edit().putBoolean("darkTheme", dark).commit();
        }
        OutputStream stream;
        File outgoing;
        boolean dragging;
        @JavascriptInterface public synchronized boolean prepare(boolean jpg,boolean drag,long length){
            if(closed||stream!=null||length<=0)return false;
            try{
                outgoing=ImageProvider.create(PrismActivity.this,jpg);
                stream=new BufferedOutputStream(new FileOutputStream(outgoing),65536);
                expected=length;written=0;dragging=drag;
                return true;
            }catch(Exception e){abort();return false;}
        }
        Uri galleryItem;
        boolean closed;
        long expected, written;
        synchronized boolean openStream(Uri uri,boolean gallery){
            if(gallery)galleryItem=uri;
            try{
                if(closed)throw new IOException();
                OutputStream dest=getContentResolver().openOutputStream(uri,"w");
                if(dest==null)throw new IOException();
                stream=new BufferedOutputStream(dest,65536);
                written=0;
                return true;
            }catch(Exception ex){abort();return false;}
        }
        @JavascriptInterface public synchronized int start(String stem,boolean jpeg,long length){
            if(closed||stream!=null||length<=0)return 0;
            expected=length;
            String name=stem.replaceAll("[^\\p{L}\\p{N}_-]","_");
            if(name.length()>52)name=name.substring(0,52);
            final String title=name+"_"+System.currentTimeMillis()+(jpeg?".jpg":".png");
            final String type=jpeg?"image/jpeg":"image/png";
            try{
                if(Build.VERSION.SDK_INT<29){
                    runOnUiThread(()->{
                        Intent create=new Intent(Intent.ACTION_CREATE_DOCUMENT).addCategory(Intent.CATEGORY_OPENABLE)
                            .setType(type).putExtra(Intent.EXTRA_TITLE,title);
                        try{startActivityForResult(create,CREATE);}
                        catch(RuntimeException e){script("finishSave('系统没有可用的保存位置',true)");}
                    });
                    return 2;
                }
                ContentValues v=new ContentValues();
                v.put(MediaStore.Images.Media.DISPLAY_NAME,title);
                v.put(MediaStore.Images.Media.MIME_TYPE,type);
                v.put(MediaStore.Images.Media.RELATIVE_PATH,"Pictures/Prism");
                v.put(MediaStore.Images.Media.IS_PENDING,1);
                Uri target=getContentResolver().insert(MediaStore.Images.Media.EXTERNAL_CONTENT_URI,v);
                if(target!=null && openStream(target,true))return 1;
            }catch(Exception ex){abort();}
            return 0;
        }
        @JavascriptInterface public synchronized boolean append(String encoded){
            if(stream==null||encoded.length()>262144)return false;
            try{
                byte[] bytes=Base64.decode(encoded,Base64.NO_WRAP);
                if(written+bytes.length>expected)throw new IOException();
                stream.write(bytes);
                written+=bytes.length;
                return true;
            }catch(Exception e){abort();return false;}
        }
        @JavascriptInterface public synchronized int commit(){
            try {
                if(stream==null||written!=expected)throw new IOException();
                stream.close();stream=null;
                if(outgoing!=null){
                    File ready=outgoing;outgoing=null;
                    boolean drag=dragging;
                    runOnUiThread(()->offerFile(ready,drag));
                    return 3;
                }
                if(galleryItem!=null){
                    ContentValues published=new ContentValues();
                    published.put(MediaStore.Images.Media.IS_PENDING,0);
                    if(getContentResolver().update(galleryItem,published,null,null)!=1)throw new IOException();
                    galleryItem=null;
                    return 1;
                }
                return 2;
            }catch(Exception e){abort();return 0;}
        }
        @JavascriptInterface public synchronized void abort(){
            try{if(stream!=null)stream.close();}catch(Exception ignored){}
            stream=null;
            if(outgoing!=null){outgoing.delete();outgoing=null;}
            try{if(galleryItem!=null)getContentResolver().delete(galleryItem,null,null);}catch(Exception ignored){}
            galleryItem=null;
        }
        synchronized void shutdown(){closed=true;abort();}
    }
}

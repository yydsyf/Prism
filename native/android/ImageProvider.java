package app.prism.offline;

import android.content.*;
import android.database.Cursor;
import android.database.MatrixCursor;
import android.net.Uri;
import android.os.ParcelFileDescriptor;
import android.provider.OpenableColumns;
import java.io.*;
import java.util.UUID;

// Per-file read grants only. The original document is never exposed.
public final class ImageProvider extends ContentProvider {
    static final String HOST="app.prism.offline.images";
    static File directory(Context c){return new File(c.getCacheDir(),"outgoing");}
    static File create(Context c,boolean jpg) throws IOException {
        File dir=directory(c);
        if(!dir.isDirectory()&&!dir.mkdirs())throw new IOException();
        File[] old=dir.listFiles();
        if(old!=null)for(File f:old)
            if(f.isFile()&&f.lastModified()<System.currentTimeMillis()-86400000L)f.delete();
        return new File(dir,"Prism-"+UUID.randomUUID()+(jpg?".jpg":".png"));
    }
    static Uri uri(File f){return new Uri.Builder().scheme("content").authority(HOST).appendPath(f.getName()).build();}
    private File resolve(Uri u){
        String name=u.getLastPathSegment();
        if(!HOST.equals(u.getAuthority())||u.getPathSegments().size()!=1||name==null||
            !name.matches("Prism-[a-f0-9-]{36}\\.(jpg|png)"))throw new IllegalArgumentException();
        return new File(directory(getContext()),name);
    }
    @Override public boolean onCreate(){return true;}
    @Override public String getType(Uri u){return resolve(u).getName().endsWith(".png")?"image/png":"image/jpeg";}
    @Override public ParcelFileDescriptor openFile(Uri u,String mode) throws FileNotFoundException {
        if(!"r".equals(mode))throw new FileNotFoundException();
        return ParcelFileDescriptor.open(resolve(u),ParcelFileDescriptor.MODE_READ_ONLY);
    }
    @Override public Cursor query(Uri u,String[] columns,String clause,String[] args,String order){
        File f=resolve(u);
        if(columns==null)columns=new String[]{OpenableColumns.DISPLAY_NAME,OpenableColumns.SIZE};
        MatrixCursor cursor=new MatrixCursor(columns);
        MatrixCursor.RowBuilder row=cursor.newRow();
        for(String column:columns){
            if(OpenableColumns.DISPLAY_NAME.equals(column))row.add(f.getName());
            else if(OpenableColumns.SIZE.equals(column))row.add(f.length());
            else if("mime_type".equals(column))row.add(getType(u));
            else row.add(null);
        }
        return cursor;
    }
    @Override public Uri insert(Uri u,ContentValues v){throw new UnsupportedOperationException();}
    @Override public int delete(Uri u,String s,String[] a){throw new UnsupportedOperationException();}
    @Override public int update(Uri u,ContentValues v,String s,String[] a){throw new UnsupportedOperationException();}
}

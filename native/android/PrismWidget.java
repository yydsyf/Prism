package app.prism.offline;

import android.app.PendingIntent;
import android.appwidget.*;
import android.content.*;
import android.widget.RemoteViews;

public class PrismWidget extends AppWidgetProvider {
    public static final class Wide extends PrismWidget {}
    private static final String KEY="app.prism.offline.OPEN.";
    private static final String[] ROUTES={"standard.decode","standard.encode","social.decode","social.encode"};
    static String route(Intent intent){
        if(intent==null || (intent.getFlags() & Intent.FLAG_ACTIVITY_LAUNCHED_FROM_HISTORY)!=0)return null;
        for(String route:ROUTES)if((KEY+route).equals(intent.getAction()))return route;
        return null;
    }
    @Override public void onAppWidgetOptionsChanged(Context ctx,AppWidgetManager manager,int id,android.os.Bundle options){
        onUpdate(ctx,manager,new int[]{id});
    }
    @Override public void onUpdate(Context ctx,AppWidgetManager manager,int[] ids){
        for(int id:ids){
            android.os.Bundle opts=manager.getAppWidgetOptions(id);
            int height=opts.getInt(AppWidgetManager.OPTION_APPWIDGET_MAX_HEIGHT);
            int width=opts.getInt(AppWidgetManager.OPTION_APPWIDGET_MIN_WIDTH);
            int landscapeHeight=opts.getInt(AppWidgetManager.OPTION_APPWIDGET_MIN_HEIGHT);
            int landscapeWidth=opts.getInt(AppWidgetManager.OPTION_APPWIDGET_MAX_WIDTH);
            manager.updateAppWidget(id,new RemoteViews(layout(ctx,landscapeWidth,landscapeHeight),layout(ctx,width,height)));
        }
    }
    private RemoteViews layout(Context ctx,int width,int height){
        boolean wide=this instanceof Wide;
        int[] buttons={R.id.decode,R.id.encode,R.id.social_decode,R.id.social_encode};
        int layout;
        if(!wide)layout=height>=220&&width<height?R.layout.compact_tall:R.layout.compact;
        else if(height>=236&&width>=330)layout=R.layout.wide_tall;
        else if(height>=236)layout=R.layout.wide_grid;
        else if(height>=165&&width>=210&&width<height*2)layout=R.layout.wide_dense;
        else layout=R.layout.wide;
        RemoteViews views=new RemoteViews(ctx.getPackageName(),layout);
        for(int i=0;i<(wide?4:2);i++){
            Intent open=new Intent(ctx,PrismActivity.class).setAction(KEY+ROUTES[i])
                .addFlags(Intent.FLAG_ACTIVITY_NEW_TASK|Intent.FLAG_ACTIVITY_CLEAR_TOP|Intent.FLAG_ACTIVITY_SINGLE_TOP);
            views.setOnClickPendingIntent(buttons[i],PendingIntent.getActivity(ctx,i,open,PendingIntent.FLAG_IMMUTABLE|PendingIntent.FLAG_UPDATE_CURRENT));
        }
        return views;
    }
}

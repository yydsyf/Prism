const fs=require('node:fs');
const base=__dirname+'/';
const read=p=>fs.readFileSync(base+p,'utf8');
function write(file,data){const path=require('node:path');fs.mkdirSync(path.dirname(base+file),{recursive:true});fs.writeFileSync(base+file,data)}
const xml='xmlns:android="http://schemas.android.com/apk/res/android"';
const layout=require('./widget-design.cjs')(write,read,xml);

for(const wide of [false,true]){
 const name=wide?'wide':'compact';

 write('res/xml/'+name+'.xml',`<appwidget-provider ${xml} android:minWidth="${wide?250:110}dp" android:minHeight="110dp" android:targetCellWidth="${wide?4:2}" android:targetCellHeight="2" android:resizeMode="horizontal|vertical" android:updatePeriodMillis="0" android:initialLayout="@layout/${name}" android:previewLayout="@layout/${wide?'wide_grid':'compact_tall'}" android:widgetCategory="home_screen"/>`);
 write('res/layout/'+name+'.xml',layout(wide));
 write('res/layout/'+name+'_tall.xml',layout(wide,wide?'row':'stack'));
 if(wide)for(const variant of ['grid','dense'])write('res/layout/wide_'+variant+'.xml',layout(true,variant));
}

const {Resvg}=require('@resvg/resvg-js');
module.exports=(write,read,xml)=>{
const svg=(w,h,body)=>`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${w} ${h}" width="${w}" height="${h}">${body}</svg>`;
const {lens,crystal}=require('./glass.cjs');
for(const dark of [false,true]){
 const suffix=dark?'-night':'';
 const ink=dark?'#F5F6F5':'#17191B', muted=dark?'#D8E0E9':'#374356';
 const asset=(name,source,w)=>write('res/drawable'+suffix+'-nodpi/'+name+'.png',new Resvg(source,{fitTo:{mode:'width',value:w}}).render().asPng());
 write('res/values'+suffix+'/palette.xml',`<resources><color name="ink">${ink}</color><color name="muted">${muted}</color><color name="line">${dark?'#42464B':'#D1D5D7'}</color></resources>`);
 write('res/drawable'+suffix+'/panel.xml',`<layer-list ${xml}>
  <item><shape><gradient android:angle="315" android:startColor="${dark?'#DA303A48':'#E9F8FCFF'}" android:centerColor="${dark?'#CB101722':'#CFDBE5EE'}" android:endColor="${dark?'#DE252F39':'#E6F8FBFF'}"/><corners android:radius="21dp"/><stroke android:width="0.85dp" android:color="${dark?'#29C4D3E6':'#50FFFFFF'}"/></shape></item>
  <item android:left="1dp" android:right="1dp" android:top="1dp" android:bottom="1dp"><shape><solid android:color="#00000000"/><corners android:radius="20dp"/><stroke android:width="1dp" android:color="#08FFFFFF"/></shape></item></layer-list>`);
 write('res/drawable'+suffix+'-xxxhdpi/lens.9.png',lens(dark));
 const map=read('../../assets/contour-a.svg').replace('stroke="#000"',`stroke="${ink}"`).replaceAll('stroke-width="1"','stroke-width="2"');
 asset('terrain',map,720);
 asset('brand',svg(145,30,`<path fill="${ink}" d="M0 27 14 3h8L8 27zm11 0 5-8h5l-3-4 5-9 12 21z"/>
 <g transform="translate(43 5)" fill="${ink}" fill-rule="evenodd">
 <path d="M0 0h14l4 4v8l-4 3H6v5H0zM6 5v5h6V5zM21 0h14l4 4v7l-4 3 5 6h-7l-4-6h-2v6h-6zM27 5v4h6V5zM43 0h6v20h-6zM56 0h14v5H59v2l9 2 3 3v5l-3 3H53v-5h12v-2l-9-2-3-3V3zM75 0h7l5 9 5-9h7v20h-6V9l-5 9h-2l-5-9v11h-6z"/></g>`),580);
 asset('spectrum',svg(48,12,['#ff21bc','#ffe919','#13dca4'].map((c,i)=>`<path fill="${c}" transform="translate(${i*14})" d="M7 0h12l-7 12H0z"/>`).join('')),192);
 for(const encode of [false,true]){
   const body=crystal(encode,dark);
   asset(encode?'pieces':'joined',svg(100,80,body),400);
 }
}
write('res/drawable/key.xml',`<ripple ${xml} android:color="#56FFFFFF"><item android:drawable="@drawable/lens"/></ripple>`);
const full='android:layout_width="match_parent" android:layout_height="match_parent"';
const flex='android:layout_width="0dp" android:layout_weight="1" android:layout_height="match_parent"';
const stack='android:layout_width="match_parent" android:layout_weight="1" android:layout_height="0dp"';
function key(social,encode){
 const text=encode?'混淆':'解混淆',id=(social?'social_':'')+(encode?'encode':'decode');
 return `<LinearLayout ${flex} android:layout_marginStart="${encode?5:0}dp" android:id="@+id/${id}" android:gravity="center" android:orientation="vertical" android:background="@drawable/key" android:contentDescription="${social?'折光专属':'标准模式'}，${text}，选择图片" android:paddingTop="5dp" android:paddingBottom="7dp">
 <ImageView ${stack} android:layout_marginHorizontal="4dp" android:scaleType="fitCenter" android:src="@drawable/${encode?'pieces':'joined'}"/>
 <TextView android:layout_width="match_parent" android:layout_height="19dp" android:gravity="center" android:text="${text}" android:textSize="14sp" android:autoSizeTextType="uniform" android:autoSizeMinTextSize="10sp" android:autoSizeMaxTextSize="15sp" android:autoSizeStepGranularity="1sp" android:includeFontPadding="false" android:textColor="@color/ink" android:textStyle="bold" android:maxLines="1"/>
 </LinearLayout>`;
}
function tallKey(social,encode,variant){
 const row=variant==='row'||variant==='dense',dense=variant==='dense';
 const size=dense?30:row?61:variant==='grid'?60:70;
 const id=(social?'social_':'')+(encode?'encode':'decode');
 const text=encode?'混淆':'解混淆',title=social?'折光专属':'标准模式';
 return `<LinearLayout ${stack} android:layout_marginTop="${encode?8:0}dp" android:id="@+id/${id}" android:gravity="center" android:orientation="${row?'horizontal':'vertical'}" android:background="@drawable/key" android:contentDescription="${title}，${text}，选择图片">
 <ImageView android:layout_width="${size}dp" android:layout_height="${Math.round(size*.79)}dp" android:scaleType="fitCenter" android:src="@drawable/${encode?'pieces':'joined'}"/>
 <TextView android:layout_width="${dense?49:66}dp" android:layout_height="${dense?20:24}dp" android:gravity="center" android:layout_marginTop="${row?0:3}dp" android:text="${text}" android:textSize="18sp" android:includeFontPadding="false" android:textColor="@color/ink" android:textStyle="bold" android:maxLines="1" android:autoSizeTextType="uniform" android:autoSizeMinTextSize="12sp" android:autoSizeMaxTextSize="${dense?14:18}sp" android:autoSizeStepGranularity="1sp"/>
 </LinearLayout>`;
}
function group(social,wide,variant){
 const tall=!!variant&&variant!=="dense";
 return `<LinearLayout ${flex} android:orientation="vertical">
 ${wide?`<TextView android:layout_width="match_parent" android:layout_height="${tall?31:20}dp" android:gravity="center" android:text="${social?'折光专属':'标准模式'}" android:textColor="@color/muted" android:textSize="${tall?16:12}sp" android:textStyle="bold" android:includeFontPadding="false" android:maxLines="1" android:layout_marginBottom="3dp"/>`:''}
 <LinearLayout ${stack} android:orientation="${variant?"vertical":"horizontal"}">${variant?tallKey(social,false,variant)+tallKey(social,true,variant):key(social,false)+key(social,true)}</LinearLayout></LinearLayout>`;
}
return (wide,variant)=>`<FrameLayout ${xml} ${full} android:id="@android:id/background" android:background="@drawable/panel">
 <ImageView android:layout_width="match_parent" android:layout_height="match_parent" android:src="@drawable/terrain" android:scaleType="fitXY" android:alpha="0.075"/>
 <LinearLayout ${full} android:padding="${variant==="row"?16:9}dp" android:orientation="vertical">
 <LinearLayout android:layout_width="match_parent" android:layout_height="${variant==="row"?26:19}dp" android:layout_marginHorizontal="4dp" android:layout_marginBottom="5dp" android:gravity="center_vertical">
 <ImageView android:layout_width="0dp" android:layout_weight="1" android:layout_height="match_parent" android:src="@drawable/brand" android:scaleType="fitStart"/>
 <ImageView android:layout_width="${wide?37:23}dp" android:layout_height="match_parent" android:layout_marginStart="4dp" android:src="@drawable/spectrum" android:scaleType="fitCenter"/>
 </LinearLayout>
 <LinearLayout ${stack} android:orientation="horizontal">${group(false,wide,variant)}${wide?`<TextView android:layout_width="1dp" android:layout_height="match_parent" android:layout_marginHorizontal="6dp" android:background="@color/line"/>${group(true,wide,variant)}`:''}</LinearLayout>
 </LinearLayout></FrameLayout>`;
};

const {PNG}=require('pngjs');
// Stretch the face, keeping the bevel and rounded corners at a fixed dp size.
function lens(dark){
 const n=320, side=n+2, img=new PNG({width:side,height:side});
 function marker(x,y){img.data.writeUInt32BE(255,4*(y*side+x))}
 for(let i=1;i<=n;i++){
   if(i>62&&i<=n-62){marker(i,0);marker(0,i)}
   marker(i,n+1);marker(n+1,i);
 }
 const clamp=t=>Math.min(1,Math.max(0,t));
 const bell=(d,s)=>Math.exp(-d*d/(s*s));
 for(let y=0;y<n;y++)for(let x=0;x<n;x++){
   const u=x/n,v=y/n, qx=Math.abs(x-159.5)-105,qy=Math.abs(y-156)-103;
   const d=50-Math.hypot(Math.max(qx,0),Math.max(qy,0))-Math.min(Math.max(qx,qy),0);
   const k=4*((y+1)*side+x+1);
   const sweep=bell(u*.82+v*.52-.24,.19),glint=bell(u+.65*v-.24,.21)+.62*bell(u+.65*v-1.38,.22);
   const edge=bell(d-1.1,1.35),inner=bell(d-4,2.8);
   const light=dark? 66-32*v+21*sweep+9*bell(v,.17):253-21*v+10*sweep;
   const shine=edge*(.025+.055*(1-v)+.16*glint)+inner*.038+bell(d,15)*.052;
   let rgb=dark?[light-5,light+1,light+10]:[light-4,light,light+5];
   let alpha=dark?.56+.16*v:.62+.12*(1-v);
   if(d<0){
     rgb=dark?[3,7,14]:[44,66,89];alpha=(dark?.35:.17)*bell(d,2+6*v);
   }else{
     alpha+=shine*(1-alpha);
     rgb=rgb.map(c=>c+(255-c)*clamp(shine)-16*bell(d-5,3)*v);
   }
   rgb.forEach((c,i)=>img.data[k+i]=Math.round(255*clamp(c/255)));
   img.data[k+3]=Math.round(255*clamp(alpha));
 }
 return PNG.sync.write(img);
}

function crystal(encode,dark){
 // Each tile has a satin face and two separately lit sides. No perimeter strokes.
 const ramp=(id,colors,axis='x1=".18" y1="0" x2=".72" y2="1"')=>
   `<linearGradient id="${id}" ${axis}>${colors.map((c,i)=>`<stop offset="${i/(colors.length-1)}" stop-color="${c}"/>`).join('')}</linearGradient>`;
 const color=encode?
   [['#fff8a4','#ffe953','#ffcc15'],['#f6bd23','#e99707'],['#ad610a','#da8905']]:
   [['#abffe3','#56edc1','#0bd0aa'],['#21c39f','#0aaa90'],['#046f68','#079686']];
 const neutral=dark?
   [['#f3f6fa','#d1dae4','#9dacbf'],['#9aaabe','#78899e'],['#47576e','#687c90']]:
   [['#8b9aaa','#516176','#334258'],['#415469','#28384d'],['#112032','#233247']];
 const material=(id,c)=>ramp(id,c[0])+ramp(id+'L',c[1],'x2=".95" y2=".3"')+ramp(id+'R',c[2],'x2="1" y2=".2"');
 const defs=`<defs>${material('a',color)}${material('b',neutral)}
 <radialGradient id="shade"><stop stop-color="#081524" stop-opacity=".48"/><stop offset=".55" stop-color="#081524" stop-opacity=".23"/><stop offset="1" stop-color="#081524" stop-opacity="0"/></radialGradient>
 <linearGradient id="gleam" x1="0" y1=".3" x2="1" y2=".55"><stop stop-color="#e6f7ff" stop-opacity=".04"/><stop offset=".39" stop-color="#e6f7ff" stop-opacity=".18"/><stop offset=".41" stop-color="#e6f7ff" stop-opacity="0"/></linearGradient></defs>`;
 function slab(x,y,w,h,t){
   const face='M-18 -2L-4 -9.3Q0 -11.3 4 -9.3L18 -2Q21.9 0 18 2L4 9.3Q0 11.3 -4 9.3L-18 2Q-21.9 0 -18 -2Z';
   return `<g transform="translate(${x} ${y}) scale(${w/40})">
     <path d="M-19.95 0v${h}q0 1 1.95 2L-4 ${h+9.3}q4 2 8 0L18 ${h+2}q1.95 -1 1.95 -2V0Z" fill="url(#${t}L)"/>
     <path d="M0 1V${h+10.3}Q2 ${h+10.3} 4 ${h+9.3}L18 ${h+2}q1.95 -1 1.95 -2V0Z" fill="url(#${t}R)"/>
     <path d="${face}" fill="url(#${t})"/>
     <path d="${face}" fill="url(#gleam)"/>
   </g>`;
 }
 const shadow=(x,y,w)=>`<ellipse cx="${x}" cy="${y}" rx="${w}" ry="${w*.34}" fill="url(#shade)"/>`;
 return defs+(encode?
  shadow(25,50,24)+shadow(76,50,23)+shadow(50,71,24)+shadow(50,30,22)+slab(50,13,37,8,'b')+slab(23,35,38,9,'a')+slab(77,32,38,9,'b')+slab(50,55,39,9,'a'):
  shadow(51,63,46)+slab(50,44,84,3.8,'a')+shadow(50,43,40)+slab(50,14,39,8,'b')+slab(28.5,25.5,39,8,'b')+slab(71.5,25.5,39,8,'a')+slab(50,37,39,8,'b'));
}
module.exports={lens,crystal};

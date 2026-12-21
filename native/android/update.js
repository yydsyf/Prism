(()=>{
 const badge=document.querySelector('.app-version'),box=$('apkBox'),go=$('apkAction'),later=$('apkLater');
 const label='当前版本 '+badge.textContent;
 let next='',state='idle';
 badge.tabIndex=0;badge.setAttribute('role','button');badge.setAttribute('aria-label',label+'，检查更新');
 badge.onclick=()=>{
   if(!box.open)box.showModal();
   if(!next&&state!=='checking')PrismUpdates.check(true);
 };
 badge.onkeydown=e=>{if(e.key==='Enter'||e.key===' '){e.preventDefault();badge.click()}};
 later.onclick=$('apkClose').onclick=()=>box.close();
 go.onclick=()=>{
   if(state==='queued'||state==='saved'){PrismUpdates.downloads();return}
   go.disabled=true;
   if(next)PrismUpdates.download();else PrismUpdates.check(true);
 };
 window.prismUpdate=(status,version,prompt)=>{
   state=status;next=version;
   badge.classList.toggle('new',!!next);
   const messages={
    checking:['正在检查新版本…',label],
    current:['已是最新版本',label],
    ready:['发现新版 V'+next,label+'。点击后直接下载 APK，下载完成后点开安装包确认更新。'],
    failed:['暂时无法检查更新','请稍后重试，图片处理仍可离线使用。'],
    queued:['已交给系统下载','请在通知栏查看进度。下载完成后，在下载记录中点开「折光 V'+next+'」确认安装。'],
    saved:['新版已下载','请在系统下载记录中打开折光 V'+next+' 安装包。'],
    noViewer:['请打开文件管理器','在「下载」目录中找到 Prism-'+next+'.apk，点开确认安装。'],
    blocked:['无法开始下载','请检查系统下载管理器是否启用，以及存储空间是否充足。']
   };
   $('apkState').textContent=messages[state][0];$('apkHint').textContent=messages[state][1];
   go.disabled=state==='checking';
   go.textContent=(state==='queued'||state==='saved')?'打开下载记录':next?'下载新版':'检查更新';
   later.textContent=state==='ready'?'稍后再说':'关闭';
   if(prompt&&!box.open){
     if(document.hidden||busy||saving||current||document.querySelector('dialog[open]'))notify('有新版 V'+next+'，点顶部版本号下载');
     else box.showModal();
   }
 };
 $('apkHint').textContent=label;
 setTimeout(()=>PrismUpdates.check(false),2800);
})();

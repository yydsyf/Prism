function canOpenWidget(){
  if(busy||saving||document.querySelector('dialog[open]')){
    notify('请先完成当前操作');return false;
  }
  document.getElementById('launch')?.remove();
  return true;
}
async function openWidgetRoute(route){
  const task=begin();
  try{
    const response=await fetch('/selected',{cache:'no-store'});
    if(!response.ok)throw Error('无法读取所选图片');
    const data=await response.blob();
    if(task!==busy)return;
    task.widget=route.split('.');
    expand(false);
    const name=decodeURIComponent(response.headers.get('X-Image-Name')||'图片');
    await receive(task,new File([data],name,{type:data.type}),null);
  }catch(error){fail(task,error)}
}

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web.Script.Serialization;

sealed partial class Studio {
 CancellationTokenSource updateStop;
 WindowsRelease readyRelease;
 bool installing,checking,startedChecks;
 void PostUpdate(string state,bool prompt){
  if(IsDisposed||Disposing||view.CoreWebView2==null)return;
  var json=new JavaScriptSerializer().Serialize(new{
   type="update",state,prompt,enabled=DesktopUpdate.Enabled,
   version=readyRelease==null?"":readyRelease.Version.ToString(),
   notes=readyRelease==null?"":readyRelease.Notes
  });
  view.CoreWebView2.PostWebMessageAsJson(json);
 }
 async void CheckUpdate(bool manual){
  if(checking||installing||testing||(!manual&&!DesktopUpdate.Enabled))return;
  checking=true;updateStop=new CancellationTokenSource();var token=updateStop.Token;
  PostUpdate("checking",false);
  try{
   var version=await Task.Run(()=>DesktopUpdate.Check(manual,()=>{
    if(!token.IsCancellationRequested)BeginInvoke(new Action(()=>PostUpdate("loading",false)));
   },token));
   if(token.IsCancellationRequested||IsDisposed||Disposing)return;
   readyRelease=version;
   PostUpdate(version==null?"current":"ready",version!=null);
  }catch(Exception){
   if(!token.IsCancellationRequested&&!IsDisposed)PostUpdate("failed",false);
  }finally{checking=false;}
 }
 async void UpdateMessage(string message){
  try{
   if(message=="update:init"&&!startedChecks){
    startedChecks=true;
    if(windowReady && startupCover==null)DesktopInstall.Ready();
    PostUpdate("idle",false);
    if(testing)return;
    await Task.Delay(2800);
    if(IsDisposed||Disposing)return;
    await Task.Run((Action)DesktopInstall.CleanPrevious);
    if(!IsDisposed&&!Disposing)CheckUpdate(false);
   }else if(message=="update:check")CheckUpdate(true);
   else if((message=="update:on"||message=="update:off")&&!installing){
    bool enable=message=="update:on";
    DesktopUpdate.SetEnabled(enable);
    if(!enable&&updateStop!=null)updateStop.Cancel();
    PostUpdate(readyRelease!=null?"ready":"idle",false);
    if(enable)CheckUpdate(false);
   }else if(message=="update:restart"&&!installing&&!checking&&readyRelease!=null){
    installing=true;PostUpdate("installing",false);
    try{
     if(await Task.Run(()=>DesktopInstall.Install(readyRelease))){
      installing=false;Close();return;
     }
     PostUpdate("restartFailed",false);
    }finally{installing=false;}
   }
  }catch(Exception){if(!IsDisposed)PostUpdate(message=="update:restart"?"restartFailed":"failed",false);}
 }
}

using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Principal;

static class DesktopInstall {
 const string Prefix=@"Local\PrismReady-";
 static string Backup(string target){return target+".prism-previous";}
 public static void Ready(){
  var args=Environment.GetCommandLineArgs();Guid id;
  if(args.Length!=3||args[1]!="--updated"||!Guid.TryParseExact(args[2],"N",out id))return;
  try{using(var ev=EventWaitHandle.OpenExisting(Prefix+args[2]))ev.Set();}
  catch(WaitHandleCannotBeOpenedException){}
 }
 public static void CleanPrevious(){
  try{
   var file=Backup(Application.ExecutablePath);
   if(!File.Exists(file)||new FileInfo(file).Length>WindowsRelease.Limit)return;
   var previous=WindowsRelease.Verify(File.ReadAllBytes(file)).Version;
   if(previous<DesktopUpdate.Running){File.Delete(file);DesktopUpdate.ForgetDownload(previous);}
  }catch(Exception){}
 }
 public static bool Install(WindowsRelease expected){
  if(expected==null||expected.Version<=DesktopUpdate.Running)throw new InvalidDataException();
  var identity=new WindowsPrincipal(WindowsIdentity.GetCurrent());
  if(identity.IsInRole(WindowsBuiltInRole.Administrator))throw new IOException("请使用普通权限运行");
  var target=Application.ExecutablePath;
  var backup=Backup(target);
  var id=Guid.NewGuid().ToString("N");
  var stage=target+"."+id+".pending";
  var data=DesktopUpdate.Candidate();
  var verified=WindowsRelease.Verify(data);
  if(verified.Version!=expected.Version||verified.Digest!=expected.Digest)throw new InvalidDataException();
  if(WindowsRelease.Verify(File.ReadAllBytes(target)).Version!=DesktopUpdate.Running)throw new IOException("当前文件已更新");
  CleanPrevious();
  if(File.Exists(backup))throw new IOException("上次备份仍在使用");
  try{
   using(var f=File.Open(stage,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
    f.Write(data,0,data.Length);f.Flush(true);
   }
   if(WindowsRelease.Verify(File.ReadAllBytes(stage)).Digest!=expected.Digest)throw new InvalidDataException();
   using(var ok=new EventWaitHandle(false,EventResetMode.ManualReset,Prefix+id)){
    File.Move(target,backup);
    bool moved=false,success=false;
    try{
     File.Move(stage,target);moved=true;
     using(var locked=File.Open(target,FileMode.Open,FileAccess.Read,FileShare.Read)){
      if(WindowsRelease.Verify(File.ReadAllBytes(target)).Digest!=expected.Digest)throw new InvalidDataException();
      using(var child=Process.Start(new ProcessStartInfo(target,"--updated "+id){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(target)})){
       for(int n=0;n<300;n++){
        if(ok.WaitOne(150)){success=true;return true;}
        if(child.HasExited)return false;
       }
       // Keep both copies if the new window is slow. Never terminate a user's process.
       success=true;
       return false;
      }
     }
    }finally{
     if(!success){
      if(moved)File.Move(target,stage);
      File.Move(backup,target);
     }
    }
   }
  }finally{try{File.Delete(stage);}catch(IOException){}}
 }
}

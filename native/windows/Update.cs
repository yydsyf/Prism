using System;
using System.IO;
using System.Net;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;

static class DesktopUpdate {
 const string Address="https://prismimg.cn/download/prism.exe";
 internal static readonly Version Running=new Version(Assembly.GetExecutingAssembly().GetName().Version.ToString(3));
 static readonly string Folder=Path.Combine(Prism.Home,"Updates");
 static readonly string Disabled=Path.Combine(Folder,"manual-only");
 static readonly string Last=Path.Combine(Folder,"checked-"+Running);
 static readonly string Cache=Path.Combine(Folder,"ready-"+Running+".bin");
 public static bool Enabled{get{return !File.Exists(Disabled);}}
 public static byte[] Candidate(){
  if(new FileInfo(Cache).Length>WindowsRelease.Limit)throw new InvalidDataException();
  return File.ReadAllBytes(Cache);
 }
 public static void ForgetDownload(Version previous){
  var file=Path.Combine(Folder,"ready-"+previous+".bin");
  if(File.Exists(file)&&VerifyFile(file).Version==Running)File.Delete(file);
 }
 public static void SetEnabled(bool value){
  Directory.CreateDirectory(Folder);
  if(value)File.Delete(Disabled);else File.WriteAllText(Disabled,"1");
 }
 static byte[] Download(int size,bool tail,CancellationToken stop){
  if(ServicePointManager.SecurityProtocol!=0)ServicePointManager.SecurityProtocol|=SecurityProtocolType.Tls12;
  var req=(HttpWebRequest)WebRequest.Create(Address+"?update="+Guid.NewGuid().ToString("N"));
  req.AllowAutoRedirect=false;req.Timeout=15000;req.ReadWriteTimeout=25000;
  if(tail)req.AddRange(-WindowsRelease.Tail);
  using(stop.Register(req.Abort))
  using(var response=(HttpWebResponse)req.GetResponse()){
   if(response.StatusCode!=(tail?HttpStatusCode.PartialContent:HttpStatusCode.OK)||response.ContentLength!=size)
    throw new InvalidDataException("官网暂未提供匹配的版本信息");
   using(var input=response.GetResponseStream()){
    var bytes=new byte[size];int n=0;
    while(n<size){
     stop.ThrowIfCancellationRequested();
     int count=input.Read(bytes,n,size-n);if(count==0)throw new EndOfStreamException();n+=count;
    }
    return bytes;
   }
  }
 }
 static WindowsRelease VerifyFile(string file){
  if(new FileInfo(file).Length>WindowsRelease.Limit)throw new InvalidDataException();
  return WindowsRelease.Verify(File.ReadAllBytes(file));
 }
 public static WindowsRelease Check(bool manual,Action downloading,CancellationToken stop){
  return CheckCore(manual,downloading,stop,Download);
 }
 internal static WindowsRelease CheckCore(bool manual,Action downloading,CancellationToken stop,Func<int,bool,CancellationToken,byte[]> fetch){
  Directory.CreateDirectory(Folder);
  WindowsRelease ready=null;
  if(File.Exists(Cache)){
   try{ready=VerifyFile(Cache);}catch(Exception){File.Delete(Cache);}
  }
  if(ready!=null&&ready.Version<=Running)ready=null;
  var age=DateTime.UtcNow-File.GetLastWriteTimeUtc(Last);
  if(!manual&&age.TotalDays>=0&&age.TotalDays<1)return ready;
  WindowsRelease release;
  try{release=WindowsRelease.Read(fetch(WindowsRelease.Tail,true,stop));}
  catch{if(!manual&&ready!=null)return ready;throw;}
  if(release.Version<=Running){File.Delete(Cache);File.WriteAllText(Last,"");return null;}
  if(ready==null||release.Digest!=ready.Digest){
   downloading();var bytes=fetch(release.Length,false,stop);
   ready=WindowsRelease.Verify(bytes);
   if(ready.Version!=release.Version||ready.Digest!=release.Digest)throw new InvalidDataException("版本已改变，请重试");
   stop.ThrowIfCancellationRequested();
   var temp=Cache+"."+Guid.NewGuid().ToString("N");
   try{
    File.WriteAllBytes(temp,bytes);
    if(File.Exists(Cache))File.Replace(temp,Cache,null);else File.Move(temp,Cache);
   }finally{File.Delete(temp);}
  }
  File.WriteAllText(Last,"");
  return ready;
 }
}

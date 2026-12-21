using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Security.Cryptography;

sealed class WindowsRelease {
 public const int Tail=1024, Header=640, Limit=64*1024*1024;
 public Version Version;
 public int Length;
 public string Digest, Notes;
 public static string Hash(byte[] data,int length){
  using(var h=SHA256.Create())return Convert.ToBase64String(h.ComputeHash(data,0,length));
 }
 public static WindowsRelease Read(byte[] footer){
  if(footer.Length!=Tail)throw new InvalidDataException("更新信息不完整");
  using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("ReleasePublic"))
  using(var reader=new StreamReader(stream))
  using(var rsa=new RSACryptoServiceProvider(new CspParameters(24))){
   rsa.PersistKeyInCsp=false;
   rsa.FromXmlString(reader.ReadToEnd());
   if(!rsa.VerifyData(footer.Take(Header).ToArray(),"SHA256",footer.Skip(Header).ToArray()))
    throw new InvalidDataException("发布签名不匹配");
  }
  var s=Encoding.UTF8.GetString(footer,0,Header).TrimEnd('\0').Split('\n');
  if(s.Length!=5||s[0]!="PRISM-WIN-X64/1")throw new InvalidDataException("无法识别的更新包");
  var r=new WindowsRelease{Version=new Version(s[1]),Length=int.Parse(s[2]),Digest=s[3],Notes=s[4]};
  if(r.Length<=Tail||r.Length>Limit||r.Version.Build<0||r.Version.Revision!=-1)throw new InvalidDataException("发布信息无效");
  return r;
 }
 public static WindowsRelease Verify(byte[] data){
  if(data.Length<=Tail||data.Length>Limit||data[0]!=77||data[1]!=90)throw new InvalidDataException("不是折光 Windows 更新包");
  var footer=new byte[Tail];Buffer.BlockCopy(data,data.Length-Tail,footer,0,Tail);
  var r=Read(footer);
  if(r.Length!=data.Length||r.Digest!=Hash(data,data.Length-Tail))throw new InvalidDataException("安装包校验不一致");
  return r;
 }
}

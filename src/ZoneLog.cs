using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Diagnostics;
using System.Globalization;
using System.Collections.Generic;
public sealed class ZoneLog {
 string source="";
 long offset;
 Tracker tracker=new Tracker();
 public string Label="", Map="";
 public int switches;
 public static IEnumerable<string> Locations(){
  yield return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"FFXIVLogs");
  yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),@"NewMoe-Technology\ACT.DieMoe\FFXIVLogs");
  var desktop=Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
  if(String.IsNullOrEmpty(desktop)||Directory.GetParent(desktop)==null)yield break;
  foreach(var d in DriveInfo.GetDrives()){
   if(d.DriveType!=DriveType.Fixed)continue;
   yield return Path.Combine(d.Name,"Users",Directory.GetParent(desktop).Name,@"Desktop\NewMoe-Technology\ACT.DieMoe\FFXIVLogs");
  }
 }
 public static DateTime Session(){
  var start=DateTime.MinValue;
  foreach(string name in new[]{"Advanced Combat Tracker","ffxiv_dx11"}){
   var processes=Process.GetProcessesByName(name);
   if(processes.Length==0)return DateTime.MaxValue;
   foreach(var p in processes)using(p){try{var t=p.StartTime.ToUniversalTime();if(t>start)start=t;}catch{}}
  }
  return start;
 }
 public string Poll(string folder,DateTime start){
  var dirs=String.IsNullOrEmpty(folder)?Locations():new[]{folder};
  FileInfo best=null;
  foreach(var dir in dirs.Distinct(StringComparer.OrdinalIgnoreCase)){
   if(!Directory.Exists(dir))continue;
   foreach(var f in new DirectoryInfo(dir).GetFiles("Network_*.log")){
    if(f.LastWriteTimeUtc>=start&&(best==null||best.LastWriteTimeUtc<f.LastWriteTimeUtc))best=f;
   }
  }
  if(best==null){Label="未找到当前会话日志";Map="";source="";return "";}
  using(var fs=new FileStream(best.FullName,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete,65536)){
   long end=fs.Length;
   if(source!=best.FullName||offset>end){
    source=best.FullName;tracker=new Tracker();Map="";offset=LastZone(fs,end);
   }
   fs.Position=offset;
   var buf=new byte[65536];var line=new MemoryStream(512);
   while(fs.Position<end){
    int n=fs.Read(buf,0,(int)Math.Min(buf.Length,end-fs.Position));if(n<=0)break;
    for(int j=0;j<n;j++){
     byte b=buf[j];
     if(b==10){
      offset=fs.Position-n+j+1;
      if(line.Length>3){
       var bytes=line.GetBuffer();
       if((bytes[0]==48&&bytes[1]==49&&bytes[2]==124)||(bytes[0]==50&&bytes[1]==53&&(bytes[2]==56||bytes[2]==57)&&bytes[3]==124))
        Apply(Encoding.UTF8.GetString(bytes,0,(int)line.Length).TrimEnd('\r'),start);
      }
      line.SetLength(0);
     }else if(line.Length<4096)line.WriteByte(b);
    }
   }
  }
  Label=best.FullName.IndexOf("DieMoe",StringComparison.OrdinalIgnoreCase)>=0?"呆萌日志":"ACT 日志";
  return Map==""?"":tracker.Snapshot();
 }
 static long LastZone(FileStream fs,long end){
  var buf=new byte[65540];long pos=end;
  while(pos>0){
   long left=Math.Max(0,pos-65536);fs.Position=left;
   int n=fs.Read(buf,0,(int)Math.Min(end-left,buf.Length));
   for(int i=n-4;i>=0;i--)if(buf[i]==10&&buf[i+1]==48&&buf[i+2]==49&&buf[i+3]==124)return left+i+1;
   pos=left;
  }
  return Math.Max(0,end-65536);
 }
 void Apply(string line,DateTime start){
  string[] r=line.Split('|');DateTimeOffset at;
  if(r.Length<4||!DateTimeOffset.TryParse(r[1],CultureInfo.InvariantCulture,DateTimeStyles.None,out at)||at.UtcDateTime<start)return;
  if(r[0]=="01"){switches++;Map=r[3];}
  else if(DateTime.UtcNow-at.UtcDateTime>TimeSpan.FromMinutes(r[0]=="259"?3:15))return;
  tracker.Accept(line,at.UtcDateTime);
 }
}



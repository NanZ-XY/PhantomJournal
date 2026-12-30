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
 public static FileInfo[] Files(string path){
  try{return new DirectoryInfo(path).GetFiles("Network*").Where(f=>f.Extension.Equals(".log",StringComparison.OrdinalIgnoreCase)||f.Extension.Equals(".txt",StringComparison.OrdinalIgnoreCase)).ToArray();}
  catch(IOException){return new FileInfo[0];}catch(UnauthorizedAccessException){return new FileInfo[0];}
 }
 public static string ReportedFolder(string file){
  try{
   if(String.IsNullOrWhiteSpace(file)||file.Length>950||file.Length<4||!Char.IsLetter(file[0])||file[1]!=':'||file[2]!=Path.DirectorySeparatorChar)return "";
   var f=new FileInfo(file);
   if(!f.Name.StartsWith("Network",StringComparison.OrdinalIgnoreCase)||!(f.Extension.Equals(".log",StringComparison.OrdinalIgnoreCase)||f.Extension.Equals(".txt",StringComparison.OrdinalIgnoreCase)))return "";
   if(new DriveInfo(file.Substring(0,1)).DriveType==DriveType.Network||!f.Exists)return "";
   return f.DirectoryName;
  }catch{return "";}
 }
 public static string Resolve(string manual,string report,out string mode){
  if(!String.IsNullOrEmpty(manual)&&Directory.Exists(manual)&&Files(manual).Length!=0){mode="手动指定";return manual;}
  string folder=ReportedFolder(report);
  if(folder!=""){mode="ACT 插件上报";return folder;}
  var best=ProcessFolders().Where(Directory.Exists).SelectMany(d=>Files(d)).OrderByDescending(x=>x.LastWriteTimeUtc).FirstOrDefault();
  if(best!=null&&best.LastWriteTimeUtc>=DateTime.UtcNow.AddMinutes(-10)){mode="ACT 进程定位";return best.DirectoryName;}
  mode="自动查找";return "";
 }
 public static IEnumerable<string> Locations(){
  foreach(var path in ProcessFolders())yield return path;
  foreach(var root in new[]{Environment.SpecialFolder.ApplicationData,Environment.SpecialFolder.LocalApplicationData,Environment.SpecialFolder.MyDocuments}){
   var path=Environment.GetFolderPath(root);
   if(path.Length>0)yield return Path.Combine(path,"Advanced Combat Tracker","FFXIVLogs");
  }
  foreach(var d in CommonFolders())yield return d;
 }
 static IEnumerable<string> ProcessFolders(){
  foreach(var proc in Process.GetProcessesByName("Advanced Combat Tracker")){
   string path=null;
   using(proc){try{path=Path.GetDirectoryName(proc.MainModule.FileName);}catch{}}
   if(!String.IsNullOrEmpty(path)){
    yield return Path.Combine(path,"FFXIVLogs");
    yield return Path.GetFullPath(Path.Combine(path,"..","FFXIVLogs"));
   }
  }
 }
 static IEnumerable<string> CommonFolders(){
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
   foreach(var f in Files(dir)){
    if(f.LastWriteTimeUtc>=start&&(best==null||best.LastWriteTimeUtc<f.LastWriteTimeUtc))best=f;
   }
  }
  if(best==null){Label="未找到当前会话日志";Map="";source="";return "";}
  using(var fs=new FileStream(best.FullName,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete,65536)){
   long end=fs.Length;
   if(source!=best.FullName||offset>end){
    player="";world=-1;duty="";entered=default(DateTime);source=best.FullName;tracker=new Tracker();Map="";offset=LastZone(fs,end);if(ReadIdentity)FindPlayer(fs,offset,start);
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
       if((bytes[0]==50&&bytes[1]==53&&bytes[2]==124)||(bytes[0]==48&&bytes[1]==50&&bytes[2]==124)||(bytes[0]==51&&bytes[1]==51&&bytes[2]==124)||(bytes[0]==48&&bytes[1]==48&&bytes[2]==124&&bytes[3]==50&&line.Length>41&&IsStart(bytes,(int)line.Length))||(bytes[0]==48&&bytes[1]==49&&bytes[2]==124)||(bytes[0]==50&&bytes[1]==53&&(bytes[2]==56||bytes[2]==57)&&bytes[3]==124))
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
 void FindPlayer(FileStream fs,long end,DateTime start){
 var b=new byte[65536+256];long stop=Math.Max(0,end-64L*1024*1024);
 for(long pos=end;pos>stop;){
 long left=Math.Max(stop,pos-65536);fs.Position=left;
 int n=fs.Read(b,0,(int)Math.Min(end-left,b.Length));
 for(int i=(int)(pos-left)-1;i>=0;i--){
 if(i+3>=n||b[i]!=48||b[i+1]!=50||b[i+2]!=124||(i==0?left!=0:b[i-1]!=10))continue;
 var row=Encoding.UTF8.GetString(b,i,Math.Min(n-i,128)).Split('|');DateTimeOffset at;
 if(row.Length>=4&&row[2].Length==8&&DateTimeOffset.TryParse(row[1],out at)){
 if(at.UtcDateTime>=start)player=row[2];return;}
 }
 pos=left;
 }
 }
 static bool IsStart(byte[] b,int n){
 int i=Array.IndexOf(b,(byte)124,3,n-3);
 return i>0&&i+6<n&&b[i+1]==48&&b[i+2]==56&&b[i+3]==51&&(b[i+4]==57||b[i+4]==69);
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
 public Dictionary<int,DateTime> expiry=new Dictionary<int,DateTime>();
 public Dictionary<int,int> progress=new Dictionary<int,int>();
 public List<string> clears=new List<string>();
 DateTime entered;string player="";int world=-1;
 public string duty="";
 public bool Capture,ReadIdentity;
 public List<string> signals=new List<string>();
 public string[] TakeSignals(){var result=signals.ToArray();signals.Clear();return result;}
 public string[] TakeClears(){var a=clears.ToArray();clears.Clear();return a;}
 internal void Apply(string line,DateTime start){
  string[] r=line.Split('|');DateTimeOffset at;
  if(r.Length<4||!DateTimeOffset.TryParse(r[1],CultureInfo.InvariantCulture,DateTimeStyles.None,out at)||at.UtcDateTime<start)return;
  if(r[0]=="02"){player=r[2];return;}
  if(r[0]=="01"){int z;world=int.TryParse(r[2],NumberStyles.HexNumber,null,out z)?z-1187:-1;switches++;Map=r[3];entered=at.UtcDateTime;expiry.Clear();progress.Clear();duty="";}
  else if(Capture&&world>=0&&world<6&&(DateTime.UtcNow-at.UtcDateTime).Duration()<TimeSpan.FromSeconds(12)){
   if(r[0]=="25"&&r.Length>5)signals.Add(world+"|"+(player!=""&&r[4]==player?"mine":"near")+"|"+r[3]+"|"+r[1]);
   if(r[0]=="00"&&r.Length>4&&r[2]=="083E"&&r[3]==""&&r[4].StartsWith("获得了")&&r[4].EndsWith("个双色宝石。"))signals.Add(world+"|gold||"+r[1]);
  }
  if(r[0]=="00"&&r.Length>4&&r[2]=="0839"&&r[4].Length>7&&r[4].StartsWith("“")&&r[4].EndsWith("”任务开始。")){duty=r[4].Substring(1,r[4].Length-7);return;}
  else if(r[0]=="33"){if(r[3]=="40000003"&&duty!=""){clears.Add(duty);duty="";}return;}
  else if(DateTime.UtcNow-at.UtcDateTime>TimeSpan.FromMinutes(r[0]=="259"?3:Map.Contains("北征")?20:15))return;
  int id,pct;
  if(r[0]=="258"&&r.Length>5&&int.TryParse(r[4],NumberStyles.HexNumber,null,out id)&&int.TryParse(r[5],NumberStyles.HexNumber,null,out pct)){
   if(r[2]=="Remove"||pct>=100){expiry.Remove(id);progress.Remove(id);}
   else{
    if(!progress.ContainsKey(id)&&r[2]=="Add"&&pct==0&&entered!=default(DateTime)&&(at.UtcDateTime-entered).TotalSeconds>15)expiry[id]=at.UtcDateTime.AddMinutes(15);
    progress[id]=pct;
   }
  }
  tracker.Accept(line,at.UtcDateTime);
 }
}



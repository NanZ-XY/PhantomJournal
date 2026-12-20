using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
public class LightRun {
 public bool manual {get;set;}
 public long time {get;set;}
 public string duty {get;set;}
 public string actor {get;set;}
 public int color {get;set;}
 public int normal {get;set;}
 public int bonus {get;set;}
 
 public DateTime Date(){return new DateTime(time,DateTimeKind.Utc).AddHours(8);}
}
public sealed class LightLog {
 class Cursor {public long offset,created;public string zone="未知副本",actor="";}
 readonly Dictionary<string,Cursor> cursors=new Dictionary<string,Cursor>(StringComparer.OrdinalIgnoreCase);
 static readonly Regex reward=new Regex(@"^([绿红黄蓝])色魔法球中积攒了([0-9,]+)点以太(作为随机任务的奖励)?[。！]?$",RegexOptions.Compiled);
 public string Actor="";
 public int files,failed,messages,settled,unmatched;
 public string directory="",fileName="";
 public DateTime modified;
 public bool emptyActor;
 public string Summary(){
  if(files==0)return "找不到 Network 日志 · 点「日志设置」";
  if(failed==files)return "日志无法读取 · 检查文件权限";
  return files+" 份日志 · "+(failed>0?failed+" 份读取失败 · ":"")+(settled>0?"结算 "+settled+" 条":messages==0?"未见 00 消息":"未见魔法球结算")+" · 更新 "+modified.ToString("MM-dd HH:mm");
 }
 public long latest;
 public static DateTime Day(DateTime cn){return cn.AddHours(1).Date;}
 public List<LightRun> Poll(string folder){
 var dirs=string.IsNullOrEmpty(folder)?ZoneLog.Locations():new[]{folder};
 var dir=dirs.Where(Directory.Exists).Distinct(StringComparer.OrdinalIgnoreCase).SelectMany(d=>ZoneLog.Files(d)).OrderByDescending(x=>x.LastWriteTimeUtc).FirstOrDefault();
 var result=new List<LightRun>();files=failed=0;
 if(dir==null){directory=folder??"";fileName="";return result;}
 if(!String.Equals(directory,dir.DirectoryName,StringComparison.OrdinalIgnoreCase)){
  cursors.Clear();messages=settled=unmatched=0;latest=0;Actor="";emptyActor=false;
 }
 directory=dir.DirectoryName;fileName=dir.Name;modified=dir.LastWriteTime;
 var buf=new byte[131072];var line=new byte[8192];var c=new Cursor();
 foreach(var f in ZoneLog.Files(directory).OrderBy(x=>x.LastWriteTimeUtc).ThenBy(x=>x.Name)){
  files++;
  try{
  Cursor old;
  if(!cursors.TryGetValue(f.FullName,out old)||old.offset>f.Length||old.created!=f.CreationTimeUtc.Ticks){
   old=new Cursor{created=f.CreationTimeUtc.Ticks,actor=c.actor,zone=c.zone};cursors[f.FullName]=old;
  }
  c=old;
  if(c.offset==f.Length)continue;
  using(var fs=new FileStream(f.FullName,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)){
   fs.Position=c.offset;int count=0,n;
   long limit=fs.Length;
   while(fs.Position<limit&&(n=fs.Read(buf,0,(int)Math.Min(limit-fs.Position,buf.Length)))>0){
    int pos=0;
    while(pos<n){
     int end=Array.IndexOf(buf,(byte)10,pos,n-pos);
     int take=Math.Min((end<0?n:end)-pos,line.Length-count);
     if(take>0){Buffer.BlockCopy(buf,pos,line,count,take);count+=take;}
     if(end<0)break;
     int start=count>=3&&line[0]==239&&line[1]==187&&line[2]==191?3:0;
     if(count>start+5&&line[start]==48&&line[start+1]>=48&&line[start+1]<=50&&line[start+2]==124){
       bool chat=line[start+1]==48;
       if(chat)messages++;
       if(!chat||Array.IndexOf(line,(byte)0xE9,start,count-start)>=0)
       Parse(Encoding.UTF8.GetString(line,start,count-start),c,result);
     }
     count=0;pos=end+1;c.offset=fs.Position-n+pos;
    }
   }
  }
  }catch(IOException){failed++;}catch(UnauthorizedAccessException){failed++;}
 }
 return result;
 }
 void Parse(string text,Cursor c,List<LightRun> result){
  var r=text.Split('|');DateTimeOffset dt;
  if(r.Length<4||!DateTimeOffset.TryParse(r[1],out dt))return;
  long ticks=dt.UtcDateTime.Ticks;
  if(r[0]=="01"){c.zone=r[3];return;}
  if(r[0]=="02"){
   if(r[2].Length<4||r[2].Trim('0')=="")return;
   c.actor=r[2];if(ticks>=latest){latest=ticks;Actor=c.actor;}return;
  }
  if(r.Length<5||!String.IsNullOrWhiteSpace(r[3])||!r[4].Contains("魔法球"))return;
  int channel;if(!int.TryParse(r[2],System.Globalization.NumberStyles.HexNumber,System.Globalization.CultureInfo.InvariantCulture,out channel))return;
  string msg=Regex.Replace(r[4],@"[\s\p{Cf}\p{Co}]","").Replace("，",",").Replace("（","").Replace("）","").Replace("。作为","作为").Replace("，作为","作为").Replace(",作为","作为");
  var m=reward.Match(msg);int points;
  if(!m.Success){unmatched++;return;}
  if(!int.TryParse(m.Groups[2].Value.Replace(",",""),out points)||points<=0||points>10000)return;
  settled++;if(c.actor=="")emptyActor=true;
  bool extra=m.Groups[3].Success;
  result.Add(new LightRun{time=ticks,color="绿红黄蓝".IndexOf(m.Groups[1].Value),actor=c.actor,duty=c.zone,normal=extra?0:points,bonus=extra?points:0});
 }
 public static void SelfTest(){
  var dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(dir);
  var one=Path.Combine(dir,"Network_custom.log");var two=Path.Combine(dir,"Network-next.txt");
  string stamp="|2026-06-02T23:00:00.000+08:00|";
  string text="00"+stamp+"003E||蓝色魔法球中积攒了356点以太。|hash";
  var log=new LightLog();var rows=new List<LightRun>();
  try{
   File.WriteAllText(one,"02"+stamp+"10000001|Example\n01"+stamp+"123|示例副本\n"+text+"\n"+text.Replace("||","|Example|")+"\n",new UTF8Encoding(true));
   Merge(rows,log.Poll(dir));
   if(rows.Count!=1||rows[0].actor!="10000001"||rows[0].duty!="示例副本"||rows[0].normal!=356)throw new Exception("history");
   File.AppendAllText(one,text.Replace("356","101").Replace("以太。","以太（作为随机任务的奖励）。"));
   if(log.Poll(dir).Count!=0)throw new Exception("partial");
   File.AppendAllText(one,"\r\n");Merge(rows,log.Poll(dir));
   if(rows.Count!=1||rows[0].bonus!=101||log.Poll(dir).Count!=0)throw new Exception("append");
   File.WriteAllText(two,text.Replace("23:00","23:10").Replace("003E","0039").Replace("356"," 356 ")+"\n");
   File.SetLastWriteTimeUtc(two,DateTime.UtcNow.AddMinutes(1));
   Merge(rows,log.Poll(dir));
   if(rows.Count!=2||rows[1].actor!="10000001")throw new Exception("rotation");
   File.AppendAllText(two,"02"+stamp.Replace("23:00","23:15")+"10000002|Example\n"+text.Replace("23:00","23:16")+"\n");
   using(var locked=new FileStream(one,FileMode.Open,FileAccess.Read,FileShare.None)){
    var fresh=new LightLog();var batch=fresh.Poll(dir);
    if(batch.Count!=2||fresh.failed!=1||fresh.Actor!="10000002"||!fresh.emptyActor)throw new Exception("lock");
   }
   Merge(rows,log.Poll(dir));Merge(rows,new LightLog().Poll(dir));
   if(rows.Count!=3||log.Actor!="10000002")throw new Exception("rescan");
  }finally{File.Delete(one);File.Delete(two);Directory.Delete(dir);}
 }
 public static void Merge(List<LightRun> dest,IEnumerable<LightRun> rows){
  foreach(var r in rows){
   var match=dest.LastOrDefault(x=>x.actor==r.actor&&x.color==r.color&&Math.Abs(x.time-r.time)<=TimeSpan.TicksPerSecond*5);
   if(match==null)dest.Add(r);
   else{match.normal=Math.Max(match.normal,r.normal);match.bonus=Math.Max(match.bonus,r.bonus);match.time=Math.Min(match.time,r.time);if(match.duty=="未知副本")match.duty=r.duty;}
  }
 }
}


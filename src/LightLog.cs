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
 class Cursor {public long offset;public string zone="未知副本",actor="";}
 readonly Dictionary<string,Cursor> cursors=new Dictionary<string,Cursor>();
 static readonly Regex reward=new Regex(@"^([绿红黄蓝])色魔法球中积攒了([0-9,]+)点以太(作为随机任务的奖励)?[。！]?$",RegexOptions.Compiled);
 public string Actor="";
 public int files;
 public long latest;
 public static DateTime Day(DateTime cn){return cn.AddHours(1).Date;}
 public List<LightRun> Poll(string folder){
 var dirs=string.IsNullOrEmpty(folder)?ZoneLog.Locations():new[]{folder};
 var dir=dirs.Where(Directory.Exists).Distinct().SelectMany(d=>new DirectoryInfo(d).GetFiles("Network_*.log")).OrderByDescending(x=>x.LastWriteTimeUtc).FirstOrDefault();
 var result=new List<LightRun>();files=0;
 if(dir==null)return result;
 var buf=new byte[131072];var line=new byte[2048];var c=new Cursor();
 foreach(var f in dir.Directory.GetFiles("Network_*.log").OrderBy(x=>x.LastWriteTimeUtc)){
  Cursor old;
  if(!cursors.TryGetValue(f.FullName,out old)||old.offset>f.Length){
   old=new Cursor{actor=c.actor,zone=c.zone};cursors[f.FullName]=old;
  }
  c=old;files++;
  if(c.offset==f.Length)continue;
  using(var fs=new FileStream(f.FullName,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)){
   fs.Position=c.offset;int count=0,n;
   while((n=fs.Read(buf,0,buf.Length))>0){
    int pos=0;
    while(pos<n){
     int end=Array.IndexOf(buf,(byte)10,pos,n-pos);
     int take=Math.Min((end<0?n:end)-pos,line.Length-count);
     if(take>0){Buffer.BlockCopy(buf,pos,line,count,take);count+=take;}
     if(end<0)break;
     if(count>5&&line[0]==48&&line[1]>=48&&line[1]<=50&&line[2]==124&&
       (line[1]!=48||Array.IndexOf(line,(byte)0xE7,0,count)>=0)){
       string text=Encoding.UTF8.GetString(line,0,count);
       if(line[1]!=48||text.Contains("色魔法球中积攒了"))Parse(text,c,result);
     }
     count=0;pos=end+1;c.offset=fs.Position-n+pos;
    }
   }
  }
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
  if(r.Length<5||r[3]!=""||!r[2].EndsWith("3E",StringComparison.OrdinalIgnoreCase))return;
  var m=reward.Match(r[4].Trim());int points;
  if(!m.Success||!int.TryParse(m.Groups[2].Value.Replace(",",""),out points)||points<=0||points>10000)return;
  bool extra=m.Groups[3].Success;
  result.Add(new LightRun{time=ticks,color="绿红黄蓝".IndexOf(m.Groups[1].Value),actor=c.actor,duty=c.zone,normal=extra?0:points,bonus=extra?points:0});
 }
 public static void Merge(List<LightRun> dest,IEnumerable<LightRun> rows){
  foreach(var r in rows){
   var match=dest.LastOrDefault(x=>x.actor==r.actor&&x.color==r.color&&Math.Abs(x.time-r.time)<=TimeSpan.TicksPerSecond*5);
   if(match==null)dest.Add(r);
   else{match.normal=Math.Max(match.normal,r.normal);match.bonus=Math.Max(match.bonus,r.bonus);match.time=Math.Min(match.time,r.time);if(match.duty=="未知副本")match.duty=r.duty;}
  }
 }
}


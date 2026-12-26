using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
public class Tracker {
 int zone;
 public int fates,ces;
 readonly Dictionary<int,DateTime> live=new Dictionary<int,DateTime>();
 public void ZoneByName(string name){
  if(String.IsNullOrEmpty(name))return;
  string[] zones={"奥阔帕恰山","克扎玛乌卡湿地","亚克特尔树海","夏劳尼荒野","遗产之地","活着的记忆"};
  for(int i=0;i<6;i++)if(name.Contains(zones[i]))zone=1187+i;
  if(name.Contains("幻境村"))zone=1278;
  if(name.Contains("新月岛")&&name.Contains("南征"))zone=1252;
 }
 static int Hex(string s){int x;return int.TryParse(s,NumberStyles.HexNumber,CultureInfo.InvariantCulture,out x)?x:-1;}
 static Regex parsed=new Regex(@"^(?:\[[^\]]+\]\s*)?(?:\d+\s+)?(01|102|103):",RegexOptions.Compiled);
 public void Accept(string line){Accept(line,DateTime.UtcNow);}
 public void Accept(string line,DateTime now){
  string kind;string[] a;
  if(line.StartsWith("01|")||line.StartsWith("258|")||line.StartsWith("259|")){
   var r=line.Split('|');kind=r[0]=="01"?"01":r[0]=="258"?"102":"103";a=r.Skip(2).ToArray();
  }else{
   var m=parsed.Match(line);if(!m.Success)return;
   kind=m.Groups[1].Value;a=line.Substring(m.Length).Split(':');
  }
  if(kind=="01"){zone=Hex(a[0]);live.Clear();return;}
  int id;
  if(kind=="102"&&a.Length>=4){
   fates++;id=Hex(a[2]);if((id<1860||id>1977)&&(zone!=1346||id<2072||id>2084))return;
   if(a[0]=="Remove"||Hex(a[3])>=100){live.Remove(id);return;}
   if(a[0]!="Add"&&a[0]!="Update")return;
   if(zone!=1346||!live.ContainsKey(id)||live[id]<=now)live[id]=now.AddMinutes(zone==1346?20:15);
  }
  if(kind=="103"&&(zone==1252||zone==1346)&&a.Length>=6){
   ces++;int key=Hex(a[3]),stage=Hex(a[5]);if(key<1||key>15)return;
   id=(zone==1346?48:32)+key;
   if(stage!=1&&stage!=2){live.Remove(id);return;}
   int seconds=Hex(a[1]);live[id]=now.AddSeconds(seconds>0?Math.Min(180,seconds):180);
  }
 }
 public string Snapshot(){
  var now=DateTime.UtcNow;
  return zone+"|"+String.Join(",",live.Where(p=>p.Value>now).Select(p=>p.Key));
 }
}
public static class LocalChannel {
 public const string Id="Local\\PhantomJournal.13";
 public const string SpeechId=Id+".Speech15";
 public const string PathId=Id+".NetworkPath";
 public static void Write(System.IO.MemoryMappedFiles.MemoryMappedFile map,string data){
   using(var view=map.CreateViewStream())using(var writer=new System.IO.BinaryWriter(view)){
    writer.Write(0L);writer.Write(data);writer.BaseStream.Position=0;writer.Write(DateTime.UtcNow.Ticks);
   }
 }
}

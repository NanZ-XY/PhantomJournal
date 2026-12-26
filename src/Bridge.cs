using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.IO.MemoryMappedFiles;
using System.Text.RegularExpressions;
using Advanced_Combat_Tracker;
using System.Windows.Forms;
[assembly:System.Reflection.AssemblyVersion("1.17.0.0")]
public class PhantomBridge : IActPluginV1 {

 readonly Tracker state=new Tracker();
 MemoryMappedFile map,paths,speech;
 long spoken;
 Timer pulse;
 readonly ZoneLog raw=new ZoneLog();
 readonly string folder=System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"FFXIVLogs");
 volatile string direct="";
 int busy;
 void ReadLog(string reported){
  if(System.Threading.Interlocked.Exchange(ref busy,1)!=0)return;
  System.Threading.ThreadPool.QueueUserWorkItem(delegate{
   try{direct=raw.Poll(reported==""?folder:reported,ZoneLog.Session());}catch{direct="";}
   finally{System.Threading.Interlocked.Exchange(ref busy,0);}
  });
 }
 Label status;
 public void InitPlugin(TabPage tab,Label label){
  map=MemoryMappedFile.CreateNew(LocalChannel.Id,4096);
  speech=MemoryMappedFile.CreateNew(LocalChannel.SpeechId,4096);
  paths=MemoryMappedFile.CreateNew(LocalChannel.PathId,4096);
  tab.Text="幻武手记";
  status=new Label{Dock=DockStyle.Fill,Padding=new Padding(14),AutoSize=false};
  tab.Controls.Add(status);
  lock(state)state.ZoneByName(ActGlobals.oFormActMain.CurrentZone);
  ActGlobals.oFormActMain.OnLogLineRead+=Line;
  pulse=new Timer{Interval=500};pulse.Tick+=Tick;pulse.Start();
  label.Text="幻武手记 · 本地桥接已启动";
 }
 void Line(bool imported,LogLineEventArgs e){
  if(imported||String.IsNullOrEmpty(e.logLine))return;
  try{lock(state)state.Accept(e.logLine);}catch(Exception){}
 }
 void Tick(object s,EventArgs ev){
  if(map==null)return;
  try{
   using(var r=new System.IO.BinaryReader(speech.CreateViewStream(0,4096,MemoryMappedFileAccess.Read))){
    long stamp=r.ReadInt64();
    if(stamp>spoken&&Math.Abs(DateTime.UtcNow.Ticks-stamp)<TimeSpan.TicksPerSecond*5){
     string msg=r.ReadString();r.BaseStream.Position=0;
     if(r.ReadInt64()==stamp&&msg.Length>0&&msg.Length<=1000){
      spoken=stamp;ActGlobals.oFormActMain.TTS(msg);
     }
    }
   }
   string data;
   lock(state){data=state.Snapshot();if(data.StartsWith("0|")){state.ZoneByName(ActGlobals.oFormActMain.CurrentZone);data=state.Snapshot();}}
   string current="";
   try{current=ActGlobals.oFormActMain.LogFilePath;}catch{}
   string reported=ZoneLog.ReportedFolder(current);
   LocalChannel.Write(paths,reported==""?"":current);
   ReadLog(reported);var latest=direct;if(latest!="")data=latest;
   LocalChannel.Write(map,data);
   status.Text="幻武手记  v1.17.0    ·    本地连接正常\r\n\r\n请打开幻武手记.exe，设置进度后点击「置顶小窗」。\r\n需同时启用 FF14 解析插件和 OverlayPlugin。中途加载请重新切图。\r\n\r\n地图 ID / 回调 FATE / CE 信号数    "+data.Split('|')[0]+"  /  "+state.fates+"  /  "+state.ces+"\r\n日志路径    "+(reported==""?"等待 ACT 打开 Network 文件":"已通过本机会话上报");
  }catch(Exception err){status.Text=err.Message;}
 }
 public void DeInitPlugin(){
  ActGlobals.oFormActMain.OnLogLineRead-=Line;
  if(pulse!=null)pulse.Dispose();
  if(speech!=null)speech.Dispose();speech=null;
  if(paths!=null)paths.Dispose();paths=null;
  if(map!=null)map.Dispose();map=null;
 }
}
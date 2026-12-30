using System;
using System.IO;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Threading;
partial class Book {
 static ZoneLog logs=new ZoneLog{ReadIdentity=true};
 static string effective="",locationMode="自动查找";
 static string logFolder="",liveData="",mapName="",feed="";
 static string config=Path.Combine(Path.GetDirectoryName(file),"logfolder.txt");
 static bool resolved;
 static void CheckPathChannel(){
  string root=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
  string other=Path.Combine(root,"自定义 目录");
  Directory.CreateDirectory(other);
  string a=Path.Combine(root,"Network_A.log"),b=Path.Combine(other,"Network_B.txt"),mode;
  try{
   File.WriteAllText(a,"");File.WriteAllText(b,"");
   string id=LocalChannel.PathId+Guid.NewGuid().ToString("N");
   using(var m=System.IO.MemoryMappedFiles.MemoryMappedFile.CreateNew(id,4096)){
    LocalChannel.Write(m,b);
    if(ZoneLog.Resolve(root,Receive(id),out mode)!=root||mode!="手动指定")throw new Exception("manual priority");
    if(ZoneLog.Resolve("",Receive(id),out mode)!=other||mode!="ACT 插件上报")throw new Exception("bridge path");
    LocalChannel.Write(m,a);
    if(ZoneLog.Resolve("",Receive(id),out mode)!=root)throw new Exception("rotation");
    if(ZoneLog.ReportedFolder("relative.log")!=""||ZoneLog.ReportedFolder(a+".missing")!="")throw new Exception("invalid");
   }
   if(Receive(id)!="")throw new Exception("disconnect");
  }finally{File.Delete(a);File.Delete(b);Directory.Delete(other);Directory.Delete(root);}
 }
 static int reading;
 static DispatcherTimer watch;
 static void Sources(){
  if(File.Exists(config))try{logFolder=File.ReadAllText(config).Trim();}catch{}
  effective=logFolder;
  watch=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(900)};
  watch.Tick+=(s,e)=>ReadLive();watch.Start();ReadLive();
 }
 static void ReadLive(){
  if(Interlocked.Exchange(ref reading,1)!=0)return;
  string path=logFolder;logs.Capture=Custom&&first&&future.tab==6;
  ThreadPool.QueueUserWorkItem(delegate{
   string data="",name="",src="",selected="",mode="自动查找";
   try{
    selected=ZoneLog.Resolve(path,Receive(LocalChannel.PathId),out mode);
    var start=ZoneLog.Session();
    if(start!=DateTime.MaxValue){
     data=logs.Poll(selected,start);name=logs.Map;src=logs.Label;
    }else src="等待 ACT 和游戏启动";
   }catch(Exception ex){src="日志不可读："+ex.Message;}
   if(data==""){
    var pipe=Receive();
    if(pipe!=""&&!pipe.StartsWith("0|")){data=pipe;src="ACT 桥接";name="";}
    else if(pipe=="0|")src="桥接未报地图 · 请检查日志目录";
   }
   var clears=logs.TakeClears();var signals=logs.TakeSignals();var duty=logs.duty;
   w.Dispatcher.BeginInvoke(new Action(delegate{
    reading=0;if(path!=logFolder)return;
    locationMode=(path!=""&&mode!="手动指定"?"手动目录无效 · ":"")+mode;
    if(!resolved||!String.Equals(effective,selected,StringComparison.OrdinalIgnoreCase)){
     resolved=true;effective=selected;latestScan=DateTime.MinValue;Scan();
    }
    liveData=data;mapName=name;feed=src;CheckEvents();LateLive(clears);BattleTick(signals,duty);
    if(name==""&&data!=""){
     int z;if(int.TryParse(data.Split('|')[0],out z))mapName=z==1252?"新月岛南征":z==1278?"幻境村":z>=1187&&z<=1192?zones[z-1187]:"区域 "+z;
    }
    Get<Button>("Source").Content=feed+(mapName==""?"":" · "+mapName);
    Get<Button>("Source").ToolTip="点击指定 Network 日志文件，自动跟随同目录新日志";
    if(mini!=null&&mini.IsVisible)RefreshMini();
   }));
  });
 }
 static void PickLog(){
  var dialog=new Microsoft.Win32.OpenFileDialog{Title="选择 ACT 正在写入的 Network 日志（自动跟随同目录新文件）",Filter="ACT 日志|Network*.log;Network*.txt"};
  if(dialog.ShowDialog(w)!=true)return;
  UseFolder(Path.GetDirectoryName(dialog.FileName));
 }
 static void UseFolder(string folder){
  logFolder=effective=folder;
  if(OnLight()){offline=false;fixedActor=false;scan=new LightLog();latestScan=DateTime.MinValue;sync="正在读取 ACT 历史…";diagnostic="等待扫描完成。";DrawLight();Persist();Scan();}
  Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllText(config,logFolder);
  ReadLive();
 }
 static void Probe(){
  var start=ZoneLog.Session();var data=logs.Poll("",start);
  File.WriteAllText("zone-check.txt",logs.Label+" "+logs.Map+" "+data+" bridge="+Receive());
 }
}

using System;
using System.IO;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Threading;
partial class Book {
 static ZoneLog logs=new ZoneLog();
 static string logFolder="",liveData="",mapName="",feed="";
 static string config=Path.Combine(Path.GetDirectoryName(file),"logfolder.txt");
 static int reading;
 static DispatcherTimer watch;
 static void Sources(){
  if(File.Exists(config))try{logFolder=File.ReadAllText(config).Trim();}catch{}
  watch=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(900)};
  watch.Tick+=(s,e)=>ReadLive();watch.Start();ReadLive();
 }
 static void ReadLive(){
  if(Interlocked.Exchange(ref reading,1)!=0)return;
  string path=logFolder;
  ThreadPool.QueueUserWorkItem(delegate{
   string data="",name="",src="";
   try{
    var start=ZoneLog.Session();
    if(start!=DateTime.MaxValue){
     data=logs.Poll(path,start);name=logs.Map;src=logs.Label;
    }else src="等待 ACT 和游戏启动";
   }catch(Exception ex){src="日志不可读："+ex.Message;}
   if(data==""){
    var pipe=Receive();
    if(pipe!=""&&!pipe.StartsWith("0|")){data=pipe;src="ACT 桥接";name="";}
    else if(pipe=="0|")src="桥接未报地图 · 请检查日志目录";
   }
   w.Dispatcher.BeginInvoke(new Action(delegate{
    reading=0;if(path!=logFolder)return;
    liveData=data;mapName=name;feed=src;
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
  var dialog=new Microsoft.Win32.OpenFileDialog{Title="选择呆萌 FFXIVLogs 目录中的任一 Network 日志",Filter="ACT 日志|Network_*.log"};
  if(dialog.ShowDialog(w)!=true)return;
  logFolder=Path.GetDirectoryName(dialog.FileName);
  Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllText(config,logFolder);
  ReadLive();
 }
 static void Probe(){
  var start=ZoneLog.Session();var data=logs.Poll("",start);
  File.WriteAllText("zone-check.txt",logs.Label+" "+logs.Map+" "+data+" bridge="+Receive());
 }
}

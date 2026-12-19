using System;
using System.Linq;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Markup;
using System.Windows.Threading;
using System.Collections.Generic;
partial class Book {
 static Window mini;
 static DispatcherTimer timer;
 static Dictionary<int,string[]> ids=new Dictionary<int,string[]>();
 static string last="";
 static bool crystalsMode;
 static string prefs=Path.Combine(Path.GetDirectoryName(file),"window.txt");
 static T M<T>(string n){return (T)mini.FindName(n);}
 static void SetupMini(){
 mini=(Window)XamlReader.Parse(Read("mini"));mini.Icon=w.Icon;
 var area=M<ComboBox>("Area");
 area.Items.Add("自动识别 · ACT 实时");area.Items.Add("手动查表 · 新月岛南征");
 foreach(string z in zones)area.Items.Add("手动查表 · "+z);
 area.SelectedIndex=0;
 area.SelectionChanged+=(s,e)=>RefreshMini();
 var glass=M<Border>("Glass");var slider=M<Slider>("Alpha");
 Action paint=delegate{
 glass.Background=new SolidColorBrush(Color.FromArgb((byte)(slider.Value*2.55),14,24,36));
 M<TextBlock>("Percent").Text="背景 "+(int)slider.Value+"%";
 };
 slider.ValueChanged+=(s,e)=>paint();
 mini.Left=SystemParameters.WorkArea.Right-350;mini.Top=SystemParameters.WorkArea.Top+60;
 if(!testing)try{
 var p=File.ReadAllLines(prefs).Select(int.Parse).ToArray();
 slider.Value=p[0];mini.Left=Math.Max(SystemParameters.VirtualScreenLeft,Math.Min(SystemParameters.VirtualScreenLeft+SystemParameters.VirtualScreenWidth-330,p[1]));mini.Top=Math.Max(SystemParameters.VirtualScreenTop,Math.Min(SystemParameters.VirtualScreenTop+SystemParameters.VirtualScreenHeight-100,p[2]));
 }catch{}
 paint();
 M<TextBlock>("Place").MouseLeftButtonDown+=(s,e)=>{if(e.LeftButton==System.Windows.Input.MouseButtonState.Pressed)mini.DragMove();};
 M<Button>("Back").Click+=(s,e)=>ReturnMain();
 M<Button>("Settings").Click+=(s,e)=>{var p=M<StackPanel>("Options");p.Visibility=p.Visibility==Visibility.Visible?Visibility.Collapsed:Visibility.Visible;};
 mini.Closing+=(s,e)=>{if(!closing&&!w.IsVisible){e.Cancel=true;w.Dispatcher.BeginInvoke(new Action(ReturnMain));}};
 timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(700)};timer.Tick+=(s,e)=>RefreshMini();
 }
 static void ReturnMain(){
 if(closing||w.Dispatcher.HasShutdownStarted)return;
 timer.Stop();M<StackPanel>("Options").Visibility=Visibility.Collapsed;try{Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllLines(prefs,new[]{(int)M<Slider>("Alpha").Value,(int)mini.Left,(int)mini.Top}.Select(n=>n.ToString()));}catch{}
 w.Show();mini.Hide();w.Activate();
 }
 static void PinMini(){
 if(mini==null)SetupMini();
 crystalsMode=!home||(!upgrade&&!orePage&&first&&v.Sum()<18);
 last="";RefreshMini();mini.Show();w.Hide();timer.Start();
 }
 static string Receive(string channel=LocalChannel.Id){
 try{using(var m=MemoryMappedFile.OpenExisting(channel,MemoryMappedFileRights.Read))
 using(var r=new BinaryReader(m.CreateViewStream(0,4096,MemoryMappedFileAccess.Read))){
 long stamp=r.ReadInt64();if(Math.Abs((DateTime.UtcNow-new DateTime(stamp)).TotalSeconds)>4)return "";
 var data=r.ReadString();r.BaseStream.Position=0;return r.ReadInt64()==stamp?data:"";
 }}catch{return "";}
 }
 static void RefreshMini(){DrawMini(M<ComboBox>("Area").SelectedIndex==0?liveData:"");}
 static void DrawMini(string payload){
 int choice=M<ComboBox>("Area").SelectedIndex;
 string key=feed+mapName+payload+";"+choice+";"+String.Join("",v)+";"+ore+";"+crystalsMode;
 if(last==key)return;last=key;
 var list=M<StackPanel>("Hits");list.Children.Clear();
 var title=M<TextBlock>("Place");
 Action<string> note=s=>{var t=Txt(s,"ECF3F9",13);t.TextWrapping=TextWrapping.Wrap;t.Margin=new Thickness(2,4,0,3);list.Children.Add(t);};
 if(Custom){title.Text=quests[future.tab];note(Get<TextBlock>("Total").Text);note(lateHint);return;}
 if(OnLight()){
 title.Text="魔球盘　"+Points.Sum()+" / 40000";
 for(int i=0;i<4;i++)if(Points[i]<10000)note("绿红黄蓝"[i]+" · "+types[i]+"　差 "+(10000-Points[i])+"　"+("保底 "+Estimate[i]+" 次"));
 if(Points.Sum()==40000)note("盖罗尔特 · 幻境村 X 6.6 Y 7.1");return;}
 if(home&&!upgrade&&!orePage&&Waiting()){title.Text="交付半魂晶　18 / 18";note("盖罗尔特 · 幻境村 X 6.6 Y 7.1");return;}
 if(home&&!upgrade&&!orePage&&!crystalsMode){title.Text=first?"半魂晶已交付":"已跳过半魂晶";note("切换至新月矿石页记录兑换。");return;}
 if(home&&upgrade&&!waxPage){
 if(third&&!first){title.Text="已跳过首件素材";note("接取「新生幻境武器」");return;}
 title.Text="强化素材　"+CountDone()+" / "+collected.Length;
 for(int j=0;j<collected.Length;j++){int ix=j;if(!collected[j])list.Children.Add(Btn(names[j]+"　＋1",()=>{Toggle(ix);last="";RefreshMini();}));}
 if(CountDone()==collected.Length)note("前往幻境村交给盖罗尔特。");return;}
 if(!crystalsMode){
 title.Text=OreName+"　"+ore+" / 3";
 note(ore==3?"幻境村 · 多多库利　X 6.7  Y 7.1":"尔密娜　X 6.9  Y 7.3　还需 "+(3-ore)*500+" 数理");
 if(ore<3){var plus=Btn("已兑换 1 个",()=>{ChangeOre(1);RefreshMini();});list.Children.Add(plus);}return;
 }
 if(v.Sum()==18){title.Text="半魂晶已集齐";note("返回主页继续兑换新月矿石。");return;}
 int zone;var fields=payload.Split('|');
 bool manual=choice>0;
 if(manual)zone=choice==1?1252:1187+choice-2;
 else if(fields.Length!=2||!int.TryParse(fields[0],out zone)){
 title.Text="等待地图信号";note(feed+"。返回主页右下角可选日志。");return;}
 bool island=zone==1252;
 if(!island&&(zone<1187||zone>1192)){
 title.Text=zone<=0?"ACT · 等待切图":"实时 · "+(zone==1278?"幻境村":mapName);note("这里不掉落半魂晶，请进入新月岛南征或黄金的遗产野外地图。");return;}
 title.Text=(manual?"查表 · ":"实时 · ")+(island?"新月岛南征":zones[zone-1187]);
 if(!island&&v[zone-1187]==3){note(Name(zone-1187)+"已满，当前地图无需继续刷。");return;}
 var live=new HashSet<string>(manual?new string[0]:fields[1].Split(','));
 foreach(var pair in ids.OrderBy(x=>x.Value[1]=="CE"?0:1)){
 var r=pair.Value;int i=int.Parse(r[0]);
 if(v[i]>=3||(island?r[1]=="岛外":r[1]!="岛外"||i!=zone-1187)||(!manual&&!live.Contains(pair.Key.ToString())))continue;
 var row=new DockPanel{Margin=new Thickness(0,3,0,3)};
 var inc=Btn("+1",()=>{Adjust(i,1);if(home&&v.Sum()==18)crystalsMode=false;RefreshMini();});inc.ToolTip="获得"+Name(i)+"后记录";inc.VerticalAlignment=VerticalAlignment.Center;DockPanel.SetDock(inc,Dock.Right);row.Children.Add(inc);
 var icon=Gem(i,26);icon.Margin=new Thickness(0,0,8,0);row.Children.Add(icon);
 var labels=new StackPanel();
 var name=Txt((r[1]=="CE"?"CE  ":"FATE  ")+r[2],"FFFFFF",13);name.ToolTip=r[2];labels.Children.Add(name);
 labels.Children.Add(Txt(Name(i).Substring(0,2)+" "+v[i]+"/3"+(island?"     X "+r[3]+"  Y "+r[4]:"")+(manual?"   · 候选":""),colors[i],12));
 row.Children.Add(labels);list.Children.Add(row);
 }
 if(list.Children.Count==0)note("暂无匹配活动 · 缺 "+String.Join("、",Enumerable.Range(0,6).Where(i=>v[i]<3).Select(i=>Name(i).Substring(0,2)+" ×"+(3-v[i]))));
 }
 static void MiniTest(){
 SetupMini();crystalsMode=true;var keep=v;v=new int[6];var track=new Tracker();
 track.Accept("[10:00:00.000] 01:4E4:South");
 track.Accept("[10:00:01.000] 258 102:Add:0000:000007AA:00000000");
 track.Accept("259|time|0000|0078|0000|01|00|01|00|00");
 string channel=LocalChannel.Id+Guid.NewGuid().ToString("N");
 using(var shared=MemoryMappedFile.CreateNew(channel,4096)){
 LocalChannel.Write(shared,track.Snapshot());if(Receive(channel)!=track.Snapshot())throw new Exception("channel");
 DrawMini(Receive(channel));
 }
 if(Receive(channel)!="")throw new Exception("disconnect");
 if(M<StackPanel>("Hits").Children.Count!=2)throw new Exception("island events "+track.Snapshot());
 var ui=M<Border>("Glass");ui.Measure(new Size(330,500));ui.Arrange(new Rect(0,0,330,ui.DesiredSize.Height));ui.UpdateLayout();
 var img=new System.Windows.Media.Imaging.RenderTargetBitmap(330,(int)Math.Ceiling(ui.ActualHeight),96,96,PixelFormats.Pbgra32);img.Render(ui);
 var enc=new System.Windows.Media.Imaging.PngBitmapEncoder();enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(img));using(var f=File.Create("mini.png"))enc.Save(f);
 track.Accept("[10:00:02.000] 259 103:0000:0000:0000:01:00:03:00:00");
 if(track.Snapshot()!="1252|1962")throw new Exception("CE");
 track.Accept("258|time|Remove|0000|000007AA|00000000");if(track.Snapshot()!="1252|")throw new Exception("remove");
 track.Accept("01|time|4A6|outside");track.Accept("258|time|Update|0000|00000744|00000000");
 DrawMini(track.Snapshot());if(!(M<StackPanel>("Hits").Children[0] is DockPanel))throw new Exception("outside");
 v[3]=3;channel=LocalChannel.Id+Guid.NewGuid().ToString("N");
 using(var shared=MemoryMappedFile.CreateNew(channel,4096)){
 LocalChannel.Write(shared,track.Snapshot());if(Receive(channel)!=track.Snapshot())throw new Exception("channel");
 DrawMini(Receive(channel));
 }
 if(Receive(channel)!="")throw new Exception("disconnect");
 if(M<StackPanel>("Hits").Children[0] is DockPanel)throw new Exception("filter");
 track.Accept("01|time|4A3|other");if(track.Snapshot()!="1187|")throw new Exception("zone");
 v=keep;
 }
}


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
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
 [System.Runtime.InteropServices.DllImport("user32.dll",EntryPoint="GetWindowLongW")] static extern int ReadStyle(IntPtr h,int index);
 [System.Runtime.InteropServices.DllImport("user32.dll",EntryPoint="SetWindowLongW")] static extern int WriteStyle(IntPtr h,int index,int style);
 static IntPtr miniHandle;
 static int hotId;
 static bool passing;
 static string hotFile=Path.Combine(Path.GetDirectoryName(file),"mini-key.txt");
 static string hotText;
 static void ReleaseKey(){
 if(hotId!=0)UnregisterHotKey(miniHandle,hotId);
 hotId=0;
 }
 static void SetPass(bool on){
 if(on&&hotId==0)return;
 int style=ReadStyle(miniHandle,-20);
 WriteStyle(miniHandle,-20,on?style|32:style&~32);
 passing=(ReadStyle(miniHandle,-20)&32)!=0;
 var label=M<TextBlock>("PassInfo");
 label.Text=passing?"鼠标穿透中　按 "+hotText+" 恢复操作":"未能开启鼠标穿透";
 label.Visibility=passing||on?Visibility.Visible:Visibility.Collapsed;
 if(passing)M<StackPanel>("Options").Visibility=Visibility.Collapsed;
 }
 static IntPtr OnMiniKey(IntPtr h,int msg,IntPtr wp,IntPtr lp,ref bool handled){
 if(msg==0x312&&hotId!=0&&wp.ToInt32()==hotId&&mini.IsVisible){
 SetPass(!passing);handled=true;
 }
 return IntPtr.Zero;
 }
 static void BindPass(bool save){
 var a=M<ComboBox>("Mods");var b=M<ComboBox>("Letter");
 string combo=a.SelectedItem+"+"+b.SelectedItem;
 var hint=M<TextBlock>("KeyHint");
 if(hotId==0||hotText!=combo){
 int next=hotId==721?722:721;
 uint vk=(uint)System.Windows.Input.KeyInterop.VirtualKeyFromKey((System.Windows.Input.Key)Enum.Parse(typeof(System.Windows.Input.Key),b.SelectedItem.ToString()));
 if(!RegisterHotKey(miniHandle,next,0x4000u|new uint[]{3,6,5,7}[a.SelectedIndex],vk)){
 hint.Text="快捷键被占用，请换键"+(hotId==0?"":"。仍用 "+hotText);
 M<Button>("Pass").IsEnabled=hotId!=0;return;
 }
 ReleaseKey();hotId=next;hotText=combo;
 }
 M<Button>("Pass").IsEnabled=true;
 hint.Text="按 "+hotText+" 开关穿透 · 仅置顶时生效";
 if(save)try{Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllText(hotFile,a.SelectedIndex+","+b.SelectedIndex);}catch{hint.Text=hotText+" 仅本次有效，保存失败";}
 }
 static void SetupPass(){
 var a=M<ComboBox>("Mods");var b=M<ComboBox>("Letter");
 foreach(string m in new[]{"Ctrl+Alt","Ctrl+Shift","Alt+Shift","Ctrl+Alt+Shift"})a.Items.Add(m);
 for(char c='A';c<='Z';c++)b.Items.Add(c.ToString());
 for(int i=1;i<=11;i++)b.Items.Add("F"+i);
 a.SelectedIndex=0;b.SelectedIndex=15;
 if(!testing)try{var p=File.ReadAllText(hotFile).Split(',').Select(int.Parse).ToArray();
 if(p.Length==2&&p[0]>=0&&p[0]<4&&p[1]>=0&&p[1]<b.Items.Count){a.SelectedIndex=p[0];b.SelectedIndex=p[1];}}catch{}
 mini.SourceInitialized+=(s,e)=>{miniHandle=new System.Windows.Interop.WindowInteropHelper(mini).Handle;System.Windows.Interop.HwndSource.FromHwnd(miniHandle).AddHook(OnMiniKey);};
 M<Button>("ApplyKey").Click+=(s,e)=>BindPass(true);
 M<Button>("Pass").Click+=(s,e)=>SetPass(true);
 }
 static void SetupMini(){
 mini=(Window)XamlReader.Parse(Read("mini"));mini.Icon=w.Icon;SetupPass();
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
 SetPass(false);ReleaseKey();timer.Stop();M<StackPanel>("Options").Visibility=Visibility.Collapsed;try{Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllLines(prefs,new[]{(int)M<Slider>("Alpha").Value,(int)mini.Left,(int)mini.Top}.Select(n=>n.ToString()));}catch{}
 w.Show();mini.Hide();w.Activate();
 }
 static void PinMini(){
 if(mini==null)SetupMini();
 crystalsMode=!home||(!upgrade&&!orePage&&first&&v.Sum()<18);
 last="";RefreshMini();mini.Show();BindPass(false);w.Hide();timer.Start();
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
 if(Custom&&future.tab==6&&first){BattleMini(list,title,note,choice);return;}
 if(Custom){title.Text=quests[future.tab];note(Get<TextBlock>("Total").Text);if(future.tab==1||future.tab==4)note(liveHint);note(lateHint);return;}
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
 static bool voice=true;
 static long voiceStart=DateTime.UtcNow.Ticks;
 static HashSet<int> announced=new HashSet<int>();
 static void InitVoice(){
 var path=Path.Combine(Path.GetDirectoryName(file),"mute.txt");
 voice=testing||!File.Exists(path);
 var b=Get<Button>("Voice");b.Content=voice?"语音开":"语音关";
 Hook("Voice",()=>{
 voice=!voice;b.Content=voice?"语音开":"语音关";
 try{Directory.CreateDirectory(Path.GetDirectoryName(file));if(voice)File.Delete(path);else File.WriteAllText(path,"mute");}
 catch{Status("语音设置仅本次有效");}
 if(voice){voiceStart=DateTime.UtcNow.Ticks;Speak("幻武手记，语音已开启");}
 });
 }
 static bool Speak(string text){
 if(!voice||testing||closing)return false;
 try{
 using(var m=MemoryMappedFile.OpenExisting(LocalChannel.SpeechId,MemoryMappedFileRights.ReadWrite)){
 LocalChannel.Write(m,text);return true;}
 }catch{Status("语音未连接，请在 ACT 启用新版幻武手记桥接，并检查两端运行权限。");return false;}
 }
 static string FullMessage(int[] before,Func<int,bool> eligible){
 var done=Enumerable.Range(0,4).Where(i=>before[i]<10000&&Points[i]>=10000&&eligible(i)).Select(i=>"绿红黄蓝"[i]+"光，"+types[i]).ToArray();
 return done.Length==0?"":String.Join("，",done)+"已满"+(Points.Sum()==40000?"，魔球盘充能完成":"");
 }
 static void ReportFull(int[] before,Func<int,bool> eligible){
 string msg=FullMessage(before,eligible);if(msg!="")Speak(msg);
 }
 static Dictionary<int,string> Matches(string payload){
 var result=new Dictionary<int,string>();int zone;var fields=payload.Split('|');
 if(fields.Length!=2||!int.TryParse(fields[0],out zone))return result;
 foreach(var value in fields[1].Split(',')){
 int id;string[] r;if(!int.TryParse(value,out id)||!ids.TryGetValue(id,out r))continue;
 int i=int.Parse(r[0]);
 if(v[i]>=3||(zone==1252?r[1]=="岛外":r[1]!="岛外"||zone!=1187+i))continue;
 result[id]=(r[1]=="CE"?"紧急遭遇战":"危命任务")+"，"+r[2]+"，"+Name(i);
 }
 return result;
 }
 static DateTime retryVoice;
 static void CheckEvents(){
 if(!voice||!first||Custom||(home&&(upgrade||orePage))||liveData==""||liveData=="0|"||
 (mini!=null&&mini.IsVisible&&M<ComboBox>("Area").SelectedIndex>0))return;
 var current=Matches(liveData);
 announced.IntersectWith(current.Keys);
 var fresh=current.Keys.Where(id=>!announced.Contains(id)).OrderBy(id=>ids[id][1]=="CE"?0:1).ToArray();
 if(fresh.Length==0||DateTime.UtcNow<retryVoice)return;
 if(Speak(String.Join("。",fresh.Select(id=>current[id]))))announced.UnionWith(fresh);
 else retryVoice=DateTime.UtcNow.AddSeconds(10);
 }
 static void MiniTest(){
 SetupMini();
 new System.Windows.Interop.WindowInteropHelper(mini).EnsureHandle();
 BindPass(false);
 if(hotId==0){M<ComboBox>("Mods").SelectedIndex=3;M<ComboBox>("Letter").SelectedIndex=35;BindPass(false);}
 if(hotId==0)throw new Exception("register");
 SetPass(true);if(!passing)throw new Exception("pass");
 SetPass(false);ReleaseKey();if(passing)throw new Exception("restore");
 crystalsMode=true;var keep=v;v=new int[6];
 var hits=Matches("1252|36,1962,36");
 if(hits.Count!=2||!hits[36].Contains("死亡爪，青色半魂晶")||!hits[1962].Contains("纳木")||Matches("1187|36").Count!=0)throw new Exception("speech events");
 v[0]=3;if(Matches("1252|36,1962").Count!=0)throw new Exception("completed");v[0]=0;
 var saved=Points;Points=new[]{10000,10000,10000,10000};
 if(FullMessage(Points,i=>true)!=""||!FullMessage(new[]{9999,10000,10000,10000},i=>true).Contains("绿光，拾级迷宫已满，魔球盘充能完成"))throw new Exception("speech light");
 Points=saved;var track=new Tracker();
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


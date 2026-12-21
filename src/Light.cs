using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Collections.Generic;
using System.Threading.Tasks;
partial class Book {
 static bool waxPage,orePage;
 static bool delivered,light,readingLight;
 static bool Waiting(){return first&&v.Sum()==18&&!delivered;}
 static bool OnLight(){return first&&!third&&upgrade&&home&&light&&!waxPage;}
 static string[] types={"拾级迷宫","讨伐歼灭战","大型任务","团队任务"};
 static string[] tones={"75D8A9","FFA199","F3C576","87BEFF"};
 static List<LightRun> runs=new List<LightRun>();
 static string actor="";
 static Dictionary<string,int[]> offsets=new Dictionary<string,int[]>();
 static LightLog scan=new LightLog();
 static DispatcherTimer clock;
 static string sync="正在读取 ACT 历史…",scannedPath;
 static DateTime day,latestScan;
 static int[] Points=new int[4],Estimate=new int[4];
 static DateTime Today(){return LightLog.Day(DateTime.UtcNow.AddHours(8));}
 static int[] Offset(){if(!offsets.ContainsKey(actor))offsets[actor]=new int[4];return offsets[actor];}
 static bool fixedActor;
 static string diagnostic="尚未完成首次扫描。";
 static void LogOptions(){
 var p=new StackPanel{Width=480,Margin=new Thickness(20)};
 var dialog=new Window{Title="魔球盘 · 日志设置",Owner=w,Content=p,SizeToContent=SizeToContent.WidthAndHeight,WindowStartupLocation=WindowStartupLocation.CenterOwner,ResizeMode=ResizeMode.NoResize};
 DialogInk(dialog);
 p.Children.Add(Label760(locationMode+"　·　"+(offline?"同步已暂停":readingLight?"读取中":sync),15));
 p.Children.Add(Label760(diagnostic));
 p.Children.Add(Label760("地图桥接与刷光独立。若文件时间不更新，请选 ACT 实际写入的 Network 日志。缺少 00 系统消息或魔法球结算时，请检查日志输出与过滤设置。仅进本或击杀无法确定实际光量。"));
 var line=new StackPanel{Orientation=Orientation.Horizontal};p.Children.Add(line);
 line.Children.Add(Btn("选择日志文件",()=>{dialog.Close();PickLog();},true));
 line.Children.Add(Btn("恢复自动查找",()=>{dialog.Close();UseFolder("");}));
 p.Children.Add(Label760("查看记录分组 · 手动选择仅本次运行生效"));
 var profiles=runs.Select(x=>x.actor??"").Concat(new[]{actor}).Distinct().ToList();
 var list=new ComboBox{Margin=new Thickness(0,5,0,10)};
 list.Items.Add("自动跟随 ACT 当前角色");
 foreach(var id in profiles)list.Items.Add((id==""?"无角色标识":("角色 …"+id.Substring(Math.Max(0,id.Length-4))))+"　"+runs.Count(x=>x.actor==id)+" 次");
 list.SelectedIndex=fixedActor?profiles.IndexOf(actor)+1:0;p.Children.Add(list);
 p.Children.Add(Btn("应用并关闭",()=>{fixedActor=list.SelectedIndex>0;if(fixedActor)actor=profiles[list.SelectedIndex-1];else if(scan.Actor!="")actor=scan.Actor;dialog.Close();DrawLight();last="";},true));
 dialog.ShowDialog();
 }
 static void InitLight(){
 Hook("LogOptions",LogOptions);
 
 Hook("AddRun",()=>EditRun(null));
 Hook("Mode",()=>{offline=!offline;scan=new LightLog();latestScan=DateTime.MinValue;sync="正在读取 ACT 历史…";DrawLight();Persist();Scan();});
 Hook("ToCrystal",()=>{orePage=false;Go(true);Persist();});
 Hook("ToOre",()=>{orePage=true;Go(true);Persist();});
 Hook("ToWax",()=>{waxPage=true;light=false;Go(true);Persist();});
 Hook("ToLight",()=>{waxPage=false;light=true;Go(true);Persist();Scan();});
 Hook("ToSupply",()=>{waxPage=false;light=false;Go(true);Persist();});
 Hook("Rescan",()=>{if(readingLight){Status("正在扫描，请稍候。");return;}scan=new LightLog();sync="正在重扫 ACT 历史…";diagnostic="等待扫描完成。";DrawLight();Scan();});
 Hook("DoneCrystal",()=>{delivered=!delivered;Update();});
 Hook("GiveCrystal",()=>CopyLoc("盖罗尔特 (X:6.6 Y:7.1)"));
 Hook("Calibrate",()=>OpenUrl("https://ff14.huijiwiki.com/wiki/任务:蕴藏属性之力的魔法球"));
 if(!testing){
 clock=new DispatcherTimer{Interval=TimeSpan.FromSeconds(3)};
 clock.Tick+=(s,e)=>{if(OnLight()){if(day!=Today()){DrawLight();last="";}Scan();}};clock.Start();
 }
 }
 static async void Scan(){
 if(!resolved||offline||testing||closing||readingLight||!OnLight())return;
 readingLight=true;var path=effective;
 if(scannedPath!=path){scannedPath=path;scan=new LightLog();}
 var reader=scan;
 try{
 var batch=await Task.Run(()=>reader.Poll(path)).ConfigureAwait(false);
 w.Dispatcher.Invoke(new Action(()=>{
 readingLight=false;if(offline||closing||path!=effective||reader!=scan)return;
 string old=actor;if(!fixedActor){if(reader.Actor!="")actor=reader.Actor;else if(reader.emptyActor)actor="";}
 LightLog.Merge(runs,batch);
 sync=reader.Summary();if(locationMode=="ACT 插件上报")sync="桥接 · "+sync;
 diagnostic=(reader.directory==""?"未定位目录":reader.directory)+"\n"+reader.fileName+"\n00 消息 "+reader.messages+"　结算行 "+reader.settled+"　格式未匹配 "+reader.unmatched+"　读取失败 "+reader.failed+(reader.emptyActor?"\n存在无角色标识的结算，可切换分组查看。":"");
 if(reader.settled>0&&!runs.Any(x=>x.actor==actor&&!x.manual))sync="当前分组无结算 · 点「日志设置」";
 bool changed=batch.Count>0||actor!=old;
 if(changed)Persist();
 if(OnLight()){
 if(changed||latestScan==DateTime.MinValue){
 var before=Points.ToArray();DrawLight();
 if(old==actor)ReportFull(before,i=>batch.Any(x=>x.actor==actor&&x.color==i&&x.time>=voiceStart));
 }
 Get<TextBlock>("Sync").Text=offline?"手动模式 · 已暂停 ACT":sync;
 Get<Button>("Mode").Content=offline?"启用 ACT":"暂停 ACT";
 Get<Button>("Rescan").Visibility=offline?Visibility.Collapsed:Visibility.Visible;
 if(mini!=null&&mini.IsVisible&&changed){last="";RefreshMini();}
 }
 latestScan=DateTime.Now;
 }));
 }catch(Exception){w.Dispatcher.Invoke(new Action(()=>{readingLight=false;if(reader==scan){sync="读取失败，请检查日志设置";if(OnLight())Get<TextBlock>("Sync").Text=sync;scan=new LightLog();}}));}
 }
 static void Steps(){
 bool show=home;
 Get<FrameworkElement>("StepBar").Visibility=show?Visibility.Visible:Visibility.Collapsed;
 Get<FrameworkElement>("LightPage").Visibility=OnLight()?Visibility.Visible:Visibility.Collapsed;
 if(!show)return;
 foreach(string id in new[]{"ToSupply","ToLight","ToWax"})Get<FrameworkElement>(id).Visibility=upgrade?Visibility.Visible:Visibility.Collapsed;
 foreach(string id in new[]{"ToCrystal","ToOre"})Get<Button>(id).Visibility=upgrade?Visibility.Collapsed:Visibility.Visible;
 if(third){
 foreach(string id in new[]{"ToLight","ToWax"})Get<FrameworkElement>(id).Visibility=Visibility.Collapsed;
 }
 foreach(string id in new[]{"ToCrystal","ToSupply","ToLight"})Get<Button>(id).IsEnabled=first;
 Get<Button>("ToCrystal").Background=!orePage?B("594934"):Brushes.Transparent;
 Get<Button>("ToOre").Background=orePage?B("594934"):Brushes.Transparent;
 Get<Button>("ToWax").Background=waxPage?B("594934"):Brushes.Transparent;
 Get<TextBlock>("Sync").Text=third?(first?"首件专属":"后续武器 · 已跳过"):!upgrade?(orePage?"每件必需":"首件专属"):waxPage?"每件强化必需":light?sync:"首次强化 · 共用进度";
 Get<Button>("ToLight").Background=light?B("594934"):Brushes.Transparent;
 Get<Button>("ToSupply").Background=!light&&!waxPage?B("594934"):Brushes.Transparent;
 if(OnLight()){DrawLight();if(!testing&&latestScan==DateTime.MinValue)w.Dispatcher.BeginInvoke(new Action(Scan));}
 }
 static void DrawLight(){
 day=Today();var rows=runs.Where(x=>x.actor==actor).OrderByDescending(x=>x.time).ToList();
 var cards=Get<Panel>("Lights");cards.Children.Clear();int sum=0;
 for(int i=0;i<4;i++){
 var list=rows.Where(x=>x.color==i).ToList();
 int current=Points[i]=Math.Min(10000,Math.Max(0,Offset()[i]+list.Sum(x=>x.normal+x.bonus)));
 int left=10000-current;sum+=current;
 int floor=minimum[i];
 Estimate[i]=(left+floor-1)/floor;
 var p=new StackPanel();var head=new DockPanel();
 var today=list.Where(x=>LightLog.Day(x.Date())==day).ToList();
 var tag=Txt(today.Any(x=>x.bonus>0)?"首奖已领":today.Count>0?"已打 · 无首奖记录":"今日无记录","AFBDD0",11);DockPanel.SetDock(tag,Dock.Right);head.Children.Add(tag);
 var name=Txt("绿红黄蓝"[i]+" · "+types[i],tones[i],14);name.FontWeight=FontWeights.Bold;head.Children.Add(name);p.Children.Add(head);
 p.Children.Add(Label760(current.ToString("N0")+" / 10,000",18,"F2F3F5"));
 var bar=new Grid{Height=5,Background=B("30455C")};bar.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(current,GridUnitType.Star)});bar.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(left,GridUnitType.Star)});bar.Children.Add(new Border{Background=B(tones[i]),CornerRadius=new CornerRadius(2)});p.Children.Add(bar);
 p.Children.Add(Label760(left==0?"已充满":"差 "+left.ToString("N0")+" 点   ·   "+("保底 "+Estimate[i]+" 次"),13,"D9E6F4"));
 p.Children.Add(Txt("今日 "+today.Count+" 次　最低 "+floor+" 点/次","AFBDD0",12));
 cards.Children.Add(new Border{Background=PanelInk(),BorderBrush=B(tones[i]),BorderThickness=new Thickness(0,2,0,0),CornerRadius=new CornerRadius(10),Margin=new Thickness(4),Padding=new Thickness(12),Child=p});
 }
 Get<TextBlock>("Hero").Text="魔球盘";Get<TextBlock>("Total").Text=sum.ToString("N0")+" / 40,000";
 Get<Border>("Bar").Width=180.0*sum/40000;
 Get<Button>("All").Content=sum==40000?"交付位置 →":"任务详情 ↗";
 Get<Button>("Reset").Content="直接填光量";
 Get<TextBlock>("Sync").Text=offline?"手动模式 · 已暂停 ACT":sync;
 Get<Button>("Mode").Content=offline?"启用 ACT":"暂停 ACT";
 Get<Button>("Rescan").Visibility=offline?Visibility.Collapsed:Visibility.Visible;
 Get<TextBlock>("HintLight").Text=sum==40000?"四球已满，请回幻境村交付。":"北京 23:00 重置 · 保底不含首奖";
 var history=Get<Panel>("History");history.Children.Clear();
 history.Children.Add(LineLight(new[]{"北京时间","副本","类别","次序 / 首奖","基础","额外","合计"},-1));
 var indexes=new Dictionary<LightRun,int>();
 foreach(var group in rows.GroupBy(x=>new{date=LightLog.Day(x.Date()),x.color})){
 int ix=0;foreach(var entry in group.OrderBy(x=>x.time))indexes[entry]=++ix;}
 foreach(var r in rows){var line=LineLight(new[]{r.Date().ToString("MM-dd HH:mm"),r.duty,types[r.color],(indexes[r]==1?(r.bonus>0?"首次":"首条"):"第 "+indexes[r]+" 次")+" / "+(r.bonus>0?"已领":"无"),r.normal.ToString(),r.bonus.ToString(),"+"+(r.normal+r.bonus)},r.color);
 if(r.manual){
 var cell=(TextBlock)line.Children[1];line.Children.Remove(cell);
 var b=Btn("编辑 · "+r.duty,()=>EditRun(r));b.HorizontalContentAlignment=HorizontalAlignment.Left;
 b.ToolTip="修改或删除这次手动记录";Grid.SetColumn(b,1);line.Children.Add(b);}
 history.Children.Add(line);}
 if(rows.Count==0)history.Children.Add(Label760("可手动记录随机任务，或点右上角「直接填光量」。指定副本不计入。"));
 }
 static Grid LineLight(string[] values,int color){
 var g=new Grid{Height=34,Background=color<0?B("1E344B"):B("172738")};
 int[] widths={110,0,100,90,60,60,65};
 for(int i=0;i<7;i++){
 g.ColumnDefinitions.Add(new ColumnDefinition{Width=widths[i]==0?new GridLength(1,GridUnitType.Star):new GridLength(widths[i])});
 var t=Txt(values[i],color>=0&&(i==2||i==6)?tones[color]:"D9E6F4",13);t.ToolTip=values[i];t.Margin=new Thickness(6,0,0,0);Grid.SetColumn(t,i);g.Children.Add(t);
 }return g;
 }
 static void Calibration(){
 if(!offline&&readingLight&&latestScan==DateTime.MinValue){Status("请等首次日志读取完成。");return;}
 var p=new StackPanel{Margin=new Thickness(18)};
 var dialog=new Window{Title="核对魔球盘",Owner=testing?null:w,Content=p,SizeToContent=SizeToContent.WidthAndHeight,WindowStartupLocation=WindowStartupLocation.CenterOwner,ResizeMode=ResizeMode.NoResize};DialogInk(dialog);
 p.Children.Add(Label760("填入游戏中的实际总量（0–10000），保留副本历史。"));
 var input=new TextBox[4];var who=actor;var count=runs.Count;
 for(int i=0;i<4;i++){var row=new DockPanel{Margin=new Thickness(4)};row.Children.Add(Txt(types[i],tones[i]));input[i]=new TextBox{Text=Points[i].ToString(),Width=100,HorizontalAlignment=HorizontalAlignment.Right};row.Children.Add(input[i]);p.Children.Add(row);}
 var save=new Button{Content="保存校准",Padding=new Thickness(10,6,10,6)};p.Children.Add(save);
 save.Click+=(s,e)=>{
 if(actor!=who||runs.Count!=count){MessageBox.Show("有新结算，请重新核对。");dialog.Close();return;}
 int[] diff=new int[4];for(int i=0;i<4;i++){int n;if(!int.TryParse(input[i].Text,out n)||n<0||n>10000){MessageBox.Show("请输入 0 到 10000 的整数。");return;}diff[i]=n-runs.Where(x=>x.actor==actor&&x.color==i).Sum(x=>x.normal+x.bonus);}
 offsets[actor]=diff;dialog.Close();DrawLight();Persist();};
 if(testing){input[0].Text="9999";save.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));return;}
 dialog.ShowDialog();
 }
}

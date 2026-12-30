using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Markup;
using System.Web.Script.Serialization;
using Microsoft.Win32;
using System.Collections.Generic;
[assembly:AssemblyVersion("1.18.1.0")]
partial class Book {
 static Window w;
 static bool closing;
 static T Get<T>(string id){return (T)w.FindName(id);}
 static string Read(string id){using(var r=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(id)))return r.ReadToEnd();}
 static string[] colors="A7B7FF 75DBFF 6CE2B8 FFBB72 DFA1EF F6DB67".Split();
 static string[] zones="奥阔帕恰山 克扎玛乌卡湿地 亚克特尔树海 夏劳尼荒野 遗产之地 活着的记忆".Split();
 static string Name(int i){return "青碧绿橙紫黄"[i]+"色半魂晶";}
 static int[] v=new int[6];
 static string[][] events;
 static int filter=-1,mode=0;
 static bool missing,testing;
 static string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"幻武手记","progress.json");
 static Dictionary<string,Brush> brushes=new Dictionary<string,Brush>();
 static Brush B(string s){if(!brushes.ContainsKey(s)){var b=(Brush)new BrushConverter().ConvertFromString("#"+s);b.Freeze();brushes[s]=b;}return brushes[s];}
 static Button Btn(object text,Action act,bool active=false){
 var b=new Button{Content=text,HorizontalContentAlignment=HorizontalAlignment.Center};
 if(active){b.Background=B("293F58");b.Foreground=B("F2D499");}
 b.Click+=(s,e)=>{try{act();}catch(System.Runtime.InteropServices.COMException){Status("系统资源正忙，请稍后重试。");}};return b;}
 static TextBlock Txt(string t,string color,double size=14){return new TextBlock{Text=t,Foreground=B(color),FontSize=size,VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};}
 static void Status(string t){Get<TextBlock>("Status").Text=t;}
 static bool first=true, home=true;
 static int baseOre,waxOre;
 static string OreName {get{return upgrade?"上弦月矿石":"新月矿石";}}
 static int ore {get{return upgrade?waxOre:baseOre;}set{if(upgrade)waxOre=value;else baseOre=value;}}
 static int? balance;
 public class Record { public Late future {get;set;} public bool thirdStage {get;set;} public bool[] supplies775 {get;set;} public bool offline {get;set;} public bool? given {get;set;} public bool charging {get;set;} public List<LightRun> history {get;set;} public string role {get;set;} public Dictionary<string,int[]> corrections {get;set;} public bool plus {get;set;} public bool[] materials {get;set;}
 public int[] crystals {get;set;}
 public bool? firstWeapon {get;set;}
 public bool? oreTab {get;set;} public bool waxTab {get;set;} public int waxCount {get;set;}
 public int oreCount {get;set;}
 public int? tomes {get;set;}
 }
 static string Json(){return new JavaScriptSerializer().Serialize(new Record{future=future,offline=offline,given=delivered,charging=light,history=runs,role=actor,corrections=offsets,plus=upgrade,materials=stored760,thirdStage=third,supplies775=stored775,crystals=v,firstWeapon=first,oreCount=baseOre,waxCount=waxOre,waxTab=waxPage,oreTab=orePage,tomes=balance});}
 static Record Parse(string s){
 var r=new JavaScriptSerializer().Deserialize<Record>(s);
 if(r==null||(r.future!=null&&!r.future.Valid())||(r.supplies775!=null&&r.supplies775.Length!=4)||(r.materials!=null&&r.materials.Length!=5)||r.crystals==null||r.crystals.Length!=6||r.crystals.Any(i=>i<0||i>3)||r.waxCount<0||r.waxCount>3||r.oreCount<0||r.oreCount>3||r.tomes<0||r.tomes>9999)throw new FormatException("进度格式无效");
 if(r.history!=null&&r.history.Any(x=>x==null||x.color<0||x.color>3||x.time<0||x.time>DateTime.MaxValue.Ticks-TimeSpan.TicksPerDay||x.normal<0||x.normal>10000||x.bonus<0||x.bonus>10000))throw new FormatException();
 if(r.corrections!=null&&r.corrections.Values.Any(x=>x==null||x.Length!=4))throw new FormatException();
 return r;
 }
 static void Restore(Record r){ClearBattle();future=r.future??new Late();offline=r.offline;delivered=r.given??(r.oreCount>0||r.plus);light=r.charging;runs=r.history??new List<LightRun>();actor=r.role??"";offsets=r.corrections??new Dictionary<string,int[]>();scan=new LightLog();latestScan=DateTime.MinValue;third=r.thirdStage;upgrade=r.plus||third;stored760=r.materials??new bool[5];stored775=r.supplies775??new bool[4];v=r.crystals;first=r.firstWeapon??true;baseOre=r.oreCount;waxOre=r.waxCount;waxPage=r.waxTab;if(waxPage)light=false;orePage=r.oreTab??(!first||delivered);if(third){light=false;waxPage=false;}if(!first)SkipFirst();balance=r.tomes;Get<TextBox>("Balance").Text=balance.ToString();}
 static void Asset(string id,string key){
 using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(key)){
 var img=new BitmapImage();img.BeginInit();img.CacheOption=BitmapCacheOption.OnLoad;img.StreamSource=stream;img.EndInit();img.Freeze();Get<Image>(id).Source=img;}
 }
 static void Calculate(){
 int cost=500*(3-ore);
 Get<TextBlock>("Needed").Text=cost==0?OreName+"已集齐":"剩余兑换费用　"+cost.ToString("#,0")+" 数理神典石";
 Get<TextBlock>("Gap").Text=balance==null?"输入余额计算缺口":balance>=cost?"余额充足":"还差 "+(cost-balance.Value)+" 数理神典石";
 }
 static void Overview(){
 Get<ScrollViewer>("HomePage").Visibility=home?Visibility.Visible:Visibility.Collapsed;
 Get<DockPanel>("Details").Visibility=home?Visibility.Collapsed:Visibility.Visible;
 Get<Button>("Home").Background=(!home||!upgrade)?B("293F58"):Brushes.Transparent;
 bool crystal=!upgrade&&!orePage;
 Get<Button>("Reset").Content=home&&!crystal?"重置矿石":"重置晶石";
 Get<Border>("CrystalCard").Visibility=crystal?Visibility.Visible:Visibility.Collapsed;
 Get<Border>("OreCard").Visibility=crystal?Visibility.Collapsed:Visibility.Visible;
 Get<Image>("Wax").Visibility=upgrade?Visibility.Visible:Visibility.Collapsed;
 Get<Image>("Ore").Visibility=upgrade?Visibility.Collapsed:Visibility.Visible;
 Get<TextBlock>("OreTitle").Text="兑换"+OreName;
 Get<TextBlock>("OreStep").Text=(upgrade?"03":"02")+"　每件必需";
 Get<TextBlock>("BuyLabel").Text="尔密娜　　兑换"+OreName;
 Get<TextBlock>("HandLabel").Text=upgrade?"多多库利　交付矿石，强化武器":"多多库利　交付矿石，领取武器";
 Get<Button>("Next").Visibility=crystal?Visibility.Collapsed:Visibility.Visible;
 
 Get<CheckBox>("First").IsChecked=first;
 Get<TextBlock>("Route").Text=upgrade?"接取「强化幻境武器」　→　兑换上弦月矿石　→　携带 745 武器交付":first?"收集并交付半魂晶　→　兑换新月矿石　→　领取武器":"跳过半魂晶　→　兑换新月矿石　→　领取武器";
 Get<TextBlock>("CrystalCount").Text=first?v.Sum()+" / 18":"已跳过";
 var box=Get<Panel>("Summary");box.Children.Clear();box.Opacity=first?1:.5;
 for(int i=0;i<6;i++){
 int index=i;var p=new StackPanel();p.Children.Add(Gem(i,38));
 var t=Txt(Name(i).Substring(0,2)+"  "+v[i]+"/3","D9E6F4",13);t.Margin=new Thickness(0,5,0,0);p.Children.Add(t);
 box.Children.Add(Btn(p,()=>{home=false;mode=0;missing=false;Get<TextBox>("Query").Clear();Select(index);}));
 }
 Get<TextBlock>("CrystalTip").Text=!first?"后续幻武无需重复收集，原进度已保留。":v.Sum()==18?"六种半魂晶已齐，可交给盖罗尔特。":"每种收集 3 个，点击晶石查看来源。";
 Get<TextBlock>("OreCount").Text=ore+" / 3";
 Get<Button>("Less").IsEnabled=ore>0;Get<Button>("More").IsEnabled=ore<3;
 Get<TextBlock>("Advice").Text="下一步　"+(first&&v.Sum()<18?"完成「幻境中的武器」的半魂晶收集，还差 "+(18-v.Sum())+" 个。":ore<3?(first?"完成「幻境中的武器」后，接取「制作幻境武器」。":"")+"前往幻境村找尔密娜，再兑换 "+(3-ore)+" 个新月矿石。":"切换到想制作幻武的职业，找多多库利交付 3 个新月矿石。领取后可开始下一件。");
 Calculate();
 if(home){
 if(v.Sum()!=18)delivered=false;
 bool pending=first&&v.Sum()<18;
 Get<Button>("GiveCrystal").Visibility=Get<Button>("DoneCrystal").Visibility=first&&!pending?Visibility.Visible:Visibility.Collapsed;
 Get<Button>("DoneCrystal").Content=delivered?"撤销交付":"确认已交付";
 if(first&&!pending)Get<TextBlock>("CrystalTip").Text=delivered?"半魂晶已交付":"盖罗尔特　·　幻境村 X 6.6  Y 7.1";
 if(Waiting())Get<TextBlock>("Advice").Text="下一步　将 18 个半魂晶交给盖罗尔特（幻境村 X 6.6  Y 7.1），再接取「制作幻境武器」。";
 if(!crystal){
 Get<TextBlock>("Hero").Text=OreName;
 Get<TextBlock>("Total").Text=ore+" / 3";
 Get<Border>("Bar").Width=60*ore;
 Get<Button>("All").Content="任务详情 ↗";
 Get<TextBlock>("Advice").Text=upgrade?
 (ore<3?"下一步　向利迪尔赛尔接取「强化幻境武器」，再向尔密娜兑换 "+(3-ore)+" 个上弦月矿石。":"下一步　使用接取任务时的职业，携带对应的 745 幻境武器和 3 个上弦月矿石，交给多多库利。"):
 (first&&!delivered?"首件请先完成半魂晶交付，再接取「制作幻境武器」。":Get<TextBlock>("Advice").Text);
 return;}
 if(!first||delivered)Get<TextBlock>("Advice").Text="下一步　选择「02　新月矿石」，记录本件武器的兑换进度。";
 Get<TextBlock>("Hero").Text=Waiting()?"交付半魂晶":pending?"半魂晶收集":first?"半魂晶已交付":"已跳过半魂晶";
 Get<TextBlock>("Total").Text=first?v.Sum()+" / 18":"";
 Get<Border>("Bar").Width=first?10*v.Sum():0;
 Get<Button>("All").Content=Waiting()?"任务详情 ↗":pending?"查看掉落 →":"前往新月矿石 →";
 }else{Get<TextBlock>("Hero").Text="半魂晶收集";Get<Button>("All").Content="全部晶石";}
 }
 static void Go(bool toHome){home=toHome;Render();Status(OnLight()?"可手动记录随机任务，点击手动记录的副本名可修改或删除。":Custom?"按游戏实际进度手动记录 · 点击任务详情查看攻略":home&&upgrade&&!waxPage?"最低挂单单价 × 用量估算，不含税及整组购买差额。":home&&!upgrade&&!orePage?"点击半魂晶查看掉落来源":home?"矿石按实际兑换数量记录　·　每件需要 3 个":"点击晶石筛选　·　点击坐标复制");}
 static void CopyLoc(string text){Clipboard.SetText("幻境村 "+text);Status("已复制　幻境村 "+text);}
 static void ChangeOre(int d){ore=Math.Max(0,Math.Min(3,ore+d));Update();}
 static void SkipFirst(){SkipLate();home=true;orePage=true;light=false;waxPage=!third;}
 static void SetFirst(bool value){first=value;if(!value)SkipFirst();else{future.tab=future.tab<3?0:future.tab<6?3:6;home=true;orePage=false;waxPage=false;light=false;}Go(true);Persist();}
 static void StartNext(){ore=0;SetFirst(false);}
 static void InitHome(){
 Asset("Wax","wax");Asset("Ore","ore");Asset("Tome","tome");
 Hook("Home",()=>{third=false;upgrade=false;Go(true);Persist();});Hook("OpenCrystals",()=>Go(false));
 Hook("Buy",()=>CopyLoc("尔密娜 (X:6.9 Y:7.3)"));Hook("Hand",()=>CopyLoc("多多库利 (X:6.7 Y:7.1)"));
 Hook("More",()=>{if(!upgrade&&Waiting()){if(!Confirm("是否已经将半魂晶交给盖罗尔特？"))return;delivered=true;}ChangeOre(1);});Hook("Less",()=>ChangeOre(-1));
 Hook("Next",()=>{if(Confirm(upgrade?"清零上弦月矿石，保留强化素材、充能及余额，开始下一件强化？":"开始下一件幻武？将清零本件矿石，跳过半魂晶，保留晶石记录与余额。"))StartNext();});
 Get<CheckBox>("First").Click+=(s,e)=>{SetFirst(Get<CheckBox>("First").IsChecked==true);};
 var input=Get<TextBox>("Balance");
 input.TextChanged+=(s,e)=>{int n;if(input.Text!=""&&(!int.TryParse(input.Text,out n)||n<0)){input.Text=balance.ToString();return;}balance=input.Text==""?(int?)null:int.Parse(input.Text);Calculate();Persist();};
 }
 static void Update(){
 Render();Persist();}
 static void Persist(){if(testing)return;
 try{Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllText(file+".tmp",Json());if(File.Exists(file))File.Replace(file+".tmp",file,null);else File.Move(file+".tmp",file);Status("进度已保存到本机");}catch(Exception e){Status("保存失败，请导出备份  "+e.Message);}
 }
 static void Adjust(int i,int d){if(d<0)delivered=false;v[i]=Math.Max(0,Math.Min(3,v[i]+d));Update();}
 static void Select(int i){filter=i;Get<ScrollViewer>("Scroll").ScrollToTop();Render();}

 static BitmapImage[] icons=new BitmapImage[6];
 static void LoadIcons(){
 for(int i=0;i<6;i++){
 var img=new BitmapImage();
 using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("gem"+i)){
 img.BeginInit();img.CacheOption=BitmapCacheOption.OnLoad;img.StreamSource=stream;img.EndInit();img.Freeze();}
 icons[i]=img;
 }
 w.Icon=icons[0];Get<Image>("Logo").Source=icons[0];
 }
 static Image Gem(int i,int size){return new Image{Source=icons[i],Width=size,Height=size};}
 static void Card(int i){
 var stack=new StackPanel();
 var label=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center};
 label.Children.Add(Gem(i,44));
 var title=Txt(Name(i),"F2F3F5",15);title.FontWeight=FontWeights.Bold;title.Margin=new Thickness(0,5,0,2);title.TextAlignment=TextAlignment.Center;label.Children.Add(title);
 var zone=Txt(zones[i],"AFBDD0",12);zone.TextAlignment=TextAlignment.Center;label.Children.Add(zone);
 var pick=Btn(label,()=>Select(filter==i?-1:i));pick.Padding=new Thickness(0,9,0,5);stack.Children.Add(pick);
 var step=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,2,0,9)};
 var minus=Btn("−",()=>Adjust(i,-1));minus.IsEnabled=v[i]>0;step.Children.Add(minus);
 var amount=Txt(v[i]+" / 3","F2F3F5");amount.FontWeight=FontWeights.Bold;amount.Margin=new Thickness(8,0,8,0);step.Children.Add(amount);
 var plus=Btn("+",()=>Adjust(i,1));plus.IsEnabled=v[i]<3;step.Children.Add(plus);
 stack.Children.Add(step);
 Get<Panel>("Cards").Children.Add(new Border{Child=stack,Background=filter==i?B("293F58"):PanelInk(),BorderBrush=filter==i?B(colors[i]):B("30455C"),BorderThickness=new Thickness(filter==i?2:1),CornerRadius=new CornerRadius(10),Margin=new Thickness(4,0,4,0)});
 }
 static void Render(){
 Get<TextBlock>("Total").Text=v.Sum()+" / 18";Get<Border>("Bar").Width=180*v.Sum()/18.0;
 Get<Button>("Complete").Visibility=first&&v.Sum()!=18?Visibility.Visible:Visibility.Collapsed; Overview();Stage();Steps();LatePage();Theme();if(home)return;
 Get<Button>("All").Background=filter<0?B("394856"):B("273444");
 Get<Panel>("Cards").Children.Clear();for(int i=0;i<6;i++)Card(i);
 var tabs=Get<StackPanel>("Tabs");tabs.Children.Clear();
 foreach(string t in new[]{"全部","岛内 FATE","岛内 CE","岛外 FATE"}){int m=tabs.Children.Count;tabs.Children.Add(Btn(t,()=>{mode=m;Select(filter);},mode==m));}
 Get<Button>("Missing").Content=(missing?"☑":"□")+" 只看未完成";
 Get<TextBlock>("Heading").Text=filter<0?"掉落一览":Name(filter);
 List();
 }
 static void List(){
 var rows=Get<StackPanel>("Rows");rows.Children.Clear();
 string q=Get<TextBox>("Query").Text.Trim();Get<TextBlock>("Hint").Visibility=q==""?Visibility.Visible:Visibility.Hidden;
 foreach(var r in events){
 int i=int.Parse(r[0]);bool outside=r[1]=="岛外",ce=r[1]=="CE";
 if((filter>=0&&filter!=i)||(missing&&v[i]==3)||(mode!=0&&mode!=(outside?3:ce?2:1)))continue;
 if((Name(i)+r[2]+(outside?zones[i]+"岛外FATE":"新月岛南征之章"+r[1])).IndexOf(q,StringComparison.OrdinalIgnoreCase)<0)continue;
 var p=new DockPanel{Height=45,Margin=new Thickness(12,0,4,0)};
 var add=Btn(v[i]==3?"已满":"+ 1",()=>Adjust(i,1));add.IsEnabled=v[i]<3;add.Width=55;add.VerticalAlignment=VerticalAlignment.Center;DockPanel.SetDock(add,Dock.Right);p.Children.Add(add);
 string pos=outside?zones[i]:"X "+r[3]+"   Y "+r[4];
 var loc=Btn(pos,()=>{try{if(outside)System.Diagnostics.Process.Start("https://ff14.huijiwiki.com/wiki/临危受命:"+Uri.EscapeDataString(r[2]));else{Clipboard.SetText("新月岛 南征之章  "+pos);Status("已复制   "+pos);}}catch(Exception e){Status(e.Message);}});
 loc.ToolTip=outside?"在浏览器打开中文维基详情":"复制新月岛坐标";loc.Width=160;loc.Foreground=B("9ED7FF");loc.FontSize=13;DockPanel.SetDock(loc,Dock.Right);p.Children.Add(loc);

 var drop=new StackPanel{Orientation=Orientation.Horizontal,Width=124};drop.Children.Add(Gem(i,24));var desc=Txt(Name(i),"D9E6F4",13);desc.Margin=new Thickness(8,0,0,0);drop.Children.Add(desc);p.Children.Add(drop);
 var type=Txt(outside?"岛外 FATE":r[1],ce?"F2D499":"9ED7FF",12);type.Width=90;p.Children.Add(type);
 var name=Txt(r[2],"F2F3F5");name.ToolTip=Name(i)+"  ·  "+r[2];p.Children.Add(name);
 rows.Children.Add(new Border{BorderThickness=new Thickness(0,0,0,1),BorderBrush=B("30455C"),Child=p});
 }
 Get<TextBlock>("Count").Text=rows.Children.Count+" 项";
 if(rows.Children.Count==0){rows.Children.Add(Txt(missing&&v.Sum()==18?"六色半魂晶已全部集齐":"没有匹配的任务","9ED7FF",16));rows.Children.Add(Btn("清除筛选",()=>{missing=false;mode=0;Get<TextBox>("Query").Clear();Select(-1);}));}
 }
 static bool Confirm(string t){return MessageBox.Show(w,t,"幻武手记",MessageBoxButton.YesNo,MessageBoxImage.Question)==MessageBoxResult.Yes;}
 static void Hook(string id,Action a){Get<Button>(id).Click+=(s,e)=>{try{a();}catch(Exception err){MessageBox.Show(w,err.Message,"操作失败");}};}
 static void SavePanel(DockPanel root,string path){
 root.Measure(new Size(920,620));root.Arrange(new Rect(0,0,920,620));root.UpdateLayout();foreach(string id in nav){var button=Get<Button>(id);if(((StackPanel)button.Content).DesiredSize.Width>button.ActualWidth-4)throw new Exception("nav width");}root.Measure(new Size(1000,780));root.Arrange(new Rect(0,0,1000,780));root.UpdateLayout();
 var bitmap=new RenderTargetBitmap(1000,780,96,96,PixelFormats.Pbgra32);bitmap.Render(root);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bitmap));using(var fs=File.Create(path))png.Save(fs);}
 [STAThread] static void Main(string[] args){

 if(args.Contains("--probe")){Probe();return;}
 testing=args.Contains("--test");w=(Window)XamlReader.Parse(Read("ui"));
 ids=Read("events").Trim().Split('\n').Select(x=>x.Trim().Split('|')).ToDictionary(r=>int.Parse(r[0]),r=>r.Skip(1).ToArray());events=ids.Values.OrderBy(r=>r[1]=="岛外").ToArray();
 w.Closing+=(s,e)=>{closing=true;if(clock!=null)clock.Stop();if(watch!=null)watch.Stop();if(timer!=null)timer.Stop();};
 LoadIcons();Init760();InitLight();InitTheme();
 Status("矿石按实际兑换数量记录　·　每件需要 3 个");
 if(!testing&&File.Exists(file))try{Restore(Parse(File.ReadAllText(file)));}catch{Status("无法读取旧进度，请导入备份");}
 Hook("PlanTome",()=>PlanTome((3-ore)*500));InitVoice();Hook("Pin",PinMini);
 InitHome();
 Hook("Complete",()=>{if(Confirm("将全部半魂晶标记为已集齐？")){v=Enumerable.Repeat(3,6).ToArray();Update();}});
 Hook("All",()=>{if(third){OpenUrl("https://ff14.huijiwiki.com/wiki/任务:"+quests[future.tab]);return;}if(home&&(upgrade?waxPage:orePage)){OpenUrl("https://ff14.huijiwiki.com/wiki/任务:"+(upgrade?"强化幻境武器":"制作幻境武器"));return;}if(OnLight()){if(Points.Sum()==40000)CopyLoc("盖罗尔特 (X:6.6 Y:7.1)");else OpenUrl("https://ff14.huijiwiki.com/wiki/任务:蕴藏属性之力的魔法球");return;}if(home&&!upgrade&&Waiting()){OpenUrl("https://ff14.huijiwiki.com/wiki/任务:幻境中的武器");return;}if(home&&upgrade){OpenUrl("https://ff14.huijiwiki.com/wiki/任务:古代工匠的技术");return;}if(home){if(first&&v.Sum()<18)Go(false);else{orePage=true;Go(true);Persist();}}else Select(-1);});Hook("Clear",()=>Get<TextBox>("Query").Clear());
 Hook("Missing",()=>{missing=!missing;Select(filter);});
 Hook("Reset",()=>{if(third){ResetLate();return;}if(OnLight()){Calibration();return;}if(home&&upgrade&&!waxPage){if(Confirm(third?"清空四种素材进度？":"清空五种素材进度？")){Array.Clear(collected,0,collected.Length);Update();}return;}bool mineral=home&&(upgrade||orePage);if(Confirm(mineral?"清零本件"+OreName+"？":"清零全部六种半魂晶进度？")){if(mineral)ore=0;else v=new int[6];Update();}});
 Hook("Save",()=>{var d=new SaveFileDialog{FileName="幻武手记进度.json",Filter="JSON|*.json"};if(d.ShowDialog(w)==true){File.WriteAllText(d.FileName,Json());Status("已导出进度");}});
 Hook("Load",()=>{var d=new OpenFileDialog{Filter="JSON|*.json"};if(d.ShowDialog(w)==true){var a=Parse(File.ReadAllText(d.FileName));if(Confirm("用备份覆盖当前进度？")){Restore(a);Go(true);Update();}}});
 Get<TextBox>("Query").TextChanged+=(s,e)=>{List();Get<ScrollViewer>("Scroll").ScrollToTop();};Render();
 if(testing){
 LightLog.SelfTest();CheckPathChannel();
 Restore(Parse("{\"crystals\":[3,3,3,3,3,3]}"));
 if(!first||ore!=0||v.Sum()!=18)throw new Exception("migration");
 ChangeOre(4);if(ore!=3)throw new Exception("limit");StartNext();if(first||ore!=0||v.Sum()!=18)throw new Exception("skip");
 Get<TextBox>("Balance").Text="600";ChangeOre(1);if(Parse(Json()).firstWeapon!=false||Parse(Json()).oreCount!=1||!Get<TextBlock>("Gap").Text.Contains("400"))throw new Exception("balance");
 first=true;Go(false);
 if(events.Length!=127)throw new Exception(); mode=2;Render();if(Get<StackPanel>("Rows").Children.Count!=15)throw new Exception();mode=0;Adjust(0,-1);if(Parse(Json()).crystals[0]!=2)throw new Exception();
 Get<TextBox>("Query").Text="死亡爪";if(Get<StackPanel>("Rows").Children.Count!=1)throw new Exception();
 Get<TextBox>("Query").Clear();Adjust(0,1);
 var root=Get<DockPanel>("Root");Select(1);root.Measure(new Size(900,580));root.Arrange(new Rect(0,0,900,580));root.UpdateLayout();if(root.DesiredSize.Width>900)throw new Exception("layout");Select(-1);upgrade=true;waxPage=false;Go(true);if(Get<DockPanel>("Stage760").Visibility!=Visibility.Visible)throw new Exception("supplies");Toggle(0);if(!Parse(Json()).materials[0]||!Parse(Json()).plus)throw new Exception("progress");
 for(selected=0;selected<5;selected++){Draw760();if(selected>=2){int keep=jobs[selected];foreach(var j in allowed[selected]){jobs[selected]=j;Draw760();}jobs[selected]=keep;}}selected=0;
 CheckFetch(System.Threading.Tasks.Task.Run<string>(()=>"invalid"));
 if(prices.Count!=0||!marketInfo.Text.Contains("失败"))throw new Exception("error recovery");
 CheckFetch(System.Threading.Tasks.Task.Run<string>(()=>"{\"items\":{\"46854\":{\"regionName\":\"中国\",\"lastUploadTime\":1700000000000,\"listings\":[{\"pricePerUnit\":250000,\"worldName\":\"测试\",\"worldID\":1}]}}}"));
 if(prices[46854]!=250000)throw new Exception("async pricing");
 prices.Clear();dates.Clear();locations.Clear();marketInfo.Text="全国服最低价 · Universalis";
 if(args.Length>1&&args[1]=="live"){try{CheckFetch(GetMarket());File.WriteAllText("market-test.txt",prices.Count.ToString());}catch(Exception err){File.WriteAllText("market-test.txt",err.ToString());}}else if(args.Length>1&&args[1]!="replay"){CheckFetch(System.Threading.Tasks.Task.Run(()=>File.ReadAllText(args[1])));if(prices.Count!=18&&prices.Count!=28&&prices.Count!=38)throw new Exception("price");}
 Draw760();root.Measure(new Size(920,620));root.Arrange(new Rect(0,0,920,620));root.UpdateLayout();foreach(string id in nav){var button=Get<Button>(id);if(((StackPanel)button.Content).DesiredSize.Width>button.ActualWidth-4)throw new Exception("nav width");}root.Measure(new Size(1000,780));root.Arrange(new Rect(0,0,1000,780));root.UpdateLayout();
 var bitmap=new RenderTargetBitmap(1000,780,96,96,PixelFormats.Pbgra32);bitmap.Render(root);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bitmap));using(var fs=File.Create("preview.png"))png.Save(fs);upgrade=false;MiniTest();
 first=true;orePage=false;ore=0;delivered=false;Go(true);if(!Waiting())throw new Exception("handoff");
 SavePanel(root,"handoff.png");
 orePage=true;ChangeOre(1);SavePanel(root,"ore.png");
 upgrade=waxPage=true;Go(true);ChangeOre(2);var snapshot=Parse(Json());
 if(snapshot.oreCount!=1||snapshot.waxCount!=2||!snapshot.waxTab||!Get<TextBlock>("Needed").Text.Contains("500"))throw new Exception("wax");
 SavePanel(root,"wax.png");Restore(snapshot);Go(true);
 if(ore!=2||baseOre!=1||!waxPage||!upgrade)throw new Exception("restore wax");
 StartNext();if(baseOre!=1||waxOre!=0||first)throw new Exception("next");
 SetFirst(true);
 if(LightLog.Day(new DateTime(2026,1,1,22,59,59))==LightLog.Day(new DateTime(2026,1,1,23,0,0)))throw new Exception("reset");
 upgrade=light=true;
 if(args.Length>1&&args[1]=="replay"){
 var data=scan.Poll("");actor=scan.Actor;LightLog.Merge(runs,data);int n=runs.Count;LightLog.Merge(runs,data);if(n!=runs.Count||scan.Poll("").Count!=0)throw new Exception("repeat");
 sync=scan.files+" 份日志 · 历史回放";
 }else{
 var start=DateTime.UtcNow.AddMinutes(-20).Ticks;
 runs.Add(new LightRun{time=start,duty="水晶塔 希尔科斯塔",color=3,normal=356,actor=""});
 runs.Add(new LightRun{time=start-TimeSpan.TicksPerHour,duty="水晶塔 希尔科斯塔",color=3,normal=356,bonus=101,actor=""});
 sync="测试记录";
 }
 Go(true);
 if(args.Length==1&&(Points[3]!=813||!Estimate.SequenceEqual(new[]{38,323,122,26})))throw new Exception("floor");
 if(args.Length==1)TestManual();
 if(args.Length==1){
 var oldPoints=Points.ToArray();SetFirst(false);
 if(OnLight()||!waxPage||!orePage||Get<Button>("ToLight").IsEnabled)throw new Exception("shared first");
 Get<Button>("Third").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
 SavePanel(root,"skip.png");SetFirst(true);
 for(int i=0;i<4;i++){selected=i;Draw760();if(i!=0)foreach(int j in allowed[i]){jobs[i]=j;Draw760();}}
 selected=2;jobs[2]=1;Toggle(0);
 var copy=Parse(Json());Restore(copy);Go(true);
 if(!third||!stored775[0]||!stored760[0]||collected.Length!=4||!first)throw new Exception("775");
 SavePanel(root,"stage775.png");CheckLate(root);
 Get<Button>("Upgrade").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
 Get<Button>("ToLight").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
 if(!OnLight()||!Points.SequenceEqual(oldPoints))throw new Exception("restore light");}
 SavePanel(root,"light.png");File.WriteAllText("counts.txt",String.Join(",",Points));return;}
 Hook("Source",PickLog);Sources();
 new Application{ShutdownMode=ShutdownMode.OnMainWindowClose}.Run(w);
 }
}




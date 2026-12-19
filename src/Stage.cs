using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
partial class Book {
 static bool upgrade;
 static bool third;
 static bool[] stored760=new bool[5],stored775=new bool[4];
 static bool[] collected {get{return Knife?future.parts:third?stored775:stored760;}}
 static int pick760,pick775;
 static int selected {get{return third?pick775:pick760;}set{if(third)pick775=value;else pick760=value;}}
 static int[] jobs775={0,0,1,6};
 static string[] names775={"灵性黏土","附加属性用的部件","附加属性用的金属材料","附加属性用的合成树脂"};
 static int[] products775={50054,50055,50056,50057};
 static int[][] allowed775={null,new[]{0,4,5},new[]{1,2,3},new[]{6,7}};
 static int[][] bills775=new int[8][];
 static int[] jobs {get{return third?jobs775:jobs760;}}
 static string[] names {get{return Knife?knifeNames:third?names775:names760;}}
 static int[] products {get{return Knife?knifeIds:third?products775:products760;}}
 static int[][] allowed {get{return third?allowed775:allowed760;}}
 static ImageSource[] icons775=new ImageSource[4],icons760=new ImageSource[5];
 static ImageSource[] materialImages {get{return Knife?knifeImages:third?icons775:icons760;}}
 
 static int[] jobs760={0,0,1,0,6};
 static string[] names760={"犎牛胶","乌托姆陨铁","人造暗物质 α","人造暗物质 β","人造暗物质 γ"};
 static int[] products760={46854,46852,46855,46856,46857};
 static string[] crafts="刻木匠 锻铁匠 铸甲匠 雕金匠 制革匠 裁衣匠 炼金术士 烹调师".Split();
 static string[] books="木工 锻冶 甲胄 雕金 皮革 裁缝 炼金 烹调".Split();
 static int[][] allowed760={null,null,new[]{1,2,3},new[]{0,4,5},new[]{6,7}};
 static int[][] bills={new[]{45968,4,45972,4,45971,4,46246,2,16,3,15,3},new[]{45969,8,45970,4,46246,2,14,3,17,3},null,null,null,null,new[]{45973,4,45971,4,46246,2,19,3,18,3},null};
 static Dictionary<int,string> items=new Dictionary<int,string>();
 static Dictionary<int,string> locations=new Dictionary<int,string>();
 static StackPanel detail=new StackPanel(),supplyList=new StackPanel();
 static TextBlock marketInfo=Txt("全国服最低价 · Universalis","AFBDD0",12);
 static Button refresh;
 static int CountDone(){return collected.Count(x=>x);}
 static void OpenUrl(string url){try{System.Diagnostics.Process.Start(url);}catch{Status("无法启动浏览器");}}
 static TextBlock Label760(string text,int size=13,string color="AFBDD0"){
 var b=Txt(text,color,size);b.TextWrapping=TextWrapping.Wrap;b.Margin=new Thickness(0,4,0,4);return b;}
 static void Init760(){
 for(int i=0;i<8;i++)if(bills[i]==null){
 var b=(int[])bills[i==7?6:i>=4?0:1].Clone();
 b[b.Length-4]=new[]{16,14,15,16,17,18,19,14}[i];b[b.Length-2]=new[]{15,17,17,14,16,16,18,19}[i];bills[i]=b;}
 int[] keys={14,15,16,17,18,19,45968,45969,45970,45971,45972,45973,46246};
 var labels="火之晶簇 冰之晶簇 风之晶簇 土之晶簇 雷之晶簇 水之晶簇 破布木原木 八面体陨铁矿石 玫瑰红纹石原石 夏劳尼咖啡豆 洋红虫染料 雷击石 紫电灵砂".Split();
 for(int i=0;i<keys.Length;i++)items.Add(keys[i],labels[i]);
 for(int i=0;i<5;i++)items.Add(products[i],names[i]);
 for(int i=0;i<4;i++)items.Add(products775[i],names775[i]);
 var raw="雷松木原木 高密度轻铝矿 玫瑰石榴石原石 蜡棕叶 奥阔亚麻 园圃软水".Split();
 for(int i=0;i<6;i++)items.Add(49207+i,raw[i]);
 for(int i=0;i<8;i++){
 var bill=i==6||i==7?new[]{49212,4,49210,4,46246,2}:i>=1&&i<=3?new[]{49208,8,49209,4,46246,2}:new[]{49207,4,49210,4,49211,4,46246,2};
 bills775[i]=bill.Concat(bills[i].Skip(bills[i].Length-4)).ToArray();}
 var bar=Get<StackPanel>("PriceBar");bar.Children.Add(Label760("Universalis · 全国服最低价"));refresh=Btn("刷新价格",()=>Fetch(),true);refresh.Margin=new Thickness(8,0,0,0);bar.Children.Add(refresh);
 Get<Border>("SupplyList").Child=supplyList;Get<ScrollViewer>("Recipe").Content=detail;
 Get<Border>("PriceLabel").Child=marketInfo;
 Hook("Third",()=>Enter(0));Hook("Fourth",()=>Enter(3));Hook("Final",()=>Enter(6));
 for(int i=0;i<4;i++)items.Add(50970+i,knifeNames[i]);
 for(int i=0;i<6;i++)items.Add(44135+i,"混铁矿 真银矿 重蚁木原木 海岛棉 图拉尔明矾 圆扇刺的花".Split()[i]);
 Hook("Upgrade",()=>{third=false;upgrade=true;if(!first)SkipFirst();Go(true);Persist();});
 }
 static void Stage(){
 Get<Button>("Third").Background=third&&future.tab<3?B("293F58"):Brushes.Transparent;
 Get<Border>("Skip775").Visibility=third&&!first?Visibility.Visible:Visibility.Collapsed;
 Get<Button>("Reset").Visibility=third&&!first?Visibility.Hidden:Visibility.Visible;
 Get<Button>("Upgrade").Background=home&&upgrade&&!third?B("293F58"):Brushes.Transparent;
 Get<FrameworkElement>("Stage760").Visibility=home&&upgrade&&!light&&!waxPage&&first?Visibility.Visible:Visibility.Collapsed;
 if(!home||!upgrade||waxPage)return;
 Get<ScrollViewer>("HomePage").Visibility=Visibility.Collapsed;
 Get<Button>("Home").Background=Brushes.Transparent;
 Get<Button>("Reset").Content="重置素材";
 string quest=third?"寻找最适合的技术":"古代工匠的技术";
 Get<TextBlock>("QuestName").Text=quest+"　·　首件专属，各取 1 个";
 Get<TextBlock>("QuestRoute").Text=third?"幻境村 X 6.6 Y 7.1 利迪尔赛尔 → 盖罗尔特 → 调查队的考古学家 → 盖罗尔特":"幻境村 X 6.6 Y 7.1 找利迪尔赛尔接取 → 对盖罗尔特做「质疑」→ 交付素材";
 Get<TextBlock>("Hero").Text=quest;Get<TextBlock>("Total").Text=CountDone()+" / "+collected.Length;
 Get<Border>("Bar").Width=180.0*CountDone()/collected.Length;Get<Button>("All").Content="任务详情 ↗";
 if(third&&!first){Get<TextBlock>("Hero").Text="新生幻境武器";Get<TextBlock>("Total").Text="已跳过首件素材";Get<Border>("Bar").Width=0;return;}
 if(light||Custom)return;Draw760();if(!testing&&refresh.IsEnabled&&prices.Count==0&&!requested){requested=true;Fetch();}
 }
 static bool requested;
 static void Toggle(int i){collected[i]=!collected[i];Update();}
 static void Draw760(){if(Custom)return;
 supplyList.Children.Clear();detail.Children.Clear();
 for(int k=0;k<collected.Length;k++){
 int i=k;var line=new DockPanel{Margin=new Thickness(0,3,0,3)};
 var check=new CheckBox{IsChecked=collected[i],VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(5,0,10,0),ToolTip="已取得 1 个"};check.Click+=(s,e)=>Toggle(i);line.Children.Add(check);
 var body=new DockPanel();var img=new Image{Height=38,Width=38,Margin=new Thickness(0,0,10,0)};body.Children.Add(img);
 var stack=new StackPanel();stack.Children.Add(Txt(names[i],"F2F3F5",15));
 var sub=Txt(Price(products[i]),"AFBDD0",12);if(dates.ContainsKey(products[i]))sub.ToolTip=dates[products[i]];sub.Margin=new Thickness(0,3,0,0);stack.Children.Add(sub);body.Children.Add(stack);
 var btn=Btn(body,()=>{selected=i;Draw760();Get<ScrollViewer>("Recipe").ScrollToTop();},i==selected);btn.HorizontalContentAlignment=HorizontalAlignment.Left;btn.Padding=new Thickness(9,8,6,8);line.Children.Add(btn);supplyList.Children.Add(line);
 if(materialImages[i]==null){
 using(var stream=typeof(Book).Assembly.GetManifestResourceStream(Knife?"p"+knifeIcons[i]:(third?"new":"part")+i)){
 var bi=new System.Windows.Media.Imaging.BitmapImage();bi.BeginInit();bi.CacheOption=System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;bi.StreamSource=stream;bi.EndInit();bi.Freeze();materialImages[i]=bi;}}
 img.Source=materialImages[i];
 }
 supplyList.Children.Add(Label760(CountDone()==collected.Length?"已集齐，交给幻境村盖罗尔特（X 6.6 Y 7.1）。":"勾选已取得的素材，点击名称查看来源。",12));
 int id=products[selected];var head=new DockPanel();
 {var mb=Btn("市场详情 ↗",()=>Market(id),true);DockPanel.SetDock(mb,Dock.Right);head.Children.Add(mb);}
 var title=Label760(names[selected]+"  × 1",18,"F2F3F5");title.FontWeight=FontWeights.Bold;head.Children.Add(title);detail.Children.Add(head);
 if(selected<(third?1:2)){
 detail.Children.Add(Label760(selected==0?"图莱尤拉　·　杂用商人 戈皮露":"亚克特尔树海　·　广域交易商 拉尔·乌鲁可",16));
 string loc=Knife?"图莱尤拉 X 13.2  Y 12.8":selected==0?"图莱尤拉 X 13.1  Y 12.7":"亚克特尔树海 X 13.8  Y 12.7";
 detail.Children.Add(Label760(loc));detail.Children.Add(Label760(Knife?"完成「新生幻境武器」后，在戈皮露处用 500,000 金币购买，或查询市场。":third?"完成「强化幻境武器」后，向戈皮露购买，或在市场布告板购买。商店价 500,000 金币。":selected==0?"完成「制作幻境武器」后，可花 300,000 金币在商店购买，也可从市场购买。":"用 600 双色宝石兑换，或在市场购买。可通过完成危命任务积攒双色宝石。"));
 detail.Children.Add(Label760("全国服最低挂单　"+Price(id),15,"F2D499"));
 if(selected==0&&prices.ContainsKey(id)){
 long diff=(third?500000:300000)-prices[id];detail.Children.Add(Label760(diff==0?"商店与市场同价":(diff>0?"市场比商店低 ":"商店比市场低 ")+Math.Abs(diff).ToString("N0")+" 金币（未计税）"));}
 detail.Children.Add(Btn("复制位置",()=>{Clipboard.SetText(loc);Status("已复制位置");},true));return;}
 int job=jobs[selected];var row=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,5,0,4)};
 foreach(int j in allowed[selected])row.Children.Add(Btn(crafts[j],()=>{jobs[selected]=j;Draw760();},job==j));
 var solver=Btn("打开求解器 ↗",()=>OpenUrl("https://tnze.yyyy.games/#/recipe?recipeId="+((Knife?38238:third?37800:36758)+job)),true);solver.Margin=new Thickness(12,0,0,0);row.Children.Add(solver);detail.Children.Add(row);
 detail.Children.Add(Label760((third?"100级 ★★★★　":"100级 ★★★　")+books[job]+"秘籍第十二卷　·　工票交易员 1,200 巧手紫票",13,"F2D499"));
 detail.Children.Add(Label760(third?"作业 ≥ 5620　加工 ≥ 5080　耐久 35　难度 5622　所需品质 14200 / 14204":"作业 ≥ 5380　加工 ≥ 4650　耐久 35　难度 5130　所需品质 12700 / 12716",12));
 var bill=Knife?KnifeBill(job):third?bills775[job]:bills[job];long total=0;bool ok=true;
 for(int j=0;j<bill.Length;j+=2){
 int item=bill[j],qty=bill[j+1];var part=new DockPanel();var price=Btn(Price(item)+" ↗",()=>Market(item));price.Padding=new Thickness(6,3,6,3);price.FontSize=12;if(dates.ContainsKey(item))price.ToolTip=dates[item];DockPanel.SetDock(price,Dock.Right);part.Children.Add(price);
 var source=Label760(items[item]+"  × "+qty+"     "+(item<20?"":item>=44135&&item<=44140?"点击查看采集地点":item==46246?"精选 / 兑换":third?(item==49208||item==49209||item==49212?"采矿 100★★★":"园艺 100★★★"):item==45969||item==45970||item==45973?"采矿 100★★":"园艺 100★★"),12);source.ToolTip="打开中文维基查看获取地点";source.Cursor=System.Windows.Input.Cursors.Hand;source.MouseLeftButtonUp+=(sender,args)=>OpenUrl("https://ff14.huijiwiki.com/wiki/物品:"+Uri.EscapeDataString(items[item]));part.Children.Add(source);
 detail.Children.Add(part);if(!prices.ContainsKey(item))ok=false;else total+=qty*prices[item];
 }
 detail.Children.Add(Label760("自制约 "+(ok?total.ToString("N0")+" 金币":"—")+"　 /　成品 "+Price(id),14,"F2D499"));
 detail.Children.Add(Label760("求解器中填写实际面板及制作力，目标品质至少 "+(third?14200:12700)+"。若未跳转，请搜索配方名。",12));
 }
 
 static Dictionary<int,string> dates=new Dictionary<int,string>();
 static Dictionary<int,long> prices=new Dictionary<int,long>();
 static string Price(int id){return prices.ContainsKey(id)?prices[id].ToString("N0")+" 金币 · "+locations[id]:prices.Count==0?"待查价":"暂无挂单";}
 static void Market(int id){OpenUrl("https://universalis.app/market/"+id);}
 public class Result{public Dictionary<string,Entry> items{get;set;}}
 public class Entry{public long lastUploadTime{get;set;} public Listing[] listings{get;set;} public string regionName{get;set;} public Dictionary<string,long> worldUploadTimes{get;set;}}
 public class Listing{public int worldID{get;set;} public string worldName{get;set;} public long pricePerUnit{get;set;}}
 static HttpClient client=new HttpClient{Timeout=TimeSpan.FromSeconds(14)};
 static void ApplyMarket(string json){
 locations.Clear();dates.Clear();var data=new JavaScriptSerializer().Deserialize<Result>(json);var p=new Dictionary<int,long>();long oldest=long.MaxValue;
 foreach(var pair in data.items){
 var e=pair.Value;if(e.regionName!="中国"||!items.ContainsKey(int.Parse(pair.Key)))continue;
 if(e.listings==null||e.listings.Length==0||e.listings[0].pricePerUnit<=0)continue;
 var listing=e.listings[0];locations[int.Parse(pair.Key)]=listing.worldName;
 long uploaded;if(e.worldUploadTimes!=null&&e.worldUploadTimes.TryGetValue(listing.worldID.ToString(),out uploaded)&&uploaded>0)e.lastUploadTime=uploaded;
 p[int.Parse(pair.Key)]=e.listings[0].pricePerUnit;oldest=Math.Min(oldest,e.lastUploadTime);dates[int.Parse(pair.Key)]="Universalis 上传时间 "+new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddMilliseconds(e.lastUploadTime).ToLocalTime().ToString("yyyy-MM-dd HH:mm");
 }
 prices=p;marketInfo.Text=p.Count==0?"未返回在售挂单":p.Count+" 项 · 最早上传 "+new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddMilliseconds(oldest).ToLocalTime().ToString("MM-dd HH:mm");
 }
 static async Task<string> GetMarket(){
 ServicePointManager.SecurityProtocol|=SecurityProtocolType.Tls12;
 string url="https://universalis.app/api/v2/"+Uri.EscapeDataString("中国")+"/"+String.Join(",",items.Keys)+"?listings=1&entries=0";
 using(var request=new HttpRequestMessage(HttpMethod.Get,url)){
 request.Headers.UserAgent.ParseAdd("PhantomJournal/1.11.0");
 using(var response=await client.SendAsync(request).ConfigureAwait(false)){
 response.EnsureSuccessStatusCode();return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
 }}
 }
 static void Fetch(){
  if(closing||!refresh.IsEnabled)return;
  StartFetch(GetMarket());
 }
 static void StartFetch(Task<string> task){
  var dispatcher=w.Dispatcher;
  refresh.IsEnabled=false;marketInfo.Text="正在查询 Universalis…";
  task.ContinueWith(done=>{
   string json=null;
   if(done.IsFaulted){var ignored=done.Exception;}
   else if(!done.IsCanceled)json=done.Result;
   if(dispatcher.HasShutdownStarted)return;
   dispatcher.BeginInvoke(new Action(()=>{
    if(closing)return;
    try{
     if(json==null)throw new InvalidDataException();
     ApplyMarket(json);
     if(home&&upgrade&&!light&&!waxPage)Status("Universalis 最低挂单单价 × 用量估算，不含税及整组购买差额。悬停查看上传时间。");
    }catch{
     prices.Clear();locations.Clear();dates.Clear();
     marketInfo.Text="查价失败，点击市场详情或重试";
    }finally{refresh.IsEnabled=true;}
    if(home&&upgrade&&first&&!light&&!waxPage)Draw760();
   }));
  },TaskScheduler.Default);
 }
 static void CheckFetch(Task<string> task){
  StartFetch(task);
  var frame=new System.Windows.Threading.DispatcherFrame();
  var limit=DateTime.UtcNow.AddSeconds(20);
  var poll=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(25)};
  poll.Tick+=(s,e)=>{if(refresh.IsEnabled||DateTime.UtcNow>limit)frame.Continue=false;};
  poll.Start();System.Windows.Threading.Dispatcher.PushFrame(frame);poll.Stop();
  if(!refresh.IsEnabled)throw new Exception("market timeout");
 }
}

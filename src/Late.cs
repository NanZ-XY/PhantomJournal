using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
partial class Book {
 public class Late{
 public int tab,clay,given,waning,eclipse;
 public bool done,firstDone,watchNorth,watchClay;public int mutedNorth;
 public bool[] parts=new bool[4],marks=new bool[59];
 public int[] gems=new int[3],fates=new int[6];
 public bool Valid(){return tab>=0&&tab<=6&&given>=0&&given<=4&&clay>=paid[given]&&clay<=1200&&waning>=0&&waning<=3&&eclipse>=0&&eclipse<=3&&parts!=null&&parts.Length==4&&marks!=null&&marks.Length==59&&gems!=null&&gems.Length==3&&gems.All(x=>x>=0&&x<=100)&&fates!=null&&fates.Length==6&&fates.All(x=>x>=0&&x<=5);}
 }
 static Late future=new Late();
 static int[] paid={0,100,300,600,1200},knifeIcons={21485,22030,21020,22671},knifeIds={50970,50971,50972,50973};
 static string[] knifeNames="研磨菜刀用的磨刀石 强化菜刀用的握柄材料 强化菜刀用的合金 研磨菜刀用的磨刀油".Split(),quests="寻找最适合的技术 寻找最适合的身体 新生幻境武器 切断幻影的方法 创造幻境菜刀 幻境武器的真容 幻境武器的最终形态".Split(),steps="强化素材 水晶混合黏土 下弦月矿石 菜刀素材 消幻晶 朔月矿石 战斗记录".Split(),targets=Read("memory").Trim().Split('|');
 static ImageSource[] knifeImages=new ImageSource[4];
 static bool Knife{get{return third&&future.tab==3;}}
 static bool Custom{get{return third&&future.tab!=0&&!Knife;}}
 static string lateHint;
 static int[] KnifeBill(int j){
 var a=j>=6?new[]{49212,2,49210,2,44140,4}:j>=1&&j<=3?new[]{49208,4,49209,2,44135,4,44136,2}:new[]{49207,2,49210,2,49211,2,44137,2,44139,2,44138,2};
 return a.Concat(bills[j].Skip(bills[j].Length-4)).ToArray();}
 static void SkipLate(){future.tab=future.tab<3?2:future.tab<6?5:6;}
 static void Enter(int t){third=upgrade=true;light=waxPage=false;future.tab=t;if(!first)SkipLate();Go(true);Get<ScrollViewer>("Later").ScrollToTop();Persist();}
 static void ResetLate(){
 int t=future.tab;if(!Confirm("清空当前步骤「"+steps[t]+"」的记录？"))return;
 if(t==0||t==3)Array.Clear(collected,0,4);
 if(t==1)future.given=future.clay=0;
 if(t==2)future.waning=0;if(t==5)future.eclipse=0;
 if(t==4)future.gems=new int[3];
 if(t==6){ClearBattle();if(first){future.marks=new bool[59];future.fates=new int[6];future.firstDone=false;}else future.done=false;}Update();}
 static StackPanel body;
 static StackPanel CardLate(string name,int id=0){
 var p=new StackPanel();body.Children.Add(new Border{Background=PanelInk(),BorderBrush=B("3B5066"),BorderThickness=new Thickness(1),Child=p,Padding=new Thickness(18,12,18,12),Margin=new Thickness(0,0,0,9),CornerRadius=new CornerRadius(10)});
 var h=new StackPanel{Orientation=Orientation.Horizontal};p.Children.Add(h);
 if(id!=0){using(var s=typeof(Book).Assembly.GetManifestResourceStream("p"+id)){
 var b=BitmapFrame.Create(s,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);h.Children.Add(new Image{Source=b,Width=40,Height=40,Margin=new Thickness(0,0,12,0)});}}
 var title=Txt(name,"F2F3F5",16);title.FontWeight=FontWeights.Bold;h.Children.Add(title);return p;}
 static StackPanel Counter(StackPanel p,int n,int max,Action<int> save,int min=0){
 var r=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,6,0,4)};p.Children.Add(r);
 Action<int> set=x=>{save(Math.Max(min,Math.Min(max,x)));Update();};
 r.Children.Add(Btn("−",()=>set(n-1)));var box=new TextBox{Text=n.ToString(),Width=70,TextAlignment=TextAlignment.Center,VerticalContentAlignment=VerticalAlignment.Center};r.Children.Add(box);
 r.Children.Add(Txt(" / "+max+"  ","D9E6F4"));r.Children.Add(Btn("＋",()=>set(n+1)));
 r.Children.Add(Btn("写入",()=>{int x;if(int.TryParse(box.Text,out x)&&x>=min&&x<=max)set(x);else MessageBox.Show("请输入 "+min+" 至 "+max+" 的整数。");},true));return r;}
 static void HeadLate(string title,int n,int max,string hint){
 lateHint=hint;Get<TextBlock>("Hero").Text=title;Get<TextBlock>("Total").Text=n+" / "+max;Get<Border>("Bar").Width=180.0*n/max;
 body.Children.Add(new Border{Background=B("1E344B"),Child=Label760(hint,14,"9ED7FF"),Padding=new Thickness(15,6,15,6),CornerRadius=new CornerRadius(8),Margin=new Thickness(0,0,0,9)});}
 static void LatePage(){
 int t=future.tab;var tabs=Get<StackPanel>("LaterTabs");tabs.Children.Clear();
 Get<Button>("Fourth").Background=third&&t>=3&&t<6?B("293F58"):Brushes.Transparent;
 Get<Button>("Final").Background=third&&t==6?B("293F58"):Brushes.Transparent;
 Get<ScrollViewer>("Later").Visibility=Custom?Visibility.Visible:Visibility.Collapsed;
 if(!third)return;
 Get<Border>("Skip775").Visibility=Visibility.Collapsed;Get<Button>("Reset").Visibility=Visibility.Visible;
 Get<Button>("ToSupply").Visibility=Visibility.Collapsed;
 for(int k=t/3*3;k<Math.Min(7,t/3*3+3);k++){int i=k;var b=Btn(IconTitle(stepKeys[i],"0"+(i%3+1)+"  "+steps[i]),()=>Enter(i),i==t);b.IsEnabled=first||i==2||i>=5;tabs.Children.Add(b);}
 Get<TextBlock>("Sync").Text=t==2||t==5?"每件必需":t==6?(first?"首件 · 战斗记录":"后续 · 直接兑换"):"首件专属";
 if(Knife){Get<TextBlock>("Hero").Text=quests[t];Get<TextBlock>("QuestName").Text="切断幻影的方法　·　首件各取 1 个";Get<TextBlock>("QuestRoute").Text="幻境村 X 6.6 Y 7.1　利迪尔赛尔接取，收集后交给盖罗尔特。";}
 if(!Custom)return;
 Get<DockPanel>("Stage760").Visibility=Visibility.Collapsed;
 Get<Button>("Reset").Content="重置本步";body=Get<StackPanel>("LaterBody");body.Children.Clear();
 if(t==1)Clay();else if(t==4)GemsLate();else if(t==6)FinalLate();else OreLate(t==2);}
 static string[] north="四颚斧花——提蔛|魔女复制体——卡洛菲斯提莉二重身|纯白守护者——雪石膏之剑|禁书化形——古术魔典|暗红尸骸——赤龙|暴食咒鬼——阿尔戈尔|残暴的母蜘蛛——新月阿剌克涅|叛逆使魔——负隅宝石兽|天道好轮回——魔亡灵法师|求道的人造人——神木巨人|诅咒的继承者——惨白魔人|魔法军团——小小法师|孤岛的绑架犯——诱拐魔|苏醒的多头龙——魔许德拉|拟态使魔——变形法师|被欺负的魔法罐|被吹飞的魔法罐|暴力牛魔——好战弥诺陶洛斯|诅咒宝珠——邪瞳|水边暴君——统领奇美拉|历战水马——凯尔派总领|魔界的叹息——妖艳魔花珊迪|自怨自艾的歌手——伊阿姆柏|狼占狗窝——遗迹冰狼|腐坏街道的守护者——忍耐基路伯|驾驭自然的巨兽——呼风狮鹫|仿制的蛇人偶——半灵美杜莎|高傲的雷兽——新月女王".Split('|');
 static string liveHint="";
 static TextBlock liveLabel;
 static System.Collections.Generic.HashSet<int> said=new System.Collections.Generic.HashSet<int>();
 static void LivePanel(StackPanel panel,bool island){
 var toggle=new CheckBox{Content=island?"提醒未集齐的消幻晶 · 北征 FATE / CE":"推荐野外 FATE 并语音提醒 · 按常规 15 分钟估算",IsChecked=island?future.watchNorth:future.watchClay,Foreground=Brushes.White};
 toggle.Click+=(s,a)=>{if(island)future.watchNorth=toggle.IsChecked==true;else future.watchClay=toggle.IsChecked==true;said.Clear();Persist();};
 panel.Children.Add(toggle);
 if(island){
 var row=new WrapPanel();panel.Children.Add(row);
 for(int k=0;k<3;k++){int bit=1<<k;var box=new CheckBox{Content="消幻晶 "+"αβγ"[k],IsChecked=(future.mutedNorth&bit)==0,Foreground=Brushes.White,Margin=new Thickness(0,6,18,4)};
 box.Click+=(s,a)=>{future.mutedNorth^=bit;Persist();};row.Children.Add(box);}
 }
 liveLabel=Txt("等待 ACT 地图信号","9ED7FF");liveLabel.TextWrapping=TextWrapping.Wrap;panel.Children.Add(liveLabel);
 }
 static string DutyKey(string name){return name.Replace(" ","").Replace("　","").Replace("：",":");}
 static void LateLive(string[] clears){
 if(!Custom||!first)return;
 if(future.tab==6){
 foreach(string clear in clears){int i=Array.FindIndex(targets,24,x=>DutyKey(x)==DutyKey(clear));if(i>=24&&!future.marks[i]){future.marks[i]=true;recentBattle="已通关 · "+clear;Update();Status("ACT 已记录通关 · "+clear);last="";}}
 return;}
 if((future.tab!=1&&future.tab!=4)||liveLabel==null)return;
 bool island=future.tab==4;
 var fields=liveData.Split('|');int zone=0;int.TryParse(fields[0],out zone);
 var active=new System.Collections.Generic.List<int>();var rows=new System.Collections.Generic.List<string>();
 var calls=new System.Collections.Generic.List<string>();
 bool enabled=island?future.watchNorth:future.watchClay;
 int best=0;double score=double.MaxValue;string tip="";
 if(fields.Length==2)foreach(var key in fields[1].Split(',')){
 int id;if(!int.TryParse(key,out id))continue;
 if(island){
 int ix=id>=2072?id-2072+15:id-49;
 if(zone!=1346||ix<0||ix>=28||(id<2072&&id>63)||future.gems.Sum()==300)continue;
 int c="αβγ".IndexOf("αγβαββαγβγαβγαγγβαβγαβγβααγβ"[ix]);
 if((future.mutedNorth&(1<<c))!=0||future.gems[c]>=100)continue;
 string line=(ix<15?"紧急遭遇战 ":"危命任务 ")+north[ix]+"，"+("消幻晶 "+"αβγ"[c]);
 rows.Add(line);active.Add(id);if(!said.Contains(id))calls.Add(line);
 }else{
 string[] r;if(zone<1187||zone>1192||!ids.TryGetValue(id,out r)||r[1]!="岛外"||int.Parse(r[0])!=zone-1187)continue;
 DateTime end;int pct;logs.progress.TryGetValue(id,out pct);
 if(!logs.expiry.TryGetValue(id,out end)){rows.Add(r[2]+" · "+pct+"% · 余时未知");continue;}
 double sec=(end-DateTime.UtcNow).TotalSeconds;
 string line=r[2]+" · "+pct+"% · 估剩 "+TimeSpan.FromSeconds(Math.Max(0,sec)).ToString(@"mm\:ss");
 bool skip=sec<=180||pct>=85;
 rows.Add(line+(skip?" · 不推荐":""));active.Add(id);
 double rank=sec+pct*6;
 if(!skip&&rank<score){score=rank;best=id;tip="优先 "+r[2]+"，预计剩余 "+(int)(sec/60)+" 分 "+(int)(sec%60)+" 秒";}
 }}
 if(!island&&best!=0&&future.clay<1200){rows.Insert(0,tip);if(!said.Contains(best))calls.Add(tip);}
 said.IntersectWith(active);
 if(enabled&&voice&&calls.Count>0&&Speak(String.Join("。",calls))){if(island)said.UnionWith(active);else said.Add(best);}
 string text=rows.Count==0?(island?"等待北征活动":"等待黄金地区野外 FATE · 余时不明、≤3 分钟或进度 ≥85% 不推荐"):String.Join("\n",rows);
 if(text!=liveHint){last="";liveHint=text;}liveLabel.Text=text;
 }
 static void PlanTome(int cost){
 if(!balance.HasValue){Status("请先填入数理余额");return;}
 if(cost<=balance.Value){Status("余额充足");return;}
 var dir=new System.IO.DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
 while(dir!=null&&dir.Parent!=null){
 string path=System.IO.Path.Combine(dir.FullName,"数理助手","app.py");
 if(System.IO.File.Exists(path)&&Confirm("使用本机数理笔记规划 "+(cost-balance.Value)+" 数理？\n"+path)){
 try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("python","\""+path+"\" "+cost+" "+balance.Value){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=System.IO.Path.GetDirectoryName(path)});}catch{Status("无法启动数理笔记，请检查 Python");}return;}
 dir=dir.Parent;}
 Status("未找到数理助手目录，请将它与幻武手记并排放置");
 }
 static async void PastDuties(){
 var record=future;var dir=effective;Status("正在核对最近 7 天 ACT 通关…");
 try{
 var names=await System.Threading.Tasks.Task.Run(()=>{
 var found=new System.Collections.Generic.HashSet<string>();
 var since=DateTime.UtcNow.AddDays(-7);
 foreach(var f in ZoneLog.Files(dir).Where(x=>x.LastWriteTimeUtc>=since)){
 string name="";
 using(var fs=f.Open(System.IO.FileMode.Open,System.IO.FileAccess.Read,System.IO.FileShare.ReadWrite|System.IO.FileShare.Delete))
 using(var input=new System.IO.StreamReader(fs)){
 string line;while((line=input.ReadLine())!=null){
 if(line.StartsWith("01|")){name="";continue;}
 if(line.StartsWith("00|")&&line.Contains("|0839||“")&&line.Contains("”任务开始。")){
 var a=line.Split('|');DateTimeOffset when;name="";
 if(a.Length>4&&a[4].Length>7&&DateTimeOffset.TryParse(a[1],out when)&&when.UtcDateTime>=since)name=DutyKey(a[4].Substring(1,a[4].Length-7));}
 if(name!=""&&line.StartsWith("33|")&&line.Split('|').ElementAtOrDefault(3)=="40000003"){found.Add(name);name="";}
 }}}
 return found;});
 if(closing||record!=future||!Custom||future.tab!=6||!first)return;
 var missing=Enumerable.Range(24,35).Where(i=>!future.marks[i]&&names.Contains(DutyKey(targets[i]))).ToArray();
 if(missing.Length==0){Status("最近 7 天没有匹配到未勾选的通关记录，请检查日志目录");return;}
 if(Confirm("近 7 天日志可能包含其他角色或接任务前的记录。确认全部补录？\n"+String.Join("、",missing.Select(i=>targets[i])))){foreach(int i in missing)future.marks[i]=true;Update();}
 }catch{Status("历史读取失败，请检查 ACT 日志目录");}
 }
 static void Clay(){
 int n=future.clay,g=future.given;
 HeadLate(steps[1],n,1200,g==4?"四轮已交付 · 与盖罗尔特对话后接取「新生幻境武器」。":"幻境村 · 盖罗尔特 X 6.7 Y 7.1　已交 "+paid[g]+"　背包 "+(n-paid[g])+"　下轮还缺 "+Math.Max(0,paid[g+1]-n));
 var p=CardLate("累计获得（含已交付）　·　100 → 200 → 300 → 600",21494);
 LivePanel(p,false);var r=Counter(p,n,1200,x=>future.clay=x,paid[g]);
 if(g<4){var b=Btn("确认已交第 "+(g+1)+" 轮 × "+(paid[g+1]-paid[g]),()=>{future.given++;Update();},true);b.IsEnabled=n>=paid[g+1];r.Children.Add(b);}
 if(g>0)r.Children.Add(Btn("撤销上轮交付",()=>{future.given--;Update();}));
 p=CardLate("获得途径　·　每次结算后点击记录，可提前攒齐");
 var wrap=new WrapPanel();p.Children.Add(wrap);
 foreach(var s in "随机练级:20 专家/满级随机:15 南征CE:5 7.0地区FATE:3 重量级普通:8 商客奇谭:14 进阶全通:16 异闻:17 格莱杨拉波尔歼殛战:9".Split()){
 var a=s.Split(':');int v=int.Parse(a[1]);wrap.Children.Add(Btn(a[0]+" +"+v,()=>{future.clay=Math.Min(1200,n+v);Update();}));}
 p.Children.Add(Label760("重量级零式 1–4 层分别为 10 / 11 / 11 / 18。深层迷宫每十层依次为 10、11、12、13、15、17、21、26、26、26。"));
 p.Children.Add(Btn("查看黏土来源 ↗",()=>OpenUrl("https://ff14.huijiwiki.com/wiki/物品:水晶混合黏土")));}
 static void GemsLate(){
 int sum=future.gems.Sum();HeadLate("消幻晶",sum,300,sum==300?"三种已齐，交给幻境村盖罗尔特 X 6.7 Y 7.1。":"北征 FATE +3、CE +10（塔除外）　按实际掉落的种类记录，或选择对应随机任务。");
 LivePanel(CardLate("北征 · 活动提醒"),true);
 for(int k=0;k<3;k++){int i=k,n=future.gems[i],v=i==0?13:5;
 var p=CardLate("消幻晶 "+"αβγ"[i]+"　·　"+types[i]+"　还需 "+((100-n+v-1)/v)+" 次随机",new[]{26229,26231,26230}[i]);
 var r=Counter(p,n,100,x=>future.gems[i]=x);
 foreach(int j in new[]{v,3,10})r.Children.Add(Btn((j==v?"随机":j==3?"FATE":"CE")+" +"+j,()=>{future.gems[i]=Math.Min(100,n+j);Update();}));}}

 static void OreLate(bool wan){
 int n=wan?future.waning:future.eclipse,need=(3-n)*500;
 HeadLate(steps[future.tab],n,3,n==3?"用接任务的职业携带 "+(wan?760:775)+" 武器，交给幻境村多多库利 X 6.7 Y 7.1。":"幻境村 · 利迪尔赛尔 X 6.6 Y 7.1 接取「"+quests[future.tab]+"」，向尔密娜兑换。");
 var p=CardLate("每个 500 数理神典石　·　共 1,500",wan?21208:21212);
 Counter(p,n,3,x=>{if(wan)future.waning=x;else future.eclipse=x;});
 p.Children.Add(Label760("还需 "+need+" 数理神典石",16));
 var r=new StackPanel{Orientation=Orientation.Horizontal};p.Children.Add(r);
 r.Children.Add(Txt("共享余额　","AFBDD0"));var input=new TextBox{Width=80,Text=balance.ToString(),MaxLength=4,VerticalContentAlignment=VerticalAlignment.Center};r.Children.Add(input);
 r.Children.Add(Btn("保存余额",()=>{int x;if(int.TryParse(input.Text,out x)&&x>=0){Get<TextBox>("Balance").Text=x.ToString();Update();}else MessageBox.Show("请填写有效余额");},true));
 r.Children.Add(Btn("数理笔记 · 规划缺口",()=>PlanTome(need)));if(balance.HasValue)r.Children.Add(Txt(balance>=need?"　余额充足":"　还差 "+(need-balance.Value),"9ED7FF"));
 p.Children.Add(Btn("复制兑换位置　尔密娜 X 6.9 Y 7.3",()=>CopyLoc("尔密娜 (X:6.9 Y:7.3)")));
 p.Children.Add(Btn("复制交付位置　多多库利 X 6.7 Y 7.1",()=>CopyLoc("多多库利 (X:6.7 Y:7.1)")));
 p.Children.Add(Btn("开始下一件",()=>{if(Confirm("清零本页矿石，保留首件记录，切换为后续武器？")){if(wan)future.waning=0;else future.eclipse=0;SetFirst(false);}}));}
 static int[] cuts={0,4,8,12,16,20,24,29,37,44,47,59},pending=new int[6];
 static string[] groups={"奥阔帕恰山","克扎玛乌卡湿地","亚克特尔树海","夏劳尼荒野","遗产之地","活着的记忆","练级迷宫","顶级迷宫","普通讨伐","团队任务","大型任务"};
 static int battleFocus=-1,currentDuty=-1;
 static string recentBattle="";
 static bool missingBattle;
 static System.Collections.Generic.HashSet<int> nearby=new System.Collections.Generic.HashSet<int>();
 static System.Collections.Generic.HashSet<string> seenBattle=new System.Collections.Generic.HashSet<string>();
 static void ClearBattle(){nearby.Clear();pending=new int[6];battleFocus=-1;recentBattle="";last="";}
 static int Left(int k){return Enumerable.Range(cuts[k],cuts[k+1]-cuts[k]).Count(i=>!future.marks[i])+(k<6?5-future.fates[k]:0);}
 static void BattleTick(string[] signals,string duty){
 if(!first||!Custom||future.tab!=6){currentDuty=-1;return;}
 int active=Array.FindIndex(targets,24,x=>DutyKey(x)==DutyKey(duty));
 if(active!=currentDuty){currentDuty=active;last="";}
 bool changed=false;
 foreach(string signal in signals){
 var a=signal.Split('|');int k=int.Parse(a[0]);
 if(a[1]=="gold"){
 if(future.fates[k]+pending[k]>=5||!seenBattle.Add(signal))continue;
 pending[k]++;recentBattle=zones[k]+" · 双色宝石结算，请确认金牌";changed=true;continue;}
 int ix=Array.IndexOf(targets,a[2],4*k,4);
 if(ix<0||future.marks[ix]||!seenBattle.Add(signal))continue;
 if(a[1]=="mine"){future.marks[ix]=true;nearby.Remove(ix);recentBattle="本人击杀 · "+targets[ix];}
 else{if(!nearby.Add(ix))continue;recentBattle="附近击杀 · "+targets[ix]+"，请核对知见水晶";}
 changed=true;
 }
 if(changed){Update();last="";Status(recentBattle);}
 }
 static void Gold(int k,bool yes){
 if(pending[k]>0)pending[k]--;
 if(yes)future.fates[k]=Math.Min(5,future.fates[k]+1);
 recentBattle=zones[k]+" · 金牌 "+future.fates[k]+"/5";BattleRefresh();
 }
 static void BattleRefresh(){Update();last="";if(mini!=null&&mini.IsVisible)RefreshMini();}
 static void BattleSummary(StackPanel p){
 var row=new WrapPanel{Margin=new Thickness(0,8,0,6)};p.Children.Add(row);
 foreach(var t in new[]{"野怪  "+future.marks.Take(24).Count(x=>x)+" / 24","金牌  "+future.fates.Sum()+" / 30","副本  "+future.marks.Skip(24).Count(x=>x)+" / 35"}){
 var label=Txt(t,"9ED7FF",16);label.Margin=new Thickness(0,0,24,0);row.Children.Add(label);}
 row.Children.Add(Btn(missingBattle?"显示全部":"只看未完成",()=>{missingBattle=!missingBattle;Update();}));
 row.Children.Add(Btn(battleFocus<0?"小窗 · 自动跟随":"取消固定 · "+groups[battleFocus],()=>{battleFocus=-1;BattleRefresh();}));
 p.Children.Add(Label760("ACT 可确认的本人击杀自动勾选。双色宝石仅提示结算，金牌请核对后确认。"));
 if(recentBattle!="")p.Children.Add(Txt(recentBattle,"F2D499"));
 }
 static void BattleMini(StackPanel list,TextBlock title,Action<string> note,int choice){
 int total=future.marks.Count(x=>x)+future.fates.Sum();
 title.Text="知见水晶  "+total+"/89";
 if(total==89){note(future.firstDone?"已领取秘影":"交付 · 幻境村 盖罗尔特 X6.6 Y7.1");return;}
 int z;int.TryParse(liveData.Split('|')[0],out z);
 int k=battleFocus;
 if(k<0&&choice>=2)k=choice-2;
 if(k<0&&currentDuty>=24)k=Enumerable.Range(6,5).First(g=>cuts[g+1]>currentDuty);
 if(k<0&&z>=1187&&z<=1192)k=z-1187;
 if(k<0)k=Enumerable.Range(0,11).First(g=>Left(g)>0);
 int group=k;
 var bar=new DockPanel();
 var next=Btn("下一组",()=>{battleFocus=Enumerable.Range(1,11).Select(i=>(group+i)%11).First(i=>Left(i)>0);last="";RefreshMini();});
 DockPanel.SetDock(next,Dock.Right);bar.Children.Add(next);
 if(battleFocus>=0){var auto=Btn("跟随",()=>{battleFocus=-1;M<ComboBox>("Area").SelectedIndex=0;last="";RefreshMini();});DockPanel.SetDock(auto,Dock.Right);bar.Children.Add(auto);}
 bar.Children.Add(Txt(groups[k]+" · 缺 "+Left(k),"F2D499",13));list.Children.Add(bar);
 if(currentDuty>=24)note((future.marks[currentDuty]?"已记录 · ":"通关目标 · ")+targets[currentDuty]);
 if(k<6){
 var row=new StackPanel{Orientation=Orientation.Horizontal};
 row.Children.Add(Txt("金牌 "+future.fates[k]+"/5  ","9ED7FF"));
 if(future.fates[k]<5)row.Children.Add(Btn(pending[k]>0?"确认金牌 +1":"金牌 +1",()=>Gold(group,true)));
 if(pending[k]>0)row.Children.Add(Btn("忽略 "+pending[k],()=>Gold(group,false)));
 list.Children.Add(row);
 }
 foreach(int j in Enumerable.Range(cuts[k],cuts[k+1]-cuts[k]).Where(i=>!future.marks[i]).OrderByDescending(i=>nearby.Contains(i))){
 int ix=j;var row=new DockPanel{Margin=new Thickness(0,2,0,1)};
 var done=Btn(nearby.Contains(ix)?"确认":"完成",()=>{future.marks[ix]=true;nearby.Remove(ix);BattleRefresh();});DockPanel.SetDock(done,Dock.Right);row.Children.Add(done);
 var text=Txt((nearby.Contains(ix)?"附近 · ":"")+targets[ix],nearby.Contains(ix)?"F2D499":"FFFFFF",13);
 text.TextWrapping=TextWrapping.Wrap;row.Children.Add(text);list.Children.Add(row);}
 if(Left(k)==0)note("本组已齐 · 下一站 "+groups[Enumerable.Range(1,11).Select(i=>(group+i)%11).First(i=>Left(i)>0)]);
 if(k<6&&future.fates[k]<5&&z==1187+k){
 var fields=liveData.Split('|');
 if(fields.Length==2)foreach(var s in fields[1].Split(',')){int id;string[] r;if(int.TryParse(s,out id)&&ids.TryGetValue(id,out r)&&r[1]=="岛外"&&r[0]==k.ToString())note("FATE · "+r[2]);}}
 if(recentBattle!="")note(recentBattle);
 }
 static void FinalLate(){
 int n=future.marks.Count(x=>x)+future.fates.Sum();
 HeadLate("秘影 · 795",first?n:(future.done?1:0),first?89:1,first?(n==89?"携带蚀影武器和知见水晶交给盖罗尔特，选择属性。":"幻境村利迪尔赛尔接取「幻境武器的最终形态」。按知见水晶勾选，每区另需 5 次金牌 FATE。"):"携带对应 790 蚀影武器，向多多库利直接兑换并选择属性，无需神典石。");
 var p=CardLate(first?"首件 · 完成记录后交付":"后续 · 幻境村多多库利 X 6.7 Y 7.1",30704);
 if(!first){p.Children.Add(Btn(future.done?"已兑换 · 开始下一件":"确认已兑换",()=>{future.done=!future.done;Update();},true));return;}
 if(n==89)p.Children.Add(Btn(future.firstDone?"已领取秘影 · 撤销":"确认已领取秘影",()=>{future.firstDone=!future.firstDone;Update();},true));
 else future.firstDone=false;
 BattleSummary(p);
 p.Children.Add(Btn("核对近 7 天通关 · 确认后补录",PastDuties));p.Children.Add(Label760("ACT 自动记录当前页的通关 · 已完成 "+future.marks.Skip(24).Count(x=>x)+" / 35 · 未勾选为待完成"));
 p.Children.Add(Label760("副本各通关一次，讨伐和大型任务选择普通难度。怪物按游戏内目标完成状态勾选。"));
 string[] labels="奥阔帕恰 克扎玛乌卡 亚克特尔树海 夏劳尼荒野 遗产之地 活着的记忆 练级迷宫 顶级迷宫 讨伐歼灭战 团队任务 大型任务".Split();
 int[] at={0,4,8,12,16,20,24,29,37,44,47,59};
 for(int k=0;k<labels.Length;k++){
 int i=k;int left=Left(i);
 if(missingBattle&&left==0)continue;
 p=CardLate(labels[i]+"　·　"+(left==0?"已完成":"剩 "+left+" 项")+(i<6?"　　金牌 FATE "+future.fates[i]+"/5":""));
 p.Children.Add(Btn(battleFocus==i?"已固定到小窗 · 取消":"固定本组到小窗",()=>{battleFocus=battleFocus==i?-1:i;Update();last="";}));
 if(i<6){var ctr=Counter(p,future.fates[i],5,x=>{future.fates[i]=x;pending[i]=0;});
 if(pending[i]>0){ctr.Children.Add(Btn("确认金牌 +1（待核 "+pending[i]+"）",()=>Gold(i,true)));ctr.Children.Add(Btn("忽略一次",()=>Gold(i,false)));}}
 var w0=new WrapPanel();p.Children.Add(w0);
 for(int j=at[i];j<at[i+1];j++){int ix=j;if(missingBattle&&future.marks[ix])continue;var check=new CheckBox{Content=targets[ix]+(nearby.Contains(ix)?" · 附近击杀，待确认":""),Margin=new Thickness(0,9,20,4),IsChecked=future.marks[ix],Foreground=B("D9E6F4")};check.Click+=(s,e)=>{nearby.Remove(ix);future.marks[ix]=check.IsChecked==true;Update();};w0.Children.Add(check);}
 }}
 static void CheckLate(DockPanel root){
 var demo=new Tracker();demo.Accept("01|time|542|North");demo.Accept("259|time|0000|0078|0000|09|00|01|00|00");
 if(demo.Snapshot()!="1346|57"||north.Length!=28)throw new Exception("north");
 var journal=new ZoneLog();string stamp=DateTime.UtcNow.ToString("o");
 journal.Capture=true;
 journal.Apply("01|"+stamp+"|4A3|test",DateTime.MinValue);
 journal.Apply("02|"+stamp+"|1234|test",DateTime.MinValue);
 journal.Apply("25|"+stamp+"|1|图拉尔蜜獾|1234|test",DateTime.MinValue);
 journal.Apply("00|"+stamp+"|083E||获得了16个双色宝石。|",DateTime.MinValue);
 var proof=journal.TakeSignals();if(proof.Length!=2||!proof[0].Contains("|mine|")||!proof[1].Contains("|gold|"))throw new Exception("battle");
 journal.Apply("00|"+stamp+"|0839||“永恒女王歼灭战”任务开始。|",DateTime.MinValue);
 journal.Apply("33|"+stamp+"|0|40000003|",DateTime.MinValue);
 if(journal.TakeClears().Single()!="永恒女王歼灭战")throw new Exception("clear");
 if(new Late{given=5}.Valid()||new Late{marks=null}.Valid()||new Late{given=3,clay=300}.Valid()||new Late{tab=7}.Valid())throw new Exception("invalid save");
 for(int j=0;j<3;j++)for(int i=0;i<7;i++){Enter(i);if(!Parse(Json()).future.Valid())throw new Exception("navigation");}
 Enter(1);future.clay=337;future.given=2;Update();SavePanel(root,"clay.png");
 Enter(2);SavePanel(root,"waning.png");Enter(3);for(int i=0;i<4;i++){selected=i;Draw760();if(i>0)foreach(int j in allowed[i]){jobs[i]=j;Draw760();}}
 SavePanel(root,"knife.png");Enter(4);SavePanel(root,"disp.png");Enter(5);SavePanel(root,"eclipse.png");Enter(6);SavePanel(root,"final.png");
 BattleTick(proof.Concat(proof).ToArray(),"永恒女王歼灭战");
 if(!future.marks[0]||pending[0]!=1||currentDuty!=39)throw new Exception("battle live");
 BattleTick(new[]{"1|near|呜噜怪|test"},"");if(future.marks[4]||!nearby.Contains(4))throw new Exception("nearby");
 DrawMini("1187|1877");Gold(0,true);if(future.fates[0]!=1||pending[0]!=0)throw new Exception("gold");
 future.marks[0]=false;future.fates[0]=0;ClearBattle();
 Restore(Parse(Json()));Go(true);if(future.clay!=337||targets.Length!=59||future.given!=2)throw new Exception("late");
 SetFirst(false);Enter(0);if(future.tab!=2)throw new Exception("skip clay");Enter(3);if(future.tab!=5)throw new Exception("skip gems");Enter(6);SetFirst(true);Enter(0);}
}

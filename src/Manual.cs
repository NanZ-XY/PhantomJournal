using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Globalization;

partial class Book {
 static bool offline;
 static int[] extra={376,614,614,101};
 static string[][] duties=Read("lights").Trim().Split('\n').Select(x=>x.Trim().Split('|')).ToArray();
 static int[] minimum=Enumerable.Range(0,4).Select(i=>duties.Where(x=>x[0]==i.ToString()).Min(x=>int.Parse(x[1]))).ToArray();
 static bool Claimed(int color,DateTime date,LightRun skip){
 return runs.Any(x=>x!=skip&&x.actor==actor&&x.color==color&&x.bonus>0&&LightLog.Day(x.Date())==LightLog.Day(date));
 }
 static void EditRun(LightRun old){
 string who=actor;
 var p=new StackPanel{Width=350,Margin=new Thickness(22)};
 var win=new Window{Title=old==null?"记录随机任务":"修改手动记录",Content=p,Owner=testing?null:w,WindowStartupLocation=WindowStartupLocation.CenterOwner,SizeToContent=SizeToContent.WidthAndHeight,ResizeMode=ResizeMode.NoResize,FontFamily=w.FontFamily,FontSize=14,Background=B("172738")};DialogInk(win);
 Action<string,Control> field=(title,box)=>{p.Children.Add(Txt(title,"AFBDD0",13));box.Margin=new Thickness(0,5,0,13);box.Padding=new Thickness(6);p.Children.Add(box);};
 var category=new ComboBox{ItemsSource=types};
 var duty=new ComboBox{IsEditable=true,MaxDropDownHeight=250};
 var amount=new TextBox();
 const string format="yyyy-MM-dd HH:mm:ss";
 var when=new TextBox{Text=(old==null?DateTime.UtcNow.AddHours(8):old.Date()).ToString(format,CultureInfo.InvariantCulture)};
 var firstRun=new CheckBox();
 field("随机任务类别",category);field("副本名称 · 可选择或直接填写",duty);
 field("基础以太 · 不含首奖，可按游戏结算修改",amount);
 field("通关时间 · 北京时间，每日 23:00 重置",when);
 p.Children.Add(firstRun);
 var total=Txt("","F2D499");total.Margin=new Thickness(0,14,0,14);p.Children.Add(total);
 Func<DateTime> date=()=>{DateTime value;return DateTime.TryParseExact(when.Text,format,CultureInfo.InvariantCulture,DateTimeStyles.None,out value)&&value.Year>=2025&&value.Year<2100?value:DateTime.MinValue;};
 Action update=()=>{int n;total.Text=int.TryParse(amount.Text,out n)&&n>0&&n<=10000?"本次合计  +"+(n+(firstRun.IsChecked==true?extra[category.SelectedIndex]:0))+" 点":"请填写正确的基础以太";};
 Action suggest=()=>{int i=category.SelectedIndex;firstRun.Content="本日该类首次通关，已获首奖  +"+extra[i];firstRun.IsChecked=!Claimed(i,date(),old);update();};
 category.SelectionChanged+=(s,e)=>{duty.ItemsSource=duties.Where(x=>x[0]==category.SelectedIndex.ToString()).Select(x=>x[2]).ToArray();duty.Text="";amount.Clear();suggest();};
 var descriptor=System.ComponentModel.DependencyPropertyDescriptor.FromProperty(ComboBox.TextProperty,typeof(ComboBox));
 EventHandler fill=(s,e)=>{
 var row=duties.FirstOrDefault(x=>x[0]==category.SelectedIndex.ToString()&&x[2]==duty.Text);
 amount.Text=row==null?"":row[1];};
 descriptor.AddValueChanged(duty,fill);win.Closed+=(s,e)=>descriptor.RemoveValueChanged(duty,fill);
 amount.TextChanged+=(s,e)=>update();when.TextChanged+=(s,e)=>suggest();firstRun.Click+=(s,e)=>update();
 category.SelectedIndex=old==null?0:old.color;
 if(old!=null){duty.Text=old.duty;amount.Text=old.normal.ToString();firstRun.IsChecked=old.bonus>0;update();}
 Action finish=()=>{win.Close();var before=Points.ToArray();DrawLight();ReportFull(before,i=>true);Persist();last="";};
 var buttons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};p.Children.Add(buttons);
 if(old!=null)buttons.Children.Add(Btn("删除记录",()=>{if(actor==who&&MessageBox.Show(win,"删除本次手动记录？","幻武手记",MessageBoxButton.YesNo)==MessageBoxResult.Yes){runs.Remove(old);finish();}}));
 buttons.Children.Add(Btn("取消",()=>win.Close()));
 buttons.Children.Add(Btn("保存记录",()=>{
 int i=category.SelectedIndex,n;var t=date();bool award=firstRun.IsChecked==true;
 if(actor!=who){MessageBox.Show(win,"角色已切换，请重新打开。");return;}
 if(t==DateTime.MinValue||t>DateTime.UtcNow.AddHours(8)){MessageBox.Show(win,"请按示例输入已通关的北京时间。");return;}
 if(string.IsNullOrWhiteSpace(duty.Text)||!int.TryParse(amount.Text,out n)||n<1||n>10000){MessageBox.Show(win,"请填写副本名及 1–10000 的基础以太。");return;}
 if(award&&Claimed(i,t,old)){MessageBox.Show(win,"该日同类已有首奖，请取消勾选或修改原记录。");return;}
 long stamp=t.AddHours(-8).Ticks;
 if(runs.Any(x=>x!=old&&x.actor==actor&&x.color==i&&Math.Abs(x.time-stamp)<=TimeSpan.TicksPerSecond*5)){MessageBox.Show(win,"该时间已有同类结算，请检查记录。");return;}
 if(old!=null)runs.Remove(old);
 runs.Add(new LightRun{actor=actor,color=i,duty=duty.Text.Trim(),time=stamp,normal=n,bonus=award?extra[i]:0,manual=true});finish();
 },true));
 if(testing){
 duty.SelectedIndex=0;
 if(amount.Text!="270"||firstRun.IsChecked!=true)throw new Exception("duty selection");
 ((Button)buttons.Children[buttons.Children.Count-1]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));return;
 }
 win.ShowDialog();
 }
 static void TestManual(){
 offline=true;EditRun(null);var r=runs.Last();
 if(Points[0]!=646||!Claimed(0,r.Date(),null)||Claimed(0,r.Date(),r)||!Parse(Json()).history.Last().manual)throw new Exception("manual");
 Calibration();var saved=Parse(Json());
 if(Points[0]!=9999||Estimate[0]!=1||!saved.offline||saved.corrections[actor][0]!=9353)throw new Exception("calibration");
 Offset()[0]=0;runs.Remove(r);offline=false;DrawLight();
 }
}

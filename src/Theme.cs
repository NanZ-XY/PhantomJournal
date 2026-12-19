using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;
partial class Book {
 static readonly string[] stepKeys={"new0","p21494","p21208","p21485","p26229","p21212","p30704"};
 static readonly string[] nav={"Home","Upgrade","Third","Fourth","Final"};
 static readonly string[] artwork={"art","art31","art41","art51","art52"};
 static readonly string[] forms={"半影","本影","黯影","蚀影","秘影"};
 static readonly string[] levels={"745","760","775","790","795"};
 static readonly Dictionary<string,ImageSource> graphic=new Dictionary<string,ImageSource>();
 static ImageSource Picture(string key){
 if(!graphic.ContainsKey(key)){
 using(var stream=typeof(Book).Assembly.GetManifestResourceStream(key)){
 if(stream==null)throw new InvalidOperationException(key);
 var img=new BitmapImage();img.BeginInit();img.CacheOption=BitmapCacheOption.OnLoad;img.StreamSource=stream;img.EndInit();img.Freeze();graphic[key]=img;}}
 return graphic[key];}
 static StackPanel IconTitle(string key,string text){
 var p=new StackPanel{Orientation=Orientation.Horizontal};
 p.Children.Add(new Image{Source=Picture(key),Width=24,Height=24,Margin=new Thickness(0,0,7,0)});
 p.Children.Add(new TextBlock{Text=text,VerticalAlignment=VerticalAlignment.Center});return p;}
 static Brush PanelInk(){return (Brush)w.Resources["PanelFill"];}
 [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
 static extern int DwmSetWindowAttribute(IntPtr window,int attribute,ref int value,int size);
 static void NightFrame(Window target){
 target.SourceInitialized+=(s,e)=>{
 try{int v=1;var h=new System.Windows.Interop.WindowInteropHelper(target).Handle;
 if(DwmSetWindowAttribute(h,20,ref v,4)!=0)DwmSetWindowAttribute(h,19,ref v,4);}
 catch(DllNotFoundException){}catch(EntryPointNotFoundException){}
 };
 }
 static void DialogInk(Window target){
 NightFrame(target);
 target.Background=B("172738");target.Foreground=B("E4EDF6");
 foreach(var type in new[]{typeof(Button),typeof(CheckBox),typeof(TextBox),typeof(ComboBox)})target.Resources[type]=w.Resources[type];
 }
 static void InitTheme(){
 NightFrame(w);
 string[] keys={"w30694","w32058","w30699","w31680","p30704"};
 string[] tips={"幻境利剑","幻境琴弓","幻境利剑","幻境长枪","幻境利剑"};
 for(int i=0;i<5;i++){
 var b=Get<Button>(nav[i]);var title="幻境武器"+(i==0?"":"+"+i);
 b.Tag="Weapon";b.Content=IconTitle(keys[i],title+" · "+levels[i]);b.ToolTip=tips[i]+"·"+forms[i];b.Padding=new Thickness(2,6,2,6);b.FontSize=13;b.Margin=new Thickness(2,0,2,0);b.HorizontalContentAlignment=HorizontalAlignment.Center;}
 string[] ids={"ToCrystal","ToOre","ToSupply","ToLight","ToWax"};
 string[] bits={"gem0","ore","part2","orb","wax"};
 for(int i=0;i<ids.Length;i++){var b=Get<Button>(ids[i]);b.Content=IconTitle(bits[i],b.Content.ToString().Replace("　","  "));}
 }
 static void Theme(){
 int active=!upgrade?0:!third?1:2+future.tab/3;
 for(int i=0;i<5;i++){
 var b=Get<Button>(nav[i]);b.Background=i==active?B("574832"):Brushes.Transparent;
 b.Foreground=i==active?B("FFDE99"):B("DFE9F5");b.FontWeight=i==active?FontWeights.Bold:FontWeights.Normal;}
 Get<TextBlock>("Caption").Text="P H A N T O M    W E A P O N S     /     "+forms[active]+"   ·   "+levels[active];
 var brush=(ImageBrush)Get<Border>("Art").Background;
 brush.ImageSource=Picture(artwork[active]);
 brush.Viewbox=new Rect(0,new[]{.08,.26,.01,.02,.09}[active],1,.6);
 }
}

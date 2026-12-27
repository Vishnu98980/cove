

using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using F=System.Windows.Forms;
using D=System.Drawing;
class Cove:Window{
 static string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"CoveDock3");
 static string file=Path.Combine(folder,"preferences.txt");
 static List<string> cfg=new List<string>(),tasks=new List<string>(),pins=new List<string>(),apps=new List<string>();
 static List<Cove> docks=new List<Cove>();
 static DateTime end=DateTime.MinValue;
 static bool done;
 static string sys=Environment.SystemDirectory;
 static string explorer=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe");
 static string brave=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),@"BraveSoftware\Brave-Browser\Application\brave.exe");
 static string[] defaults={explorer,brave,Path.Combine(sys,"notepad.exe"),Path.Combine(sys,"calc.exe"),Path.Combine(sys,"mspaint.exe")};
 static bool Has(string s){if(s=="light"&&Neo)return !cfg.Contains("neo-dark");return cfg.Contains(s);}
 static void Save(){if(testing)return;
 try{Directory.CreateDirectory(folder);File.WriteAllLines(file,cfg.Concat(tasks.Select(x=>"T"+x)).Concat(pins.Select(x=>"P"+x)));}
 catch(Exception e){MessageBox.Show(e.Message);}
 }
 static void Toggle(string key){if(key=="light"&&Neo)key="neo-dark";if(!cfg.Remove(key))cfg.Add(key);Save();Refresh();}
 static void Refresh(){sharedGlass=null;foreach(var d in docks)d.Build();if(!testing&&docks.Count>0)docks[0].Setup();}
 static Brush B(string c){return (Brush)new BrushConverter().ConvertFromString(c);}
 static Brush Ink{get{return B(Has("light")?"#191830":"#FAF9FF");}}
 static Brush Muted{get{return B(Has("light")?"#514D6A":"#C7C6DE");}}
 static Brush Tile{get{if(Liquid)return B(Has("light")?"#55FFFFFF":"#19FFFFFF");return B(Has("light")?"#130F103A":"#18FFFFFF");}}
 static bool Arctic{get{return Opt("style","Glass")=="Arctic";}}
 static Brush FillAccent{get{return Arctic&&!Has("light")?new SolidColorBrush(Mix(ColorOf("#031A28"),((SolidColorBrush)Accent).Color,.35,255)):Accent;}}
 static Brush Accent{get{if(Arctic)return Tint(Tone("accent"),"#00FFE1");if(Neo)return Tint(Tone("accent"),"#83B1FA");if(Liquid)return Gem(Hue,Second);return Tint(Tone("accent"),Opt("accent","#765FE3"));}}
 static bool Liquid{get{return Opt("style","Glass")=="Liquid Glass";}}
 static string Tone(string key){return Liquid?"liquid-"+key:Opt("style","Glass").ToLowerInvariant()+"-"+key;}
 static string[] hues={"Iris|#7856EF|#61DDE8","Lagoon|#009BAA|#81F2B7","Rose|#D94691|#FFA870","Sky|#346DED|#70EFF4","Amber|#DC741E|#FFD984","Pearl|#71829F|#F9DDFF"};
 static Color ColorOf(string hex){return (Color)ColorConverter.ConvertFromString(hex);}
 static Color Mix(Color x,Color y,double amount,int alpha){return Color.FromArgb((byte)alpha,(byte)(x.R+(y.R-x.R)*amount),(byte)(x.G+(y.G-x.G)*amount),(byte)(x.B+(y.B-x.B)*amount));}
 static Color Hue{get{return ColorOf(Opt("liquid-accent","#7856EF"));}}
 static Color Second{get{return ColorOf(Opt("liquid-second","#61DDE8"));}}
 static Brush Blend(Color a,Color b,Color c,double degrees){
 var g=new LinearGradientBrush(a,c,degrees);g.GradientStops.Add(new GradientStop(b,.49));g.Freeze();return g;}
 static Brush Gem(Color a,Color b){return Blend(Mix(a,Colors.White,.32,252),a,Mix(a,b,.65,249),35);}
 static void Pick(string a,string b){cfg.RemoveAll(z=>z.StartsWith("liquid-accent=")||z.StartsWith("liquid-second="));cfg.Add("liquid-accent="+a);cfg.Add("liquid-second="+b);Save();Refresh();}
 static Brush LiquidBase(){
 bool light=Has("light");var baseTint=ColorOf(Opt("liquid-surface",light?"#F4F4FE":"#171929"));
 int alpha=255;
 return Blend(Mix(baseTint,Hue,light?.19:.29,alpha),Mix(baseTint,Second,light?.14:.15,alpha),Mix(baseTint,Hue,.13,alpha),35);}
 class Lens:Border{
 public bool outer;
 protected override void OnRender(DrawingContext dc){
 base.OnRender(dc);if(ActualWidth<6||ActualHeight<6||Background==Brushes.Transparent)return;
 if(!outer&&Background is LinearGradientBrush&&!Has("no-glow")){var glow=Mix(Hue,Second,.4,54);dc.DrawRoundedRectangle(null,new Pen(new SolidColorBrush(glow),5),new Rect(0,0,ActualWidth,ActualHeight),20,20);}
 double w=ActualWidth,h=ActualHeight,r=Math.Min(CornerRadius.TopLeft,Math.Min(w,h)/2);
 var frame=new Rect(.85,.85,w-1.7,h-1.7);
 var clear=Color.FromArgb(0,255,255,255);
 var shine=Blend(Color.FromArgb((byte)(outer?63:48),255,255,255),clear,Mix(Second,Colors.White,.55,outer?18:30),90);
 var edge=Blend(Color.FromArgb(215,255,255,255),Color.FromArgb(42,255,255,255),Mix(Second,Colors.White,.78,198),68);
 dc.DrawRoundedRectangle(shine,new Pen(edge,outer?1.45:1),frame,r,r);
 var glint=new RadialGradientBrush(Mix(Second,Colors.White,.7,outer?105:78),clear);
 glint.Center=glint.GradientOrigin=new Point(.88,.99);glint.RadiusX=.25;glint.RadiusY=outer?.16:.36;
 dc.DrawRoundedRectangle(glint,null,frame,r,r);
 if(w>60&&h>20){var inner=new Rect(2.5,2.5,w-5,h-5);dc.DrawRoundedRectangle(null,new Pen(Blend(Color.FromArgb(95,255,255,255),clear,Color.FromArgb(60,255,255,255),105),1),inner,Math.Max(0,r-2),Math.Max(0,r-2));}
 }}
 static Brush Glass(){if(sharedGlass==null){sharedGlass=MakeGlass().Clone();sharedGlass.Opacity=Level()/100.0;}return sharedGlass;} static Brush MakeGlass(){if(Arctic)return Tint(Tone("surface"),Has("light")?"#DDEFFF":"#12283F");if(Liquid)return LiquidBase();if(Neo&&Has("light")&&Opt(Tone("surface"),"")=="")return SoftFace();
 var col=((SolidColorBrush)Tint(Tone("surface"),Opt("surface",Has("light")?"#F4F2FF":"#15182C"))).Color;
 col.A=255;
 var other=col;other.B=(byte)Math.Min(255,other.B+22);other.R=(byte)Math.Min(255,other.R+14);
 return new LinearGradientBrush(other,col,60);
 }
static TextBlock Txt(string t,double size=13,bool muted=false){return new TextBlock{Text=t,Foreground=muted?Muted:Ink,FontSize=size,FontWeight=size>=14?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};}
 static StackPanel Row(){return new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};}
 static Border Box(UIElement child,double r=15,bool glass=false){if(Neo&&Has("light"))return Soft(child,r,glass);if(Liquid)return new Lens{outer=glass,Child=child,Background=glass?Glass():Tile,CornerRadius=new CornerRadius(glass?r:20),Padding=new Thickness(8,5,8,5),Margin=new Thickness(3)};return new Border{Child=child,Background=glass?Glass():Tile,CornerRadius=new CornerRadius(r),BorderThickness=new Thickness(glass?1:0),BorderBrush=B("#35AAA0D4"),Padding=new Thickness(8,5,8,5),Margin=new Thickness(3)};}
 static Border Btn(UIElement child,Action act,string hint="",double w=0){
 var b=Box(child,12);b.Cursor=Cursors.Hand;b.Focusable=true;if(w>0)b.Width=w;if(hint!="")b.ToolTip=hint;
 b.RenderTransformOrigin=new Point(.5,.5);var t=new ScaleTransform();var lift=new TranslateTransform();var group=new TransformGroup();group.Children.Add(t);group.Children.Add(lift);b.RenderTransform=group;
 Action<double> scale=v=>{if(!Has("still")&&SystemParameters.ClientAreaAnimation){bool gentle=Has("gentle");var duration=TimeSpan.FromMilliseconds(gentle?190:140);var ease=new QuadraticEase{EasingMode=EasingMode.EaseOut};
 if(gentle)lift.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(v>1?-5:0,duration){EasingFunction=ease});
 var a=new DoubleAnimation(v,duration){EasingFunction=Has("spring")?(IEasingFunction)new BackEase{Amplitude=.45,EasingMode=EasingMode.EaseOut}:gentle?ease:null};t.BeginAnimation(ScaleTransform.ScaleXProperty,a);t.BeginAnimation(ScaleTransform.ScaleYProperty,a);}};
 Brush old=null;b.MouseEnter+=(s,e)=>{old=b.Background;b.Background=Liquid?Gem(Hue,Second):Arctic?B("#DD23526B"):B("#558B7BFF");scale(b.Uid=="app"?1+Zoom()/100.0:1.06);};b.MouseLeave+=(s,e)=>{b.Background=old;scale(1);};
b.Tag=act;b.MouseLeftButtonDown+=(sender,ev)=>scale(.94); b.MouseLeftButtonUp+=(s,e)=>{e.Handled=true;scale(1);if(b.Uid=="app"&&Has("spring")&&!Has("still")&&SystemParameters.ClientAreaAnimation)lift.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(-7,0,TimeSpan.FromMilliseconds(360)){EasingFunction=new BounceEase{Bounces=2,EasingMode=EasingMode.EaseOut}});act();};b.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;act();}};return b;
 }
 static Border Btn(string name,Action a,double w=0){var t=Txt(name);t.HorizontalAlignment=HorizontalAlignment.Center;return Btn(t,a,name,w);}
 static TextBox Input(string hint){var f=new TextBox{Background=Brushes.Transparent,Foreground=Ink,CaretBrush=Ink,FontSize=15,BorderThickness=new Thickness(0),ToolTip=hint,Padding=new Thickness(5),MaxLength=200};return f;}
 static void Run(string path){Dismiss();try{Process.Start(new ProcessStartInfo(path){UseShellExecute=true});}catch(Exception ex){MessageBox.Show(ex.Message,"Cove");}}
 static Dictionary<string,string> packaged=new Dictionary<string,string>();
 static void MoreApps(){
 try{dynamic sh=Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));dynamic folderView=sh.NameSpace("shell:AppsFolder");
 foreach(dynamic item in folderView.Items()){try{string name=item.Name;string path=item.Path;if(string.IsNullOrEmpty(path)||string.IsNullOrWhiteSpace(name))continue;
 if(Path.IsPathRooted(path)&&File.Exists(path)){if(!apps.Contains(path)){apps.Add(path);packaged[path]=name;}}
 else if(path.Contains("!")&&!path.Contains("\"")){string id=@"shell:AppsFolder\"+path;packaged[id]=name;apps.Add(id);}}catch{}}}catch{}
 }
 static string NameOf(string path){if(packaged.ContainsKey(path))return packaged[path];string n=Path.GetFileNameWithoutExtension(path);return n=="explorer"?"Files":n=="calc"?"Calculator":n=="mspaint"?"Paint":n=="brave"?"Brave":n=="notepad"?"Notepad":n;}
 static Dictionary<string,ImageSource> images=new Dictionary<string,ImageSource>();
 static FrameworkElement AppIcon(string path,int size=24){
 try{if(path.StartsWith("shell:AppsFolder")){var letter=Txt(NameOf(path).Substring(0,1),16);letter.HorizontalAlignment=HorizontalAlignment.Center;return letter;}if(!images.ContainsKey(path)){using(var i=D.Icon.ExtractAssociatedIcon(path)){var im=Imaging.CreateBitmapSourceFromHIcon(i.Handle,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());im.Freeze();images[path]=im;}}
 return new Image{Source=images[path],Width=size,Height=size,HorizontalAlignment=HorizontalAlignment.Center};}catch{return Txt("◆",16);}
 }
 static void Scan(string root){try{foreach(string p in Directory.GetFiles(root,"*.lnk"))apps.Add(p);foreach(string p in Directory.GetDirectories(root))if((File.GetAttributes(p)&FileAttributes.ReparsePoint)==0)Scan(p);}catch{}}
 static void Pin(string p){if(!pins.Remove(p)){if(pins.Count>=10){MessageBox.Show("Unpin an app first (10 maximum).");return;}pins.Add(p);}Save();Refresh();}
 static Border AppTile(string p,bool label){
 var col=new StackPanel();col.Children.Add(AppIcon(p,label?31:23));if(label){var t=Txt(NameOf(p),11);t.Margin=new Thickness(0,6,0,1);t.TextAlignment=TextAlignment.Center;col.Children.Add(t);}
 var b=Btn(col,()=>Run(p),NameOf(p)+"  ·  Right click for options",label?88:36);b.Padding=new Thickness(3);b.Background=Brushes.Transparent;b.Uid="app";
 var m=new ContextMenu();var pin=new MenuItem{Header=pins.Contains(p)?"Unpin":"Pin to dock"};pin.Click+=(s,e)=>Pin(p);m.Items.Add(pin);
 if(pins.Contains(p)){var left=new MenuItem{Header="Move left"};left.Click+=(s,e)=>{int i=pins.IndexOf(p);if(i>0){pins.RemoveAt(i);pins.Insert(i-1,p);Save();Refresh();}};m.Items.Add(left);}
 var show=new MenuItem{Header="Show folder"};show.Click+=(s,e)=>Run(Path.GetDirectoryName(p));if(!p.StartsWith("shell:AppsFolder"))m.Items.Add(show);if(!p.StartsWith("shell:AppsFolder")){var admin=new MenuItem{Header="Run as administrator"};admin.Click+=(s,e)=>{Dismiss();try{Process.Start(new ProcessStartInfo(p){UseShellExecute=true,Verb="runas"});}catch(Exception ex){MessageBox.Show(ex.Message);}};m.Items.Add(admin);}b.ContextMenu=m;var origin=new Point();b.PreviewMouseLeftButtonDown+=(s,e)=>origin=e.GetPosition(b);
b.MouseMove+=(s,e)=>{if(e.LeftButton==MouseButtonState.Pressed&&(origin-e.GetPosition(b)).Length>8&&pins.Contains(p))DragDrop.DoDragDrop(b,new DataObject("Cove.Pin",p),DragDropEffects.Move);};
b.AllowDrop=true;b.Drop+=(s,e)=>{var src=e.Data.GetData("Cove.Pin") as string;if(src==null||src==p||!pins.Contains(src)||!pins.Contains(p))return;int to=pins.IndexOf(p);pins.Remove(src);pins.Insert(to,src);e.Handled=true;Save();Refresh();};
return b;
 }
 [DllImport("user32.dll")]static extern void keybd_event(byte key,byte scan,uint flags,UIntPtr extra);
 static void Media(byte k){keybd_event(k,0,0,UIntPtr.Zero);keybd_event(k,0,2,UIntPtr.Zero);}
 delegate bool EnumProc(IntPtr h,IntPtr l);
 [DllImport("user32.dll")]static extern bool EnumWindows(EnumProc cb,IntPtr p);
 [DllImport("user32.dll")]static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll")]static extern bool IsIconic(IntPtr h);
 [DllImport("user32.dll")]static extern bool ShowWindowAsync(IntPtr h,int n);
 [DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetWindowText(IntPtr h,StringBuilder t,int n);
 [DllImport("kernel32.dll")]static extern bool GetSystemTimes(out ulong idle,out ulong kernel,out ulong user);
 [DllImport("kernel32.dll")]static extern bool GlobalMemoryStatusEx([In,Out]ulong[] data);
 ulong prevIdle,prevTotal;TextBlock cpu,ram,clock,pill,homeTime;
 F.Screen screen; Window fly;string page="";DispatcherTimer tick=new DispatcherTimer();double x,y,sw,sh;bool hidden;
 DateTime month=DateTime.Today;string tab="To do";
 Cove(F.Screen sc){
 screen=sc;Title="Cove Dock";WindowStyle=WindowStyle.None;AllowsTransparency=true;Background=Brushes.Transparent;ShowInTaskbar=false;ResizeMode=ResizeMode.NoResize;Height=62;Topmost=true;
 SourceInitialized+=(s,e)=>{((HwndSource)PresentationSource.FromVisual(this)).AddHook(TrackClick);Build();};tick.Interval=TimeSpan.FromMilliseconds(500);tick.Tick+=(s,e)=>Update();tick.Start();
 MouseEnter+=(s,e)=>{hideSince=-1;if(hidden)Reveal();};MouseLeave+=(s,e)=>{if(!hidden)hideSince=NowMs();};KeyDown+=(s,e)=>{if(e.Key==Key.Escape)ClosePanel();};
 Closed+=(s,e)=>{tick.Stop();ClosePanel();};
 }

 
 static bool testing,dialog; static string exe=System.Reflection.Assembly.GetExecutingAssembly().Location;
 static string Opt(string key,string def){string s=cfg.FirstOrDefault(z=>z.StartsWith(key+"="));return s==null?def:s.Substring(key.Length+1);}
 static void Put(string k,string v){cfg.RemoveAll(z=>z.StartsWith(k+"="));cfg.Add(k+"="+v);Save();Refresh();}
 static Brush Tint(string key,string d){try{return B(Opt(key,d));}catch{return B(d);}}
  [DllImport("user32.dll",EntryPoint="GetWindowLongW")]static extern int Styles(IntPtr h,int index);
 [DllImport("user32.dll")]static extern IntPtr GetWindow(IntPtr h,uint cmd);
 [DllImport("dwmapi.dll")]static extern int DwmGetWindowAttribute(IntPtr h,int attr,out int cloaked,int size);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern IntPtr SendMessageTimeout(IntPtr h,uint msg,IntPtr wp,IntPtr lp,uint flags,uint timeout,out IntPtr result);
 static bool Listed(IntPtr h,out int pid){
 pid=0;if(!IsWindowVisible(h))return false;GetWindowThreadProcessId(h,out pid);if(pid==own||pid<=0)return false;
 int ex=Styles(h,-20);if((ex&0x40000)==0&&((ex&0x08000080)!=0||GetWindow(h,4)!=IntPtr.Zero)&&ClassOf(h)!="OSKMainClass")return false;
 if(shells.Contains(ClassOf(h)))return false;
 int c;return DwmGetWindowAttribute(h,14,out c,4)!=0||c==0;}
 static ImageSource RunningIcon(IntPtr h,int pid){
 try{IntPtr icon;SendMessageTimeout(h,127,(IntPtr)1,IntPtr.Zero,2,35,out icon);
 if(icon!=IntPtr.Zero){var img=Imaging.CreateBitmapSourceFromHIcon(icon,Int32Rect.Empty,BitmapSizeOptions.FromWidthAndHeight(24,24));img.Freeze();return img;}}catch{}
 try{using(var proc=Process.GetProcessById(pid))using(var ico=D.Icon.ExtractAssociatedIcon(proc.MainModule.FileName)){var img=Imaging.CreateBitmapSourceFromHIcon(ico.Handle,Int32Rect.Empty,BitmapSizeOptions.FromWidthAndHeight(24,24));img.Freeze();return img;}}catch{return null;}
 }
 class Item{public IntPtr h;public int pid;public string title;public Border tile,mark;public int state=-1;}
 readonly List<Item> running=new List<Item>();
 StackPanel strip;Border extra;IntPtr priorWindow;DateTime nextScan;
  static bool Neo{get{return Opt("style","Glass")=="Neumorphic";}}
 static string ShapeMode{get{return Opt("shape",Neo?"Soft square":"Pill");}}
 static Brush SoftFace(){return Blend(ColorOf("#FFF9FAFD"),ColorOf("#E8EBF1"),ColorOf("#D4DAE3"),55);}
 static Border Soft(UIElement child,double radius,bool glass){
 var b=new Border{Child=child,CornerRadius=new CornerRadius(radius),Margin=new Thickness(5),Padding=new Thickness(8,5,8,5),BorderThickness=new Thickness(1.4),BorderBrush=Blend(Colors.White,ColorOf("#E8EBF1"),ColorOf("#B8C1D1"),60),Background=glass?Glass():SoftFace()};
 b.Effect=new System.Windows.Media.Effects.DropShadowEffect{Direction=310,ShadowDepth=3,BlurRadius=8,Color=ColorOf("#55657D"),Opacity=.36};
 return b;}
 static bool IsKeyboard(int id){try{using(var p=Process.GetProcessById(id))return string.Equals(p.ProcessName,"osk",StringComparison.OrdinalIgnoreCase);}catch{return false;}}
 static bool MinimizeOnClick(bool toggle,bool active,bool minimized){return toggle&&active&&!minimized;}
 IntPtr pressedWindow,lastRequested,requestFocus;
 int switchSerial;
 IntPtr TrackClick(IntPtr h,int msg,IntPtr wp,IntPtr lp,ref bool handled){if(msg==0x312&&wp.ToInt32()>=880&&wp.ToInt32()<=885&&island!=null&&!Has("no-island")){handled=true;int id=wp.ToInt32();Dispatcher.BeginInvoke(new Action(()=>{if(id==880)Island(!expanded);else if(id==881)Go("Clipboard");else if(id==882)Go("Chat");else ToolI(id==883?"Area":id==884?"Color picker":"Record screen");}));}
if(msg==0x312&&wp.ToInt32()==723){handled=true;Dispatcher.BeginInvoke(new Action(()=>PanelFor("Windows")));}if(msg==0x31D&&Has("clips")&&!testing)ReadClip();
 if(msg==0x21)priorWindow=GetForegroundWindow();
 return IntPtr.Zero;}
 void Press(Item item){
 var fg=GetForegroundWindow();pressedWindow=item.h;
 if(fg!=new WindowInteropHelper(this).Handle)priorWindow=fg;
 else if(item.state==1)priorWindow=item.h;
 }
 async void SwitchTo(Item item,bool minimize){Dismiss();
 int id;if(!Listed(item.h,out id)||id!=item.pid)return;
 int serial=++switchSerial;var fg=GetForegroundWindow();var dock=new WindowInteropHelper(this).Handle;
 bool mini=IsIconic(item.h);bool osk=ClassOf(item.h)=="OSKMainClass"||IsKeyboard(id);
 bool active=fg==item.h||(fg==dock&&(item.state==1||priorWindow==item.h))||
 (pressedWindow==item.h&&priorWindow==item.h)||lastRequested==item.h;
 pressedWindow=priorWindow=lastRequested=IntPtr.Zero;ClosePanel();hideSince=-1;nextScan=DateTime.MinValue;
 bool down=MinimizeOnClick(minimize,active||osk,mini);
 // OSK is a non-activating window. Its system commands work even when focus stays in another app.
 if(down||mini){
 IntPtr result;
 if(SendMessageTimeout(item.h,0x112,(IntPtr)(down?0xF020:0xF120),IntPtr.Zero,2,200,out result)==IntPtr.Zero)ShowWindowAsync(item.h,down?6:9);
 }
 if(!down&&!osk){lastRequested=item.h;requestFocus=fg;SetForegroundWindow(item.h);}
 await System.Threading.Tasks.Task.Delay(200);
 if(serial!=switchSerial||!Listed(item.h,out id)||id!=item.pid)return;
 if(down){if(!IsIconic(item.h))ShowWindowAsync(item.h,6);return;}
 if(IsIconic(item.h)){if(osk)Run(Path.Combine(sys,"osk.exe"));else ShowWindowAsync(item.h,9);}
 if(!osk&&GetForegroundWindow()==dock)SetForegroundWindow(item.h);
 } void ShapeSettings(StackPanel p){
 Heading(p,"BAR SHAPE");
 var choices=new UniformGrid{Columns=3};
 foreach(var mode in new[]{"Soft square","Pill","Circle"}){var b=Btn((mode==ShapeMode?"✓  ":"")+(mode=="Pill"?"Split capsules":mode),()=>Put("shape",mode));b.Height=38;if(mode==ShapeMode)b.Background=FillAccent;choices.Children.Add(b);}
 p.Children.Add(choices);}

void MoreWindows(){
 var menu=new ContextMenu{MaxHeight=sh*.7};
 foreach(var a in running){var entry=new MenuItem{Header=a.title.Replace("_","__"),MaxWidth=465};entry.Click+=(s,e)=>SwitchTo(a,false);menu.Items.Add(entry);}
 menu.PlacementTarget=strip;menu.Placement=Has("top")?PlacementMode.Bottom:PlacementMode.Top;menu.IsOpen=true;
 }
 void RefreshRunning(bool force=false){
 if(strip==null||(!force&&DateTime.UtcNow<nextScan))return;
 nextScan=DateTime.UtcNow.AddMilliseconds(900);
 var live=new HashSet<IntPtr>();var foreground=GetForegroundWindow();if(lastRequested!=IntPtr.Zero&&foreground!=requestFocus&&foreground!=new WindowInteropHelper(this).Handle&&foreground!=lastRequested)lastRequested=IntPtr.Zero;bool changed=force;
 var title=new StringBuilder(360);
 EnumWindows((h,l)=>{int pid;if(!Listed(h,out pid))return true;
 title.Clear();if(GetWindowText(h,title,title.Capacity)==0)return true;string caption=title.ToString();
 if(caption=="Program Manager"||caption=="Cove Dock")return true;
 live.Add(h);var item=running.FirstOrDefault(z=>z.h==h);
 if(item!=null&&item.pid!=pid){running.Remove(item);item=null;}
 if(item==null){item=new Item{h=h,pid=pid};running.Add(item);changed=true;}
 if(caption!=item.title){item.title=caption;if(item.tile!=null)item.tile.ToolTip=caption;}
 return true;},IntPtr.Zero);
 if(running.RemoveAll(z=>!live.Contains(z.h))>0)changed=true;
 int limit=sw<1200?4:sw<1600?6:8;
 if(changed)strip.Children.Clear();
 for(int i=0;i<Math.Min(limit,running.Count);i++){
 var item=running[i];if(item.tile==null){
 var im=RunningIcon(item.h,item.pid);var col=new StackPanel{VerticalAlignment=VerticalAlignment.Center};FrameworkElement visual;
 if(im==null){visual=Txt(IsKeyboard(item.pid)?"⌨":item.title.Substring(0,1).ToUpperInvariant(),15);visual.Height=22;}else visual=new Image{Source=im,Width=22,Height=22};
 visual.HorizontalAlignment=HorizontalAlignment.Center;col.Children.Add(visual);
 item.mark=new Border{Height=3,CornerRadius=new CornerRadius(2),Margin=new Thickness(0,3,0,0),HorizontalAlignment=HorizontalAlignment.Center};col.Children.Add(item.mark);
 item.tile=Btn(col,()=>SwitchTo(item,true),item.title,33);item.tile.PreviewMouseLeftButtonDown+=(sender,ev)=>Press(item);item.tile.Padding=new Thickness(1);item.tile.Margin=new Thickness(2,0,2,0);item.tile.Height=35;item.tile.Uid="app";PreviewEvents(item);
 item.tile.MouseRightButtonUp+=(s,e)=>{e.Handled=true;MoreWindows();};}
 bool active=foreground==item.h, mini=IsIconic(item.h);int state=mini?2:active?1:0;
 if(item.state!=state){item.state=state;item.mark.Width=active?20:mini?4:9;item.mark.Background=active?Accent:Muted;item.tile.Opacity=mini?.68:1;item.tile.Background=active?Tile:Brushes.Transparent;}
 if(ShapeMode=="Circle"){item.tile.CornerRadius=new CornerRadius(20);item.tile.Background=active?Tile:Glass();item.tile.Width=35;}if(changed)strip.Children.Add(item.tile);}
 if(changed){
 if(running.Count>limit){extra=Btn("+"+(running.Count-limit),MoreWindows);extra.ToolTip="All open windows";strip.Children.Add(extra);}
 if(running.Count==0)strip.Children.Add(Btn("No open apps",()=>PanelFor("Windows")));}
 }
 static string OpKey(){switch(Opt("style","Glass")){case "Arctic":return "arctic-opacity";case "Neumorphic":return "neo-opacity";case "Solid":return "solid-opacity";case "Liquid Glass":return "liquid-opacity";case "Neon":return "neon-opacity";default:return "glass-opacity";}}
 static int Level(){int n;string k=OpKey();return int.TryParse(Opt(k,k=="arctic-opacity"?"56":k=="solid-opacity"||k=="neo-opacity"?"100":k=="liquid-opacity"?"85":Opt("opacity","85")),out n)?Math.Max(0,Math.Min(100,n)):85;}
 static Brush sharedGlass;
 static void ChangeOpacity(int value){
 string key=OpKey();cfg.RemoveAll(z=>z.StartsWith(key+"="));cfg.Add(key+"="+value);if(sharedGlass!=null)sharedGlass.Opacity=value/100.0;}
 static string[] orderKeys={"Stats","Controls","Style","Clock","Home","Apps","Running Apps","Search","Menu"};
 static IEnumerable<string> Order(){var l=Opt("order","").Split(',').Concat(orderKeys).Where(z=>orderKeys.Contains(z)).Distinct().ToList();if(!Opt("order","").Contains("Running Apps")){l.Remove("Running Apps");l.Insert(l.IndexOf("Apps")+1,"Running Apps");}if(!Opt("order","").Contains("Stats")){l.RemoveAll(z=>arcs.Contains(z));l.InsertRange(0,arcs.Reverse());}return l;}
 static void Move(string a,string b){var l=Order().ToList();if(!l.Contains(a)||!l.Contains(b)||a==b)return;int i=l.IndexOf(b);l.Remove(a);l.Insert(i,a);Put("order",string.Join(",",l));}
 static void Sortable(Border b,string name){
 Point origin=new Point();b.PreviewMouseLeftButtonDown+=(s,e)=>origin=e.GetPosition(b);
 b.MouseMove+=(s,e)=>{if(!e.Handled&&!(e.OriginalSource is Image)&&e.LeftButton==MouseButtonState.Pressed&&(origin-e.GetPosition(b)).Length>10)DragDrop.DoDragDrop(b,new DataObject("Cove.Module",name),DragDropEffects.Move);};
 b.AllowDrop=true;b.Drop+=(s,e)=>{if(e.Data.GetDataPresent("Cove.Module")){e.Handled=true;Move((string)e.Data.GetData("Cove.Module"),name);}};
 }
 double scrollOffset;static string taskKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
static string installed=Path.Combine(folder,"Cove.exe");
 static bool Installed(){return string.Equals(exe,installed,StringComparison.OrdinalIgnoreCase);}
 static bool Startup(){if(testing)return false;using(var k=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(taskKey))return k!=null&&string.Equals(k.GetValue("Cove") as string,"\""+installed+"\"",StringComparison.OrdinalIgnoreCase);}
 static void Repair(){if(testing||!Installed())return;try{using(var k=Microsoft.Win32.Registry.CurrentUser.CreateSubKey(taskKey)){if(k.GetValue("CoveDock3")!=null||k.GetValue("Cove")!=null){k.SetValue("Cove","\""+installed+"\"");k.DeleteValue("CoveDock3",false);}}}catch{} }
static void StartChange(){if(testing)return;if(!Installed()){MessageBox.Show("Open the installed Cove to change sign-in.");return;}try{bool on=Startup();using(var k=Microsoft.Win32.Registry.CurrentUser.CreateSubKey(taskKey)){if(on)k.DeleteValue("Cove",false);else k.SetValue("Cove","\""+installed+"\"");}Refresh();}catch(Exception ex){MessageBox.Show(ex.Message);}}
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetClassName(IntPtr h,StringBuilder t,int len);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out int id);
 [DllImport("user32.dll")]static extern bool GetWindowRect(IntPtr h,out RectI rect);
 [StructLayout(LayoutKind.Sequential)]struct RectI{public int l,t,r,b;}
 static string ClassOf(IntPtr h){var s=new StringBuilder(256);GetClassName(h,s,256);return s.ToString();}
 static bool Tray(IntPtr h){string n=ClassOf(h);return n=="Shell_TrayWnd"||n=="Shell_SecondaryTrayWnd";}
 static List<IntPtr> bars=new List<IntPtr>();
 static void Restore(){foreach(var h in bars)if(Tray(h))ShowWindowAsync(h,8);bars.Clear();}
 static readonly int own=Process.GetCurrentProcess().Id;
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern IntPtr FindWindowEx(IntPtr parent,IntPtr after,string name,string title);
 static Dictionary<IntPtr,Process> guards=new Dictionary<IntPtr,Process>();
 static string[] trays={"Shell_TrayWnd","Shell_SecondaryTrayWnd"};
 static void ApplyTray(){
 if(testing)return;if(!Has("replace")){if(bars.Count>0)Restore();return;}
 foreach(string kind in trays){
 IntPtr h=IntPtr.Zero;
 for(int i=0;i<32;i++){
 h=FindWindowEx(IntPtr.Zero,h,kind,null);if(h==IntPtr.Zero)break;
 if(!IsWindowVisible(h))continue;
 try{
 Process guard;if(!guards.TryGetValue(h,out guard)||guard.HasExited){
 guard=Process.Start(exe,"--restore "+own+" "+h.ToInt64());if(guard==null)continue;guards[h]=guard;}
 if(!bars.Contains(h))bars.Add(h);ShowWindowAsync(h,0);
 }catch{Restore();return;}
 }}
 }
 static int cachedId=-1;static string cachedName="",cachedPath="";static DateTime cacheUntil;
 static string[] shells={"Progman","WorkerW","Shell_TrayWnd","Shell_SecondaryTrayWnd"};
 
static bool ActiveApp(out int pid,out string name,out bool full){
 var h=GetForegroundWindow();GetWindowThreadProcessId(h,out pid);full=false;name="";
 if(h==IntPtr.Zero||pid==own||shells.Contains(ClassOf(h)))return false;
 try{if(cachedId!=pid||DateTime.UtcNow>=cacheUntil){using(var proc=Process.GetProcessById(pid)){cachedName=proc.ProcessName;cachedPath="";if(Has("fps"))try{cachedPath=proc.MainModule.FileName.ToLowerInvariant();}catch{}cachedId=pid;cacheUntil=DateTime.UtcNow.AddSeconds(20);}}name=cachedName;
 RectI r;if(GetWindowRect(h,out r)){var a=F.Screen.FromHandle(h).Bounds;full=r.l<=a.Left+2&&r.t<=a.Top+2&&r.r>=a.Right-2&&r.b>=a.Bottom-2;}
 return true;}catch{return false;}
 }
  static int DelaySeconds(){int n;return int.TryParse(Opt("hide-delay","5"),out n)?Math.Max(1,Math.Min(30,n)):5;}
 long hideSince=-1;
 static long NowMs(){return (long)(Stopwatch.GetTimestamp()*(1000.0/Stopwatch.Frequency));}
 bool ShouldHide(bool eligible,long ms){
 if(!eligible){hideSince=-1;return false;}
 if(hideSince<0)hideSince=ms;
 return ms-hideSince>=DelaySeconds()*1000L;
 }  UIElement normal;TextBlock net,gpu,playing; Border handle;Window fpsWindow;TextBlock fpsText;
 void Reveal(){if(hidden)RefreshRunning();hideSince=-1;hidden=false;Place();}
 void Place(){
 if(normal==null)return;string corner=Opt("corner","Bottom right");Height=hidden?32:62;Width=hidden?104:Math.Min(sw-6,1450);
 if(Content!=(hidden?(object)handle:normal))Content=hidden?(object)handle:normal;
 Left=hidden?(corner.Contains("left")?x+4:x+sw-Width-4):x+(sw-Width)/2;
 Top=(hidden?corner.Contains("Top"):Has("top"))?y:y+sh-Height;if(!hidden&&Has("vertical")){Left=x;Top=y;Height=sh;Width=62;}
 }
 static BitmapImage cover;static string coverKey;Image artwork;
 static string rate="—",gpuVal="—",track="No active player",fps="";static bool sampling,fetching; static DateTime sampled,lastMusic;
 static long lastBytes; [DllImport("pdh.dll",CharSet=CharSet.Unicode)]static extern uint PdhOpenQuery(string src,IntPtr user,out IntPtr query);
 [DllImport("pdh.dll",CharSet=CharSet.Unicode)]static extern uint PdhAddEnglishCounter(IntPtr query,string path,IntPtr data,out IntPtr counter);
 [DllImport("pdh.dll")]static extern uint PdhCollectQueryData(IntPtr query);
 [DllImport("pdh.dll")]static extern uint PdhCloseQuery(IntPtr query);
 [DllImport("pdh.dll",CharSet=CharSet.Unicode)]static extern uint PdhGetFormattedCounterArray(IntPtr counter,uint format,ref uint size,out uint count,IntPtr buf);
 static IntPtr query,counter;static bool warm;
 static void GPU(){
 if(query==IntPtr.Zero){
 if(PdhOpenQuery(null,IntPtr.Zero,out query)!=0)throw new Exception();
 if(PdhAddEnglishCounter(query,@"\GPU Engine(*)\Utilization Percentage",IntPtr.Zero,out counter)!=0){PdhCloseQuery(query);query=IntPtr.Zero;throw new Exception();}}
 if(PdhCollectQueryData(query)!=0)throw new Exception();
 if(!warm){warm=true;return;}
 uint size=0,count;PdhGetFormattedCounterArray(counter,512,ref size,out count,IntPtr.Zero);
 if(size==0||size>16777216)throw new Exception();
 var mem=Marshal.AllocHGlobal((int)size);
 try{if(PdhGetFormattedCounterArray(counter,512,ref size,out count,mem)!=0)throw new Exception();
 var sums=new Dictionary<string,double>();for(int j=0;j<count;j++){
 var p=IntPtr.Add(mem,j*24);if(Marshal.ReadInt32(p,8)>1)continue;
 string key=Marshal.PtrToStringUni(Marshal.ReadIntPtr(p));if(key==null||!key.Contains("engtype_3D"))continue;
 int idx=key.IndexOf("luid");if(idx<0)continue;key=key.Substring(idx);
 double val=BitConverter.Int64BitsToDouble(Marshal.ReadInt64(p,16));
 if(!sums.ContainsKey(key))sums[key]=0;sums[key]+=val;}
 gpuVal=sums.Count==0?"N/A":Math.Min(100,sums.Values.Max()).ToString("0")+"%";
 }finally{Marshal.FreeHGlobal(mem);}}
 
 static void Samples(){
 if(sampling||(DateTime.Now-sampled).TotalSeconds<1.6)return;sampling=true;var elapsed=(DateTime.Now-sampled).TotalSeconds;sampled=DateTime.Now;
 System.Threading.Tasks.Task.Run(()=>{
 try{
 long w=-1,eth=-1;long bytes=0;foreach(var a in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces())if(a.OperationalStatus==System.Net.NetworkInformation.OperationalStatus.Up&&(a.NetworkInterfaceType==System.Net.NetworkInformation.NetworkInterfaceType.Wireless80211||a.NetworkInterfaceType==System.Net.NetworkInformation.NetworkInterfaceType.Ethernet)){var v=a.GetIPv4Statistics();long count=v.BytesReceived+v.BytesSent;bytes+=count;if(a.NetworkInterfaceType==System.Net.NetworkInformation.NetworkInterfaceType.Wireless80211)w=Math.Max(0,w)+count;else eth=Math.Max(0,eth)+count;}wifi=Speed(w,ref lastWifi,elapsed);wired=Speed(eth,ref lastWired,elapsed);
 if(lastBytes>0)rate=(Math.Max(0,bytes-lastBytes)*8/elapsed/1000000).ToString("0.0")+" Mb/s";lastBytes=bytes;
 }catch{rate="N/A";}
 try{GPU();
}catch{gpuVal="N/A";}finally{sampling=false;}
 });}
 static string pm=@"C:\Program Files\AMD\CNext\CNext\PresentMon-x64.exe";
 static int watching;static DateTime retry,lastFrame; static string lastApp="";
 static bool Game(string n,bool full,int pid){
 string path=cachedPath;
 if(Has("game:"+n))return true;
 return path.Contains(@"\steamapps\common\")||path.Contains(@"\epic games\")&&!path.Contains(@"\launcher\")||path.Contains(@"\riot games\")||path.Contains(@"\xboxgames\")||System.Text.RegularExpressions.Regex.IsMatch(n,"^(javaw|cs2|GTA5|RobloxPlayerBeta|Minecraft.Windows|VALORANT-Win64-Shipping|FortniteClient-Win64-Shipping)$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)||(full&&Has("fullscreen"));
 }
 static void Frames(int id){
 if(watching!=0||DateTime.Now<retry)return;
 if(!File.Exists(pm)){fps="No PresentMon";return;}
 watching=id;fps="Sampling";lastFrame=DateTime.Now;
 System.Threading.Tasks.Task.Run(()=>{try{var info=new ProcessStartInfo(pm,"-process_id "+id+" -output_stdout -timed 10 -terminate_after_timed -terminate_on_proc_exit -session_name CoveFrame"+Process.GetCurrentProcess().Id){CreateNoWindow=true,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
 using(var proc=Process.Start(info)){proc.ErrorDataReceived+=(s,e)=>{};proc.BeginErrorReadLine();string line;int index=-1;var q=new Queue<double>();double sum=0;
 while((line=proc.StandardOutput.ReadLine())!=null){var c=line.Split(',');if(index<0){index=Array.FindIndex(c,z=>z.Trim().Equals("MsBetweenPresents",StringComparison.OrdinalIgnoreCase)||z.Trim().Equals("FrameTime",StringComparison.OrdinalIgnoreCase));continue;}
 double v;if(index<c.Length&&double.TryParse(c[index],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out v)&&v>0){q.Enqueue(v);sum+=v;while(q.Count>90)sum-=q.Dequeue();if(q.Count>3){fps=Math.Round(1000*q.Count/sum)+" FPS";lastFrame=DateTime.Now;}}}
 proc.WaitForExit();if(proc.ExitCode!=0){fps="FPS unavailable";retry=DateTime.Now.AddSeconds(15);}
 }}catch{fps="FPS unavailable";retry=DateTime.Now.AddSeconds(15);}finally{watching=0;}});
 }
 void GameHud(bool show){
 if(!show){if(fpsWindow!=null)fpsWindow.Hide();return;}
 if(fpsWindow==null){fpsText=Txt("",14);fpsWindow=new Window{WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brushes.Transparent,ShowActivated=false,Topmost=true,ShowInTaskbar=false,IsHitTestVisible=false,Width=155,Height=45,Left=x+10,Top=y+40,Content=Box(fpsText,13,true)};}
 fpsText.Text=(DateTime.Now-lastFrame).TotalSeconds>4?"FPS  —":fps;if(!fpsWindow.IsVisible)fpsWindow.Show();
 }
 static IntPtr Vlc(out string title){
 title="";foreach(var proc in Process.GetProcessesByName("vlc"))using(proc){if(proc.MainWindowHandle!=IntPtr.Zero){title=proc.MainWindowTitle.Replace(" - VLC media player","");return proc.MainWindowHandle;}}return IntPtr.Zero;
 }
 [DllImport("user32.dll")]static extern bool PostMessage(IntPtr h,uint m,IntPtr w,IntPtr l);
 static async System.Threading.Tasks.Task<T> Finish<T>(Windows.Foundation.IAsyncOperation<T> op){int n=0;while(op.Status==Windows.Foundation.AsyncStatus.Started&&n++<100)await System.Threading.Tasks.Task.Delay(40);return op.GetResults();}
 static string choice="Auto";static ComboBox sources; static List<string> labels=new List<string>();static bool changing;
 static string Player(string id){string low=id.ToLowerInvariant();foreach(var v in new[]{"Spotify","Brave","Chrome","Firefox","YouTube Music","YouTube","VLC","MusicBee","iTunes","Microsoft Edge","Media Player"})if(low.Contains(v.ToLowerInvariant()))return v;
 if(low.Contains("msedge"))return "Edge";return id.Split('!')[0];}
 static void FillSources(List<string> names){
 if(sources==null||sources.IsDropDownOpen)return;
 if(!names.Contains(choice))choice="Auto";
 if(labels.SequenceEqual(names)&&sources.Items.Count>0)return;
 changing=true;labels=names;sources.Items.Clear();foreach(var v in names)sources.Items.Add(v);sources.SelectedItem=choice;changing=false;}
 static void VLCKey(int cmd,IntPtr vlc,string title){if(vlc!=IntPtr.Zero){
 track="VLC   ·   "+title;
 if(cmd!=0){int key=cmd==179?32:cmd==176?78:80;int scan=key==32?57:key==78?49:25;PostMessage(vlc,256,(IntPtr)key,(IntPtr)(1+(scan<<16)));PostMessage(vlc,257,(IntPtr)key,(IntPtr)(unchecked((int)0xC0000001)+(scan<<16)));}return;}
}
 static async void Music(int cmd){
 if(cmd==0&&fetching)return;if(cmd==0){fetching=true;lastMusic=DateTime.Now;}
 string title="";IntPtr vlc=IntPtr.Zero;
 try{vlc=Vlc(out title);
 if(choice=="VLC shortcut"&&vlc!=IntPtr.Zero&&cmd!=0){VLCKey(cmd,vlc,title);return;}
 if(choice=="System media keys"&&cmd!=0){Media((byte)cmd);return;}
 var mgr=await Finish(Windows.Media.Control.GlobalSystemMediaTransportControlsSessionManager.RequestAsync());
 var session=mgr.GetCurrentSession();var all=mgr.GetSessions();
 var names=new List<string>{"Auto"};var map=new Dictionary<string,Windows.Media.Control.GlobalSystemMediaTransportControlsSession>();
 foreach(var item in all){string kind=Player(item.SourceAppUserModelId);string key=kind;int index=2;while(map.ContainsKey(key)||names.Contains(key))key=kind+" "+index++;map[key]=item;names.Add(key);}
 if(vlc!=IntPtr.Zero)names.Add("VLC shortcut");names.Add("System media keys");FillSources(names);
 if(choice=="VLC shortcut"&&vlc!=IntPtr.Zero){VLCKey(cmd,vlc,title);return;}
 if(map.ContainsKey(choice))session=map[choice];
 else if(choice=="Auto"){
 var active=all.FirstOrDefault(z=>z.GetPlaybackInfo().PlaybackStatus==Windows.Media.Control.GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing);
 if(active!=null&&(session==null||session.GetPlaybackInfo().PlaybackStatus!=Windows.Media.Control.GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing))session=active;
 if(active==null&&vlc!=IntPtr.Zero){VLCKey(cmd,vlc,title);return;}}
 if(session==null){track="Start playback in a player or browser";if(cmd!=0)Media((byte)cmd);return;}
 if(cmd==0){var meta=await Finish(session.TryGetMediaPropertiesAsync());track=Player(session.SourceAppUserModelId)+"   ·   "+(string.IsNullOrWhiteSpace(meta.Title)?"Media":meta.Title)+(string.IsNullOrWhiteSpace(meta.Artist)?"":"  ·  "+meta.Artist);mediaKey=track;titleText=string.IsNullOrEmpty(meta.Title)?"Media":meta.Title;artistText=string.IsNullOrWhiteSpace(meta.Artist)?Player(session.SourceAppUserModelId):meta.Artist;
 try{activeSong=session.GetPlaybackInfo().PlaybackStatus==Windows.Media.Control.GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;var tl=session.GetTimelineProperties();elapsedSong=Math.Max(0,tl.Position.TotalSeconds);lengthSong=tl.EndTime.TotalSeconds;}catch{elapsedSong=lengthSong=0;}
 if((Has("artwork")||!Has("no-island"))&&meta.Thumbnail!=null&&coverKey!=track){
 string titleKey=track;
 try{using(var stream=await Finish(meta.Thumbnail.OpenReadAsync()))
 using(var reader=new Windows.Storage.Streams.DataReader(stream.GetInputStreamAt(0))){
 if(stream.Size>8388608||stream.Size==0)return;
 var read=await Finish(reader.LoadAsync((uint)stream.Size));var bytes=new byte[read];reader.ReadBytes(bytes);
 using(var data=new MemoryStream(bytes)){
 var img=new BitmapImage();img.BeginInit();img.CacheOption=BitmapCacheOption.OnLoad;img.DecodePixelWidth=160;img.StreamSource=data;img.EndInit();img.Freeze();cover=img;coverKey=titleKey;}}}
 catch{cover=null;coverKey=null;}}
 }
 else{bool ok=cmd==179?await Finish(session.TryTogglePlayPauseAsync()):cmd==176?await Finish(session.TrySkipNextAsync()):await Finish(session.TrySkipPreviousAsync());if(!ok&&choice=="Auto")Media((byte)cmd);else if(!ok)track="Player did not accept this command";}
 }catch{if(vlc!=IntPtr.Zero&&(choice=="Auto"||choice=="VLC shortcut"))VLCKey(cmd,vlc,title);else if(cmd!=0&&choice=="Auto")Media((byte)cmd);else track="Media info unavailable";
 if(cmd==0){var fallback=new List<string>{"Auto"};if(vlc!=IntPtr.Zero)fallback.Add("VLC shortcut");fallback.Add("System media keys");FillSources(fallback);}
 }finally{if(cmd==0)fetching=false;}
 }
 static bool arcTest;static string[] arcs={"Style","Stats","Controls"};
 static string[] Catalog(string n){
 if(n=="Style")return new[]{"Glass","Solid","Neon","Liquid Glass","Dark mode","Neumorphic","Arctic","Colors","Wallpaper","Themes","Motion","Personalize"};
 if(n=="Stats")return new[]{"CPU","GPU","RAM","Wi-Fi","Ethernet","Storage","Battery","Network","Task Mgr"};
 return new[]{"Wi-Fi","Bluetooth","Sound","Brightness","Power","Hotspot","Night light","Airplane","Volume","Snip","Focus","Settings"};}
 static List<string> Picks(string n){
 var all=Catalog(n);var selected=Opt("slots-"+n,string.Join(",",all.Take(5))).Split(',').Where(z=>all.Contains(z)).Distinct().ToList();if(n=="Style"&&!Has("style-edited39")&&!selected.Contains("Neumorphic")&&selected.Count<8)selected.Add("Neumorphic");if(n=="Style"&&!Has("style-edited41")&&!selected.Contains("Arctic")&&selected.Count<8)selected.Insert(0,"Arctic");return selected;}
 static void SetPicks(string n,List<string> items){if(n=="Style"&&!Has("style-edited41"))cfg.Add("style-edited41");if(n=="Style"&&!Has("style-edited39"))cfg.Add("style-edited39");Put("slots-"+n,string.Join(",",items));}
 void Customize(StackPanel p,string n){
 Heading(p,"ACTIVE   ·   1–8 SLOTS    /    USE ARROWS TO REORDER");
 var list=Picks(n);
 foreach(string key in list){
 var r=Row();r.Children.Add(Btn(key,()=>LaunchItem(n,key),156));
 foreach(int d in new[]{-1,1})r.Children.Add(Btn(d<0?"↑":"↓",()=>{int i=list.IndexOf(key)+d;if(i>=0&&i<list.Count){list.Remove(key);list.Insert(i,key);SetPicks(n,list);}},52));
 r.Children.Add(Btn("−",()=>{if(list.Count>1){list.Remove(key);SetPicks(n,list);}},52));p.Children.Add(r);}
 Heading(p,list.Count>=8?"REMOVE A SLOT TO ADD ANOTHER":"ADD A SHORTCUT");
 var grid=new UniformGrid{Columns=2};foreach(string key in Catalog(n).Except(list)){
 var a=Btn("+  "+key,()=>{if(list.Count<8){list.Add(key);SetPicks(n,list);}});a.IsEnabled=list.Count<8;grid.Children.Add(a);}
 p.Children.Add(grid);p.Children.Add(Btn("Restore default shortcuts",()=>SetPicks(n,Catalog(n).Take(5).ToList())));
 p.Children.Add(Btn("Show "+n,()=>PanelFor(n)));}
 static string wifi="—",wired="—";static long lastWifi=-1,lastWired=-1;
 static string Speed(long bytes,ref long last,double seconds){
 string v=bytes<0?"Offline":last<0?"…":(Math.Max(0,bytes-last)*8/seconds/1000000).ToString("0.0")+" Mb/s";last=bytes;return v;}
 string ValueFor(string n){
 if(n=="CPU")return cpu.Text.Replace("⌁  CPU  ","").Replace("CPU","").Trim();
 if(n=="GPU")return gpu.Text.Replace("GPU","").Trim();
 if(n=="RAM")return ram.Text.Replace("◉  RAM  ","").Replace("RAM","").Trim();
 if(n=="Network")return rate;if(n=="Wi-Fi")return wifi;if(n=="Ethernet")return wired;
 if(n=="Battery"){var v=F.SystemInformation.PowerStatus.BatteryLifePercent;return v>=0&&v<=1?Math.Round(100*v)+"%":"AC";}
 return "";}
 TextBlock meterValue;ProgressBar meter;readonly Dictionary<string,TextBlock> arcLabels=new Dictionary<string,TextBlock>();
 void LiveValues(){
 if(fly==null)return;
 if(page=="Stats")foreach(var pair in arcLabels)pair.Value.Text=ValueFor(pair.Key);
 if(meterValue!=null){string v=ValueFor(page);meterValue.Text=v;double pct;
 if(double.TryParse(v.TrimEnd('%'),out pct))meter.Value=Math.Max(0,Math.Min(100,pct));}}
  static readonly string[] metrics={"CPU","RAM","GPU","Wi-Fi","Ethernet","Network","Battery"};
 class Sample {public long time;public double value;}
 readonly Dictionary<string,List<Sample>> history=metrics.ToDictionary(n=>n,n=>new List<Sample>());
 long nextSample;TextBlock rangeText,summaryText;System.Windows.Shapes.Polyline trace;System.Windows.Shapes.Polygon area;
 void Record(){
 long t=NowMs();if(t<nextSample)return;nextSample=t+950;
 foreach(string n in metrics){
 var points=history[n];points.RemoveAll(a=>a.time<t-60000);
 double v;if(double.TryParse(ValueFor(n).Replace(" Mb/s","").Replace("%","").Trim(),out v))points.Add(new Sample{time=t,value=v});
 }
 if(fly!=null&&metrics.Contains(page)&&trace!=null)DrawChart(page);
 }
 void DrawChart(string n){
 long t=NowMs();var values=history[n].Where(a=>a.time>=t-60000).ToArray();
 bool netMode=n=="Wi-Fi"||n=="Ethernet"||n=="Network";
 double max=values.Length==0?0:values.Max(v=>v.value),limit=netMode?Math.Max(1,Math.Ceiling(max)):100;
 string unit=netMode?" Mb/s":"%";
 rangeText.Text="60 seconds                                            "+limit.ToString("0")+unit;
 summaryText.Text=values.Length==0?"Waiting for data   ·   "+ValueFor(n):"Average   "+values.Average(v=>v.value).ToString("0.0")+unit+"        Peak   "+max.ToString("0.0")+unit;
 var line=new PointCollection();foreach(var a in values)line.Add(new Point(400-Math.Min(400,(t-a.time)/150.0),149-148*Math.Min(1,a.value/limit)));
 if(line.Count==1)line.Insert(0,new Point(Math.Max(0,line[0].X-4),line[0].Y));trace.Points=line;var shape=line.Clone();if(line.Count>0){shape.Add(new Point(line.Last().X,150));shape.Add(new Point(line.First().X,150));}area.Points=shape;
 }
 void Chart(StackPanel p,string n){
 var row=Row();foreach(string metric in metrics.Take(5)){var btn=Btn(metric,()=>PanelFor(metric,true),70);if(metric==n)btn.Background=FillAccent;row.Children.Add(btn);}p.Children.Add(row);
 rangeText=Txt("",12,true);rangeText.Margin=new Thickness(6);p.Children.Add(rangeText);
 var plot=new Canvas{Width=400,Height=150,Background=B(Has("light")?"#D9F7FAFF":"#E0091420"),ClipToBounds=true};
 var ink=Has("light")?B("#106694"):B("#63D6FF");
 for(int j=0;j<=16;j++)plot.Children.Add(new System.Windows.Shapes.Line{X1=25*j,X2=25*j,Y1=0,Y2=150,Stroke=B("#38577A97")});
 for(int j=0;j<=6;j++)plot.Children.Add(new System.Windows.Shapes.Line{Y1=25*j,Y2=25*j,X1=0,X2=400,Stroke=B("#38577A97")});
 area=new System.Windows.Shapes.Polygon{Fill=ink,Opacity=.17};trace=new System.Windows.Shapes.Polyline{Stroke=ink,StrokeThickness=2,StrokeLineJoin=PenLineJoin.Round};plot.Children.Add(area);plot.Children.Add(trace);
 p.Children.Add(new Viewbox{Child=plot,Margin=new Thickness(6)});summaryText=Txt("",13);summaryText.Margin=new Thickness(6);p.Children.Add(summaryText);DrawChart(n);
 if(n=="CPU"){var label=testing?"CPU":Microsoft.Win32.Registry.GetValue(@"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0","ProcessorNameString","") as string;Heading(p,(label??"").Trim());}
 }
 void StyleChoice(string style){
 ClosePanel();if(style!=null)Put("style",style);PanelFor("Choose color",true);
 }
 void ApplyPair(string a,string b){
 ClosePanel();if(Liquid){Pick(a,b);return;}
 string accent=Tone("accent"),surface=Tone("surface");cfg.RemoveAll(z=>z.StartsWith(accent+"=")||z.StartsWith(surface+"="));
 cfg.Add(accent+"="+a);var tint=Mix(Has("light")?Colors.White:ColorOf("#080C14"),ColorOf(a),Has("light")?.23:.42,255);
 cfg.Add(surface+"="+string.Format("#{0:X2}{1:X2}{2:X2}",tint.R,tint.G,tint.B));Save();Refresh();
 }
 void Detail(StackPanel p,string n){ Chart(p,n);
 Heading(p,n=="CPU"?"PROCESSOR   ·   "+Environment.ProcessorCount+" LOGICAL CORES":n=="GPU"?"BUSIEST 3D ENGINE":n=="RAM"?"PHYSICAL MEMORY":n=="Battery"?"CURRENT CHARGE":"RECEIVE + SEND    /    LIVE RATE");
 meterValue=Txt(ValueFor(n),34);meterValue.Margin=new Thickness(8);p.Children.Add(meterValue);
 meter=new ProgressBar{Height=7,Foreground=Accent,Margin=new Thickness(8)};
 if(n=="CPU"||n=="GPU"||n=="RAM"||n=="Battery")p.Children.Add(meter);
 if(n=="RAM"){var m=new ulong[8];m[0]=64;if(GlobalMemoryStatusEx(m))Heading(p,(m[2]/1073741824.0).ToString("0.0")+" GB available of "+(m[1]/1073741824.0).ToString("0.0")+" GB");}
 if(n=="Wi-Fi"||n=="Ethernet"||n=="Network"){try{foreach(var a in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()){
 var kind=a.NetworkInterfaceType.ToString();if((kind=="Wireless80211"&&n!="Ethernet")||(kind=="Ethernet"&&n!="Wi-Fi"))p.Children.Add(Box(Txt(a.Name+"    ·    "+a.OperationalStatus)));}}catch{}
 p.Children.Add(Btn("Network settings",()=>Run("ms-settings:network-status")));}
 if(n=="GPU")p.Children.Add(Btn("Graphics settings",()=>Run("ms-settings:display-advancedgraphics")));
 if(n=="Battery")p.Children.Add(Btn("Power settings",()=>Run("ms-settings:powersleep")));
 p.Children.Add(Btn("Task Manager",()=>Run(Path.Combine(sys,"Taskmgr.exe"))));p.Children.Add(Btn("‹  All stats",()=>PanelFor("Stats")));LiveValues();}
 static string RadioUri(string key){return key=="Wi-Fi"?"ms-settings:network-wifi":"ms-settings:bluetooth";}
 bool switching;
 async void RadioAction(string key,bool toggle){
 TextBlock label;if(!arcLabels.TryGetValue(key,out label)||switching)return;
 var current=fly;
 try{
 if(toggle){switching=true;label.Text="…";dialog=true;
 var permission=await Finish(Windows.Devices.Radios.Radio.RequestAccessAsync());
 if(permission!=Windows.Devices.Radios.RadioAccessStatus.Allowed)throw new Exception();}
 var radios=await Finish(Windows.Devices.Radios.Radio.GetRadiosAsync());
 var radio=radios.FirstOrDefault(z=>z.Kind==(key=="Wi-Fi"?Windows.Devices.Radios.RadioKind.WiFi:Windows.Devices.Radios.RadioKind.Bluetooth));
 if(radio==null||radio.State==Windows.Devices.Radios.RadioState.Disabled||radio.State==Windows.Devices.Radios.RadioState.Unknown)throw new Exception();
 if(toggle&&current==fly){var next=radio.State==Windows.Devices.Radios.RadioState.On?Windows.Devices.Radios.RadioState.Off:Windows.Devices.Radios.RadioState.On;
 if(await Finish(radio.SetStateAsync(next))!=Windows.Devices.Radios.RadioAccessStatus.Allowed)throw new Exception();
 await System.Threading.Tasks.Task.Delay(450);}
 if(!switching||toggle)label.Text=radio.State.ToString().ToUpperInvariant();
 }catch{label.Text="Settings";if(toggle)Run(RadioUri(key));}finally{if(toggle){switching=false;dialog=false;}}
 }
 void LaunchItem(string n,string key){
 if(n=="Style"){ClosePanel();
 if(key=="Dark mode"){ClosePanel();Toggle("light");return;}
 if(key=="Motion"){ClosePanel();Toggle("still");return;}
 if(key=="Colors"){StyleChoice(null);return;}
 if(key=="Personalize"){Run("ms-settings:personalization");return;}if(key=="Wallpaper"||key=="Themes"){Run(key=="Themes"?"ms-settings:themes":"ms-settings:personalization-background");return;}
 StyleChoice(key);return;}
 if(n=="Stats"){if(key=="Task Mgr")Run(Path.Combine(sys,"Taskmgr.exe"));else PanelFor(key=="Storage"?"System":key);return;}
 if(key=="Wi-Fi"||key=="Bluetooth"){if(arcLabels.ContainsKey(key))RadioAction(key,true);else Run(RadioUri(key));return;}
 if(key=="Volume"){PanelFor("Quick");return;}
 if(key=="Snip"){Run("ms-screenclip:");return;}
 string uri=key=="Sound"?"sound":key=="Brightness"?"display":key=="Power"?"powersleep":key=="Hotspot"?"network-mobilehotspot":key=="Night light"?"nightlight":key=="Airplane"?"network-airplanemode":key=="Focus"?"quiethours":"";
 Run("ms-settings:"+uri);}
 Dictionary<string,Border> anchors=new Dictionary<string,Border>();
  static double Sweep(int count){return Has("half-arc")?Math.PI:Math.Min(.84*Math.PI,Math.Max(0,count-1)*Math.PI/5);}
 static double Radius(int count){
 // Fill a semicircle before making it larger. Maintain 84 DIP centre spacing.
 return count<=1?148:Math.Max(148,Math.Ceiling(42/Math.Sin(Sweep(count)/(2*(count-1)))));
 }
 static readonly string[] classicColors={"Violet|#7560EF|#7560EF","Pink|#C93C86|#C93C86","Teal|#00897B|#00897B","Blue|#2563EB|#2563EB","Orange|#C25E12|#C25E12"}; void ColorAction(string key){ if(key=="Classic"){PanelFor("Classic accents");return;} if(page=="Classic accents"){var choice=classicColors.Select(z=>z.Split('|')).First(z=>z[0]==key);ClosePanel();Put(Tone("accent"),choice[1]);return;}
 if(key=="Custom"){
 dialog=true;try{using(var picker=new F.ColorDialog{FullOpen=true})if(picker.ShowDialog()==F.DialogResult.OK){var c=picker.Color;ApplyPair(string.Format("#{0:X2}{1:X2}{2:X2}",c.R,c.G,c.B),Opt("liquid-second","#61DDE8"));}}finally{dialog=false;}
 return;}
 var pair=hues.Select(z=>z.Split('|')).First(z=>z[0]==key);ApplyPair(pair[1],pair[2]);
 }
  static List<string> AdjustItems(){
 var l=new List<string>{"Colors",Liquid?"Tint":"Accent"};
 if(Liquid)l.Add("Highlight");
 l.AddRange(new[]{"Surface","Reset","Dark mode","Motion","Customize"});return l;
 }
 static string Part(string key){return key=="Highlight"?"second":key=="Surface"?"surface":"accent";}
 static string PartColor(string key){
 var part=Part(key);if(Arctic)return Opt(Tone(part),part=="surface"?(Has("light")?"#DDEFFF":"#12283F"):"#00FFE1");return Opt(Tone(part),part=="second"?"#61DDE8":part=="surface"?(Liquid?(Has("light")?"#F4F4FE":"#171929"):Opt("surface",Has("light")?"#F4F2FF":"#15182C")):Liquid?"#7856EF":Opt("accent","#765FE3"));
 }
 void AdjustAction(string key){
 if(key=="Customize"){PanelFor("Edit Style");return;}
 if(key=="Colors"){StyleChoice(null);return;}
 if(key=="Dark mode"||key=="Motion"){Toggle(key=="Motion"?"still":"light");return;}
 if(key=="Reset"){
 cfg.RemoveAll(a=>a.StartsWith(Tone("surface")+"=")||a.StartsWith(Tone("accent")+"=")||a.StartsWith(Tone("second")+"=")||a.StartsWith(OpKey()+"="));
 Save();Refresh();return;}
 dialog=true;try{using(var chooser=new F.ColorDialog{FullOpen=true,Color=D.ColorTranslator.FromHtml(PartColor(key))}){
 if(chooser.ShowDialog()==F.DialogResult.OK){var c=chooser.Color;Put(Tone(Part(key)),string.Format("#{0:X2}{1:X2}{2:X2}",c.R,c.G,c.B));}}}finally{dialog=false;}
 }
 Border TransparencyCard(){
 var p=new StackPanel();
 var caption=Txt("",12);caption.HorizontalAlignment=HorizontalAlignment.Center;caption.FontWeight=FontWeights.SemiBold;
 Action setLabel=()=>caption.Text=Opt("style","Glass")+"  ·  "+(Arctic?Level()+"% opacity":(100-Level())+"% clear");setLabel();p.Children.Add(caption);
 var opacity=new Slider{Minimum=0,Maximum=100,Value=Arctic?Level():100-Level(),TickFrequency=1,IsSnapToTickEnabled=true,Margin=new Thickness(2,4,2,1),AutoToolTipPlacement=AutoToolTipPlacement.TopLeft,ToolTip=Arctic?"Background opacity":"Background transparency",IsMoveToPointEnabled=true};
 opacity.ValueChanged+=(s,e)=>{ChangeOpacity((int)Math.Round(Arctic?opacity.Value:100-opacity.Value));setLabel();};
 opacity.PreviewMouseLeftButtonUp+=(s,e)=>Save();opacity.LostMouseCapture+=(s,e)=>Save();opacity.KeyUp+=(s,e)=>Save();p.Children.Add(opacity);
 var card=Box(p,18);card.Width=196;card.Height=61;card.Margin=new Thickness(0);card.Padding=new Thickness(10,7,10,5);card.Background=Has("light")?B("#FFF4F2FF"):B("#FF181E34");card.BorderThickness=new Thickness(1);card.BorderBrush=Accent;return card;
 }
 void Arc(Window f,string n){
 bool classic=n=="Classic accents",palette=classic||n=="Choose color",adjust=n=="Adjust";
 var list=adjust?AdjustItems():classic?classicColors.Select(z=>z.Split('|')[0]).ToList():palette?hues.Select(z=>z.Split('|')[0]).Concat(Liquid?new[]{"Custom"}:new[]{"Custom","Classic"}).ToList():Picks(n);
 bool top=Has("top");double size=76,rad=adjust?Math.Max(194,Radius(list.Count)):Radius(list.Count),pad=46,span=2*(rad+pad),height=rad+2*pad;
 Border anchor;double ax=x+sw/2;
 if(anchors.TryGetValue(palette||adjust?"Style":n,out anchor)&&anchor.IsVisible){try{var pt=anchor.TranslatePoint(new Point(anchor.ActualWidth/2,0),this);ax=Left+pt.X;}catch{}}
 var canvas=new Canvas{Width=span,Height=height,Background=null};
 double scale=Math.Min(1,Math.Min((sw-8)/span,(sh-68)/height));
 f.Width=span*scale;f.Height=height*scale;f.SizeToContent=SizeToContent.Manual;
 double cx=span/2,cy=top?pad:height-pad;
 f.Left=Math.Max(x,Math.Min(x+sw-f.Width,ax-f.Width/2));f.Top=top?y+60:y+sh-60-f.Height;if(Has("vertical")){f.Left=x+65;f.Top=y+(sh-f.Height)/2;}
 if(scale<1)f.Content=new Viewbox{Child=canvas};else f.Content=canvas;
 Action<Border,double,double> put=(b,dx,dy)=>{Canvas.SetLeft(b,cx+dx-b.Width/2);Canvas.SetTop(b,cy+dy-b.Height/2);canvas.Children.Add(b);};
 double sweep=Sweep(list.Count);
 Func<double,Point> pos=angle=>new Point(Math.Sin(angle)*rad,(top?1:-1)*Math.Cos(angle)*rad);
 if(list.Count>1){
 var guide=new System.Windows.Shapes.Polyline{Stroke=B("#99A096DF"),StrokeThickness=2,IsHitTestVisible=false};
 for(int j=0;j<=60;j++){var v=pos(sweep*(j/60.0-.5));guide.Points.Add(new Point(cx+v.X,cy+v.Y));}
 canvas.Children.Add(guide);}
 bool animate=(!testing||arcTest)&&!Has("still")&&SystemParameters.ClientAreaAnimation;
 for(int i=0;i<list.Count;i++){
 string key=list[i];var col=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
 var name=Txt(key,key=="Neumorphic"?10:key=="Liquid Glass"?10.5:11.5);name.TextAlignment=TextAlignment.Center;col.Children.Add(name);
 string status=adjust?(key=="Dark mode"?(!Has("light")?"ON":"OFF"):key=="Motion"?(Has("still")?"OFF":"ON"):key=="Reset"?"Colors":""):palette?"":n=="Stats"?ValueFor(key):n=="Style"?(key=="Dark mode"?!Has("light")?"ON":"OFF":key=="Motion"?Has("still")?"OFF":"ON":Opt("style","Glass")==key?"Selected":""):key=="Wi-Fi"||key=="Bluetooth"?"…":"↗";
 var value=Txt(status,10);value.TextAlignment=TextAlignment.Center;arcLabels[key]=value;if(status!="")col.Children.Add(value);
 var btn=Btn(col,()=>Dispatcher.BeginInvoke(new Action(()=>{if(fly!=f)return;if(adjust)AdjustAction(key);else if(palette)ColorAction(key);else LaunchItem(n,key);})),key);
 btn.Margin=new Thickness(0);btn.Width=btn.Height=size;btn.Padding=new Thickness(0);btn.CornerRadius=new CornerRadius(50);
 btn.Background=status=="Selected"?FillAccent:Has("light")?B("#FFF3F1FF"):B("#FF1B2034");btn.BorderBrush=Accent;btn.BorderThickness=new Thickness(1.5);
 if(adjust&&new[]{"Accent","Tint","Highlight","Surface"}.Contains(key)){var swatch=new Border{Background=B(PartColor(key)),CornerRadius=new CornerRadius(7),Height=13,Width=32,Margin=new Thickness(0,5,0,0),BorderThickness=new Thickness(1),BorderBrush=Muted};col.Children.Add(swatch);} if(palette&&key!="Custom"&&key!="Classic"){
 var pair=(classic?classicColors:hues)[i].Split('|');name.Foreground=B("#161535");name.FontWeight=FontWeights.SemiBold;
 btn.Background=Gem(Mix(ColorOf(pair[1]),Colors.White,.46,255),ColorOf(pair[2]));btn.BorderBrush=B("#EDFFFFFF");
 if(classic){btn.Background=B(pair[1]);name.Foreground=Brushes.White;}if(Opt(Tone("accent"),"")==pair[1])name.Text="✓ "+key;
 }
 if(n=="Controls"&&(key=="Wi-Fi"||key=="Bluetooth")){btn.MouseRightButtonUp+=(s,e)=>Run(RadioUri(key));btn.ToolTip="Click to toggle · Right click for settings";if(!testing||arcTest)RadioAction(key,false);}
 var xy=pos(list.Count==1?0:sweep*(i/(double)(list.Count-1)-.5));
 put(btn,xy.X,xy.Y);
 if(animate){var move=new TranslateTransform();var transforms=new TransformGroup();transforms.Children.Add(btn.RenderTransform);transforms.Children.Add(move);btn.RenderTransform=transforms;
 var delay=TimeSpan.FromMilliseconds(i*20);
 Func<double,DoubleAnimation> travel=from=>new DoubleAnimation(from,0,TimeSpan.FromMilliseconds(490)){BeginTime=delay,EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut}};
 move.X=-xy.X;move.Y=-xy.Y;move.BeginAnimation(TranslateTransform.XProperty,travel(-xy.X));move.BeginAnimation(TranslateTransform.YProperty,travel(-xy.Y));btn.Opacity=0;btn.BeginAnimation(OpacityProperty,new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(200)){BeginTime=delay});}}
 var close=Btn("×  Close",ClosePanel);close.Width=close.Height=70;close.Margin=new Thickness(0);close.CornerRadius=new CornerRadius(40);close.Background=FillAccent;put(close,0,0);
 if(adjust){put(TransparencyCard(),0,(top?1:-1)*86);var back=Btn("‹  Style",()=>PanelFor("Style"));back.Width=84;back.Height=33;back.Margin=new Thickness(0);back.Background=Has("light")?B("#FFF1F3FF"):B("#FF25283D");put(back,-94,0);} else{var edit=Btn(n=="Style"?"Adjust":classic?"‹  Colors":palette?"‹  "+Opt("style","Glass"):"Customize",()=>PanelFor(n=="Style"?"Adjust":classic?"Choose color":palette?"Style":"Edit "+n));edit.Width=106;edit.Height=34;edit.Margin=new Thickness(0);edit.Background=Has("light")?B("#FFF1F3FF"):B("#FF25283D");put(edit,0,(top?1:-1)*65);}f.KeyDown+=(s,e)=>{if(e.Key==Key.Escape)ClosePanel();};
 f.Deactivated+=(s,e)=>Dispatcher.BeginInvoke(new Action(()=>{if(!testing&&fly==f&&!dialog&&!f.IsActive&&!IsMouseOver)ClosePanel();}));
 f.Closed+=(s,e)=>{if(fly==f){hideSince=-1;fly=null;}};f.Show();f.Activate();}
void Build(){anchors.Clear();strip=null;running.Clear();
 var mat=PresentationSource.FromVisual(this).CompositionTarget.TransformFromDevice;var a=screen.WorkingArea;
 x=a.X*mat.M11;y=a.Y*mat.M22;sw=a.Width*mat.M11;sh=a.Height*mat.M22;
 var r=Row();if(Has("vertical"))r.Orientation=Orientation.Vertical;cpu=Txt("CPU  –");ram=Txt("RAM  –");clock=Txt("");pill=Txt("◆   Home",14);
 gpu=Txt("GPU  —");net=Txt("↕  —");handle=Btn("━   Cove",Reveal);handle.Background=Glass();
 foreach(string n in Order()){
 if(Has("off:"+n)&&n!="Menu")continue;Border b;
 if(n=="Running Apps"){strip=Row();b=Box(strip,24,true);b.Padding=new Thickness(5,0,5,0);RefreshRunning(true);}else if(n=="Apps"){var icons=Row();var start=Btn("⠿",()=>PanelFor("Start"),33);start.ToolTip="Start and search";start.Background=FillAccent;icons.Children.Add(start);
 foreach(string p in pins){var icon=AppTile(p,false);if(ShapeMode=="Circle"){icon.Background=Glass();icon.Height=36;icon.CornerRadius=new CornerRadius(20);}icons.Children.Add(icon);}if(ShapeMode=="Circle"){start.CornerRadius=new CornerRadius(20);start.Height=33;}b=Box(icons,24,true);b.Padding=new Thickness(5,0,5,0);b.AllowDrop=true;b.Drop+=(sender,ev)=>{if(!ev.Data.GetDataPresent(DataFormats.FileDrop))return;ev.Handled=true;ev.Effects=DragDropEffects.Copy;foreach(string path in (string[])ev.Data.GetData(DataFormats.FileDrop))if(pins.Count<10&&File.Exists(path)&&!pins.Contains(path))pins.Add(path);Save();Refresh();};}
 else if(arcs.Contains(n)){var t=Txt(n=="Style"?"◈  Style":n=="Stats"?"⌁  Stats":"☷  Controls",13);b=Btn(t,()=>PanelFor(n),n);anchors[n]=b;Sortable(b,n);}else{string target=n=="Clock"?"Quick":n=="Menu"?"Settings":n=="Search"?"Windows":n=="Home"?"Home":"System";
 var u=n=="CPU"?cpu:n=="RAM"?ram:n=="GPU"?gpu:n=="Network"?net:n=="Clock"?clock:n=="Home"?pill:Txt(n=="Menu"?"☰":"⌕  Search");
 b=Btn(u,()=>PanelFor(target),n);b.Padding=new Thickness(12,4,12,4);Sortable(b,n);}
 bool round=ShapeMode=="Circle"||Has("vertical");if(round&&n!="Apps"&&n!="Running Apps"){var symbol=Txt(n=="Stats"?"⌁":n=="Controls"?"☷":n=="Style"?"◈":n=="Clock"?"◷":n=="Home"?"✦":n=="Search"?"⌕":"☰",18);symbol.TextAlignment=TextAlignment.Center;b.Child=symbol;b.Width=43;b.Padding=new Thickness(0);b.ToolTip=n;b.ToolTipOpening+=(sender,ev)=>{b.ToolTip=n=="Clock"?clock.Text:n=="Home"?pill.Text:n;};}b.Background=Glass();b.CornerRadius=new CornerRadius(ShapeMode=="Soft square"?11:24);b.Height=43;b.BorderBrush=Arctic?new SolidColorBrush(((SolidColorBrush)Accent).Color){Opacity=.5}:Opt("style","Glass")=="Neon"?Accent:B("#55DEE1FF");b.BorderThickness=new Thickness(Liquid?0:1);
 if(Opt("style","Glass")=="Neon")b.Effect=new System.Windows.Media.Effects.DropShadowEffect{ShadowDepth=0,BlurRadius=11,Color=((SolidColorBrush)Accent).Color};
 if(round&&(n=="Apps"||n=="Running Apps")){b.Background=Brushes.Transparent;b.BorderThickness=new Thickness(0);b.Effect=null;}if(n=="Apps"||n=="Running Apps"){Sortable(b,n);if(Has("vertical")){((StackPanel)b.Child).Orientation=Orientation.Vertical;b.Height=double.NaN;b.Padding=new Thickness(2,5,2,5);}}r.Children.Add(b);}
 normal=new Viewbox{Child=r,StretchDirection=StretchDirection.DownOnly};Topmost=!Has("unpinned");Reveal();Update();
if(fly!=null)PanelFor(page,true);
 }
 void Update(){
 if(clock==null)return;var now=DateTime.Now;
 int id;string name;bool full;bool active=ActiveApp(out id,out name,out full);
 fullI=active&&full;if(active)lastApp=name;
 if(!testing){
 if(docks.Count>0&&this==docks[0]){ApplyTray();if(expanded||docks.Any(d=>!d.hidden))Samples();bool game=Has("fps")&&active&&Game(name,full,id);if(game)Frames(id);GameHud(game&&(watching==0||watching==id));}
 if(fly!=null&&page=="Home"&&(now-lastMusic).TotalSeconds>2)Music(0);
 bool collapse=ShouldHide(preview==null&&fly==null&&!dialog&&!IsMouseOver&&(Has("hide")||(Has("auto")&&active)),NowMs());
 if(hidden!=collapse&&!IsMouseOver){hidden=collapse;Place();}}
 if(end!=DateTime.MinValue&&end<=now){done=true;end=DateTime.MinValue;System.Media.SystemSounds.Asterisk.Play();}if(!testing&&docks[0]==this)Pulse();
 if(hidden&&fly==null&&!(expanded&&section=="Controls"))return;if(!testing)RefreshRunning();
 net.Text="↕  "+rate;gpu.Text="GPU  "+gpuVal;
 if(playing!=null){if(artwork!=null)artwork.Source=coverKey==track?cover:null;playing.Text=track;playing.ToolTip=track;}
var status=F.SystemInformation.PowerStatus;float charge=status.BatteryLifePercent;
 clock.Text=(charge>=0&&charge<=1?"▰ "+Math.Round(charge*100)+"%    ":"")+now.ToString("ddd d   HH:mm");
 ulong i,k,u;if(GetSystemTimes(out i,out k,out u)){ulong total=k+u;if(total>prevTotal)cpu.Text="⌁  CPU  "+Math.Round(100*(1-(double)(i-prevIdle)/(total-prevTotal)))+"%";prevTotal=total;prevIdle=i;}
 ulong[] data=new ulong[8];data[0]=64;if(GlobalMemoryStatusEx(data))ram.Text="◉  RAM  "+(data[0]>>32)+"%";

 Record();LiveValues();string timer=done?"Time’s up":end==DateTime.MinValue?"Home":(end-now).ToString(@"mm\:ss");
 pill.Text="✦   Home";if(homeTime!=null)homeTime.Text=now.ToString("HH:mm")+"     ·     "+timer;
 }
 void ClosePanel(){trace=null;area=null;meterValue=null;arcLabels.Clear();hideSince=-1;sequence++;artwork=null;playing=null;if(Has("no-island"))sources=null;if(fly!=null){var f=fly;fly=null;f.Close();}homeTime=null;}
 void PanelFor(string name,bool force=false){
 bool same=fly!=null&&page==name;scrollOffset=same&&name=="Settings"?((ScrollViewer)((Border)fly.Content).Child).VerticalOffset:0;ClosePanel();if(same&&!force)return;
 page=name;hidden=false;Place();var f=new Window{Title="Cove "+name,WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,ShowInTaskbar=false,Owner=this,ResizeMode=ResizeMode.NoResize,Topmost=Topmost};
 fly=f;if(name=="Classic accents"||name=="Choose color"||name=="Adjust"||arcs.Contains(name)){Arc(f,name);return;}f.Width=Math.Min(sw-16,name=="Start"?610:name=="Quick"?402:466);
 var p=new StackPanel();var head=new DockPanel();var close=Btn("×",ClosePanel,32);DockPanel.SetDock(close,Dock.Right);head.Children.Add(close);
 var gear=Btn("☰",()=>PanelFor("Settings"),34);DockPanel.SetDock(gear,Dock.Right);head.Children.Add(gear);
 head.Children.Add(Txt(name=="Home"?(DateTime.Now.Hour<12?"Good morning":DateTime.Now.Hour<18?"Good afternoon":"Good evening"):name=="Quick"?"Quick settings":name,19));p.Children.Add(head);
 if(name.StartsWith("Edit "))Customize(p,name.Substring(5));if(Catalog("Stats").Contains(name))Detail(p,name);if(name=="Home")Home(p);if(name=="Settings")Settings(p);if(name=="Quick")Quick(p);if(name=="System")SystemPage(p);if(name=="Windows"||name=="Start")Search(p,name=="Windows");
 var scroll=new ScrollViewer{Content=p,VerticalScrollBarVisibility=ScrollBarVisibility.Hidden,MaxHeight=Math.Max(150,sh-132)};var card=Box(scroll,26,true);card.Padding=new Thickness(16);f.Content=card;
 f.SizeToContent=SizeToContent.Height;f.Left=x+(sw-f.Width)/2;f.Top=y+65;
 f.SizeChanged+=(s,e)=>{if(Has("vertical")){f.Left=x+65;f.Top=y+(sh-f.ActualHeight)/2;return;}f.Top=Has("top")?y+60:y+sh-60-f.ActualHeight;};
 f.KeyDown+=(s,e)=>{if(e.Key==Key.Escape)ClosePanel();};f.Deactivated+=(s,e)=>Dispatcher.BeginInvoke(new Action(()=>{if(!testing&&fly==f&&!dialog&&!f.IsActive&&!IsMouseOver)ClosePanel();}));f.Closed+=(s,e)=>{if(fly==f){hideSince=-1;fly=null;sequence++;}};Backdrop(f,card);f.Show();Pop(card);f.Activate();if(scrollOffset>0)scroll.ScrollToVerticalOffset(scrollOffset);if(!Has("still")&&SystemParameters.ClientAreaAnimation){card.BeginAnimation(OpacityProperty,new DoubleAnimation(.25,1,TimeSpan.FromMilliseconds(150)));}
 }
 static void Heading(StackPanel p,string s){var t=Txt(s,12,true);t.Margin=new Thickness(7,11,0,6);p.Children.Add(t);}
 
 static void Web(string url){Dismiss();if(Has("brave")&&File.Exists(brave))Process.Start(brave,"\""+url.Replace("\"","%22")+"\"");else Run(url);}
 static string[] sites={"youtube.com","github.com","google.com","epicgames.com","store.steampowered.com","reddit.com","microsoft.com","wikipedia.org","chatgpt.com","brave.com","discord.com","netflix.com","spotify.com","amazon.in","flipkart.com","instagram.com","facebook.com","whatsapp.com","canva.com","twitch.tv","linkedin.com","roblox.com","store.google.com"};
 static string Url(string q){Uri uri;if(!q.Contains(" ")&&q.Contains(".")&&Uri.TryCreate(q.Contains("://")?q:"https://"+q,UriKind.Absolute,out uri)&&(uri.Scheme=="http"||uri.Scheme=="https")&&uri.Host.Contains("."))return uri.AbsoluteUri;
 return "https://search.brave.com/search?q="+Uri.EscapeDataString(q);}
 static List<string> Indexed(string text){
 var found=new List<string>();try{using(var conn=new System.Data.OleDb.OleDbConnection("Provider=Search.CollatorDSO;Extended Properties='Application=Windows';")){conn.Open();
 string term=text.Replace("'","''").Replace("%","").Replace("_"," ");
 using(var cmd=conn.CreateCommand()){cmd.CommandTimeout=4;cmd.CommandText="SELECT TOP 15 System.ItemPathDisplay FROM SystemIndex WHERE System.FileName LIKE '%"+term+"%'";
 using(var r=cmd.ExecuteReader())while(r.Read()){string path=r.GetValue(0) as string;if(path!=null&&Path.IsPathRooted(path)&&!path.StartsWith(@"\\")&&(File.Exists(path)||Directory.Exists(path)))found.Add(path);}
 }}}catch{}return found;}
 static List<string> Deep(string q,Func<bool> stop,bool audio=false){
 var found=new List<string>();var todo=new Queue<string>();if(audio)todo.Enqueue(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic));todo.Enqueue(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
 foreach(var drive in DriveInfo.GetDrives())if(drive.DriveType==DriveType.Fixed&&drive.IsReady)todo.Enqueue(drive.Name);
 var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 while(todo.Count>0&&!stop()&&found.Count<(audio?25:60)){var here=todo.Dequeue();if(!seen.Add(here))continue;
 try{foreach(var p in Directory.EnumerateFileSystemEntries(here)){if(stop()||found.Count>=(audio?25:60))break;
 if((!audio||(audioTypes.Contains(Path.GetExtension(p))&&File.Exists(p)))&&Path.GetFileName(p).IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0)found.Add(p);
 try{var a=File.GetAttributes(p);if((a&FileAttributes.Directory)!=0&&(a&FileAttributes.ReparsePoint)==0)todo.Enqueue(p);}catch{}
 }}catch{}}return found;}
 static void Paths(StackPanel host,List<string> paths){
 host.Children.Clear();Heading(host,paths.Count==0?"No matches here":"FILES & FOLDERS   ·   SELECT IN EXPLORER");
 foreach(string path in paths){var col=new StackPanel();col.Children.Add(Txt(Path.GetFileName(path),14));col.Children.Add(Txt(path,11,true));host.Children.Add(Btn(col,()=>RevealFile("/select,\""+path+"\""),path));}}
 int sequence;
 static List<string> Online(string q){
 try{var req=(System.Net.HttpWebRequest)System.Net.WebRequest.Create("https://suggestqueries.google.com/complete/search?client=firefox&q="+Uri.EscapeDataString(q));req.Timeout=3500;req.ReadWriteTimeout=3500;
 using(var r=req.GetResponse())using(var reader=new StreamReader(r.GetResponseStream())){var data=new System.Web.Script.Serialization.JavaScriptSerializer().DeserializeObject(reader.ReadToEnd()) as object[];return ((object[])data[1]).OfType<string>().Take(5).ToList();}}catch{return new List<string>();}}
 async void FindMore(string q,StackPanel results,int id){
 var online=new StackPanel();var local=new StackPanel();var deep=new StackPanel();
 if(q.Length>=2)foreach(string domain in sites.Where(z=>z.Contains(q.ToLowerInvariant().Replace(" ",""))).Take(3)){results.Children.Add(Btn(Txt("↗   "+domain,14),()=>Web("https://"+domain)));}results.Children.Add(online);results.Children.Add(local);
 if(q.Length<2)return;
 results.Children.Add(Btn("Search all local drives for “"+q+"”",async ()=>{
 Heading(deep,"Scanning accessible folders… Type to cancel.");
 var paths=await System.Threading.Tasks.Task.Run(()=>Deep(q,()=>sequence!=id));if(sequence==id)Paths(deep,paths);
 }));results.Children.Add(deep);
 if(testing)return;
 await System.Threading.Tasks.Task.Delay(350);if(id!=sequence)return;
 var files=System.Threading.Tasks.Task.Run(()=>Indexed(q));
 if(Has("online")&&q.Length>=3&&q.IndexOfAny(new[]{'\\','/',':','@'})<0){
 var list=await System.Threading.Tasks.Task.Run(()=>Online(q));if(id!=sequence)return;
 Heading(online,list.Count==0?"Suggestions unavailable":"WEB SUGGESTIONS   ·   GOOGLE");
 foreach(string name in list)online.Children.Add(Btn(Txt("↗   "+name),()=>Web(Url(name))));}
 var hits=await files;if(id==sequence)Paths(local,hits);
 }
 static string switchLabel;
 void Settings(StackPanel p){
Action<string,bool,Action> option=(label,on,action)=>{
 var row=new DockPanel();var knob=new Border{Background=Brushes.White,CornerRadius=new CornerRadius(9),Width=16,Height=16,HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(3,0,0,0)};
 var trackBar=new Border{Background=on?Accent:B("#77788494"),CornerRadius=new CornerRadius(12),Child=knob,Width=42,Height=22,ToolTip=on?"On":"Off"};
 var slide=new TranslateTransform(on?20:0,0);knob.RenderTransform=slide;DockPanel.SetDock(trackBar,Dock.Right);row.Children.Add(trackBar);row.Children.Add(Txt(label,14));
 var b=Btn(row,()=>{switchLabel=label;action();switchLabel=null;});b.Height=39;
 if(label==switchLabel&&!Has("still")&&SystemParameters.ClientAreaAnimation)slide.BeginAnimation(TranslateTransform.XProperty,new DoubleAnimation(on?0:20,on?20:0,TimeSpan.FromMilliseconds(180)){EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseOut}});
 if(on)b.Background=Liquid?Blend(Mix(Hue,Colors.Transparent,0,85),Mix(Hue,Second,.45,62),Mix(Second,Colors.White,.2,78),20):Arctic?FillAccent:B("#467C72DE");p.Children.Add(b);};
 ShapeSettings(p);Heading(p,"MOTION AND MEDIA");
 option("Gentle lift",Has("gentle"),()=>Toggle("gentle"));
 option("Half-circle menus",Has("half-arc"),()=>Toggle("half-arc"));
 option("Music artwork",Has("artwork"),()=>Toggle("artwork"));
 option("Large artwork",Has("big-art"),()=>Toggle("big-art"));
foreach(string pair in new[]{"vertical|Vertical dock on left","spring|Spring motion","still|Motion still","blur|Panel blur","previews|Window previews","hotkey|Alt + Space search","hud|Volume and brightness HUD","clips|Save copied text locally (last 20)","yt-live|Send music queries to YouTube"}){var a=pair.Split('|');option(a[1],Has(a[0]),()=>Toggle(a[0]));}
 option("Liquid Glass glow",!Has("no-glow"),()=>Toggle("no-glow"));
 option("Dynamic Island",!Has("no-island"),()=>Toggle("no-island"));if(!Has("no-island"))p.Children.Add(Btn("Island settings",()=>{ClosePanel();docks[0].Go("Settings");}));
 p.Children.Add(Btn("Use wallpaper accent",Wallpaper));
 var title=Txt("Icon magnification   "+Zoom()+"%");p.Children.Add(title);var zoom=new Slider{Minimum=0,Maximum=60,Value=Zoom(),Margin=new Thickness(8)};zoom.ValueChanged+=(sender,ev)=>{int z=(int)zoom.Value;title.Text="Icon magnification   "+z+"%";cfg.RemoveAll(v=>v.StartsWith("zoom="));cfg.Add("zoom="+z);Save();};p.Children.Add(zoom);
 Heading(p,"WINDOWS");option("Start Cove at sign-in",Startup(),StartChange);
 option("Hide taskbar while Cove runs",Has("replace"),()=>{Toggle("replace");ApplyTray();});
 option("Hide dock when another app is active",Has("auto"),()=>Toggle("auto"));
  var delayText=Txt("Auto-hide delay    "+DelaySeconds()+" s",14);
 delayText.Margin=new Thickness(8,9,0,2);p.Children.Add(delayText);
 var delay=new Slider{Tag="delay",Minimum=1,Maximum=30,Value=DelaySeconds(),SmallChange=1,LargeChange=5,IsSnapToTickEnabled=true,TickFrequency=1,IsMoveToPointEnabled=true,AutoToolTipPlacement=AutoToolTipPlacement.TopLeft,Margin=new Thickness(8,4,8,1)};
 delay.ValueChanged+=(s,e)=>{int n=(int)Math.Round(delay.Value);delayText.Text="Auto-hide delay    "+n+" s";cfg.RemoveAll(z=>z.StartsWith("hide-delay="));cfg.Add("hide-delay="+n);foreach(var d in docks)d.hideSince=-1;};
 Action persist=()=>{if(!testing)Save();};
 delay.LostMouseCapture+=(s,e)=>persist();delay.PreviewMouseLeftButtonUp+=(s,e)=>persist();delay.KeyUp+=(s,e)=>persist();delay.LostKeyboardFocus+=(s,e)=>persist();p.Children.Add(delay);
 var times=new UniformGrid{Columns=5};foreach(int n in new[]{1,3,5,10,30})times.Children.Add(Btn(n+" s",()=>{delay.Value=n;persist();}));p.Children.Add(times); Heading(p,"REVEAL HANDLE   ·   "+Opt("corner","Bottom right"));
 var corners=new UniformGrid{Columns=2};foreach(string c in new[]{"Top left","Top right","Bottom left","Bottom right"}){var btn=Btn(c,()=>Put("corner",c));if(Opt("corner","Bottom right")==c)btn.Background=FillAccent;corners.Children.Add(btn);}p.Children.Add(corners);
 Heading(p,"CUSTOMIZE ARC MENUS");var editors=new UniformGrid{Columns=2};foreach(string n in new[]{"Stats","Controls"})editors.Children.Add(Btn(n,()=>PanelFor("Edit "+n)));p.Children.Add(editors);foreach(var v in new[]{"top|Place dock at top","hide|Always collapse when idle","unpinned|Allow windows above dock","brave|Use Brave instead of default browser","online|Send typed search terms to Google","fps|Automatic game FPS overlay","fullscreen|Treat fullscreen apps as games"}){
 var k=v.Split('|');option(k[1],Has(k[0]),()=>Toggle(k[0]));}
 if(lastApp!=""){string game=lastApp;option("Track FPS for "+game,Has("game:"+game),()=>Toggle("game:"+game));}
 Heading(p,"DOCK   ·   DRAG BAR SECTIONS OR USE ARROWS");
 foreach(var name in Order()){var row=Row();string key="off:"+name;var show=Btn((Has(key)?"○   ":"●   ")+name,()=>{if(name!="Menu")Toggle(key);},174);row.Children.Add(show);
 foreach(int delta in new[]{-1,1})row.Children.Add(Btn(delta<0?"←":"→",()=>{var l=Order().ToList();int j=l.IndexOf(name)+delta;if(j>=0&&j<l.Count)Move(name,l[j]);},65));p.Children.Add(row);}
 
 p.Children.Add(Btn("Exit Cove and restore taskbar",()=>{Restore();Application.Current.Shutdown();}));
 }

void SystemPage(StackPanel p){
 Heading(p,Environment.MachineName+"   ·   "+Environment.ProcessorCount+" logical processors");
 foreach(var d in DriveInfo.GetDrives()){try{if(d.DriveType!=DriveType.Fixed||!d.IsReady)continue;
 var col=new StackPanel();col.Children.Add(Txt(d.Name+"     "+(d.AvailableFreeSpace>>30)+" GB free of "+(d.TotalSize>>30)+" GB"));
 col.Children.Add(new ProgressBar{Value=100-100.0*d.AvailableFreeSpace/d.TotalSize,Height=6,Foreground=Accent,Margin=new Thickness(0,8,0,5)});p.Children.Add(Btn(col,()=>Run(d.Name)));}catch{}}
 p.Children.Add(Btn("Task Manager",()=>Run(Path.Combine(sys,"Taskmgr.exe"))));
 }
 [ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]class MMDevices{}
[ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Devices{void Skip();void GetDefaultAudioEndpoint(int flow,int role,out Device dev);}
[ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Device{void Activate(ref Guid id,uint cls,IntPtr args,[MarshalAs(UnmanagedType.IUnknown)]out object obj);}
[ComImport,Guid("5CDF2C82-841E-4546-9722-0CF74078229A"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Volume{void Register();void Unregister();void GetCount();void SetDb();void SetMasterVolumeLevelScalar(float value,ref Guid id);void GetDb();void GetMasterVolumeLevelScalar(out float value);}
static void Sound(StackPanel p){
 try{var devs=(Devices)new MMDevices();Device dev;devs.GetDefaultAudioEndpoint(0,1,out dev);Guid g=typeof(Volume).GUID;object o;dev.Activate(ref g,23,IntPtr.Zero,out o);var volume=(Volume)o;float v;volume.GetMasterVolumeLevelScalar(out v);
 var slider=new Slider{Minimum=0,Maximum=100,Value=v*100,IsMoveToPointEnabled=true,Margin=new Thickness(8),AutoToolTipPlacement=AutoToolTipPlacement.TopLeft,Foreground=Accent};
 slider.ValueChanged+=(s,e)=>{try{Guid id=Guid.Empty;volume.SetMasterVolumeLevelScalar((float)(slider.Value/100),ref id);}catch{slider.IsEnabled=false;}};p.Children.Add(slider);}catch{}
}
 void Quick(StackPanel p){
 var grid=new UniformGrid{Columns=2};foreach(string v in new[]{"Sound output|sound","Power|powersleep","Brightness|display","Night light|nightlight","Volume mixer|apps-volume","Accessibility|easeofaccess","Notifications|notifications","Wallpaper|personalization-background","Clipboard|clipboard","Windows Update|windowsupdate"}){
 var k=v.Split('|');var b=Btn(k[0]+"   ›",()=>Run("ms-settings:"+k[1]));b.Height=47;grid.Children.Add(b);}
p.Children.Add(grid);Heading(p,"VOLUME");Sound(p);
p.Children.Add(Btn("Change theme",()=>Toggle("light")));
 }
 void TimerSet(int minutes){paused=TimeSpan.Zero;done=false;end=minutes>0?DateTime.Now.AddMinutes(minutes):DateTime.MinValue;Update();}
 void Home(StackPanel p){
 homeTime=Txt("",14);p.Children.Add(homeTime);Update();


 playing=Txt(track,15);playing.Margin=new Thickness(8);var nowPlaying=new DockPanel();
 if(Has("artwork")){int size=Has("big-art")?84:48;var album=new Grid{Width=size,Height=size,Margin=new Thickness(5),Background=Tile};
 var note=Txt("♫",24);note.HorizontalAlignment=HorizontalAlignment.Center;album.Children.Add(note);
 artwork=new Image{Source=coverKey==track?cover:null,Stretch=Stretch.UniformToFill};album.Children.Add(artwork);nowPlaying.Children.Add(album);}
 nowPlaying.Children.Add(playing);p.Children.Add(nowPlaying);if(!testing)Music(0);

 if(Has("no-island")){ sources=new ComboBox{Height=30,Margin=new Thickness(6,6,6,2),Padding=new Thickness(7,4,7,4),ToolTip="Select a player or browser session"};
 sources.Items.Add(choice);sources.SelectedIndex=0;labels.Clear();sources.SelectionChanged+=(s,e)=>{if(!changing&&sources.SelectedItem!=null){choice=sources.SelectedItem.ToString();Music(0);}};p.Children.Add(sources);var music=Row();music.Children.Add(Txt("  Media     ",15));music.Children.Add(Btn("⏮",()=>Music(177),55));music.Children.Add(Btn("Play / Pause",()=>Music(179),115));music.Children.Add(Btn("⏭",()=>Music(176),55));p.Children.Add(Box(music)); var timer=Row();foreach(int n in new[]{5,15,25,0}){var b=Btn(n==0?"Clear":n==25?"Focus 25":n+" min",()=>TimerSet(n),76);if(n==25)b.Background=FillAccent;timer.Children.Add(b);}p.Children.Add(timer);}
 var tabs=Row();foreach(string v in new[]{"To do","Calendar"}){var b=Btn(v,()=>{tab=v;PanelFor("Home",true);},110);if(tab==v)b.Background=FillAccent;tabs.Children.Add(b);}p.Children.Add(tabs);
 if(tab=="Calendar"){CalendarView(p);return;}




 {Heading(p,"Add a task and press Enter");var input=Input("New task");p.Children.Add(Box(input));input.KeyDown+=(s,e)=>{if(e.Key==Key.Enter&&input.Text.Trim()!=""){tasks.Add(input.Text.Trim());Save();PanelFor("Home",true);}};}

foreach(string item in tasks){var row=new DockPanel();var del=Btn("✓",()=>{tasks.Remove(item);Save();PanelFor("Home",true);},35);DockPanel.SetDock(del,Dock.Right);row.Children.Add(del);
row.Children.Add(Txt(item));p.Children.Add(row);}
 }
 void CalendarView(StackPanel p){
 var r=Row();r.Children.Add(Btn("‹",()=>{month=month.AddMonths(-1);PanelFor("Home",true);},45));r.Children.Add(Btn(month.ToString("MMMM yyyy"),()=>{month=DateTime.Today;PanelFor("Home",true);},228));r.Children.Add(Btn("›",()=>{month=month.AddMonths(1);PanelFor("Home",true);},45));p.Children.Add(r);
 var g=new UniformGrid{Columns=7};foreach(var day in "Mo Tu We Th Fr Sa Su".Split(' '))g.Children.Add(Txt(day,12,true));
 var first=new DateTime(month.Year,month.Month,1);for(int j=0;j<((int)first.DayOfWeek+6)%7;j++)g.Children.Add(new Border());
 for(int j=1;j<=DateTime.DaysInMonth(month.Year,month.Month);j++){var b=Box(Txt(j.ToString()));if(first.AddDays(j-1)==DateTime.Today)b.Background=FillAccent;g.Children.Add(b);}p.Children.Add(g);return;}
  static bool ready; static void LoadApps(){if(ready)return;ready=true;apps.AddRange(defaults.Where(File.Exists));foreach(var desk in new[]{Environment.SpecialFolder.DesktopDirectory,Environment.SpecialFolder.CommonDesktopDirectory})try{apps.AddRange(Directory.GetFiles(Environment.GetFolderPath(desk),"*.lnk"));}catch{}Scan(Environment.GetFolderPath(Environment.SpecialFolder.Programs));Scan(Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms));MoreApps();apps=apps.GroupBy(NameOf,StringComparer.OrdinalIgnoreCase).Select(g=>g.First()).OrderBy(NameOf).ToList();
 }
 void Search(StackPanel p,bool windows){LoadApps();
 var input=Input("Search");Heading(p,windows?"Search windows, apps, files and the web":"Search apps   ·   timer 10   ·   yt music   ·   gh rust   ·   14*3");
 p.Children.Add(Box(input));var results=new StackPanel();p.Children.Add(results);
 var items=new Dictionary<IntPtr,string>();EnumWindows((h,l)=>{if(IsWindowVisible(h)){var t=new StringBuilder(512);GetWindowText(h,t,512);string v=t.ToString();if(v.Length>0&&v!="Program Manager"&&!v.StartsWith("Cove "))items[h]=v;}return true;},IntPtr.Zero);
 Action first=null;Action draw=()=>{
 sequence++;results.Children.Clear();first=null;string q=input.Text.Trim();
 if(windows||q.Length>0){foreach(var pair in items.Where(z=>z.Value.IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0).Take(q.Length==0?100:3)){var h=pair.Key;Action go=()=>{int id;GetWindowThreadProcessId(h,out id);SwitchTo(new Item{h=h,pid=id},false);};if(first==null)first=go;results.Children.Add(Btn(Txt(pair.Value),go,pair.Value));}if(q.Length==0)return;}
 if(q.Length==0){Heading(results,"PINNED");var grid=new WrapPanel();foreach(var app in pins)grid.Children.Add(AppTile(app,true));results.Children.Add(grid);}
 int minutes;
 if(q.StartsWith("timer ")&&int.TryParse(q.Substring(6),out minutes)&&minutes>0&&minutes<=59){int n=minutes;first=()=>{TimerSet(n);PanelFor("Home");};results.Children.Add(Btn("Start "+n+" minute timer",first));return;}
 if(q.Length>0&&System.Text.RegularExpressions.Regex.IsMatch(q,@"^[\d.+*/() -]+$")){try{string answer=new System.Data.DataTable().Compute(q,"").ToString();results.Children.Add(Box(Txt("=  "+answer,20)));}catch{}}
 Heading(results,"APPS    /    RIGHT CLICK TO PIN");
 var wrap=new WrapPanel();foreach(var path in apps.Where(z=>NameOf(z).IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0)){if(first==null)first=()=>Run(path);wrap.Children.Add(AppTile(path,true));}results.Children.Add(wrap);
 if(q.Length>0){bool yt=q.StartsWith("yt "),gh=q.StartsWith("gh ");string url=yt?"https://www.youtube.com/results?search_query=":gh?"https://github.com/search?q=":"https://search.brave.com/search?q=";Action go=()=>Web(yt||gh?url+Uri.EscapeDataString(q.Substring(3)):Url(q));if(first==null||yt||gh)first=go;results.Children.Add(Btn(yt?"Search YouTube":gh?"Search GitHub":"Open / search   ↗   "+q,go));FindMore(q,results,sequence);}
 };
Border selected=null;input.TextChanged+=(s,e)=>{selected=null;draw();};input.PreviewKeyDown+=(s,e)=>{
 if(e.Key==Key.Enter){e.Handled=true;if(selected!=null&&selected.IsLoaded)((Action)selected.Tag)();else if(first!=null)first();return;}
 if(e.Key!=Key.Down&&e.Key!=Key.Up)return;e.Handled=true;var rows=Find<Border>(results).Where(z=>z.Tag is Action).ToList();if(rows.Count==0)return;int ix=rows.IndexOf(selected);
 if(selected!=null)selected.Opacity=1;selected=rows[ix<0?(e.Key==Key.Down?0:rows.Count-1):(ix+(e.Key==Key.Down?1:rows.Count-1))%rows.Count];selected.Opacity=.55;selected.BringIntoView();};input.Loaded+=(s,e)=>input.Focus();draw();
 }
  static IEnumerable<T> Find<T>(DependencyObject node) where T:DependencyObject{
 if(node is T)yield return (T)node;
 for(int j=0;j<VisualTreeHelper.GetChildrenCount(node);j++)foreach(var v in Find<T>(VisualTreeHelper.GetChild(node,j)))yield return v;
 }
 void Check(string dest){
 var log=new List<string>();var before=new List<string>(cfg);cfg.RemoveAll(z=>z.StartsWith("style=")||z.StartsWith("arctic-"));cfg.Add("style=Arctic");cfg.Add("artwork");cfg.Add("half-arc");Refresh();
 Setup();Island(true);island.UpdateLayout();log.Add("Island "+(expanded&&Find<Border>(island).Any(z=>object.Equals(z.ToolTip,"Play / Pause"))));foreach(string key in sections){Go(key);island.UpdateLayout();log.Add(key+" render "+(island.Width>450&&island.Height>100));}log.Add("Base64 "+(TransformI("Base64 decode",TransformI("Base64 encode","hello"))=="hello"));Island(false);island.Hide();cfg.Add("vertical");Refresh();log.Add("Vertical "+(Width==62));cfg.Remove("vertical");Refresh();
 log.Add("Arctic "+(Level()==56&&Math.Abs(Glass().Opacity-.56)<.001&&Sweep(3)==Math.PI));
 PanelFor("Home",true);log.Add("Artwork control "+(artwork!=null));
ClosePanel();cfg=before;Refresh();
 log.Add("Click toggle "+(MinimizeOnClick(true,true,false)&&!MinimizeOnClick(true,false,false)&&!MinimizeOnClick(true,true,true)&&!MinimizeOnClick(false,true,false)));for(int count=1;count<=8;count++){double span=Sweep(count);double gap=count<2?100:2*Radius(count)*Math.Sin(span/2/(count-1));log.Add(count+" radius "+Radius(count)+" spacing "+(gap>=84));}log.Add("Epic shortcut "+apps.Any(p=>NameOf(p).ToLower().Contains("epic game")));log.Add("Desktop and Start shortcuts "+apps.Count);log.Add("Windows index "+Indexed("notepad").Count);log.Add("Packaged entries "+packaged.Count);
 try{
 PanelFor("Windows",true);fly.UpdateLayout();Find<TextBox>(fly).First().Text="epic game";fly.UpdateLayout();log.Add("Search result Epic "+Find<TextBlock>(fly).Any(z=>z.Text.Contains("Epic Games")));PanelFor("Start",true);fly.UpdateLayout();var field=Find<TextBox>(fly).First();
 foreach(string q in new[]{"14*3","timer 10","notepad"}){
 field.Text=q;fly.UpdateLayout();string expect=q=="14*3"?"=  42":q=="timer 10"?"Start 10 minute timer":"Notepad";
 bool pass=Find<TextBlock>(fly).Any(t=>t.Text==expect);log.Add(q+" "+pass);}
 TimerSet(5);log.Add("Timer "+(end>DateTime.Now));TimerSet(0);
 PanelFor("Windows",true);fly.UpdateLayout();Find<TextBox>(fly).First().Text="nonexistent-title-cove-check-219";log.Add("Window filter rendered");
  PanelFor("Settings",true);fly.UpdateLayout();var delay=Find<Slider>(fly).Single(z=>object.Equals(z.Tag,"delay"));
 foreach(int n in new[]{1,5,10,30}){delay.Value=n;hideSince=-1;bool pass=DelaySeconds()==n&&!ShouldHide(true,0)&&!ShouldHide(true,n*1000-1)&&ShouldHide(true,n*1000)&&!ShouldHide(false,n*1000+1)&&!ShouldHide(true,n*1000+2);log.Add("Delay and reset "+n+"s "+pass);} int kTest=12;foreach(var style in new[]{"Glass","Solid","Neon","Liquid Glass"}){cfg.RemoveAll(z=>z.StartsWith("style="));cfg.Add("style="+style);sharedGlass=null;Build();PanelFor("Adjust",true);fly.UpdateLayout();log.Add(style+" rendered "+(fly.ActualHeight>100));var slider=Find<Slider>(fly).First(z=>z.Tag==null);slider.Value=kTest;log.Add(style+" live "+(Math.Abs(sharedGlass.Opacity-(100-kTest)/100.0)<0.001));kTest+=15;}
 log.Add("Running windows: "+running.Count);log.Add("Independent transparency "+(Opt("glass-opacity","")=="88"&&Opt("solid-opacity","")=="73"&&Opt("neon-opacity","")=="58"&&Opt("liquid-opacity","")=="43"));foreach(var pair in hues){var v=pair.Split('|');cfg.RemoveAll(z=>z.StartsWith("liquid-accent=")||z.StartsWith("liquid-second="));cfg.Add("liquid-accent="+v[1]);cfg.Add("liquid-second="+v[2]);Build();fly.UpdateLayout();log.Add(v[0]+" "+(Hue==ColorOf(v[1])&&Second==ColorOf(v[2])));}
 foreach(string name in new[]{"Settings","Quick","System","Home","Style","Stats","Controls","Choose color","CPU","RAM","GPU","Wi-Fi","Ethernet","Edit Controls"}){PanelFor(name,true);fly.UpdateLayout();log.Add(name+" "+(fly.ActualHeight>100));}
 foreach(var n in metrics){PanelFor("Stats",true);LaunchItem("Stats",n);fly.UpdateLayout();log.Add(n+" chart "+(page==n&&trace!=null));}foreach(var style in new[]{"Glass","Solid","Liquid Glass","Neon"}){PanelFor("Style",true);LaunchItem("Style",style);bool ok=page=="Choose color"&&fly!=null;ApplyPair("#346DED","#70EFF4");log.Add(style+" palette and close "+(ok&&fly==null));if(!Liquid){StyleChoice(null);ColorAction("Classic");ColorAction("Teal");log.Add(style+" classic "+(fly==null&&Opt(Tone("accent"),"")=="#00897B"));}PanelFor("Adjust",true);AdjustAction("Reset");log.Add(style+" reset "+(Opt(Tone("accent"),"")==""));}}catch(Exception ex){log.Add(ex.ToString());}
 File.WriteAllLines(Path.Combine(dest,"check.txt"),log);ClosePanel();Application.Current.Shutdown();
 }
 async void Diagnose(string dest){
 var log=new List<string>();try{
 Samples();Music(0);await System.Threading.Tasks.Task.Delay(2600);Samples();await System.Threading.Tasks.Task.Delay(1700);
 log.Add("Network "+rate);log.Add("GPU "+gpuVal);log.Add("Media "+(track=="Media info unavailable"?track:track=="No active player"?track:"Session found"));
 log.Add("Web suggestions test (query: github) "+(await System.Threading.Tasks.Task.Run(()=>Online("github"))).Count);
 PanelFor("Settings",true);fly.UpdateLayout();log.Add("Settings height "+fly.ActualHeight);ClosePanel();
log.Add("Taskbar untouched in test mode");
 }catch(Exception e){log.Add(e.ToString());}finally{Restore();File.WriteAllLines(Path.Combine(dest,"diagnostics.txt"),log);Application.Current.Shutdown();}}
  async void TestArc(string dest){
 var log=new List<string>();try{
 Samples();PanelFor("Controls",true);await System.Threading.Tasks.Task.Delay(2400);
 foreach(var key in new[]{"Wi-Fi","Bluetooth"})log.Add(key+" state read: "+arcLabels[key].Text);
 Samples();await System.Threading.Tasks.Task.Delay(1100);PanelFor("Stats",true);await System.Threading.Tasks.Task.Delay(800);LiveValues();
 foreach(var entry in arcLabels)log.Add(entry.Key+" "+entry.Value.Text);
 foreach(string n in arcs){
 cfg.RemoveAll(a=>a.StartsWith("slots-"+n+"="));cfg.Add("slots-"+n+"="+string.Join(",",Catalog(n).Take(8)));
 PanelFor(n,true);await System.Threading.Tasks.Task.Delay(750);
 var view=(Canvas)fly.Content;var buttons=view.Children.OfType<Border>().Take(8).ToArray();
 log.Add(n+" 8 items settled: "+(buttons.Length==8&&buttons.All(z=>Math.Abs(z.RenderTransform.Transform(new Point()).X)<.01&&Math.Abs(z.RenderTransform.Transform(new Point()).Y)<.01)));
 }
 }catch(Exception e){log.Add(e.ToString());}finally{File.WriteAllLines(Path.Combine(dest,"arctest.txt"),log);ClosePanel();Application.Current.Shutdown();}}  async void GraphTest(string dest){
 var log=new List<string>();try{
 PanelFor("Stats",true);await System.Threading.Tasks.Task.Delay(500);
 var button=((Canvas)fly.Content).Children.OfType<Border>().First(b=>object.Equals(b.ToolTip,"CPU"));
 button.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice,Environment.TickCount,MouseButton.Left){RoutedEvent=UIElement.MouseLeftButtonUpEvent});
 await System.Threading.Tasks.Task.Delay(500);
 log.Add("CPU arc routed click "+(page=="CPU"&&trace!=null));
 for(int j=0;j<11;j++){Samples();await System.Threading.Tasks.Task.Delay(1000);}
 log.Add("Real samples "+trace.Points.Count);
 var w=fly;w.UpdateLayout();var bm=new RenderTargetBitmap((int)w.ActualWidth,(int)w.ActualHeight,96,96,PixelFormats.Pbgra32);bm.Render(w);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bm));using(var stream=File.Create(Path.Combine(dest,"Live.png")))png.Save(stream);
 PanelFor("Style",true);await System.Threading.Tasks.Task.Delay(400);var style=((Canvas)fly.Content).Children.OfType<Border>().First(b=>object.Equals(b.ToolTip,"Solid"));
 style.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice,Environment.TickCount,MouseButton.Left){RoutedEvent=UIElement.MouseLeftButtonUpEvent});await System.Threading.Tasks.Task.Delay(400);log.Add("Solid routed click "+(page=="Choose color"));
 var pick=Find<Border>(fly).First(b=>object.Equals(b.ToolTip,"Rose"));pick.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice,Environment.TickCount,MouseButton.Left){RoutedEvent=UIElement.MouseLeftButtonUpEvent});await System.Threading.Tasks.Task.Delay(400);log.Add("Rose selected and closed "+(fly==null&&Opt("solid-accent","")=="#D94691"));
 }catch(Exception e){log.Add(e.ToString());}finally{File.WriteAllLines(Path.Combine(dest,"graphlog.txt"),log);ClosePanel();Application.Current.Shutdown();}} void Snapshot(string dest){Setup();foreach(var nameI in new[]{"Home","Text","Note","Controls","Settings","Music","Clipboard","Chat","Weather"}){Go(nameI);island.UpdateLayout();var shot=new RenderTargetBitmap((int)island.Width,(int)island.Height,96,96,PixelFormats.Pbgra32);shot.Render(island);var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(shot));using(var stream=File.Create(Path.Combine(dest,nameI=="Home"?"Island.png":"Island-"+nameI+".png")))enc.Save(stream);}island.Hide();int n=0;foreach(string name in new[]{"Dock","Home","Quick","Start","Windows","Settings","System","Style","Stats","Controls","Edit Stats","Choose color","Adjust","CPU"}){Window w=this;if(name!="Dock"){PanelFor(name,true);w=fly;}w.UpdateLayout();if(w==fly&&w.Content is Border)((Border)w.Content).BeginAnimation(OpacityProperty,null);if(name!="Windows"&&name!="Start"){var bm=new RenderTargetBitmap((int)w.ActualWidth,(int)w.ActualHeight,96,96,PixelFormats.Pbgra32);bm.Render(w);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bm));using(var stream=File.Create(Path.Combine(dest,name+".png")))png.Save(stream);}n++;}ClosePanel();Application.Current.Shutdown();}
 [STAThread]static void Main(string[] args){
 if(args.Length>=3&&args[0]=="--restore"){try{using(var pr=Process.GetProcessById(int.Parse(args[1])))pr.WaitForExit();}catch{}foreach(var v in args.Skip(2)){long num;if(long.TryParse(v,out num)&&Tray((IntPtr)num))ShowWindowAsync((IntPtr)num,8);}return;}
 testing=args.Length>0;arcTest=args.Length==2&&args[0]=="--arctest";bool created;var single=new System.Threading.Mutex(true,"Local\\Cove3-"+(testing?Guid.NewGuid().ToString():"Dock"),out created);if(!created){MessageBox.Show("Cove is already open.");return;}
 var app=new Application();app.Exit+=(s,e)=>Restore();try{if(File.Exists(file))foreach(var s in File.ReadAllLines(file)){if(s.StartsWith("T"))tasks.Add(s.Substring(1));else if(s.StartsWith("P")){if(File.Exists(s.Substring(1))||s.Substring(1).StartsWith("shell:AppsFolder"))pins.Add(s.Substring(1));}else cfg.Add(s);}}catch{}cfg.RemoveAll(v=>v=="quiet-drop"||v=="off:Shelf");if(cfg.Any(v=>v.StartsWith("order="))){var order=string.Join(",",Order());cfg.RemoveAll(v=>v.StartsWith("order="));cfg.Add("order="+order);}if(!File.Exists(file))cfg.Add("hide");
 if(pins.Count==0&&!File.Exists(file))pins.AddRange(defaults.Where(File.Exists));if(testing||pins.Any(z=>z.StartsWith("shell:AppsFolder")))LoadApps();
 if(!File.Exists(file)||(args.Length==2&&args[0]=="--arctic")){
 cfg.RemoveAll(z=>z.StartsWith("style=")||z.StartsWith("shape=")||z.StartsWith("arctic-")||z=="light"||z=="still");
 foreach(string z in new[]{"style=Arctic","shape=Pill","gentle","half-arc","artwork"})if(!cfg.Contains(z))cfg.Add(z);
 if(testing&&args[0]=="--arctic")args[0]="--preview";}
 if(args.Length==2&&args[0].StartsWith("--neo-")){cfg.RemoveAll(z=>z.StartsWith("style=")||z.StartsWith("shape="));cfg.Add("style=Neumorphic");cfg.Add("shape="+args[0].Substring(6));args[0]="--preview";}if(args.Length==2&&args[0]=="--liquid-light"){if(!Has("light"))cfg.Add("light");args[0]="--liquid";}
 if(args.Length==2&&args[0]=="--liquid"){cfg.RemoveAll(v=>v.StartsWith("style=")||v.StartsWith("liquid-"));cfg.Add("style=Liquid Glass");}
Repair(); foreach(var sc in F.Screen.AllScreens){var dock=new Cove(sc);docks.Add(dock);dock.Show();}if(!testing){docks[0].Setup();Save();}
 if(args.Length==2&&(args[0]=="--preview"||args[0]=="--liquid"))app.Dispatcher.BeginInvoke(new Action(()=>docks[0].Snapshot(args[1])),DispatcherPriority.ApplicationIdle);
 if(args.Length==2&&args[0]=="--check")app.Dispatcher.BeginInvoke(new Action(()=>docks[0].Check(args[1])),DispatcherPriority.ApplicationIdle);if(args.Length==2&&args[0]=="--diagnose")app.Dispatcher.BeginInvoke(new Action(()=>docks[0].Diagnose(args[1])),DispatcherPriority.ApplicationIdle);if(args.Length==2&&args[0]=="--graphs")app.Dispatcher.BeginInvoke(new Action(()=>docks[0].GraphTest(args[1])),DispatcherPriority.ApplicationIdle);if(arcTest)app.Dispatcher.BeginInvoke(new Action(()=>docks[0].TestArc(args[1])),DispatcherPriority.ApplicationIdle);ApplyTray();app.Run();GC.KeepAlive(single);
 }
 [DllImport("user32.dll")]static extern bool RegisterHotKey(IntPtr h,int id,uint mod,uint key);
 [DllImport("user32.dll")]static extern bool UnregisterHotKey(IntPtr h,int id);
 [DllImport("user32.dll")]static extern bool AddClipboardFormatListener(IntPtr h);
 [DllImport("user32.dll")]static extern bool RemoveClipboardFormatListener(IntPtr h);
 [DllImport("user32.dll")]static extern bool LockWorkStation();
 Window island;bool expanded,registered,listening;TextBlock song,timeText,focusText,clipText;
 static string clipFile=Path.Combine(folder,"clips.txt");
 List<string> clips=new List<string>();
 static void Dismiss(){if(testing)return;foreach(var d in docks){d.ClosePanel();if(d.expanded)d.Island(false);}}
 static void RevealFile(string args){Dismiss();Process.Start(explorer,args);}
 static int Zoom(){int v;return int.TryParse(Opt("zoom","13"),out v)?Math.Max(0,Math.Min(60,v)):13;}
 void HotkeysI(IntPtr h){if(testing)return;int ii=880;foreach(char ch in "IVASCR"){UnregisterHotKey(h,ii);if(!Has("no-island")&&!Has("i-nohotkeys"))RegisterHotKey(h,ii,0x4003,ch);ii++;}}
 void Setup(){
 if(testing){MakeIsland();return;}if(!Has("hud")&&hud!=null)hud.Hide();if(preview!=null)preview.Close();var h=new WindowInteropHelper(this).Handle;HotkeysI(h);
 if(registered&&!Has("hotkey")){UnregisterHotKey(h,723);registered=false;}
 if(!registered&&Has("hotkey")){registered=RegisterHotKey(h,723,0x4001,32);if(!registered){cfg.Remove("hotkey");Save();MessageBox.Show("Another app is using Alt + Space.");}}
 if(listening&&!Has("clips")){RemoveClipboardFormatListener(h);listening=false;clips.Clear();}
 if(!listening&&Has("clips")){listening=AddClipboardFormatListener(h);try{clips=File.ReadLines(clipFile).Take(20).Select(z=>Encoding.UTF8.GetString(Convert.FromBase64String(z))).ToList();}catch{}}
 if(Has("no-island")){if(island!=null)island.Hide();expanded=false;sources=null;musicGeneration++;return;}
 MakeIsland();}
 void MakeIsland(){if(island==null){island=new Window{Owner=this,Title="Cove Island",Topmost=true,ShowInTaskbar=false,WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,ResizeMode=ResizeMode.NoResize,ShowActivated=false};
island.Deactivated+=(s,e)=>{if(!testing&&expanded&&!dialog&&!pinned)Island(false);};
 island.MouseEnter+=async(s,e)=>{int id=++hoverId;if(testing||expanded||Has("i-hover")||Has("i-through"))return;await System.Threading.Tasks.Task.Delay(380);if(id==hoverId&&island.IsMouseOver&&!expanded)Island(true);};
 island.MouseLeave+=async(s,e)=>{int id=++hoverId;await System.Threading.Tasks.Task.Delay(650);if(!testing&&id==hoverId&&expanded&&!pinned&&!island.IsMouseOver&&!island.IsKeyboardFocusWithin&&!dialog)Island(false);};
 island.MouseWheel+=(s,e)=>{if(!expanded){Media((byte)(e.Delta>0?175:174));e.Handled=true;}};island.KeyDown+=(s,e)=>{if(e.Key==Key.Escape){pinned=false;Island(false);}};}
 Island(false);}
 void SaveClips(){try{Directory.CreateDirectory(folder);File.WriteAllLines(clipFile,clips.Select(z=>Convert.ToBase64String(Encoding.UTF8.GetBytes(z))));}catch{}if(clipText!=null)clipText.Text=clips.FirstOrDefault()??"No copied text";}
 void ReadClip(){try{if(!Clipboard.ContainsText())return;string v=Clipboard.GetText();if(v.Length==0||v.Length>65536)return;clips.Remove(v);clips.Insert(0,v);clips=clips.Take(20).ToList();SaveClips();}catch{}}
 void CopyLatest(){try{if(clips.Count>0)Clipboard.SetText(clips[0]);}catch{}}

 string section="Home",draft="",noteName="Note",forecast="",temperature="";
 bool pinned,overEdge;int hoverId;IntPtr priorTarget;
 static double elapsedSong,lengthSong;static bool activeSong;static string mediaKey,artistText,titleText;
 TextBlock artistLine,startLine,endLine,playGlyph,statLine,warningLine;
 Border artTile;Image haze;System.Windows.Shapes.Rectangle seekBar;
 
 bool fullI;bool wasDone;
 DateTime bannerUntil;string banner="";TextBlock notice;
 static bool SystemLightI(){if(testing)return false;try{return Convert.ToInt32(Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",1))!=0;}catch{return false;}}
 static bool systemLight;
 [DllImport("user32.dll")]static extern bool SetWindowDisplayAffinity(IntPtr h,uint mode);
 [DllImport("user32.dll",EntryPoint="SetWindowLongW")]static extern int SetStyleI(IntPtr h,int index,int value);
 void CharacterI(Panel row){
 if(Has("i-eyes")){var pair=Row();pair.Margin=new Thickness(9,0,0,0);
 for(int i=0;i<2;i++){var look=new TranslateTransform();var pupil=new Border{Width=5,Height=6,CornerRadius=new CornerRadius(4),Background=Face,RenderTransform=look};
 var eye=new Border{Width=12,Height=15,CornerRadius=new CornerRadius(7),Background=Fore,Child=pupil,Margin=new Thickness(1)};
 if(MotionI()){var blink=new ScaleTransform();eye.RenderTransformOrigin=new Point(.5,.5);eye.RenderTransform=blink;
 var anim=new DoubleAnimationUsingKeyFrames{RepeatBehavior=RepeatBehavior.Forever};foreach(var v in new[]{new[]{0,1},new[]{3900,1},new[]{4000,0},new[]{4100,1}})anim.KeyFrames.Add(new LinearDoubleKeyFrame(v[1],KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(v[0]))));blink.BeginAnimation(ScaleTransform.ScaleYProperty,anim);
 eye.Loaded+=(s,e)=>{var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(125)};timer.Tick+=(a,b)=>{if(!eye.IsVisible)return;var p=F.Cursor.Position;var pt=eye.PointFromScreen(new Point(p.X,p.Y));look.X=Math.Max(-3,Math.Min(3,pt.X/60));look.Y=Math.Max(-3,Math.Min(3,pt.Y/80));};eye.Unloaded+=(a,b)=>timer.Stop();timer.Start();};}
 pair.Children.Add(eye);}row.Children.Add(pair);}
 if(Has("i-snow"))row.Children.Add(LabelI("  ❄",16));}
 void DecorI(Grid layer){
 if(!Has("i-snow"))return;
 var lights=new UniformGrid{Rows=1,Height=9,Margin=new Thickness(18,0,18,2),VerticalAlignment=VerticalAlignment.Bottom,IsHitTestVisible=false};
 for(int i=0;i<(expanded?28:12);i++){var dot=new Border{CornerRadius=new CornerRadius(4),Height=4,Width=4,Background=B(new[]{"#FF8175","#FFDB6B","#91DAFD","#84F5AC"}[i%4])};
 if(MotionI())dot.BeginAnimation(OpacityProperty,new DoubleAnimation(.3,1,TimeSpan.FromMilliseconds(650+i%4*180)){AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever});lights.Children.Add(dot);}layer.Children.Add(lights);}
 void RemindI(StackPanel panel){
 var field=EditorI("",34);field.ToolTip="Reminder text";panel.Children.Add(CardI(field));
 var actions=Row();foreach(int m in new[]{5,15,60})actions.Children.Add(KeyI("+"+m+"m",()=>{if(string.IsNullOrWhiteSpace(field.Text))return;StoreI("remind",DateTime.UtcNow.AddMinutes(m).Ticks+"|"+Convert.ToBase64String(Encoding.UTF8.GetBytes(field.Text)));Go("Note");},"",31));panel.Children.Add(actions);
 var parts=Opt("i-remind","").Split('|');long ticks;if(parts.Length==2&&long.TryParse(parts[0],out ticks)&&ticks>0&&ticks<DateTime.MaxValue.Ticks)panel.Children.Add(KeyI("Cancel alert   "+new DateTime(ticks,DateTimeKind.Utc).ToLocalTime().ToString("HH:mm"),()=>{StoreI("remind","");Go("Note");}));}
 void AlertI(){
 if(done&&!wasDone){banner="Time’s up";bannerUntil=DateTime.Now.AddSeconds(12);}wasDone=done;
 var parts=Opt("i-remind","").Split('|');long ticks;if(parts.Length==2&&long.TryParse(parts[0],out ticks)&&ticks<=DateTime.UtcNow.Ticks){
 try{banner=Encoding.UTF8.GetString(Convert.FromBase64String(parts[1]));bannerUntil=DateTime.Now.AddSeconds(15);System.Media.SystemSounds.Asterisk.Play();}catch{}StoreI("remind","");}
 if(notice!=null){notice.Text=banner;notice.Visibility=bannerUntil>DateTime.Now?Visibility.Visible:Visibility.Collapsed;}}

 static bool Pale{get{return Opt("i-theme","Dark")=="Light"||(Opt("i-theme","Dark")=="System"&&systemLight);}}
 static Brush Face{get{return Pale?B("#F8F8FA"):Brushes.Black;}}
 static Brush TileI{get{return Pale?B("#EAEAEE"):B("#101010");}}
 static Brush Fore{get{return Pale?B("#141418"):Brushes.White;}}
 static Brush Pink{get{return Tint("i-color","#CF5073");}}
 static TextBlock LabelI(string v,double size=13,bool faded=false){var t=Txt(v,size);t.Foreground=faded?B(Pale?"#606065":"#A4A4AA"):Fore;t.FontWeight=faded?FontWeights.Normal:FontWeights.SemiBold;return t;}
 static Border CardI(UIElement u,double radius=14){return new Border{Background=TileI,Child=u,CornerRadius=new CornerRadius(radius),Margin=new Thickness(3),Padding=new Thickness(9)};}
 static Border KeyI(string title,Action act,string icon="",double height=36,bool selected=false){
 var row=Row();row.HorizontalAlignment=HorizontalAlignment.Center;
 if(icon!=""){var symbol=LabelI(icon,15,!selected);symbol.FontFamily=new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets");symbol.Margin=new Thickness(0,0,title==""?0:8,0);row.Children.Add(symbol);}
 if(title!="")row.Children.Add(LabelI(title=="Record screen"?"Record\nscreen":title,12));
 var b=CardI(row,Math.Min(17,height/4));b.Height=height;b.Padding=new Thickness(9,0,9,0);b.Focusable=true;b.Cursor=Cursors.Hand;b.Tag=act;
 var normal=selected?B(Pale?"#D3D4DA":"#242424"):TileI;b.Background=normal;
 b.MouseEnter+=(s,e)=>b.Background=B(Pale?"#D8D8DF":"#303034");b.MouseLeave+=(s,e)=>b.Background=normal;
 b.MouseLeftButtonUp+=(s,e)=>{e.Handled=true;act();};b.KeyDown+=(s,e)=>{if(e.Key==Key.Enter||e.Key==Key.Space){e.Handled=true;act();}};return b;}
 static int NumberI(string k,int def,int min,int max){int n;return int.TryParse(Opt("i-"+k,""),out n)?Math.Max(min,Math.Min(max,n)):def;}
 static void StoreI(string k,string value){cfg.RemoveAll(z=>z.StartsWith("i-"+k+"="));cfg.Add("i-"+k+"="+value);Save();}
 void Go(string key){section=key;Island(true);}
 static readonly string[] sections={"Home","Clipboard","Text","Chat","Note","Weather","Controls","Music","Settings"};
 static readonly string[] glyphs={"\uE80F","\uE77F","\uE8D2","\uE8BD","\uE70B","\uE753","\uE9E9","\uE8D6","\uE713"};
 void Island(bool open){
 if(island==null||(!testing&&Has("no-island")))return;systemLight=SystemLightI();
 if(open&&!expanded){var h=GetForegroundWindow();int process;GetWindowThreadProcessId(h,out process);if(process!=own)priorTarget=h;}
 bool animate=open&&!expanded;expanded=open;musicGeneration++;clipText=null;sources=null;labels.Clear();hoverId++;
 song=artistLine=startLine=endLine=playGlyph=statLine=warningLine=null;artTile=null;seekBar=null;haze=null;
 var p=new StackPanel();timeText=LabelI("",14);focusText=LabelI("",13);focusText.Foreground=Pink;
 var bar=new DockPanel{Height=open?40:32};p.Children.Add(bar);
 if(open){
 var pin=KeyI("",()=>{pinned=!pinned;Island(true);},pinned?"\uE77A":"\uE718",32,pinned);pin.ToolTip=pinned?"Unpin":"Keep open";DockPanel.SetDock(pin,Dock.Right);bar.Children.Add(pin);
 var close=KeyI("",()=>{pinned=false;Island(false);},"\uE70D",32);close.ToolTip="Collapse";DockPanel.SetDock(close,Dock.Right);bar.Children.Add(close);
 var tabs=Row();bar.Children.Add(tabs);
 for(int i=0;i<sections.Length;i++){var name=sections[i];if(Has("omit-"+name)&&section!=name)continue;bool sel=name==section;
 var key=KeyI(sel?name:"",()=>Go(name),glyphs[i],32,sel);key.ToolTip=name;key.CornerRadius=new CornerRadius(17);if(!sel)key.Background=Face;tabs.Children.Add(key);}
 var content=new StackPanel{Margin=new Thickness(0,7,0,0)};
 if(section=="Home")PlayerHome(content);else if(section=="Music"){PlayerSource(content);MusicSearch(content);}
 else if(section=="Controls")ControlTab(content);else if(section=="Text")TextTab(content);else if(section=="Clipboard")HistoryTab(content);
 else if(section=="Note")NotesTab(content);else if(section=="Chat")ChatTab(content);else if(section=="Weather")WeatherTab(content);else IslandOptions(content);
 p.Children.Add(new ScrollViewer{Content=content,VerticalScrollBarVisibility=ScrollBarVisibility.Hidden,MinHeight=section=="Weather"||section=="Music"||section=="Clipboard"?330:0,MaxHeight=440});
 }else{
 section="Home";song=LabelI("",12);song.Margin=new Thickness(12,0,10,0);DockPanel.SetDock(focusText,Dock.Right);bar.Children.Add(focusText);bar.Children.Add(timeText);CharacterI(bar);bar.Children.Add(song);}
 var card=new Border{Child=p,Width=open?680:Has("i-wide")?420:292,Padding=open?new Thickness(13,9,13,16):new Thickness(18,2,18,2),CornerRadius=new CornerRadius(0,0,open?30:19,open?30:19),Background=Face,Opacity=NumberI(open?"open":"fold",100,25,100)/100.0};
 if(!open){card.Cursor=Cursors.Hand;card.MouseLeftButtonUp+=(s,e)=>Island(true);}
 var layer=new Grid();layer.Children.Add(card);
 if(!Has("i-flat")){var wave=new System.Windows.Shapes.Path{Stroke=Pink,StrokeThickness=1.55,Data=Geometry.Parse("M0,0 Q12,-3 24,0 T48,0 T72,0 T96,0 T120,0 T144,0 T168,0 T192,0 T216,0 T240,0 T264,0 T288,0 T312,0 T336,0 T360,0 T384,0"),Stretch=Stretch.Fill,VerticalAlignment=VerticalAlignment.Bottom,Height=5,Margin=new Thickness(36,0,36,-2),IsHitTestVisible=false};
 layer.Children.Add(wave);if(MotionI()){var tug=new TranslateTransform();wave.RenderTransform=tug;layer.MouseMove+=(s,e)=>{var pt=e.GetPosition(layer);tug.X=(pt.X/layer.ActualWidth-.5)*26;tug.Y=Math.Max(0,4*(1-(layer.ActualHeight-pt.Y)/55));};layer.MouseLeave+=(s,e)=>{tug.X=tug.Y=0;};}if(MotionI()&&(open||activeSong)){var rhythm=new DoubleAnimation(3,activeSong?11:6,TimeSpan.FromMilliseconds(activeSong?360:1500)){AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever,EasingFunction=new SineEase()};wave.BeginAnimation(HeightProperty,rhythm);}}
 DecorI(layer);notice=LabelI("",13);notice.Visibility=Visibility.Collapsed;notice.Background=Pink;notice.VerticalAlignment=VerticalAlignment.Bottom;notice.HorizontalAlignment=HorizontalAlignment.Center;layer.Children.Add(notice);var shell=new Border{Child=layer,Padding=new Thickness(0,0,0,7)};
 var monitor=F.Screen.AllScreens[NumberI("monitor",0,0,F.Screen.AllScreens.Length-1)].WorkingArea;
 var dpi=PresentationSource.FromVisual(this).CompositionTarget.TransformFromDevice;
 double scale=Math.Min(NumberI("size",100,80,200)/100.0,Math.Min(monitor.Width*dpi.M11/card.Width,(monitor.Height*dpi.M22-78)/520));
 shell.LayoutTransform=new ScaleTransform(scale,scale);shell.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
 var desired=shell.DesiredSize;island.Width=Math.Ceiling(desired.Width);island.Height=Math.Ceiling(desired.Height);island.Content=shell;
 island.Left=monitor.X*dpi.M11+(monitor.Width*dpi.M11-island.Width)*NumberI("position",50,0,100)/100.0;
 island.Top=monitor.Y*dpi.M22+(Has("top")&&!Has("vertical")?62:0);
 if(!island.IsVisible)island.Show();if(!testing){var iw=new WindowInteropHelper(island).Handle;int flags=Styles(iw,-20);SetStyleI(iw,-20,!open&&Has("i-through")?flags|32:flags&~32);SetWindowDisplayAffinity(iw,Has("i-visible")?0u:17u);}IslandText();
 if(animate&&MotionI()){var t=new ScaleTransform();shell.RenderTransformOrigin=new Point(.5,0);shell.RenderTransform=t;var ease=new BackEase{Amplitude=.22,EasingMode=EasingMode.EaseOut};t.BeginAnimation(ScaleTransform.ScaleXProperty,new DoubleAnimation(.52,1,TimeSpan.FromMilliseconds(265)){EasingFunction=ease});t.BeginAnimation(ScaleTransform.ScaleYProperty,new DoubleAnimation(.14,1,TimeSpan.FromMilliseconds(300)){EasingFunction=ease});}
 if(open&&!testing)Music(0);}
 static bool MotionI(){return !testing&&!Has("still")&&SystemParameters.ClientAreaAnimation;}
 static string Stamp(double n){return TimeSpan.FromSeconds(Math.Max(0,n)).ToString(n>=3600?@"h\:mm\:ss":@"m\:ss");}
 void IslandText(){if(island==null||timeText==null)return;var now=DateTime.Now;timeText.Text=now.ToString(Has("i-seconds")?"HH:mm:ss":"HH:mm");
 var power=F.SystemInformation.PowerStatus.BatteryLifePercent;
 focusText.Text=done?"Time’s up":end>now?Stamp((end-now).TotalSeconds):paused.TotalSeconds>0?Stamp(paused.TotalSeconds):power>=0&&power<=1?Math.Round(power*100)+"%":"";
 if(!expanded){song.Text=activeSong&&mediaKey==track?titleText:temperature!=""?temperature:Has("i-stats")?cpu.Text+"  "+ram.Text:now.ToString("ddd, MMM d");song.ToolTip=track;}
 else if(artTile!=null){bool valid=track==mediaKey;var img=coverKey==track?cover:null;
 if(haze.Source!=img){haze.Source=img;artTile.Background=img==null?Gem(ColorOf("#FF7549"),ColorOf("#582072")):(Brush)new ImageBrush(img){Stretch=Stretch.UniformToFill};artTile.Child=img==null?LabelI("♫",26):null;}
 song.Text=valid?titleText:track;artistLine.Text=valid?artistText:"Select a player in Music";playGlyph.Text=activeSong&&valid?"Ⅱ":"▶";
 startLine.Text=Stamp(valid?elapsedSong:0);endLine.Text=Stamp(valid?lengthSong:0);seekBar.Width=valid&&lengthSong>0?Math.Min(380,380*elapsedSong/lengthSong):0;}
 if(statLine!=null)statLine.Text=cpu.Text+"      "+ram.Text+"      "+gpu.Text+"      "+net.Text;
 if(warningLine!=null)warningLine.Text=done||end>now||paused.TotalSeconds>0?focusText.Text:"25:00";}
 void PlayerSource(StackPanel p){
   sources=new ComboBox{Height=30,Margin=new Thickness(6,6,6,2),Padding=new Thickness(7,4,7,4),ToolTip="Select a player or browser session"};
  sources.Items.Add(choice);sources.SelectedIndex=0;sources.SelectionChanged+=(s,e)=>{if(!changing&&sources.SelectedItem!=null){choice=sources.SelectedItem.ToString();Music(0);}};p.Children.Add(sources);}
 void PlayerHome(StackPanel p){
 var row=Row();p.Children.Add(row);
 if(!Has("i-player")){
 var left=new StackPanel{Width=Has("i-tools")?654:418};row.Children.Add(left);
 var frame=new Grid{Height=216,ClipToBounds=true};haze=new Image{Height=134,VerticalAlignment=VerticalAlignment.Top,Opacity=.53,Stretch=Stretch.UniformToFill,Effect=new System.Windows.Media.Effects.BlurEffect{Radius=49}};frame.Children.Add(haze);
 artTile=new Border{Width=96,Height=96,CornerRadius=new CornerRadius(15),VerticalAlignment=VerticalAlignment.Top,Margin=new Thickness(0,10,0,0),Background=Gem(ColorOf("#FF7549"),ColorOf("#582072")),Child=new TextBlock{Text="♫",Foreground=Brushes.White,FontSize=36,VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center}};frame.Children.Add(artTile);
 song=LabelI("",16);artistLine=LabelI("",13,true);song.TextAlignment=artistLine.TextAlignment=TextAlignment.Center;song.VerticalAlignment=artistLine.VerticalAlignment=VerticalAlignment.Top;song.Margin=new Thickness(12,113,12,0);artistLine.Margin=new Thickness(12,135,12,0);frame.Children.Add(song);frame.Children.Add(artistLine);
 var rail=new Border{Width=380,Height=4,Background=B("#443F4146"),VerticalAlignment=VerticalAlignment.Top,Margin=new Thickness(0,165,0,0)};seekBar=new System.Windows.Shapes.Rectangle{Fill=Pink,HorizontalAlignment=HorizontalAlignment.Left,Width=0};rail.Child=seekBar;frame.Children.Add(rail);
 var transport=Row();transport.VerticalAlignment=VerticalAlignment.Bottom;transport.HorizontalAlignment=HorizontalAlignment.Center;transport.Children.Add(KeyI("",()=>Music(177),"\uE892"));
 var play=KeyI("Play / Pause",()=>Music(179));play.ToolTip="Play / Pause";playGlyph=LabelI("▶",15);playGlyph.Foreground=Face;playGlyph.HorizontalAlignment=HorizontalAlignment.Center;play.Child=playGlyph;play.Width=36;play.Background=Fore;play.MouseLeave+=(s,e)=>play.Background=Fore;play.CornerRadius=new CornerRadius(18);transport.Children.Add(play);
 transport.Children.Add(KeyI("",()=>Music(176),"\uE893"));frame.Children.Add(transport);startLine=LabelI("",11,true);endLine=LabelI("",11,true);
 foreach(var t in new[]{startLine,endLine}){t.VerticalAlignment=VerticalAlignment.Bottom;t.Margin=new Thickness(15,0,15,12);t.HorizontalAlignment=t==startLine?HorizontalAlignment.Left:HorizontalAlignment.Right;frame.Children.Add(t);}
 var main=CardI(frame,16);main.Padding=new Thickness(0);left.Children.Add(main);
 var vol=Row();vol.Children.Add(KeyI("",()=>Media(173),"\uE767",32));var level=new StackPanel{Width=220};Sound(level);vol.Children.Add(level);vol.Children.Add(KeyI("Mixer",()=>Run("ms-settings:apps-volume"),"\uE9E9",32));vol.Children.Add(KeyI("Output",()=>Run("ms-settings:sound"),"",32));var box=CardI(vol);box.Padding=new Thickness(1);left.Children.Add(box);}
 if(!Has("i-tools")){var grid=new UniformGrid{Columns=Has("i-player")?4:2,Width=Has("i-player")?654:236};row.Children.Add(grid);
 foreach(var v in new[]{"Area|E722","Full screen|E7F4","Screen text|E8D2","QR code|ED14","Color picker|EF3C","Plain text|E77F","Record screen|E714","Command|E721"}){var a=v.Split('|');grid.Children.Add(KeyI(a[0],()=>ToolI(a[0]),char.ConvertFromUtf32(Convert.ToInt32(a[1],16)),60));}}
 if(!Has("i-launch")){var icons=Row();foreach(var path in pins.Take(10)){var icon=AppTile(path,false);icon.Width=46;icon.Height=40;icons.Children.Add(icon);}icons.Children.Add(KeyI("",()=>{Island(false);PanelFor("Start");},"\uE710",38));var tile=CardI(icons);tile.Padding=new Thickness(4);p.Children.Add(tile);}}

 static void CopyI(string text){if(testing||string.IsNullOrEmpty(text))return;try{Clipboard.SetText(text);}catch{MessageBox.Show("Clipboard is busy.");}}
 static TextBox EditorI(string text,int height){return new TextBox{Text=text,Height=height,Padding=new Thickness(12),Background=Brushes.Transparent,Foreground=Fore,CaretBrush=Fore,BorderThickness=new Thickness(0),TextWrapping=TextWrapping.Wrap,AcceptsReturn=height>48,FontSize=14,VerticalScrollBarVisibility=ScrollBarVisibility.Hidden,MaxLength=64000};}
 static void KeysI(params byte[] keys){if(testing)return;foreach(byte k in keys)keybd_event(k,0,0,UIntPtr.Zero);foreach(byte k in keys.Reverse())keybd_event(k,0,2,UIntPtr.Zero);}
 async void PasteI(string text){if(testing||text=="")return;CopyI(text);Island(false);if(priorTarget==IntPtr.Zero)return;SetForegroundWindow(priorTarget);await System.Threading.Tasks.Task.Delay(130);try{if(GetForegroundWindow()==priorTarget&&Clipboard.ContainsText()&&Clipboard.GetText()==text)KeysI(17,86);}catch{}}
 async void ToolI(string action){if(testing)return;
 if(action=="Command"){Island(false);PanelFor("Windows");return;}
 if(action=="QR code"||action=="Screen text"){MessageBox.Show(action=="QR code"?"Capture the QR code, then select Text actions in Snipping Tool.":"Capture an area, then select Text actions in Snipping Tool.","Cove");}
 Island(false);await System.Threading.Tasks.Task.Delay(200);
 try{switch(action){case "Plain text":PasteI(Clipboard.GetText());break;
 case "Full screen":Clipboard.SetImage(ScreenImage());break;
 case "Color picker":PickPixel();break;
 case "Record screen":KeysI(91,16,82);break;
 case "Dictate":KeysI(91,72);break;
 default:KeysI(91,16,83);break;}}catch(Exception ex){MessageBox.Show(ex.Message,"Cove");}}
 static BitmapSource ScreenImage(){var a=F.SystemInformation.VirtualScreen;using(var bmp=new D.Bitmap(a.Width,a.Height)){using(var g=D.Graphics.FromImage(bmp))g.CopyFromScreen(a.Location,D.Point.Empty,a.Size);var h=bmp.GetHbitmap();try{var img=Imaging.CreateBitmapSourceFromHBitmap(h,IntPtr.Zero,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());img.Freeze();return img;}finally{FreeBitmap(h);}}}
 void PickPixel(){var img=ScreenImage();var a=F.SystemInformation.VirtualScreen;var m=PresentationSource.FromVisual(this).CompositionTarget.TransformFromDevice;
 var w=new Window{WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,Topmost=true,ShowInTaskbar=false,Left=a.Left*m.M11,Top=a.Top*m.M22,Width=a.Width*m.M11,Height=a.Height*m.M22,Cursor=Cursors.Cross,Content=new Image{Source=img,Stretch=Stretch.Fill}};
 w.KeyDown+=(s,e)=>{if(e.Key==Key.Escape)w.Close();};w.MouseDown+=(s,e)=>{var pt=e.GetPosition(w);var pixel=new byte[4];img.CopyPixels(new Int32Rect((int)(pt.X*img.PixelWidth/w.ActualWidth),(int)(pt.Y*img.PixelHeight/w.ActualHeight),1,1),pixel,4,0);w.Close();CopyI(string.Format("#{0:X2}{1:X2}{2:X2}",pixel[2],pixel[1],pixel[0]));};w.Show();w.Activate();}
 void HistoryTab(StackPanel p){
 if(!Has("clips")||testing){p.Children.Add(LabelI("Local text history is off. Saved entries are not encrypted."));p.Children.Add(KeyI("Enable clipboard history",()=>Toggle("clips")));return;}
 var search=EditorI("",36);p.Children.Add(CardI(search));var list=new StackPanel();p.Children.Add(list);
 Action draw=()=>{list.Children.Clear();foreach(var entry in clips.Where(c=>c.IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0)){var row=new DockPanel();
 var del=KeyI("×",()=>{clips.Remove(entry);SaveClips();Go("Clipboard");});var copy=KeyI("Copy",()=>CopyI(entry));foreach(var b in new[]{del,copy}){DockPanel.SetDock(b,Dock.Right);row.Children.Add(b);}
 var paste=KeyI("",()=>PasteI(entry));paste.Child=LabelI(entry.Replace("\n"," "));paste.ToolTip="Paste into previous window";row.Children.Add(paste);list.Children.Add(row);}};
 search.TextChanged+=(s,e)=>draw();draw();p.Children.Add(KeyI("Clear history",()=>{clips.Clear();SaveClips();Go("Clipboard");}));}
 static string TransformI(string key,string v){
 switch(key){case "UPPER":return v.ToUpperInvariant();case "lower":return v.ToLowerInvariant();
 case "Title Case":return System.Globalization.CultureInfo.GetCultureInfo("en-US").TextInfo.ToTitleCase(v.ToLowerInvariant());
 case "Sentence":return System.Text.RegularExpressions.Regex.Replace(v.ToLowerInvariant(),@"(^|[.!?]\s+)\p{L}",m=>m.Value.ToUpperInvariant());
 case "Join lines":return System.Text.RegularExpressions.Regex.Replace(v,@"\s*[\r\n]+\s*"," ");case "Extra spaces":return System.Text.RegularExpressions.Regex.Replace(v,@"[ \t]+"," ").Trim();
 case "Base64 encode":return Convert.ToBase64String(Encoding.UTF8.GetBytes(v));case "Base64 decode":return Encoding.UTF8.GetString(Convert.FromBase64String(v));
 case "URL encode":return Uri.EscapeDataString(v);case "URL decode":return Uri.UnescapeDataString(v);
 case "Layout":var a="qwertyuiop[]asdfghjkl;'zxcvbnm,.";var b="йцукенгшщзхъфывапролджэячсмитьбю";if(v.Any(c=>b.Contains(char.ToLowerInvariant(c)))){var temp=a;a=b;b=temp;}return new string(v.Select(c=>{int j=a.IndexOf(char.ToLowerInvariant(c));return j<0?c:char.IsUpper(c)?char.ToUpperInvariant(b[j]):b[j];}).ToArray());
 case "Translit":var letters="абвгдеёжзийклмнопрстуфхцчшщъыьэюя";var map="a b v g d e yo zh z i y k l m n o p r s t u f kh ts ch sh shch  y  e yu ya".Split(' ');return string.Concat(v.Select(c=>{int j=letters.IndexOf(char.ToLowerInvariant(c));return j<0?c.ToString():char.IsUpper(c)?map[j].ToUpperInvariant():map[j];}));
 default:var json=new System.Web.Script.Serialization.JavaScriptSerializer();var raw=json.Serialize(json.DeserializeObject(v));if(key=="JSON minify")return raw;
 var sb=new StringBuilder();int depth=0;bool quoted=false;for(int i=0;i<raw.Length;i++){char c=raw[i];if(c=='\\'&&quoted){sb.Append(c).Append(raw[++i]);continue;}if(c=='"')quoted=!quoted;if(!quoted&&(c==']'||c=='}'))sb.AppendLine().Append(' ',2*--depth);sb.Append(c);if(!quoted&&(c==','||c=='{'||c=='[')){if(c!=',')depth++;sb.AppendLine().Append(' ',2*depth);}}return sb.ToString();}}
 void TextTab(StackPanel p){var row=Row();var left=new StackPanel{Width=382};var field=EditorI(draft,218);left.Children.Add(CardI(field));var count=LabelI("",12,true);left.Children.Add(count);
 Action update=()=>{draft=field.Text;count.Text="   "+draft.Length+" chars     "+System.Text.RegularExpressions.Regex.Matches(draft,@"\S+").Count+" words     "+draft.Split('\n').Length+" lines";};field.TextChanged+=(s,e)=>update();update();row.Children.Add(left);
 var grid=new UniformGrid{Columns=2,Width=272};foreach(string k in new[]{"Layout","UPPER","lower","Title Case","Sentence","Translit","Join lines","Extra spaces","JSON pretty","JSON minify","Base64 encode","Base64 decode","URL encode","URL decode","Undo","Copy"}){
 grid.Children.Add(KeyI(k,()=>{try{if(k=="Copy")CopyI(field.Text);else if(k=="Undo")field.Undo();else{field.SelectAll();field.SelectedText=TransformI(k,field.Text);}}catch{count.Text="Invalid input for "+k;}}, "",30));}row.Children.Add(grid);p.Children.Add(row);}
 static TimeSpan paused;static string notePath(string n){return Path.Combine(folder,"island-"+n+".txt");}
 void NotesTab(StackPanel p){var row=Row();var left=new StackPanel{Width=408};var tabs=Row();foreach(var k in new[]{"Note","Ideas","Shopping"})tabs.Children.Add(KeyI(k,()=>{noteName=k;Go("Note");},"",32,k==noteName));left.Children.Add(tabs);
 string path=notePath(noteName);var editor=EditorI(!testing&&File.Exists(path)?File.ReadAllText(path):"",210);
 var status=LabelI("   Saved locally",12,true);editor.TextChanged+=(s,e)=>{if(testing)return;try{Directory.CreateDirectory(folder);File.WriteAllText(path,editor.Text);status.Text="   Saved locally";}catch{status.Text="   Could not save. Copy your note.";}};left.Children.Add(CardI(editor));left.Children.Add(status);row.Children.Add(left);
 var right=new StackPanel{Width=222};warningLine=LabelI("",26);warningLine.HorizontalAlignment=HorizontalAlignment.Center;right.Children.Add(new Border{Width=104,Height=104,BorderThickness=new Thickness(6),BorderBrush=B("#FFA500"),CornerRadius=new CornerRadius(52),Child=warningLine});
 var times=new UniformGrid{Columns=2};foreach(int n in new[]{5,15,25,0})times.Children.Add(KeyI(n==0?"Reset":n+" min",()=>TimerSet(n),"",32));right.Children.Add(times);
 right.Children.Add(KeyI("Pause / Resume",()=>{if(end>DateTime.Now){paused=end-DateTime.Now;end=DateTime.MinValue;}else if(paused.TotalSeconds>0){end=DateTime.Now+paused;paused=TimeSpan.Zero;}IslandText();}));
 right.Children.Add(KeyI("+1 minute",()=>{if(paused.TotalSeconds>0)paused+=TimeSpan.FromMinutes(1);else if(end>DateTime.Now)end=end.AddMinutes(1);else TimerSet(1);}));
 right.Children.Add(LabelI("   Remind me",13));RemindI(right);row.Children.Add(CardI(right));p.Children.Add(row);}
 void ChatTab(StackPanel p){p.Children.Add(LabelI("  Open a chat in your browser",17));var row=new UniformGrid{Columns=3};foreach(var entry in new[]{"ChatGPT|https://chatgpt.com/","Gemini|https://gemini.google.com/","DeepSeek|https://chat.deepseek.com/"}){var v=entry.Split('|');row.Children.Add(KeyI(v[0],()=>Web(v[1]),"\uE8BD",92));}p.Children.Add(row);}
 void ControlTab(StackPanel p){
 var grid=new UniformGrid{Columns=4};foreach(var key in new[]{"Wi-Fi","Bluetooth"}){var btn=KeyI("",()=>RadioAction(key,true),"",90);var stack=new StackPanel{VerticalAlignment=VerticalAlignment.Center};stack.Children.Add(LabelI(key,15));var state=LabelI("Settings",12,true);arcLabels[key]=state;stack.Children.Add(state);btn.Child=stack;btn.ToolTip="Right click for settings";btn.MouseRightButtonUp+=(s,e)=>Run(RadioUri(key));grid.Children.Add(btn);if(!testing)RadioAction(key,false);}
 grid.Children.Add(KeyI(Pale?"Light theme":"Dark theme",()=>{StoreI("theme",Pale?"Dark":"Light");Go("Controls");},"\uE706",90));grid.Children.Add(KeyI("Battery",()=>Run("ms-settings:batterysaver"),"\uE83F",90));p.Children.Add(grid);
 statLine=LabelI("",14);p.Children.Add(CardI(statLine));var next=new UniformGrid{Columns=4};
 foreach(var item in new[]{"Lock","Sleep","Restart","Shut down"})next.Children.Add(KeyI(item,()=>{if(testing||MessageBox.Show(item+" this PC? Save your work first.","Cove",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;if(item=="Lock")LockWorkStation();else if(item=="Sleep")F.Application.SetSuspendState(F.PowerState.Suspend,false,false);else Process.Start("shutdown.exe",item=="Restart"?"/r /t 0":"/s /t 0");},"",64));p.Children.Add(next);
 var more=new UniformGrid{Columns=3};more.Children.Add(KeyI("Brightness",()=>Run("ms-settings:display")));more.Children.Add(KeyI("Dictation",()=>ToolI("Dictate")));more.Children.Add(KeyI("More controls",()=>{Island(false);PanelFor("Controls");}));p.Children.Add(more);}

 static Dictionary<string,object> FetchI(string url){var r=(System.Net.HttpWebRequest)System.Net.WebRequest.Create(url);r.Timeout=7000;r.ReadWriteTimeout=7000;using(var response=r.GetResponse())using(var reader=new StreamReader(response.GetResponseStream()))return new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Dictionary<string,object>>(reader.ReadToEnd());}
 static string ForecastI(string q){
 var cities=FetchI("https://geocoding-api.open-meteo.com/v1/search?count=1&language=en&name="+Uri.EscapeDataString(q));
 var place=(Dictionary<string,object>)((System.Collections.IList)cities["results"])[0];
 var data=FetchI(string.Format(System.Globalization.CultureInfo.InvariantCulture,"https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&current=temperature_2m,relative_humidity_2m,wind_speed_10m,pressure_msl&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max,uv_index_max&timezone=auto",place["latitude"],place["longitude"]));
 var now=(Dictionary<string,object>)data["current"];var daily=(Dictionary<string,object>)data["daily"];
 var result=new StringBuilder(now["temperature_2m"]+"°C     "+place["name"]+", "+place["country"]+"\nWind  "+now["wind_speed_10m"]+" km/h     Humidity  "+now["relative_humidity_2m"]+"%     Pressure  "+now["pressure_msl"]+" hPa\n");
 for(int i=0;i<7;i++){Func<string,object> val=k=>((System.Collections.IList)daily[k])[i];result.Append("\n"+val("time")+"       "+val("temperature_2m_min")+"°  —  "+val("temperature_2m_max")+"°       Rain "+val("precipitation_probability_max")+"%       UV "+val("uv_index_max"));}return result.ToString();}
 void WeatherTab(StackPanel p){var row=Row();var city=EditorI(testing?"":Opt("i-city",""),34);city.Width=380;row.Children.Add(CardI(city));
 var info=LabelI(forecast==""?"Enter a city for a seven-day forecast.":forecast,15);
 Action search=async()=>{string name=city.Text.Trim();if(name.Length==0||testing)return;info.Text="Looking up weather…";try{string result=await System.Threading.Tasks.Task.Run(()=>ForecastI(name));if(city.Text.Trim()!=name)return;forecast=info.Text=result;temperature=result.Split(' ')[0];StoreI("city",name);}catch{info.Text="City not found or weather service unavailable.";}};row.Children.Add(KeyI("Forecast",search,"\uE753"));row.Children.Add(KeyI("Open-Meteo",()=>Web("https://open-meteo.com/")));city.KeyDown+=(s,e)=>{if(e.Key==Key.Enter)search();};p.Children.Add(row);p.Children.Add(CardI(info));}
 void IslandOptions(StackPanel p){
 var themes=Row();foreach(var mode in new[]{"Dark","Light","System"})themes.Children.Add(KeyI(mode,()=>{StoreI("theme",mode);Go("Settings");},"",34,Opt("i-theme","Dark")==mode));
 themes.Children.Add(KeyI("Accent",()=>{dialog=true;try{using(var picker=new F.ColorDialog{FullOpen=true})if(picker.ShowDialog()==F.DialogResult.OK){StoreI("color",string.Format("#{0:X2}{1:X2}{2:X2}",picker.Color.R,picker.Color.G,picker.Color.B));Go("Settings");}}finally{dialog=false;}}));
 themes.Children.Add(KeyI("Display "+(1+NumberI("monitor",0,0,F.Screen.AllScreens.Length-1)),()=>{StoreI("monitor",((NumberI("monitor",0,0,100)+1)%F.Screen.AllScreens.Length).ToString());Go("Settings");}));
 themes.Children.Add(KeyI("Cove settings",()=>{Island(false);PanelFor("Settings");}));p.Children.Add(themes);
 var sliders=new UniformGrid{Columns=2};foreach(var field in new[]{"size|Size","position|Position","fold|Pill opacity","open|Panel opacity"}){
 var v=field.Split('|');string k=v[0];int min=k=="size"?80:k=="position"?0:25,max=k=="size"?200:100;
 var col=new StackPanel();var slider=new Slider{Minimum=min,Maximum=max,Value=NumberI(k,k=="position"?50:100,min,max),IsMoveToPointEnabled=true};
 var title=LabelI(v[1]+"    "+slider.Value+"%");col.Children.Add(title);col.Children.Add(slider);sliders.Children.Add(CardI(col));
 slider.ValueChanged+=(s,e)=>title.Text=v[1]+"    "+(int)slider.Value+"%";Action save=()=>{StoreI(k,((int)slider.Value).ToString());Go("Settings");};slider.PreviewMouseLeftButtonUp+=(s,e)=>save();slider.KeyUp+=(s,e)=>save();}
 p.Children.Add(sliders);var grid=new UniformGrid{Columns=3};
 Action<string,string,bool> add=(key,title,reverse)=>{bool on=Has(key)!=reverse;grid.Children.Add(KeyI((on?"✓   ":"○   ")+title,()=>{if(!cfg.Remove(key))cfg.Add(key);Save();if(key=="i-nohotkeys")HotkeysI(new WindowInteropHelper(this).Handle);Go("Settings");},"",34,on));};
 add("i-eyes","Eyes",false);add("i-snow","Holiday lights",false);add("i-visible","Show in captures",false);add("i-through","Click through",false);add("i-games","Hide fullscreen",true);add("i-nohotkeys","Island hotkeys",true);add("i-hover","Hover to open",true);add("i-hide","Auto-hide",false);add("i-flat","Liquid edge",true);add("i-wide","Wide pill",false);add("i-seconds","Seconds",false);add("i-stats","System load",false);
 add("i-player","Player",true);add("i-tools","Quick tools",true);add("i-launch","Launcher",true);
 foreach(string name in sections.Skip(1).Take(7))add("omit-"+name,name+" tab",true);p.Children.Add(grid);}
 void EdgeI(){if(testing||island==null||Has("no-island"))return;var pos=F.Cursor.Position;var rect=F.Screen.AllScreens[NumberI("monitor",0,0,F.Screen.AllScreens.Length-1)].WorkingArea;
 bool edge=pos.Y>=rect.Top&&pos.Y<=rect.Top+3&&Math.Abs(pos.X-(rect.Left+rect.Width*NumberI("position",50,0,100)/100))<130;
 if(!expanded&&edge&&!overEdge&&!Has("i-through")&&!Has("i-hover"))Island(true);overEdge=edge;
 if(!expanded){if((fullI&&!Has("i-games"))||(Has("i-hide")&&!edge&&!island.IsMouseOver&&DateTime.Now>=bannerUntil))island.Hide();else if(!island.IsVisible)island.Show();}}
























 void Pulse(){if(!Has("no-island")&&island!=null){AlertI();EdgeI();IslandText();if((DateTime.Now-lastMusic).TotalSeconds>2)Music(0);}if(Has("hud"))Levels();}
 static HashSet<string> audioTypes=new HashSet<string>(".mp3 .wav .flac .m4a .aac .ogg .wma .opus .aif .aiff .mp4".Split(' '),StringComparer.OrdinalIgnoreCase);
 volatile int musicGeneration;
 static List<KeyValuePair<string,string>> Videos(string q){
 var hits=new List<KeyValuePair<string,string>>();try{
 var request=(System.Net.HttpWebRequest)System.Net.WebRequest.Create("https://www.youtube.com/results?search_query="+Uri.EscapeDataString(q));request.Timeout=5500;request.ReadWriteTimeout=5500;request.UserAgent="Mozilla/5.0";using(var resp=request.GetResponse())using(var reader=new StreamReader(resp.GetResponseStream())){
 var pageData=reader.ReadToEnd();var json=new System.Web.Script.Serialization.JavaScriptSerializer();
 foreach(System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(pageData,"\"videoRenderer\":\\s*\\{\\s*\"videoId\":\"([\\w-]{11})\".{0,8000}?\"title\":\\{\"runs\":\\[\\{\"text\":(\"(?:[^\"\\\\]|\\\\.)*\")",System.Text.RegularExpressions.RegexOptions.Singleline,TimeSpan.FromSeconds(1))){
 var id=m.Groups[1].Value;if(!hits.Any(z=>z.Key==id))hits.Add(new KeyValuePair<string,string>(id,json.Deserialize<string>(m.Groups[2].Value)));if(hits.Count==8)break;}}}catch{}return hits;}
 void MusicSearch(StackPanel p){
 p.Children.Add(LabelI(Has("yt-live")?"   Music   ·   Local + YouTube":"   Music   ·   Local search"));
 var field=EditorI("",34);field.ToolTip="Song or artist";p.Children.Add(CardI(field));var result=new StackPanel();string last="",topUrl="";
 Action search=async ()=>{var q=field.Text.Trim();int stamp=++musicGeneration;result.Children.Clear();topUrl="";last="";if(q=="")return;
 await System.Threading.Tasks.Task.Delay(650);if(stamp!=musicGeneration)return;
 Heading(result,"Searching…");var watch=Stopwatch.StartNew();
 var local=System.Threading.Tasks.Task.Run(()=>Deep(q,()=>stamp!=musicGeneration||watch.ElapsedMilliseconds>=8000,true));
 if(Has("yt-live")){var hits=await System.Threading.Tasks.Task.Run(()=>Videos(q));if(stamp!=musicGeneration)return;result.Children.Clear();Heading(result,hits.Count==0?"No YouTube results available":"YOUTUBE");
 foreach(var hit in hits){var url="https://music.youtube.com/watch?v="+hit.Key;if(topUrl=="")topUrl=url;result.Children.Add(KeyI(hit.Value,()=>Web(url)));}last=q;}
 var files=await local;if(stamp!=musicGeneration)return;if(!Has("yt-live"))result.Children.Clear();Heading(result,files.Count==0?"No local matches":"LOCAL MUSIC");
 foreach(var path in files){if(topUrl=="")topUrl=path;result.Children.Add(KeyI(Path.GetFileName(path),()=>Run(path)));}last=q;};
 Action play=()=>{if(last!=field.Text.Trim()||last==""){search();return;}if(topUrl.StartsWith("https://"))Web(topUrl);else if(topUrl!="")Run(topUrl);};
 field.TextChanged+=(s,e)=>search();field.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;play();}};
 p.Children.Add(KeyI("Play top match",play));var services=new UniformGrid{Columns=2};foreach(string v in new[]{"YouTube Music|music.youtube.com/search?q=","Spotify|open.spotify.com/search/","SoundCloud|soundcloud.com/search?q=","Apple Music|music.apple.com/us/search?term=","Deezer|www.deezer.com/search/","JioSaavn|www.jiosaavn.com/search/"}){var a=v.Split('|');services.Children.Add(KeyI(a[0],()=>Web("https://"+a[1]+Uri.EscapeDataString(field.Text.Trim()))));}p.Children.Add(services);p.Children.Add(result);}

 static void Pop(Border b){if(!Has("spring")||Has("still")||!SystemParameters.ClientAreaAnimation)return;
 var t=new ScaleTransform();b.RenderTransformOrigin=new Point(.5,.5);b.RenderTransform=t;var a=new DoubleAnimation(.91,1,TimeSpan.FromMilliseconds(280)){EasingFunction=new BackEase{Amplitude=.45,EasingMode=EasingMode.EaseOut}};t.BeginAnimation(ScaleTransform.ScaleXProperty,a);t.BeginAnimation(ScaleTransform.ScaleYProperty,a);}
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool SystemParametersInfo(int action,int count,StringBuilder path,int flags);
 static void Wallpaper(){if(testing)return;try{var path=new StringBuilder(2048);SystemParametersInfo(115,path.Capacity,path,0);using(var img=new D.Bitmap(path.ToString()))using(var sample=new D.Bitmap(img,32,32)){
 var c=Enumerable.Range(0,1024).Select(i=>sample.GetPixel(i%32,i/32)).OrderByDescending(z=>z.GetSaturation()-Math.Abs(z.GetBrightness()-.55)).First();
 Put(Tone("accent"),string.Format("#{0:X2}{1:X2}{2:X2}",c.R,c.G,c.B));}}catch{MessageBox.Show("Wallpaper image unavailable.");}}
 static void Backdrop(Window w,Border b){if(testing||!Has("blur"))return;
 b.Loaded+=(s,e)=>{try{RectI rect;if(!GetWindowRect(new WindowInteropHelper(w).Handle,out rect))return;
 int width=rect.r-rect.l,height=rect.b-rect.t;if(width<=0||height<=0)return;
 using(var bmp=new D.Bitmap(width,height)){using(var g=D.Graphics.FromImage(bmp))g.CopyFromScreen(rect.l,rect.t,0,0,bmp.Size);
 var h=bmp.GetHbitmap();try{var src=Imaging.CreateBitmapSourceFromHBitmap(h,IntPtr.Zero,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());
 var bg=new Image{Source=src,Width=width,Height=height,Effect=new System.Windows.Media.Effects.BlurEffect{Radius=22}};
 bg.Measure(new Size(width,height));bg.Arrange(new Rect(0,0,width,height));var target=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);target.Render(bg);target.Freeze();
 var draw=new DrawingGroup();using(var dc=draw.Open()){var area=new Rect(0,0,width,height);dc.DrawImage(target,area);dc.DrawRectangle(Glass(),null,area);}b.Background=new DrawingBrush(draw);
 }finally{FreeBitmap(h);}}}catch{}};}
 [DllImport("gdi32.dll",EntryPoint="DeleteObject")]static extern bool FreeBitmap(IntPtr o);
 [DllImport("dwmapi.dll")]static extern int DwmRegisterThumbnail(IntPtr dest,IntPtr src,out IntPtr thumb);
 [DllImport("dwmapi.dll")]static extern int DwmUnregisterThumbnail(IntPtr thumb);
 [DllImport("dwmapi.dll")]static extern int DwmUpdateThumbnailProperties(IntPtr thumb,ref Thumb props);
 [StructLayout(LayoutKind.Sequential)]struct Thumb{public int flags;public RectI dest,src;public byte opacity;public int visible,client;}
 Window preview;int hovering;
 void PreviewEvents(Item item){
 item.tile.MouseEnter+=async(s,e)=>{if(testing||!Has("previews"))return;int n=++hovering;await System.Threading.Tasks.Task.Delay(360);
 if(n!=hovering||!item.tile.IsMouseOver||!item.tile.IsLoaded||fly!=null)return;
 if(preview!=null)preview.Close();var w=new Window{Title="Cove Preview",Width=258,Height=171,WindowStyle=WindowStyle.None,ShowInTaskbar=false,ResizeMode=ResizeMode.NoResize,Owner=this,ShowActivated=false,Topmost=true,Background=Has("light")?Brushes.White:B("#142338")};preview=w;
 var pt=PointFromScreen(item.tile.PointToScreen(new Point(0,0)));w.Left=Has("vertical")?x+60:Math.Max(x,Math.Min(x+sw-258,Left+pt.X-110));w.Top=Has("vertical")?Math.Max(y,Math.Min(y+sh-171,Top+pt.Y-65)):Has("top")?Top+56:Top-165;
 var body=new StackPanel();var head=new DockPanel();var close=Btn("×",()=>{int pid;if(Listed(item.h,out pid)&&pid==item.pid)PostMessage(item.h,16,IntPtr.Zero,IntPtr.Zero);w.Close();},32);DockPanel.SetDock(close,Dock.Right);head.Children.Add(close);head.Children.Add(Txt(item.title));body.Children.Add(head);
 var tile=Btn("Switch to window",()=>{w.Close();SwitchTo(item,false);});tile.Height=126;body.Children.Add(tile);w.Content=body;
 IntPtr thumb=IntPtr.Zero;w.Closed+=(a,b)=>{if(thumb!=IntPtr.Zero)DwmUnregisterThumbnail(thumb);if(preview==w)preview=null;};w.MouseLeave+=(a,b)=>w.Close();w.Show();
 if(DwmRegisterThumbnail(new WindowInteropHelper(w).Handle,item.h,out thumb)==0){
 var m=PresentationSource.FromVisual(w).CompositionTarget.TransformToDevice;var props=new Thumb{flags=9,visible=1,dest=new RectI{l=6,t=(int)(38*m.M22),r=(int)(252*m.M11),b=(int)(165*m.M22)}};DwmUpdateThumbnailProperties(thumb,ref props);}};
 item.tile.MouseLeave+=async(s,e)=>{hovering++;var w=preview;await System.Threading.Tasks.Task.Delay(300);if(w!=null&&w==preview&&!w.IsMouseOver)w.Close();};}
 Window hud;int lastVol=-1,lastBright=-1;DateTime until,probe;bool querying;Volume endpoint;
 void NotifyLevel(string name,int value,ref int old){if(value<0)return;int prev=old;if(prev>=0&&Math.Abs(prev-value)<2)return;old=value;if(prev<0||!Has("hud"))return;
 if(hud==null)hud=new Window{Title="Cove Level",Owner=this,Width=230,Height=60,ShowInTaskbar=false,ShowActivated=false,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,Topmost=true,AllowsTransparency=true,Background=Brushes.Transparent};
 var p=new StackPanel();p.Children.Add(Txt(name+"   "+value+"%",14));p.Children.Add(new ProgressBar{Value=value,Foreground=Accent,Height=5,Margin=new Thickness(0,6,0,0)});hud.Content=Box(p,18,true);hud.Left=x+(sw-230)/2;hud.Top=Has("top")?y+70:y+sh-130;until=DateTime.Now.AddMilliseconds(1450);hud.Show();}
 static int Brightness(){try{using(var query=new System.Management.ManagementObjectSearcher(@"root\WMI","SELECT CurrentBrightness FROM WmiMonitorBrightness"))using(var items=query.Get()){foreach(System.Management.ManagementObject i in items)return Convert.ToInt32(i["CurrentBrightness"]);}}catch{}return -1;}
 async void Levels(){if(hud!=null&&DateTime.Now>until)hud.Hide();
 try{if(endpoint==null){var devs=(Devices)new MMDevices();Device dev;devs.GetDefaultAudioEndpoint(0,1,out dev);Guid g=typeof(Volume).GUID;object o;dev.Activate(ref g,23,IntPtr.Zero,out o);endpoint=(Volume)o;}
 float v;endpoint.GetMasterVolumeLevelScalar(out v);NotifyLevel("Volume",(int)Math.Round(v*100),ref lastVol);}catch{endpoint=null;}
 if(querying||DateTime.Now<probe)return;querying=true;int level=await System.Threading.Tasks.Task.Run(()=>Brightness());querying=false;probe=DateTime.Now.AddSeconds(level<0?60:1);NotifyLevel("Brightness",level,ref lastBright);}

}


























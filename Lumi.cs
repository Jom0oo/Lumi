using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Interop;
using System.Windows.Threading;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Input;
using Windows.Media.Control;
using System.Windows.Automation;
using System.Text.RegularExpressions;
partial class Lumi : Window {
 [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint mod,uint key);
 [DllImport("user32.dll")] static extern void keybd_event(byte k,byte s,uint flags,UIntPtr extra);
 [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out long idle,out long kernel,out long user);
 [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx([In,Out] long[] data);
 long i,k,u;
 static readonly Dictionary<string,Brush> brushes=new Dictionary<string,Brush>();
 static Brush B(string s){
 Brush b;if(!brushes.TryGetValue(s,out b)){b=(Brush)new BrushConverter().ConvertFromString(s);b.Freeze();brushes[s]=b;}return b;}
 static TextBlock T(string s,double size,string color="#FAFAFA"){
 return new TextBlock{Text=s,FontSize=size,Foreground=B(color),VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};}
 static StackPanel Row(){return new StackPanel{Orientation=Orientation.Horizontal};}
 static void Put(Panel p,UIElement e,double x,double y){Canvas.SetLeft(e,x);Canvas.SetTop(e,y);p.Children.Add(e);}
 static Border Glass(UIElement child,double w,double h){
 return new Border{Width=w,Height=h,CornerRadius=new CornerRadius(17),BorderThickness=new Thickness(1.2),BorderBrush=B("#22FFFFFF"),Background=B("#F5202020"),Child=child,Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=24,ShadowDepth=7,Opacity=.22}};}
 static Border Button(string text,double w,Action action,string tip){
 var label=T(text,16);label.HorizontalAlignment=HorizontalAlignment.Center;
 var b=Glass(label,w,46);b.Effect=null;b.CornerRadius=new CornerRadius(11);b.Margin=new Thickness(4);b.ToolTip=tip;b.Cursor=Cursors.Hand;
 b.Background=B("#1BFFFFFF");b.BorderBrush=B("#26FFFFFF");
 b.MouseEnter+=(s,e)=>b.Background=B("#24FFFFFF");b.MouseLeave+=(s,e)=>b.Background=B("#12FFFFFF");
 b.MouseLeftButtonUp+=(s,e)=>action();return b;}
 Canvas scene=new Canvas{Width=1390,Height=470,ClipToBounds=true};
 TextBlock time=T("",32),date=T("",14),cpu=T("",13),ram=T("",13),hint=T("STRG + LEERTASTE",13,"#A6DDED");
 TextBox search=new TextBox{Width=388,FontSize=17,Background=Brushes.Transparent,BorderThickness=new Thickness(0),Foreground=Brushes.White,CaretBrush=Brushes.White};
 StackPanel results=new StackPanel();
 Border popup,brief,mainPanel; UIElement[] dashboardItems;
 Dictionary<string,string> apps=new Dictionary<string,string>(StringComparer.CurrentCultureIgnoreCase){
 {"Explorer","explorer.exe"},{"Einstellungen","ms-settings:"},{"Rechner","calc.exe"},{"Editor","notepad.exe"},{"Anzeige","ms-settings:display"},{"Bluetooth","ms-settings:bluetooth"},{"WLAN","ms-settings:network-wifi"},{"Sound","ms-settings:sound"},{"Personalisierung","ms-settings:personalization"},{"Task-Manager","taskmgr.exe"}};
 string first;
 
 static string root=AppDomain.CurrentDomain.BaseDirectory;
 [ComImport,Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Factory{void GetImage(long size,uint flags,out IntPtr bitmap);}
 [DllImport("shell32.dll",CharSet=CharSet.Unicode,PreserveSig=false)]
 static extern void SHCreateItemFromParsingName(string path,IntPtr ctx,ref Guid id,[MarshalAs(UnmanagedType.Interface)]out Factory obj);
 [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr h);
 Dictionary<string,ImageSource> icons=new Dictionary<string,ImageSource>();
 ImageSource IconFor(string path){
 if(path==null)return null;
 if(icons.ContainsKey(path))return icons[path];
 if(icons.Count>=64)icons.Clear();
 IntPtr h=IntPtr.Zero;
 Factory f=null;try{Guid id=typeof(Factory).GUID;SHCreateItemFromParsingName(path.StartsWith("ms-settings:")?Path.Combine(Environment.SystemDirectory,"SystemSettingsAdminFlows.exe"):path,IntPtr.Zero,ref id,out f);
 f.GetImage((64L<<32)+64,4,out h);icons[path]=Imaging.CreateBitmapSourceFromHBitmap(h,IntPtr.Zero,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());icons[path].Freeze();}
 catch{icons[path]=null;}finally{if(h!=IntPtr.Zero)DeleteObject(h);if(f!=null)Marshal.ReleaseComObject(f);}return icons[path];}
 Border Tile(string name,string path,bool small){
 var b=Button("",small?79:598,()=>Launch(path),name);b.Height=small?70:44;b.Background=Brushes.Transparent;b.BorderBrush=Brushes.Transparent;b.MouseLeave+=(s,e)=>b.Background=Brushes.Transparent;
 var p=Row();if(small)p.Orientation=Orientation.Vertical;p.VerticalAlignment=VerticalAlignment.Center;
 var icon=IconFor(path);int sz=small?30:24;
 if(icon!=null)p.Children.Add(new Image{Source=icon,Height=sz,Width=sz,Margin=new Thickness(10,0,10,0)});
 else p.Children.Add(T("  ◇  ",19));
 var label=T(small?name.Replace(" Games Launcher","").Replace(" Player",""):name,small?12:16);
 if(small){label.HorizontalAlignment=HorizontalAlignment.Center;label.Margin=new Thickness(0,7,0,0);}else label.Width=515;
 p.Children.Add(label);b.Child=p;
 var cm=new ContextMenu();var mi=new MenuItem{Header=small?"Aus Leiste entfernen":"Zur Leiste hinzufügen"};
 mi.Click+=(s,e)=>{if(small)Unpin(path);else Pin(name,path);};cm.Items.Add(mi);b.ContextMenu=cm;return b;}
 TextBlock battery=T("Akku nicht verfügbar",14,"#DDDDDD");
 bool busy;readonly Stopwatch phoneAge=new Stopwatch();
 TextBlock song=T("Spotify",15),artist=T("Keine Wiedergabe",13,"#E2E2E2");
 bool reading;string coverKey;Border island;
 GlobalSystemMediaTransportControlsSessionManager manager;
 GlobalSystemMediaTransportControlsSession session;
 Image cover=new Image{Width=38,Height=38,Stretch=Stretch.UniformToFill,Cursor=Cursors.Hand};
 static async System.Threading.Tasks.Task<TItem> ReadOp<TItem>(Windows.Foundation.IAsyncOperation<TItem> op){
 for(int n=0;n<100&&op.Status==Windows.Foundation.AsyncStatus.Started;n++)await System.Threading.Tasks.Task.Delay(30);
 return op.GetResults();}
 async void Music(){
 if(reading)return;reading=true;
 try{
 if(manager==null)manager=await ReadOp(GlobalSystemMediaTransportControlsSessionManager.RequestAsync());
 var all=manager.GetSessions().ToList();
 session=all.FirstOrDefault(x=>x.GetPlaybackInfo().PlaybackStatus==GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing)??manager.GetCurrentSession()??all.FirstOrDefault();
 if(session!=null){
 var meta=await ReadOp(session.TryGetMediaPropertiesAsync());
 song.Text=meta.Title;artist.Text=meta.Artist+(session.GetPlaybackInfo().PlaybackStatus==GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing?"":"  ·  Pausiert");
 var key=meta.Title+"|"+meta.Artist;
 if(key!=coverKey){
 cover.Source=IconFor(Get("Spotify"));
 if(meta.Thumbnail!=null){
 using(var ras=await ReadOp(meta.Thumbnail.OpenReadAsync())){
 if(ras.Size>0&&ras.Size<=8388608){
 uint size=(uint)ras.Size;
 using(var reader=new Windows.Storage.Streams.DataReader(ras.GetInputStreamAt(0))){
 await ReadOp<uint>(reader.LoadAsync(size));
 var bytes=new byte[size];reader.ReadBytes(bytes);
 using(var stream=new MemoryStream(bytes)){
 var img=new BitmapImage();img.BeginInit();img.DecodePixelWidth=96;img.CacheOption=BitmapCacheOption.OnLoad;img.StreamSource=stream;img.EndInit();img.Freeze();cover.Source=img;
 }}}}}coverKey=key;}
 }else{song.Text="Keine Wiedergabe";artist.Text="Play öffnet Spotify";cover.Source=IconFor(Get("Spotify"));coverKey=null;}
 }catch(Exception e){manager=null;session=null;artist.Text="Medien nicht lesbar";Log(e);}
 finally{reading=false;}
 }
 async void Media(byte code){
 if(session==null){if(code==179)Launch(Get("Spotify"));return;}
 try{if(code==177)await ReadOp(session.TrySkipPreviousAsync());else if(code==176)await ReadOp(session.TrySkipNextAsync());else await ReadOp(session.TryTogglePlayPauseAsync());Music();}
 catch(Exception e){Log(e);}}
 [ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class DeviceEnumerator{}
 [ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface IDeviceEnumerator{void EnumAudioEndpoints();void GetDefaultAudioEndpoint(int flow,int role,out IDevice device);}
 [ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface IDevice{void Activate(ref Guid iid,int context,IntPtr args,[MarshalAs(UnmanagedType.IUnknown)]out object result);}
 [ComImport,Guid("5CDF2C82-841E-4546-9722-0CF74078229A"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface IVolume{void Register();void Unregister();void GetChannelCount();void SetLevel();
 void SetScalar(float level,ref Guid context);void GetLevel();void GetScalar(out float level);
 void SetChannelLevel();void SetChannelScalar();void GetChannelLevel();void GetChannelScalar();
 void SetMute([MarshalAs(UnmanagedType.Bool)]bool mute,ref Guid context);}
 Slider volume=new Slider{Minimum=0,Maximum=100,Width=126,IsMoveToPointEnabled=true,ToolTip="Lautstärke am PC"};bool syncing;
 static float AudioLevel(float? write){
 var devices=(IDeviceEnumerator)new DeviceEnumerator();
 IDevice device=null;object raw=null;
 try{
 devices.GetDefaultAudioEndpoint(0,1,out device);
 Guid id=typeof(IVolume).GUID;device.Activate(ref id,23,IntPtr.Zero,out raw);
 var endpoint=(IVolume)raw;
 if(write.HasValue){var context=Guid.Empty;endpoint.SetScalar(write.Value,ref context);
 if(write.Value>0)endpoint.SetMute(false,ref context);return write.Value;}
 float level;endpoint.GetScalar(out level);return level;
 }finally{
 if(raw!=null)Marshal.ReleaseComObject(raw);
 if(device!=null)Marshal.ReleaseComObject(device);
 Marshal.ReleaseComObject(devices);}
 }
 int volumeVersion;bool fetchingVolume;
 void SetVolume(){if(syncing)return;volumeVersion++;
 try{AudioLevel((float)(volume.Value/100));}catch(Exception e){Log(e);}}
 async void ReadVolume(){
 if(fetchingVolume)return;fetchingVolume=true;int version=volumeVersion;
 try{var level=await System.Threading.Tasks.Task.Run(()=>AudioLevel(null));
 if(version!=volumeVersion)return;syncing=true;volume.Value=level*100;
 }catch(Exception e){Log(e);}finally{syncing=false;fetchingVolume=false;}}
 const string SliderXaml=@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Slider'>
<Track x:Name='PART_Track'>
<Track.DecreaseRepeatButton><RepeatButton Command='Slider.DecreaseLarge' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Grid Background='Transparent'><Border Height='4' CornerRadius='2' Background='#F1F6FF'/></Grid></ControlTemplate></RepeatButton.Template></RepeatButton></Track.DecreaseRepeatButton>
<Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType='Thumb'><Grid Width='20' Height='20'><Ellipse Fill='#454545' Stroke='#22FFFFFF'/><Ellipse Width='11' Height='11' Fill='#F1F6FF'/></Grid></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
<Track.IncreaseRepeatButton><RepeatButton Command='Slider.IncreaseLarge' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Grid Background='Transparent'><Border Height='4' CornerRadius='2' Background='#47FFFFFF'/></Grid></ControlTemplate></RepeatButton.Template></RepeatButton></Track.IncreaseRepeatButton>
</Track></ControlTemplate>";
 StackPanel dock=Row();
 void Pin(string name,string path){var l=Favs();if(l.Any(x=>x[1]==path))return;if(l.Count>=6){hint.Text="Leiste ist voll";return;}l.Add(new[]{name,path});Save(l);}
 void Unpin(string path){var l=Favs();l.RemoveAll(x=>x[1]==path);Save(l);}
 void Pick(){var d=new Microsoft.Win32.OpenFileDialog{Filter="Programme|*.exe;*.lnk",DereferenceLinks=false};if(d.ShowDialog(this)==true)Pin(Path.GetFileNameWithoutExtension(d.FileName),d.FileName);ShowPanel();}
 void FillDock(){dock.Children.Clear();var l=Favs();foreach(var x in l.Take(6))dock.Children.Add(Tile(x[0],x[1],true));
 if(l.Count<6){var add=Button("+",79,Pick,"App hinzufügen");add.Height=70;dock.Children.Add(add);}}
 string Get(string name){string p;return apps.TryGetValue(name,out p)?p:null;}
 static void Log(Exception e){try{File.AppendAllText(Path.Combine(data,"lumi.log"),DateTime.Now+" "+e.Message+Environment.NewLine);}catch(IOException){}catch(UnauthorizedAccessException){}}

 void Phone(){
 if(busy||phoneAge.IsRunning&&phoneAge.ElapsedMilliseconds<10000)return;busy=true;phoneAge.Restart();
 System.Threading.Tasks.Task.Run(()=>{string value="Akku nicht verfügbar";
 try{foreach(var proc in Process.GetProcessesByName("PhoneExperienceHost"))using(proc){
 if(proc.MainWindowHandle==IntPtr.Zero)continue;
 var win=AutomationElement.FromHandle(proc.MainWindowHandle);
 var cache=new CacheRequest{AutomationElementMode=AutomationElementMode.None};cache.Add(AutomationElement.NameProperty);cache.Add(AutomationElement.AutomationIdProperty);cache.Add(AutomationElement.HelpTextProperty);
 using(cache.Activate()){
 var nodes=win.FindAll(TreeScope.Descendants,System.Windows.Automation.Condition.TrueCondition);
 bool iphone=false;string level=null;
 foreach(AutomationElement n in nodes){string name=n.Cached.Name??"";string str=name+" "+n.Cached.AutomationId+" "+n.Cached.HelpText;
 if(name.Trim().StartsWith("iPhone",StringComparison.OrdinalIgnoreCase))iphone=true;
 if(Regex.IsMatch(str,"Akku|Batter|Ladestand",RegexOptions.IgnoreCase)||Regex.IsMatch(name,@"^\s*\d{1,3}\s*%\s*$")){
 var m=Regex.Match(str,@"\b(100|[0-9]{1,2})\s*(%|Prozent|percent)",RegexOptions.IgnoreCase);if(m.Success&&level==null)level=m.Groups[1].Value+" %";}if(iphone&&level!=null)break;}
 if(iphone&&level!=null)value=level;}}}
 catch{}Dispatcher.BeginInvoke(new Action(()=>{battery.Text=value;busy=false;}));});}
 void Launch(string path){if(path==null){hint.Text="Nicht gefunden";return;}try{var info=path.StartsWith("shell:")?new ProcessStartInfo("explorer.exe",path):new ProcessStartInfo(path);info.UseShellExecute=true;Process.Start(info);HidePanel();}catch(Exception e){Log(e);hint.Text="Start fehlgeschlagen";}}

 Canvas sheet=new Canvas{Width=1020,Height=400};
  delegate IntPtr Handler(int code,IntPtr msg,IntPtr data);
 [DllImport("user32.dll")] static extern IntPtr SetWindowsHookEx(int type,Handler callback,IntPtr mod,uint thread);
 [DllImport("kernel32.dll")] static extern IntPtr GetModuleHandle(string name);
 [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr h);
 [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr h,int code,IntPtr msg,IntPtr data);
 [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
 Handler callback;IntPtr hook;int win;
 // Pass shortcuts through. Only mask the Start action on an unmodified Win release.
 IntPtr OnKey(int code,IntPtr msg,IntPtr data){
 if(code==0){
 int vk=Marshal.ReadInt32(data);bool down=(msg.ToInt32()&1)==0;
 if(vk==91||vk==92){
 if(down){if((GetAsyncKeyState(vk)&32768)==0)win=(GetAsyncKeyState(16)>=0&&GetAsyncKeyState(17)>=0&&GetAsyncKeyState(18)>=0)?vk:0;}
 else if(win==vk){win=0;keybd_event(0xE8,0,0,UIntPtr.Zero);keybd_event(0xE8,0,2,UIntPtr.Zero);keybd_event((byte)vk,0,3,UIntPtr.Zero);
 Dispatcher.BeginInvoke(new Action(()=>{Toggle();}));return new IntPtr(1);}
 }else if(down)win=0;}
 return CallNextHookEx(hook,code,msg,data);}

 TranslateTransform drop=new TranslateTransform();
 void Slide(double end){drop.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(end,TimeSpan.FromMilliseconds(225)){EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut}});}
 
 bool open;
 void Toggle(){if(open)HidePanel();else ShowPanel();}
 readonly DispatcherTimer live=new DispatcherTimer(DispatcherPriority.Background){Interval=TimeSpan.FromSeconds(1)};
 readonly Stopwatch mediaAge=new Stopwatch();
 void RefreshWidgets(){
 if(!open)return;
 Tick();Phone();
 if(!mediaAge.IsRunning||mediaAge.ElapsedMilliseconds>=1950){mediaAge.Restart();Music();}}
 void HidePanel(){open=false;live.Stop();side.Children.Clear();currentList=null;account=null;mailActive=false;search.Clear();brief.Visibility=Visibility.Collapsed;Keyboard.ClearFocus();sheet.Visibility=Visibility.Hidden;island.Background=B("#C4272729");}
 void ShowPanel(){
 if(open){Activate();search.Focus();search.SelectAll();return;}
 open=true;WindowState=WindowState.Normal;sheet.Visibility=Visibility.Visible;island.Background=B("#BF585F68");Activate();search.Focus();search.SelectAll();
 // Present the panel before touching audio, media sessions or Phone Link.
 live.Start();
 Dispatcher.BeginInvoke(DispatcherPriority.Background,new Action(()=>{if(open){ReadVolume();RefreshWidgets();}}));}
 void Filter(){
 if(brief!=null)brief.Visibility=Visibility.Collapsed;results.Children.Clear();first=null;var q=search.Text.Trim();
 if(q.Length>0)foreach(var a in apps.Where(a=>a.Key.IndexOf(q,StringComparison.CurrentCultureIgnoreCase)>=0).OrderBy(a=>!a.Key.StartsWith(q,StringComparison.CurrentCultureIgnoreCase)).ThenBy(a=>a.Key.Length).Take(4)){
 var path=a.Value;if(first==null)first=path;results.Children.Add(SearchRow(a.Key,path,results.Children.Count==0));}
 if(q.Length>0&&first==null)results.Children.Add(new Border{Child=T("Keine passende App gefunden",14,"#E7E7E7"),Height=50,Padding=new Thickness(14,0,0,0)});
 foreach(var item in dashboardItems)item.Visibility=q.Length==0?Visibility.Visible:Visibility.Collapsed;
 mainPanel.Height=q.Length==0?362:137+55*results.Children.Count;
 popup.Visibility=q.Length==0?Visibility.Collapsed:Visibility.Visible;}
 readonly long[] mem=new long[8]; DateTime lastClock; void Tick(){
 var now=DateTime.Now;if(now.Minute!=lastClock.Minute||now.Hour!=lastClock.Hour||now.Date!=lastClock.Date)time.Text=now.ToString("HH:mm");if(now.Date!=lastClock.Date)date.Text=now.ToString("dddd, d. MMMM",CultureInfo.GetCultureInfo("de-DE"));lastClock=now;
 long a,b,c;if(GetSystemTimes(out a,out b,out c)){double total=b-k+c-u;if(total>0&&k>0)cpu.Text=Math.Max(0,100-100*(a-i)/total).ToString("0")+" %";i=a;k=b;u=c;}
 mem[0]=64;if(GlobalMemoryStatusEx(mem))ram.Text=(mem[0]>>32)+" %";}
 Lumi(){
 Restore();RestoreAccount();
 Title="LUMI";Topmost=true;ShowInTaskbar=true;ShowActivated=false;FontFamily=new FontFamily("Segoe UI Variable, Segoe UI");WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;var work=SystemParameters.WorkArea;double scale=Math.Min(1,Math.Min(work.Width/1390,work.Height/470));Width=1390*scale;Height=470*scale;Left=work.Left+(work.Width-Width)/2;Top=work.Top;
 AllowsTransparency=true;Background=Brushes.Transparent;Content=new Viewbox{Child=scene};

 var list=Path.Combine(root,"apps.tsv");
 foreach(var line in File.Exists(list)?File.ReadAllLines(list):new string[0]){
 var parts=line.Split('\t');if(parts.Length!=2||Regex.IsMatch(parts[0],"Uninstall|Deinstall",RegexOptions.IgnoreCase))continue;
 var id=parts[1];apps[parts[0]]=File.Exists(id)?id:@"shell:AppsFolder\"+id;}
 if(File.Exists(@"C:\Program Files\Google\Chrome\Application\chrome.exe"))apps["Chrome"]=@"C:\Program Files\Google\Chrome\Application\chrome.exe";

 var cap=new Canvas{Background=Brushes.Transparent};
 island=Glass(cap,46,13);island.Background=B("#C4272729");island.CornerRadius=new CornerRadius(0,0,7,7);island.BorderBrush=B("#35FFFFFF");island.Cursor=Cursors.Hand;island.Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=10,ShadowDepth=2,Opacity=.38};
 var dots=new System.Windows.Shapes.Path{Data=Geometry.Parse("M0,0 h5 v5 h-5 Z M7,0 h5 v5 h-5 Z M0,7 h5 v5 h-5 Z M7,7 h5 v5 h-5 Z"),Fill=B("#EEEEEE")};
 dots.RenderTransform=new ScaleTransform(.6,.6);Put(cap,dots,19,2);
 island.MouseLeftButtonUp+=(s,e)=>Toggle();island.MouseEnter+=(s,e)=>island.Background=B("#FF343434");island.MouseLeave+=(s,e)=>island.Background=B(open?"#BF585F68":"#C4272729");
 var menu=new ContextMenu();var quit=new MenuItem{Header="LUMI beenden"};quit.Click+=(s,e)=>Close();menu.Items.Add(quit);
 var winKey=new MenuItem{Header="Windows-Taste öffnet Lumi",IsCheckable=true};menu.Items.Add(winKey);
 winKey.Checked+=(s,e)=>{prefs.WindowsKey=true;Persist();callback=OnKey;hook=SetWindowsHookEx(13,callback,GetModuleHandle(null),0);};
 winKey.Unchecked+=(s,e)=>{prefs.WindowsKey=false;Persist();if(hook!=IntPtr.Zero)UnhookWindowsHookEx(hook);hook=IntPtr.Zero;};var autoMail=new MenuItem{Header="Gmail jede Minute abrufen",IsCheckable=true,IsChecked=prefs.AutoMail};
 autoMail.Click+=(s,e)=>{prefs.AutoMail=autoMail.IsChecked;Persist();Poll();};menu.Items.Add(autoMail);
 var limits=new MenuItem{Header="Codex-Limits anzeigen"};limits.Click+=(s,e)=>Dispatcher.BeginInvoke(new Action(Limits));menu.Items.Add(limits);
 var folderItem=new MenuItem{Header="Einstellungsordner öffnen"};folderItem.Click+=(s,e)=>Launch(data);menu.Items.Add(folderItem);island.ContextMenu=menu;
 Put(scene,island,672,0);Put(scene,sheet,340,62);
 var body=new Canvas{Background=Brushes.Transparent};
 mainPanel=Surface(body,650,false);Put(sheet,mainPanel,30,2);
 var head=new Canvas{Width=526,Height=64,Background=Brushes.Transparent};
 Put(body,head,0,0);
 time.FontWeight=FontWeights.Light;Put(head,time,26,10);Put(head,date,125,24);date.Foreground=B("#DADADA");
 Action<Canvas,string,double,Action,string,double> chip=(host,title,x,act,tip,w)=>{var b=Button(title,w,act,tip);b.Height=29;b.Background=Brushes.Transparent;b.BorderBrush=Brushes.Transparent;b.MouseLeave+=(s,e)=>b.Background=Brushes.Transparent;((TextBlock)b.Child).FontSize=13;Put(host,b,x,13);};
 chip(body,"Task-Manager",350,()=>Launch("taskmgr.exe"),"Task-Manager öffnen",125);
 chip(body,"Einstellungen",485,()=>Launch("ms-settings:"),"Windows-Einstellungen",130);
 var bar=new Canvas();var field=Glass(bar,606,46);field.Effect=null;field.Background=Fade(90,"#410D0E11","#27121419");field.BorderBrush=Fade(85,"#30FFFFFF","#55FFFFFF");field.CornerRadius=new CornerRadius(13);Put(body,field,21,65);
 var lens=new System.Windows.Shapes.Path{Data=Geometry.Parse("M 14,8 A 6,6 0 1 1 2,8 A 6,6 0 1 1 14,8 M 12,12 L 18,18"),Stroke=B("#F3F4F6"),StrokeThickness=1.6};Put(bar,lens,14,12);
 var placeholder=T("Apps und Einstellungen suchen",15,"#E2E2E2");placeholder.IsHitTestVisible=false;
 search.FontSize=15;Put(bar,placeholder,45,11);Put(bar,search,43,10);Put(bar,hint,467,13);hint.Text="Strg  +  Leertaste";hint.Foreground=B("#DDDDDD");
 bar.Background=Brushes.Transparent;bar.MouseLeftButtonDown+=(s,e)=>search.Focus();
 apps["YouTube"]="https://www.youtube.com";FillDock();
 Put(body,dock,19,117);
 brief=Surface(side,326,true);Put(sheet,brief,692,2);brief.Visibility=Visibility.Collapsed;
 var foot=new Canvas{Height=53,Width=606};Put(body,foot,21,195);
 Put(foot,new Border{Background=B("#30FFFFFF"),Height=1,Width=606},0,0);
 chip(foot,"E-Mails  ›",0,Mail,"Posteingang öffnen",78);
 mailText=(TextBlock)((Border)foot.Children[foot.Children.Count-1]).Child;
 var phone=new Canvas{Background=Brushes.Transparent,Cursor=Cursors.Hand,ToolTip="Smartphone-Link öffnen"};
 phone.MouseLeftButtonUp+=(s,e)=>Launch(Get("Smartphone-Link"));
 phone.Width=182;phone.Height=40;Put(foot,phone,102,9);Put(phone,T("iPhone",13),0,12);battery.FontSize=12;Put(phone,battery,49,13);
 Put(foot,T("CPU",11,"#E2E2E2"),290,23);Put(foot,cpu,320,20);Put(foot,T("RAM",11,"#E2E2E2"),374,23);Put(foot,ram,405,20);
 var player=new Canvas{Width=606,Height=57};Put(body,player,21,249);
 Put(player,new Border{Background=B("#30FFFFFF"),Height=1,Width=606},0,0);
 cover.MouseLeftButtonUp+=(s,e)=>Launch(Get("Spotify"));Put(player,cover,6,10);
 song.Width=artist.Width=395;song.FontWeight=FontWeights.SemiBold;Put(player,song,55,8);Put(player,artist,55,30);
 int pos=468;foreach(var pair in new[]{Tuple.Create("◀◀",177,"Zurück"),Tuple.Create("▶ Ⅱ",179,"Play / Pause"),Tuple.Create("▶▶",176,"Weiter")}){byte code=(byte)pair.Item2;chip(player,pair.Item1,pos,()=>Media(code),pair.Item3,37);pos+=45;}
 
 volume.ValueChanged+=(s,e)=>SetVolume();
 volume.Template=(ControlTemplate)System.Windows.Markup.XamlReader.Parse(SliderXaml);volume.Width=510;volume.Height=24;
 var sound=new Canvas{Width=606,Height=46};Put(body,sound,21,310);
 Put(sound,new Border{Background=B("#30FFFFFF"),Height=1,Width=606},0,0);
 var speaker=T("\uE767",17);speaker.FontFamily=new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets");speaker.Cursor=Cursors.Hand;speaker.Background=Brushes.Transparent;
 double before=50;speaker.MouseLeftButtonUp+=(s,e)=>{if(volume.Value>0){before=volume.Value;volume.Value=0;}else volume.Value=before;};
 var percent=T("",13,"#DADADA");volume.ValueChanged+=(s,e)=>percent.Text=volume.Value.ToString("0");
 Put(sound,speaker,12,14);Put(sound,volume,48,11);Put(sound,percent,572,14);
 dashboardItems=new UIElement[]{dock,foot,player,sound};popup=new Border{Child=results,Width=606};Put(body,popup,21,119);Filter();
 search.TextChanged+=(s,e)=>{placeholder.Visibility=search.Text.Length==0?Visibility.Visible:Visibility.Hidden;Filter();};
 PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape){if(search.Text.Length>0)search.Clear();else if(brief.IsVisible)brief.Visibility=Visibility.Collapsed;else HidePanel();}if(e.Key==Key.Enter)Launch(first);};
 foreach(var folder in new[]{Environment.SpecialFolder.Programs,Environment.SpecialFolder.CommonPrograms})try{foreach(var file in Directory.EnumerateFiles(Environment.GetFolderPath(folder),"*.lnk",SearchOption.AllDirectories)){var name=Path.GetFileNameWithoutExtension(file);if(!Regex.IsMatch(name,"Uninstall|Deinstall",RegexOptions.IgnoreCase)&&!apps.ContainsKey(name))apps.Add(name,file);}}catch(IOException){}catch(UnauthorizedAccessException){}
 SourceInitialized+=(s,e)=>{var h=new WindowInteropHelper(this).Handle;if(!RegisterHotKey(h,1,0x4002,32))hint.Text="Kürzel belegt";else HwndSource.FromHwnd(h).AddHook(Hook);};
 cpu.Text=ram.Text="–";Tick();live.Tick+=(s,e)=>RefreshWidgets();HidePanel();Loaded+=(s,e)=>{winKey.IsChecked=prefs.WindowsKey;Poll();var polling=new DispatcherTimer{Interval=TimeSpan.FromMinutes(1)};polling.Tick+=(a,b)=>Poll();polling.Start();};Closed+=(s,e)=>{if(hook!=IntPtr.Zero)UnhookWindowsHookEx(hook);};Deactivated+=(s,e)=>{if(open&&!dialog)HidePanel();};StateChanged+=(s,e)=>{if(WindowState==WindowState.Minimized){HidePanel();WindowState=WindowState.Normal;}};}
 IntPtr Hook(IntPtr h,int msg,IntPtr w,IntPtr l,ref bool done){if(msg==0x312){ShowPanel();done=true;}return IntPtr.Zero;}
 [STAThread] static void Main(string[] args){if(args.Length>0&&args[0]=="--test"){SelfTest();return;}bool fresh;var gate=new System.Threading.Mutex(true,"LumiDesktop",out fresh);if(!fresh)return;
 try{new Application().Run(new Lumi());}catch(Exception e){Log(e);MessageBox.Show("Lumi konnte nicht starten: "+e.Message);}GC.KeepAlive(gate);}
}

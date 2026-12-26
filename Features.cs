using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;

partial class Lumi
{
    readonly Canvas now = new Canvas();
    readonly TextBlock track = T("",13);
    readonly Image art = new Image { Width=30, Height=30, Stretch=Stretch.UniformToFill };
    bool playing; Border play;
    MenuItem keyOption, mailOption;
    readonly DispatcherTimer watch = new DispatcherTimer { Interval=TimeSpan.FromSeconds(4) };

    void SetupFeatures(MenuItem key, MenuItem mail)
    {
        keyOption=key;
        mailOption=mail;
        Put((Canvas)island.Child,now,0,0);
        Put(now,art,9,6);
        track.Width=173;
        track.FontWeight=FontWeights.SemiBold;
        Put(now,track,49,12);
        int x=224;
        foreach(byte code in new byte[]{177,179,176})
        {
            var control=Mini(code==177?"◀◀":code==176?"▶▶":"Ⅱ",36,()=>Media(code));
            control.Margin=new Thickness(0);
            control.ToolTip=code==177?"Zurück":code==176?"Weiter":"Play / Pause";
            control.MouseLeftButtonUp+=(s,e)=>e.Handled=true;
            if(code==179)play=control;
            Put(now,control,x,5);
            x+=40;
        }
        watch.Tick+=(s,e)=>{if(!open)Music();};
        Loaded+=(s,e)=>{if(!prefs.HideIsland){watch.Start();Music();}};
        ApplyLook();
    }

    void UpdateIsland()
    {
        if(play==null)return;
        bool active=session!=null && !prefs.HideIsland && !String.IsNullOrWhiteSpace(song.Text);
        SetIsland(active);
        track.Text=active?song.Text:"";
        now.ToolTip=track.Text+"  "+artist.Text;
        art.Source=active?cover.Source:null;
        ((TextBlock)play.Child).Text=!playing?"▶":"Ⅱ";
    }

    void SetIsland(bool active)
    {
        now.Visibility=active?Visibility.Visible:Visibility.Collapsed;
        ((Canvas)island.Child).Children[0].Visibility=active?Visibility.Hidden:Visibility.Visible;
        island.Width=active?354:46;
        island.Height=active?45:13;
        Canvas.SetLeft(island,695-island.Width/2);
        island.CornerRadius=active?new CornerRadius(0,0,17,17):new CornerRadius(0,0,7,7);
    }

    void ApplyLook()
    {
        foreach(var panel in new[]{mainPanel,brief})
        {
            var layers=(Grid)panel.Child;
            layers.Children[0].Opacity=prefs.LightGlass ? .82 : 1;
        }
        UpdateIsland();
    }

    void ToolsPanel(string title)
    {
        mailActive=false;
        currentList=null;
        account=null;
        Side(title);
    }

    void Option(string title,bool on,int y,Action change)
    {
        var row=Mini("",282,()=>{
            change();
            Persist();
            ApplyLook();
            Personalize();
        });
        row.Margin=new Thickness(0);
        row.Height=42;
        row.ToolTip=title;
        var line=new Canvas();
        Put(line,T(title,14),13,10);
        var trackSwitch=new Border{Width=39,Height=23,CornerRadius=new CornerRadius(12),
            Background=B(on?"#35B978":"#53506177"),
            Child=new Border{Width=19,Height=19,Margin=new Thickness(2),CornerRadius=new CornerRadius(10),
                Background=Brushes.White,HorizontalAlignment=on?HorizontalAlignment.Right:HorizontalAlignment.Left}};
        Put(line,trackSwitch,228,8);
        row.Child=line;
        Put(side,row,20,y);
    }

    void Personalize()
    {
        ToolsPanel("Lumi anpassen");
        Option("Musik in der Island",!prefs.HideIsland,55,()=>{
            prefs.HideIsland=!prefs.HideIsland;
            if(prefs.HideIsland)watch.Stop();else {watch.Start();Music();}
        });
        Option("Mehr Transparenz",prefs.LightGlass,106,()=>prefs.LightGlass=!prefs.LightGlass);
        Option("Dateien durchsuchen",!prefs.NoFiles,157,()=>{
            prefs.NoFiles=!prefs.NoFiles;
            files.Clear();
            fileAge=DateTime.MinValue;
        });
        Option("Windows-Taste",prefs.WindowsKey,208,()=>keyOption.IsChecked=!prefs.WindowsKey);
        Option("Gmail jede Minute",prefs.AutoMail,259,()=>{
            prefs.AutoMail=!prefs.AutoMail;
            mailOption.IsChecked=prefs.AutoMail;
            Poll();
        });
        Put(side,T("Änderungen werden lokal gespeichert",12,"#DADADA"),25,320);
    }

    void Quick()
    {
        ToolsPanel("Kontrollzentrum");
        var names=new[]{"WLAN","Bluetooth","Anzeige","Audioausgabe","Task-Manager","Windows"};
        var paths=new[]{"ms-settings:network-wifi","ms-settings:bluetooth","ms-settings:display","ms-settings:sound","taskmgr.exe","ms-settings:"};
        var glyphs=new[]{"\uE701","\uE702","\uE706","\uE767","\uE9D9","\uE713"};
        for(int i=0;i<names.Length;i++)
        {
            string target=paths[i];
            var tile=Mini(names[i],137,()=>Launch(target));
            tile.Height=68;
            tile.CornerRadius=new CornerRadius(15);
            tile.Margin=new Thickness(0);
            tile.Background=Fade(120,"#38FFFFFF","#11FFFFFF");
            var inner=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
            var icon=T(glyphs[i],18,"#AEE1FF");
            icon.FontFamily=new FontFamily("Segoe MDL2 Assets");
            icon.HorizontalAlignment=HorizontalAlignment.Center;
            icon.Margin=new Thickness(0,0,0,5);
            inner.Children.Add(icon);
            var label=(TextBlock)tile.Child;
            tile.Child=inner;
            inner.Children.Add(label);
            Put(side,tile,20+i%2*146,54+i/2*76);
        }
        Put(side,T("Lautstärke",13),23,284);
        var level=new Slider{Template=volume.Template,Height=24,Width=181,Maximum=100,IsMoveToPointEnabled=true};
        level.SetBinding(Slider.ValueProperty,new System.Windows.Data.Binding("Value"){Source=volume,Mode=System.Windows.Data.BindingMode.TwoWay});
        Put(side,level,118,281);
        Put(side,T("Helligkeit",13),23,319);
        var fallback=Mini("Anzeige öffnen  ↗",175,()=>Launch("ms-settings:display"));
        Put(side,fallback,116,305);
        if(open)Brightness(fallback);
        ReadVolume();
    }

    static byte? MonitorLevel(byte? value)
    {
        string type=value.HasValue?"WmiMonitorBrightnessMethods":"WmiMonitorBrightness";
        try{
            using(var query=new System.Management.ManagementObjectSearcher(@"root\WMI","SELECT * FROM "+type+" WHERE Active = TRUE"))
            using(var monitors=query.Get()){
                foreach(System.Management.ManagementObject monitor in monitors)
                using(monitor){
                    if(!value.HasValue)return Convert.ToByte(monitor["CurrentBrightness"]);
                    var result=monitor.InvokeMethod("WmiSetBrightness",new object[]{0u,value.Value});
                    if(Convert.ToUInt32(result)==0)return value;
                }
            }
        }catch(Exception){}
        return null;
    }

    async void Brightness(Border fallback)
    {
        var current=await Task.Run(()=>MonitorLevel(null));
        if(!current.HasValue||!side.Children.Contains(fallback))return;
        fallback.Visibility=Visibility.Hidden;
        var light=new Slider{Template=volume.Template,Height=24,Width=181,Maximum=100,
            Value=current.Value,IsMoveToPointEnabled=true,ToolTip="Displayhelligkeit"};
        Put(side,light,118,316);
        var delay=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(240)};
        delay.Tick+=async (s,e)=>{
            delay.Stop();
            light.IsEnabled=false;
            byte next=(byte)Math.Round(light.Value);
            var result=await Task.Run(()=>MonitorLevel(next));
            if(!result.HasValue){
                light.Visibility=Visibility.Hidden;
                fallback.Visibility=Visibility.Visible;
            }else light.IsEnabled=true;
        };
        light.ValueChanged+=(s,e)=>{delay.Stop();delay.Start();};
    }

    class Calculation
    {
        string input;
        int pos;
        bool Eat(char op)
        {
            while(pos<input.Length && input[pos]==' ')pos++;
            if(pos>=input.Length||input[pos]!=op)return false;
            pos++;
            return true;
        }

        decimal Atom()
        {
            if(Eat('-'))return -Atom();
            if(Eat('+'))return Atom();
            if(Eat('(')){
                decimal value=Sum();
                if(!Eat(')'))throw new FormatException();
                return value;
            }
            int start=pos;
            while(pos<input.Length && (Char.IsDigit(input[pos])||input[pos]=='.'))pos++;
            return Decimal.Parse(input.Substring(start,pos-start),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture);
        }

        decimal Product()
        {
            decimal n=Atom();
            while(true){
                if(Eat('*'))n*=Atom();
                else if(Eat('/'))n/=Atom();
                else return n;
            }
        }

        decimal Sum()
        {
            decimal n=Product();
            while(true){
                if(Eat('+'))n+=Product();
                else if(Eat('-'))n-=Product();
                else return n;
            }
        }

        public static string Solve(string q)
        {
            if(q.Length>120||q.IndexOfAny("+-*/×÷".ToCharArray())<0||
               q.Any(c=>!"0123456789.,+-*/×÷() ".Contains(c)))return null;
            var calc=new Calculation{input=q.Replace(',','.').Replace('×','*').Replace('÷','/')};
            try{
                var result=calc.Sum();
                return calc.pos==q.Length?result.ToString("0.############################",CultureInfo.GetCultureInfo("de-DE")):null;
            }catch(FormatException){return null;}
             catch(ArithmeticException){return "Rechenfehler";}
        }
    }

    string answer;
    void CopyAnswer()
    {
        if(answer=="Rechenfehler")return;
        try{Clipboard.SetText(answer);hint.Text="Kopiert";}
        catch(System.Runtime.InteropServices.COMException){hint.Text="Kopieren fehlgeschlagen";}
    }

    List<string> files=new List<string>();
    DateTime fileAge;
    bool indexing;

    static List<string> ReadNames()
    {
        var list=new List<string>();
        var timer=System.Diagnostics.Stopwatch.StartNew();
        var dirs=new Queue<string>(new[]{
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads")
        });
        int roots=dirs.Count;
        while(dirs.Count>0){
            string dir=dirs.Dequeue();
            bool root=roots-- > 0;
            try{
                if(String.IsNullOrEmpty(dir)||dir.StartsWith(@"\\")||(File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0)continue;
                foreach(var entry in new DirectoryInfo(dir).EnumerateFileSystemInfos()){
                    if(list.Count>=3000||timer.ElapsedMilliseconds>1500)return list;
                    if((entry.Attributes&(FileAttributes.Hidden|FileAttributes.System|FileAttributes.ReparsePoint))!=0)continue;
                    if(entry is DirectoryInfo){
                        if(root)dirs.Enqueue(entry.FullName);
                    }else if(!System.Text.RegularExpressions.Regex.IsMatch(entry.Extension,@"^\.(pdf|txt|docx|xlsx|pptx|png|jpe?g|webp|mp3|mp4|md|csv)$",System.Text.RegularExpressions.RegexOptions.IgnoreCase))continue;
                    list.Add(entry.FullName);
                }
            }catch(IOException){}catch(UnauthorizedAccessException){}
        }
        return list;
    }

    async void IndexFiles()
    {
        if(indexing||DateTime.UtcNow-fileAge<TimeSpan.FromMinutes(1))return;
        indexing=true;
        try{
            var names=await Task.Run(()=>ReadNames());
            if(prefs.NoFiles)return;
            files=names;
            fileAge=DateTime.UtcNow;
            if(open && search.Text.Trim().Length>=2 && answer==null)Filter();
        }catch(Exception e){Log(e);}
        finally{indexing=false;}
    }

    void Matches(string q)
    {
        answer=Calculation.Solve(q);
        hint.Text="Strg  +  Leertaste";
        if(q.Length==0)return;
        if(answer!=null){
            var result=Mini(answer=="Rechenfehler"?"Nicht berechenbar":"=  "+answer+"     ·     Enter zum Kopieren",598,CopyAnswer);
            result.Height=47;
            results.Children.Add(result);
            return;
        }
        bool local=!prefs.NoFiles && q.Length>=2;
        if(local && open)IndexFiles();
        var paths=local?files.Where(p=>Path.GetFileName(p).IndexOf(q,StringComparison.CurrentCultureIgnoreCase)>=0)
            .OrderBy(p=>!Path.GetFileName(p).StartsWith(q,StringComparison.CurrentCultureIgnoreCase)).Take(4).ToList():new List<string>();
        foreach(var a in apps.Where(a=>a.Key.IndexOf(q,StringComparison.CurrentCultureIgnoreCase)>=0)
            .OrderBy(a=>!a.Key.StartsWith(q,StringComparison.CurrentCultureIgnoreCase)).ThenBy(a=>a.Key.Length).Take(paths.Count>0?3:4)){
            if(first==null)first=a.Value;
            results.Children.Add(SearchRow(a.Key,a.Value,results.Children.Count==0));
        }
        foreach(string path in paths.Take(4-results.Children.Count)){
            if(first==null)first=path;
            var row=Mini(Path.GetFileName(path)+"    ·    "+Path.GetFileName(Path.GetDirectoryName(path)),598,()=>Launch(path));
            row.ToolTip=path;
            row.Height=47;
            results.Children.Add(row);
        }
        if(first==null)results.Children.Add(new Border{Child=T(local&&indexing?"Dateien werden gesucht …":"Keine Treffer",14),Height=50,Padding=new Thickness(14,0,0,0)});
    }
}

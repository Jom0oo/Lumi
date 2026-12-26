using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Effects;

partial class Lumi
{
    static LinearGradientBrush Fade(double angle, params string[] colors)
    {
        string key=angle+"|"+string.Join("|",colors);
        LinearGradientBrush cached;
        if(gradients.TryGetValue(key,out cached))return cached;
        var brush = new LinearGradientBrush(Colors.Transparent,Colors.Transparent,angle);
        brush.GradientStops.Clear();
        for(int i=0;i<colors.Length;i++)
            brush.GradientStops.Add(new GradientStop(Tone(colors[i]), i/(double)(colors.Length-1)));
        gradients[key]=brush;
        return brush;
    }

    Border SearchRow(string name,string path,bool top)
    {
        var row=Tile(name,path,false);
        row.Margin=new Thickness(0,3,0,3);
        row.Width=606;
        row.Height=49;
        row.CornerRadius=new CornerRadius(13);
        row.BorderThickness=new Thickness(1);
        var normal=top ? Fade(110,"#B3FFFFFF","#77FFFFFF","#66CBE6FF") : Fade(110,"#12FFFFFF","#08FFFFFF","#12EDF7FF");
        var edge=top ? Fade(70,"#89FFFFFF","#21FFFFFF","#4DFFFFFF") : Fade(70,"#28FFFFFF","#08FFFFFF","#1EFFFFFF");
        row.Background=normal;
        row.BorderBrush=edge;
        row.MouseEnter+=(s,e)=>{row.Background=Fade(110,"#50FFF4E9","#30FFFFFF","#42D9EEFF");row.BorderBrush=B("#84FFFFFF");};
        row.MouseLeave+=(s,e)=>{row.Background=normal;row.BorderBrush=edge;};
        var stack=(StackPanel)row.Child;
        stack.Margin=new Thickness(5,0,0,0);
        var label=(TextBlock)stack.Children[stack.Children.Count-1];
        label.Width=502;
        label.FontSize=15;
        if(top)label.FontWeight=FontWeights.SemiBold;
        var cue=T(top?"↵":"↗",17,"#E6FFFFFF");
        stack.Children.Add(cue);
        return row;
    }
    static Border Surface(Canvas content, double width, bool sidebar)
    {
        var layers = new Grid();
        var radius = new CornerRadius(27);
        var baseLayer = new Border {
            CornerRadius=radius,
            Background=Fade(87,sidebar?"#ECF4F9FF":"#E5E5F3FE","#E0F6FAFF","#D1E8ECE9","#D7DEE5E7"),
            Effect=new DropShadowEffect { BlurRadius=22, ShadowDepth=6, Opacity=.32 }
        };
        layers.Children.Add(baseLayer);
        layers.Children.Add(new Border {
            CornerRadius=radius,
            Background=Fade(119,"#29FFE1C7","#06FFFFFF","#01FFFFFE","#10C8E1FF","#04FFFFFF"),
            IsHitTestVisible=false
        });
        layers.Children.Add(new Border {
            CornerRadius=radius,BorderThickness=new Thickness(1.35),
            BorderBrush=Fade(53,"#DEFFF6EE","#6FFFE5CC","#25FFFFFF","#16FFFFFF","#48C4DBEB","#A4FFFFFF"),
            IsHitTestVisible=false
        });
        layers.Children.Add(new Border {
            CornerRadius=new CornerRadius(25),Margin=new Thickness(2),
            BorderThickness=new Thickness(1,1,1,0),
            BorderBrush=Fade(90,"#35FFFFFF","#01FFFFFF","#00FFFFFF"),
            IsHitTestVisible=false
        });
        content.Margin=new Thickness(sidebar?1:189,1,1,1);
        layers.Children.Add(content);
        return new Border { Width=width,Height=362,Child=layers };
    }

    // Retain native scrolling, page clicks, thumb dragging and keyboard access.
    const string ScrollStyle=@"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
      xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='{x:Type ScrollBar}'>
      <Setter Property='Width' Value='15'/>
      <Setter Property='Template'>
       <Setter.Value><ControlTemplate TargetType='{x:Type ScrollBar}'>
        <Grid Background='Transparent' Margin='0,3'>
         <Grid.Resources>
          <Style TargetType='{x:Type RepeatButton}'>
           <Setter Property='Focusable' Value='False'/>
           <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='{x:Type RepeatButton}'><Border Background='Transparent'/></ControlTemplate></Setter.Value></Setter>
          </Style>
         </Grid.Resources>
         <Border Width='3' Background='#17617888' CornerRadius='2'/>
         <Track x:Name='PART_Track' IsDirectionReversed='True' Orientation='Vertical'>
          <Track.DecreaseRepeatButton><RepeatButton Command='ScrollBar.PageUpCommand'/></Track.DecreaseRepeatButton>
          <Track.Thumb><Thumb MinHeight='26' Cursor='Hand'>
           <Thumb.Template><ControlTemplate TargetType='{x:Type Thumb}'>
            <Grid Background='Transparent'><Border x:Name='Grip' Background='#80617888' CornerRadius='4' Width='4'/></Grid>
            <ControlTemplate.Triggers>
             <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Grip' Property='Width' Value='6'/><Setter TargetName='Grip' Property='Background' Value='#D9FFFFFF'/></Trigger>
             <Trigger Property='IsDragging' Value='True'><Setter TargetName='Grip' Property='Width' Value='6'/><Setter TargetName='Grip' Property='Background' Value='White'/></Trigger>
            </ControlTemplate.Triggers>
           </ControlTemplate></Thumb.Template>
          </Thumb></Track.Thumb>
          <Track.IncreaseRepeatButton><RepeatButton Command='ScrollBar.PageDownCommand'/></Track.IncreaseRepeatButton>
         </Track>
        </Grid>
       </ControlTemplate></Setter.Value>
      </Setter>
    </Style>";

    static ScrollViewer MailViewer(StackPanel list)
    {
        var viewer=new ScrollViewer { Content=list,Height=225,Width=297,
            VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,
            PanningMode=PanningMode.VerticalOnly,CanContentScroll=false };
        viewer.Resources[typeof(ScrollBar)]=(Style)System.Windows.Markup.XamlReader.Parse(ScrollStyle);
        return viewer;
    }
}

partial class Lumi
{
    System.Action<string> selectNav = delegate { };
    void Navigation(Canvas body)
    {
        var rail=new Canvas{Width=188,Height=360};
        Put(body,rail,-188,0);
        Put(rail,new Border{Width=188,Height=360,CornerRadius=new CornerRadius(26,0,0,26),
            Background=Fade(90,"#324A99CB","#11729EAC","#24798176"),
            BorderThickness=new Thickness(0,0,1.3,0),BorderBrush=B("#CFFFFFFF")},0,0);
        var brand=T("Lumi",21);brand.FontWeight=FontWeights.SemiBold;Put(rail,brand,21,17);
        Put(rail,T("Favoriten",12,"#777777"),21,66);
        NavRow(rail,89,"\uE80F","Übersicht",()=>{search.Clear();brief.Visibility=Visibility.Collapsed;search.Focus();},true);
        NavRow(rail,125,"\uE896","Downloads",()=>Launch("shell:Downloads"),false);
        NavRow(rail,161,"\uE8A5","Dokumente",()=>Launch("shell:Personal"),false);
        NavRow(rail,197,"\uE7F4","Desktop",()=>Launch("shell:Desktop"),false);
        Put(rail,T("System",12,"#777777"),21,246);
        NavRow(rail,269,"\uE9E9","Kontrollzentrum",Quick,false);
        NavRow(rail,305,"\uE713","Einstellungen",Personalize,false);
    }

    void NavRow(Canvas rail,int y,string glyph,string label,System.Action action,bool home)
    {
        var row=Mini(label,164,action);
        var line=new Canvas();
        var icon=T(glyph,15);
        icon.FontFamily=new FontFamily("Segoe MDL2 Assets");
        Put(line,icon,11,8);
        Put(line,T(label,14),37,5);
        row.Child=line;
        row.Margin=new Thickness(0);
        row.CornerRadius=new CornerRadius(10);
        row.BorderBrush=home?B("#BCFFFFFF"):Brushes.Transparent;
        var normal=home?Fade(100,"#88FFFFFF","#4DFFFFFF"):Fade(0,"#00FFFFFF","#00FFFFFF");
        selectNav+=section=>{
            bool selected=section==label;
            normal=selected?Fade(100,"#88FFFFFF","#4DFFFFFF"):Fade(0,"#00FFFFFF","#00FFFFFF");
            row.BorderBrush=selected?B("#BCFFFFFF"):Brushes.Transparent;
            row.Background=normal;
        };
        row.Background=normal;
        row.MouseEnter+=(s,e)=>row.Background=B("#A0FFFFFF");
        row.MouseLeave+=(s,e)=>row.Background=normal;
        Put(rail,row,12,y);
    }
}

partial class Lumi
{
    static bool dark;
    static readonly System.Collections.Generic.Dictionary<string,LinearGradientBrush> gradients =
        new System.Collections.Generic.Dictionary<string,LinearGradientBrush>();

    static Color Tone(string hex)
    {
        if(dark){
            switch(hex){
                case "#192330": case "#152333": case "#20354A": hex="#F4F7FC";break;
                case "#425365": case "#415066": case "#455466":hex="#C4CFDD";break;
                case "#2467CD": case "#245DC7":hex="#83BCFF";break;
                case "#EBE6F2FA": case "#F5EBF6FF":hex="#F01B202A";break;
                case "#FFF7FBFF":hex="#FF343D4B";break;
                case "#E5E5F3FE": case "#ECF4F9FF":hex="#F329313F";break;
                case "#E0F6FAFF":hex="#EF202632";break;
                case "#D1E8ECE9":hex="#EE191E27";break;
                case "#D7DEE5E7":hex="#F0141820";break;
                case "#2021384A": case "#23293B50":hex="#25FFFFFF";break;
                case "#66CBE6FF": case "#42D9EEFF":hex="#334C91F2";break;
                default:
                    if(hex.Length==9 && hex.EndsWith("FFFFFF")){
                        var c=(Color)ColorConverter.ConvertFromString(hex);
                        c.A=(byte)(c.A*.32);
                        return c;
                    }
                    break;
            }
        }
        return (Color)ColorConverter.ConvertFromString(hex);
    }

    static void Theme(bool enabled)
    {
        if(enabled==dark)return;
        dark=enabled;
        foreach(var pair in brushes)((SolidColorBrush)pair.Value).Color=Tone(pair.Key);
        foreach(var pair in gradients){
            var keys=pair.Key.Split('|');
            for(int i=0;i<pair.Value.GradientStops.Count;i++)
                pair.Value.GradientStops[i].Color=Tone(keys[i+1]);
        }
    }

    void Reveal()
    {
        if(!SystemParameters.ClientAreaAnimation)return;
        var scale=new ScaleTransform(1,1,261,0);
        var slide=new TranslateTransform();
        var motion=new TransformGroup();
        motion.Children.Add(scale);
        motion.Children.Add(slide);
        sheet.RenderTransform=motion;
        scale.BeginAnimation(ScaleTransform.ScaleXProperty,Opening(.90,1,270));
        scale.BeginAnimation(ScaleTransform.ScaleYProperty,Opening(.80,1,300));
        slide.BeginAnimation(TranslateTransform.YProperty,Opening(-32,0,290));
        sheet.BeginAnimation(OpacityProperty,Opening(0,1,170));
    }

    static System.Windows.Media.Animation.DoubleAnimation Opening(double from,double to,int ms)
    {
        return new System.Windows.Media.Animation.DoubleAnimation(from,to,System.TimeSpan.FromMilliseconds(ms)){
            EasingFunction=new System.Windows.Media.Animation.CubicEase{EasingMode=System.Windows.Media.Animation.EasingMode.EaseOut},
            FillBehavior=System.Windows.Media.Animation.FillBehavior.Stop
        };
    }
}

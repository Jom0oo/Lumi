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
        var brush = new LinearGradientBrush(Colors.Transparent,Colors.Transparent,angle);
        brush.GradientStops.Clear();
        for(int i=0;i<colors.Length;i++)
            brush.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(colors[i]), i/(double)(colors.Length-1)));
        brush.Freeze();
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
        var normal=top ? Fade(110,"#3BFFF6EB","#1FFFFFFF","#2BCBE6FF") : Fade(110,"#12FFFFFF","#08FFFFFF","#12EDF7FF");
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
        var radius = new CornerRadius(21);
        var baseLayer = new Border {
            CornerRadius=radius,
            Background=Fade(87,sidebar?"#B4323132":"#953B3431","#A8252528","#AB212329","#BD11151B"),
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
            CornerRadius=new CornerRadius(19),Margin=new Thickness(2),
            BorderThickness=new Thickness(1,1,1,0),
            BorderBrush=Fade(90,"#35FFFFFF","#01FFFFFF","#00FFFFFF"),
            IsHitTestVisible=false
        });
        content.Margin=new Thickness(1);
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
         <Border Width='3' Background='#13FFFFFF' CornerRadius='2'/>
         <Track x:Name='PART_Track' IsDirectionReversed='True' Orientation='Vertical'>
          <Track.DecreaseRepeatButton><RepeatButton Command='ScrollBar.PageUpCommand'/></Track.DecreaseRepeatButton>
          <Track.Thumb><Thumb MinHeight='26' Cursor='Hand'>
           <Thumb.Template><ControlTemplate TargetType='{x:Type Thumb}'>
            <Grid Background='Transparent'><Border x:Name='Grip' Background='#8AFFFFFF' CornerRadius='4' Width='4'/></Grid>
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

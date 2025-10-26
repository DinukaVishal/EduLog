using System;
using System.Windows;
using WpfColor = System.Windows.Media.Color;
using WpfColorConverter = System.Windows.Media.ColorConverter;
using WpfUserControl = System.Windows.Controls.UserControl;
using WpfButton = System.Windows.Controls.Button;
using WpfStackPanel = System.Windows.Controls.StackPanel;
using WpfTextBlock = System.Windows.Controls.TextBlock;
using WpfOrientation = System.Windows.Controls.Orientation;
using System.Windows.Media;
using MaterialDesignThemes.Wpf;

namespace EduLog.UI.Components
{
  public partial class Sidebar : WpfUserControl
 {
    public event EventHandler<string>? NavigationRequested;
 private string? activeButton;

 public Sidebar()
 {
      InitializeComponent();
     }

  public void AddNavigationButton(string iconKind, string text, string page)
    {
        // Parse the icon kind from string
  PackIconKind kind;
       if (!Enum.TryParse(iconKind, out kind))
      {
        kind = PackIconKind.Circle; // Fallback icon
            }

     var icon = new PackIcon
      {
       Kind = kind,
    Width = 20,
        Height = 20,
       Margin = new Thickness(0, 0, 10, 0),
    VerticalAlignment = VerticalAlignment.Center
 };

     var button = new WpfButton
  {
       Content = new WpfStackPanel
 {
     Orientation = WpfOrientation.Horizontal,
     Children =
    {
    icon,
   new WpfTextBlock { Text = text, FontSize = 14, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center }
     }
  },
   Tag = page,
         Height = 50,
 Margin = new Thickness(0, 0, 0, 5),
   Background = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#2d2d30")),
 Foreground = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#FFFFFF")),
    BorderThickness = new Thickness(0),
  Cursor = System.Windows.Input.Cursors.Hand,
      HorizontalContentAlignment = System.Windows.HorizontalAlignment.Left,
  Padding = new Thickness(20, 0, 0, 0),
 Style = null
        };

  button.Click += NavButton_Click;
   NavigationButtons.Children.Add(button);
   }

private void NavButton_Click(object sender, RoutedEventArgs e)
   {
   var button = (WpfButton)sender;
       string page = button.Tag.ToString() ?? "";

 // Update active button styling
    foreach (var child in NavigationButtons.Children)
    {
     if (child is WpfButton btn)
      {
btn.Background = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#2d2d30"));
       btn.Foreground = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#FFFFFF"));
  }
  }

button.Background = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#F9B233"));
button.Foreground = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#1e1e1e"));
 activeButton = page;

  NavigationRequested?.Invoke(this, page);
 }

  public void SetActivePage(string page)
  {
foreach (var child in NavigationButtons.Children)
 {
     if (child is WpfButton btn && btn.Tag.ToString() == page)
    {
btn.Background = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#F9B233"));
      btn.Foreground = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#1e1e1e"));
  activeButton = page;
}
     else if (child is WpfButton otherBtn)
     {
  otherBtn.Background = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#2d2d30"));
   otherBtn.Foreground = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#FFFFFF"));
  }
   }
     }
    }
}

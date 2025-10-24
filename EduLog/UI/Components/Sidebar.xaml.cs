using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EduLog.UI.Components
{
    public partial class Sidebar : UserControl
    {
      public event EventHandler<string>? NavigationRequested;
        private string? activeButton;

 public Sidebar()
        {
            InitializeComponent();
     }

        public void AddNavigationButton(string icon, string text, string page)
        {
            var button = new Button
  {
         Content = new StackPanel
       {
       Orientation = Orientation.Horizontal,
              Children =
    {
        new TextBlock { Text = icon, FontSize = 18, Margin = new Thickness(0, 0, 10, 0) },
     new TextBlock { Text = text, FontSize = 14, FontWeight = FontWeights.SemiBold }
     }
  },
   Tag = page,
         Height = 50,
 Margin = new Thickness(0, 0, 0, 5),
       Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2d2d30")),
 Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF")),
            BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand,
        HorizontalContentAlignment = HorizontalAlignment.Left,
  Padding = new Thickness(20, 0, 0, 0),
         Style = null
        };

     button.Click += NavButton_Click;
            NavigationButtons.Children.Add(button);
        }

private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
       string page = button.Tag.ToString() ?? "";

    // Update active button styling
        foreach (var child in NavigationButtons.Children)
    {
     if (child is Button btn)
      {
    btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2d2d30"));
  }
  }

     button.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F9B233"));
button.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1e1e1e"));
 activeButton = page;

  NavigationRequested?.Invoke(this, page);
   }

  public void SetActivePage(string page)
  {
foreach (var child in NavigationButtons.Children)
 {
     if (child is Button btn && btn.Tag.ToString() == page)
    {
      btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F9B233"));
      btn.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1e1e1e"));
  activeButton = page;
         }
     else if (child is Button otherBtn)
     {
  otherBtn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2d2d30"));
   otherBtn.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
  }
       }
        }
    }
}

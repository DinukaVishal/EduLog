using EduLog.Security;
using EduLog.UI.Login;
using EduLog.UI.Dialogs;
using System;
using System.Windows;
using WpfUserControl = System.Windows.Controls.UserControl;

namespace EduLog.UI.Components
{
  public partial class HeaderBar : WpfUserControl
 {
        public event EventHandler? LogoutRequested;

      public HeaderBar()
   {
      InitializeComponent();
     LoadUserInfo();
    }

     private void LoadUserInfo()
  {
  if (SessionManager.IsLoggedIn)
            {
       txtUsername.Text = SessionManager.GetUserCode() ?? "User";  // Show code instead of username
  txtRole.Text = SessionManager.GetRole();
     }
        }

  public void SetPageTitle(string title)
 {
  txtPageTitle.Text = title;
    }

   private void btnLogout_Click(object sender, RoutedEventArgs e)
 {
     var dialog = new LogoutDialog
          {
    Owner = Window.GetWindow(this)
          };
    
    if (dialog.ShowDialog() == true)
   {
   LogoutRequested?.Invoke(this, EventArgs.Empty);
}
 }
    }
}

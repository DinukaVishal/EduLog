using EduLog.Security;
using EduLog.UI.Login;
using System;
using System.Windows;
using WpfUserControl = System.Windows.Controls.UserControl;
using WpfMessageBox = System.Windows.MessageBox;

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
var result = WpfMessageBox.Show("Are you sure you want to logout?", 
  "Confirm Logout", 
   MessageBoxButton.YesNo, 
 MessageBoxImage.Question);

  if (result == MessageBoxResult.Yes)
  {
   LogoutRequested?.Invoke(this, EventArgs.Empty);
}
   }
    }
}

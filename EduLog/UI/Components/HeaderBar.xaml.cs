using EduLog.Security;
using EduLog.UI.Login;
using System;
using System.Windows;
using System.Windows.Controls;

namespace EduLog.UI.Components
{
    public partial class HeaderBar : UserControl
 {
        public event EventHandler? LogoutRequested;

        public HeaderBar()
   {
         InitializeComponent();
     LoadUserInfo();
    }

        private void LoadUserInfo()
    {
  if (SessionManager.CurrentUser != null)
        {
         txtUsername.Text = SessionManager.CurrentUser.Username;
      txtRole.Text = SessionManager.CurrentUser.Role;
  }
        }

        public void SetPageTitle(string title)
 {
    txtPageTitle.Text = title;
        }

   private void btnLogout_Click(object sender, RoutedEventArgs e)
 {
var result = MessageBox.Show("Are you sure you want to logout?", 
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

using System.Windows;

namespace EduLog.UI.Dialogs
{
    public partial class LogoutDialog : Window
    {
        public LogoutDialog()
        {
   InitializeComponent();
        }

   private void btnCancel_Click(object sender, RoutedEventArgs e)
     {
            DialogResult = false;
  Close();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
    }
    }
}

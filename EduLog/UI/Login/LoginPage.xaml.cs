using EduLog.Controllers;
using EduLog.Security;
using EduLog.UI.Dashboards;
using EduLog.UI.Admin;
using System.Windows;
using System.Windows.Controls;

namespace EduLog.UI.Login
{
public partial class LoginPage : Window
    {
  private bool isPasswordVisible = false;

   public LoginPage()
  {
       InitializeComponent();
   }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
   {
            // Hide previous error
     txtError.Visibility = Visibility.Collapsed;

        // Validate inputs
string usernameOrEmail = txtUsername.Text.Trim();
          string password = isPasswordVisible ? txtPasswordVisible.Text : txtPassword.Password;
   string role = ((ComboBoxItem)cmbRole.SelectedItem).Content.ToString() ?? "Student";

            if (string.IsNullOrEmpty(usernameOrEmail))
  {
     ShowError("Please enter your username or email.");
        return;
  }

       if (string.IsNullOrEmpty(password))
       {
     ShowError("Please enter your password.");
   return;
            }

// Attempt login
 var (success, user, message) = AuthController.Login(usernameOrEmail, password, role);

     if (success && user != null)
 {
     // Set session
   SessionManager.Login(user, null);

  // Open appropriate dashboard based on role
      if (user.Role == "Teacher")
      {
   // Launch Windows Forms Admin Dashboard for teachers
         this.Hide(); // Hide WPF login window (don't close)
        
        // Launch admin dashboard and wait for it to close
    AdminDashboardLauncher.LaunchAdminDashboardAndWait();
     
       // When admin dashboard closes, logout and show login again
        SessionManager.Logout();
        ClearLoginForm();
 this.Show(); // Show login window again
   }
  else // Student
         {
         // Get student ID for students
          int? studentId = AuthController.GetStudentId(user.Id);
    if (studentId == null)
 {
    ShowError("Student profile not found.");
    return;
  }
      
         // Update session with student ID
     SessionManager.Login(user, studentId);
    
     // Open WPF Student Dashboard
      var studentDashboard = new StudentDashboard();
      studentDashboard.Show();
   this.Close();
     }
    }
 else
    {
ShowError(message);
     }
        }

        private void btnTogglePassword_Click(object sender, RoutedEventArgs e)
  {
     isPasswordVisible = !isPasswordVisible;

            if (isPasswordVisible)
   {
  txtPasswordVisible.Text = txtPassword.Password;
     txtPassword.Visibility = Visibility.Collapsed;
   txtPasswordVisible.Visibility = Visibility.Visible;
     btnTogglePassword.Content = "??";
  }
      else
            {
    txtPassword.Password = txtPasswordVisible.Text;
         txtPasswordVisible.Visibility = Visibility.Collapsed;
   txtPassword.Visibility = Visibility.Visible;
 btnTogglePassword.Content = "??";
          }
    }

        private void ShowError(string message)
        {
  txtError.Text = message;
  txtError.Visibility = Visibility.Visible;
     }

  /// <summary>
        /// Clear login form fields
        /// </summary>
    private void ClearLoginForm()
        {
 txtUsername.Text = string.Empty;
     txtPassword.Password = string.Empty;
 txtPasswordVisible.Text = string.Empty;
    txtError.Visibility = Visibility.Collapsed;
   cmbRole.SelectedIndex = 1; // Reset to Student
        }
    }
}

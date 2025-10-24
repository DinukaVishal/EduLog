using EduLog.Controllers;
using EduLog.Security;
using EduLog.UI.Dashboards;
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
     // Get student ID if logging in as student
                int? studentId = null;
      if (user.Role == "Student")
         {
 studentId = AuthController.GetStudentId(user.Id);
       if (studentId == null)
         {
               ShowError("Student profile not found.");
return;
   }
        }

        // Set session
         SessionManager.Login(user, studentId);

          // Open appropriate dashboard
          if (user.Role == "Teacher")
      {
    var teacherDashboard = new TeacherDashboard();
           teacherDashboard.Show();
   }
             else
         {
        var studentDashboard = new StudentDashboard();
      studentDashboard.Show();
     }

     this.Close();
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
    }
}

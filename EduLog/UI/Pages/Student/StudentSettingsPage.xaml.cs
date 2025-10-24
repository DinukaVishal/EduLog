using EduLog.Controllers;
using EduLog.Security;
using EduLog.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfColor = System.Windows.Media.Color;

namespace EduLog.UI.Pages.Student
{
    public partial class StudentSettingsPage : Page
    {
        public StudentSettingsPage()
        {
            InitializeComponent();
     LoadUserInfo();
        }

        private void LoadUserInfo()
      {
       try
    {
        if (SessionManager.CurrentUser != null)
      {
 txtUsername.Text = SessionManager.CurrentUser.Username;
  txtRole.Text = SessionManager.CurrentUser.Role;

     // Load student info
 if (SessionManager.CurrentStudentId.HasValue)
  {
   var student = StudentController.GetStudentById(SessionManager.CurrentStudentId.Value);
   if (student != null)
{
           txtStudentCode.Text = student.StudentCode;
     txtFullName.Text = $"{student.FirstName} {student.LastName}";
}
      }
        }
   }
catch (Exception ex)
 {
      ShowMessage($"Error loading user info: {ex.Message}", false);
  }
        }

        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
   {
            try
  {
      // Validate inputs
      string currentPassword = txtCurrentPassword.Password;
string newPassword = txtNewPassword.Password;
      string confirmPassword = txtConfirmPassword.Password;

     if (string.IsNullOrWhiteSpace(currentPassword))
     {
 ShowMessage("Please enter your current password", false);
txtCurrentPassword.Focus();
       return;
     }

         if (string.IsNullOrWhiteSpace(newPassword))
      {
    ShowMessage("Please enter a new password", false);
               txtNewPassword.Focus();
         return;
        }

    if (string.IsNullOrWhiteSpace(confirmPassword))
      {
        ShowMessage("Please confirm your new password", false);
      txtConfirmPassword.Focus();
        return;
     }

  if (newPassword != confirmPassword)
     {
       ShowMessage("New passwords do not match", false);
    txtConfirmPassword.Password = string.Empty;
    txtConfirmPassword.Focus();
      return;
    }

       // Validate password strength
   var (isValid, validationMessage) = PasswordService.ValidatePasswordStrength(newPassword);
   if (!isValid)
       {
         ShowMessage(validationMessage, false);
  txtNewPassword.Focus();
          return;
          }

      // Change password
    if (SessionManager.CurrentUser != null)
    {
           var (success, message) = PasswordService.ChangePassword(
        SessionManager.CurrentUser.Id,
             currentPassword,
        newPassword
            );

         if (success)
        {
     ShowMessage(message, true);
         
  // Clear password fields
       txtCurrentPassword.Password = string.Empty;
         txtNewPassword.Password = string.Empty;
 txtConfirmPassword.Password = string.Empty;

 // Show success message for longer
  var timer = new System.Windows.Threading.DispatcherTimer();
      timer.Interval = TimeSpan.FromSeconds(3);
         timer.Tick += (s, args) =>
   {
   txtPasswordMessage.Visibility = Visibility.Collapsed;
         timer.Stop();
         };
   timer.Start();
}
  else
 {
   ShowMessage(message, false);
    txtCurrentPassword.Password = string.Empty;
  txtCurrentPassword.Focus();
         }
}
  else
        {
         ShowMessage("User session not found. Please login again.", false);
       }
     }
     catch (Exception ex)
   {
      ShowMessage($"Error changing password: {ex.Message}", false);
        }
        }

      private void ShowMessage(string message, bool isSuccess)
        {
        txtPasswordMessage.Text = message;
     txtPasswordMessage.Foreground = new SolidColorBrush(
        isSuccess ? WpfColor.FromRgb(76, 175, 80) : WpfColor.FromRgb(244, 67, 54)
 );
     txtPasswordMessage.Visibility = Visibility.Visible;
        }
 }
}

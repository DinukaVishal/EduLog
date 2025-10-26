using EduLog.Controllers;
using EduLog.Database;
using EduLog.Security;
using MySql.Data.MySqlClient;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfMessageBox = System.Windows.MessageBox;
using MaterialDesignThemes.Wpf;

namespace EduLog.UI.Pages.Student
{
    public partial class StudentSettingsPage : Page
    {
        public StudentSettingsPage()
        {
            InitializeComponent();
            LoadStudentInfo();
        }

        private void LoadStudentInfo()
        {
            try
            {
                string studentCode = SessionManager.GetUserCode();
                if (!string.IsNullOrEmpty(studentCode))
                {
                    txtStudentCode.Text = studentCode;
                    txtUsername.Text = studentCode; // Using student_code as username
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading student info: {ex.Message}");
            }
        }

        private void btnToggleCurrentPassword_Click(object sender, RoutedEventArgs e)
        {
            if (txtCurrentPassword.Visibility == Visibility.Visible)
            {
                // Show password
                txtCurrentPasswordVisible.Text = txtCurrentPassword.Password;
                txtCurrentPasswordVisible.Visibility = Visibility.Visible;
                txtCurrentPassword.Visibility = Visibility.Collapsed;
                iconCurrentPassword.Kind = PackIconKind.EyeOff;
            }
            else
            {
                // Hide password
                txtCurrentPassword.Password = txtCurrentPasswordVisible.Text;
                txtCurrentPassword.Visibility = Visibility.Visible;
                txtCurrentPasswordVisible.Visibility = Visibility.Collapsed;
                iconCurrentPassword.Kind = PackIconKind.Eye;
            }
        }

        private void btnToggleNewPassword_Click(object sender, RoutedEventArgs e)
        {
            if (txtNewPassword.Visibility == Visibility.Visible)
            {
                // Show password
                txtNewPasswordVisible.Text = txtNewPassword.Password;
                txtNewPasswordVisible.Visibility = Visibility.Visible;
                txtNewPassword.Visibility = Visibility.Collapsed;
                iconNewPassword.Kind = PackIconKind.EyeOff;
            }
            else
            {
                // Hide password
                txtNewPassword.Password = txtNewPasswordVisible.Text;
                txtNewPassword.Visibility = Visibility.Visible;
                txtNewPasswordVisible.Visibility = Visibility.Collapsed;
                iconNewPassword.Kind = PackIconKind.Eye;
            }
        }

        private void btnToggleConfirmPassword_Click(object sender, RoutedEventArgs e)
        {
            if (txtConfirmPassword.Visibility == Visibility.Visible)
            {
                // Show password
                txtConfirmPasswordVisible.Text = txtConfirmPassword.Password;
                txtConfirmPasswordVisible.Visibility = Visibility.Visible;
                txtConfirmPassword.Visibility = Visibility.Collapsed;
                iconConfirmPassword.Kind = PackIconKind.EyeOff;
            }
            else
            {
                // Hide password
                txtConfirmPassword.Password = txtConfirmPasswordVisible.Text;
                txtConfirmPassword.Visibility = Visibility.Visible;
                txtConfirmPasswordVisible.Visibility = Visibility.Collapsed;
                iconConfirmPassword.Kind = PackIconKind.Eye;
            }
        }

        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Get passwords
                string currentPassword = txtCurrentPassword.Visibility == Visibility.Visible
                    ? txtCurrentPassword.Password
                    : txtCurrentPasswordVisible.Text;
                string newPassword = txtNewPassword.Visibility == Visibility.Visible
                    ? txtNewPassword.Password
                    : txtNewPasswordVisible.Text;
                string confirmPassword = txtConfirmPassword.Visibility == Visibility.Visible
                    ? txtConfirmPassword.Password
                    : txtConfirmPasswordVisible.Text;

                // Validate inputs
                if (string.IsNullOrWhiteSpace(currentPassword))
                {
                    ShowError("Please enter your current password");
                    return;
                }

                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    ShowError("Please enter a new password");
                    return;
                }

                if (string.IsNullOrWhiteSpace(confirmPassword))
                {
                    ShowError("Please confirm your new password");
                    return;
                }

                // Validate new password
                if (newPassword.Length < 6)
                {
                    ShowError("New password must be at least 6 characters long");
                    return;
                }

                // Check if new password matches confirmation
                if (newPassword != confirmPassword)
                {
                    ShowError("New password and confirmation do not match");
                    return;
                }

                // Check if new password is different from current
                if (currentPassword == newPassword)
                {
                    ShowError("New password must be different from current password");
                    return;
                }

                // Get student code
                string studentCode = SessionManager.GetUserCode();
                if (string.IsNullOrEmpty(studentCode))
                {
                    ShowError("Unable to identify current user. Please login again.");
                    return;
                }

                // Verify current password and update
                if (ChangeStudentPassword(studentCode, currentPassword, newPassword))
                {
                    ShowSuccess("Password changed successfully!");

                    // Clear all password fields
                    txtCurrentPassword.Password = string.Empty;
                    txtCurrentPasswordVisible.Text = string.Empty;
                    txtNewPassword.Password = string.Empty;
                    txtNewPasswordVisible.Text = string.Empty;
                    txtConfirmPassword.Password = string.Empty;
                    txtConfirmPasswordVisible.Text = string.Empty;

                    // Show confirmation dialog
                    var result = WpfMessageBox.Show(
                        "Password changed successfully!\n\nYou will need to use your new password on next login.",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    ShowError("Current password is incorrect");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Error changing password: {ex.Message}");
                Console.WriteLine($"Password change error: {ex.Message}");
            }
        }

        private bool ChangeStudentPassword(string studentCode, string currentPassword, string newPassword)
        {
            try
            {
                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    // First, verify current password
                    string verifyQuery = "SELECT password FROM students WHERE student_code = @studentCode";
                    using (var cmd = new MySqlCommand(verifyQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentCode", studentCode);
                        var result = cmd.ExecuteScalar();

                        if (result == null)
                        {
                            return false; // User not found
                        }

                        string storedHash = result.ToString() ?? "";
                        string currentPasswordHash = Hashing.HashPassword(currentPassword);

                        if (storedHash != currentPasswordHash)
                        {
                            return false; // Current password incorrect
                        }
                    }

                    // Update password
                    string newPasswordHash = Hashing.HashPassword(newPassword);
                    string updateQuery = "UPDATE students SET password = @password WHERE student_code = @studentCode";

                    using (var cmd = new MySqlCommand(updateQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@password", newPasswordHash);
                        cmd.Parameters.AddWithValue("@studentCode", studentCode);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ChangeStudentPassword: {ex.Message}");
                return false;
            }
        }

        private void ShowError(string message)
        {
            txtMessage.Text = message;
            txtMessage.Foreground = new SolidColorBrush(Color.FromRgb(244, 67, 54)); // Red
            txtMessage.Visibility = Visibility.Visible;
        }

        private void ShowSuccess(string message)
        {
            txtMessage.Text = message;
            txtMessage.Foreground = new SolidColorBrush(Color.FromRgb(76, 175, 80)); // Green
            txtMessage.Visibility = Visibility.Visible;
        }
    }
}

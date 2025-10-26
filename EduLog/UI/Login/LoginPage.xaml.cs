using EduLog.Controllers;
using EduLog.Security;
using EduLog.UI.Dashboards;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace EduLog.UI.Login
{
    public partial class LoginPage : Window
    {
        private bool isPasswordVisible = false;

        public LoginPage()
        {
            InitializeComponent();
            
            // Try to load the logo and add error handling
            TryLoadLogo();
        }

        private void TryLoadLogo()
        {
            try
            {
                // Try multiple URI formats
                var uris = new[]
                {
                    "pack://application:,,,/Assets/Images/Logo.png",
                    "/Assets/Images/Logo.png",
                    "Assets/Images/Logo.png",
                    "pack://application:,,,/EduLog;component/Assets/Images/Logo.png"
                };

                foreach (var uri in uris)
                {
                    try
                    {
                        var bitmap = new BitmapImage(new Uri(uri, UriKind.RelativeOrAbsolute));
                        imgLogo.Source = bitmap;
                        Console.WriteLine($"Successfully loaded logo from: {uri}");
                        return;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to load logo from {uri}: {ex.Message}");
                    }
                }

                Console.WriteLine("All logo loading attempts failed. Using fallback.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in TryLoadLogo: {ex.Message}");
            }
        }

        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            UpdatePasswordPlaceholder();
        }

        private void UpdatePasswordPlaceholder()
        {
            // Show placeholder only when password is empty
            if (txtPassword.Visibility == Visibility.Visible)
            {
                txtPasswordPlaceholder.Visibility = string.IsNullOrEmpty(txtPassword.Password) 
                    ? Visibility.Visible 
                    : Visibility.Collapsed;
            }
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string loginCode = txtUsername.Text.Trim();
                string password = txtPassword.Visibility == Visibility.Visible
                    ? txtPassword.Password
                    : txtPasswordVisible.Text;

                string role = ((ComboBoxItem)cmbRole.SelectedItem)?.Content?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(loginCode))
                {
                    ShowError("Please enter your login code");
                    return;
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    ShowError("Please enter password");
                    return;
                }

                // Attempt login
                var (success, user, message) = AuthController.Login(loginCode, password, role);

                if (success && user != null)
                {
                    // Set current user in session
                    SessionManager.CurrentUser = user;

                    // Navigate to appropriate dashboard
                    if (user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        var adminDashboard = new Dashboards.AdminDashboard();
                        adminDashboard.Show();
                        Close();
                    }
                    else if (user.Role.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                    {
                        var teacherDashboard = new Dashboards.TeacherDashboard();
                        teacherDashboard.Show();
                        Close();
                    }
                    else if (user.Role.Equals("Student", StringComparison.OrdinalIgnoreCase))
                    {
                        var studentDashboard = new Dashboards.StudentDashboard();
                        studentDashboard.Show();
                        Close();
                    }
                }
                else
                {
                    ShowError(message);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Login error: {ex.Message}");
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
                txtPasswordPlaceholder.Visibility = Visibility.Collapsed;
                
                // Update button icon through FindName in template
                if (btnTogglePassword.Template?.FindName("iconPasswordToggle", btnTogglePassword) is MaterialDesignThemes.Wpf.PackIcon icon)
                {
                    icon.Kind = MaterialDesignThemes.Wpf.PackIconKind.EyeOff;
                }
            }
            else
            {
                txtPassword.Password = txtPasswordVisible.Text;
                txtPasswordVisible.Visibility = Visibility.Collapsed;
                txtPassword.Visibility = Visibility.Visible;
                UpdatePasswordPlaceholder();
                
                // Update button icon through FindName in template
                if (btnTogglePassword.Template?.FindName("iconPasswordToggle", btnTogglePassword) is MaterialDesignThemes.Wpf.PackIcon icon)
                {
                    icon.Kind = MaterialDesignThemes.Wpf.PackIconKind.Eye;
                }
            }
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            txtError.Visibility = Visibility.Visible;
        }
    }

    // Text to Visibility Converter for placeholder text
    public class TextToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string text)
            {
                return string.IsNullOrEmpty(text) ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

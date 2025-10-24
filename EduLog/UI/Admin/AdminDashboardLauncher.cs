using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using MessageBox = System.Windows.MessageBox;

namespace EduLog.UI.Admin
{
    /// <summary>
    /// Launcher for Windows Forms Admin Dashboard
    /// This class bridges WPF and Windows Forms
    /// Now uses local copy bundled with the application
    /// </summary>
    public static class AdminDashboardLauncher
    {
        // Relative path to admin dashboard in project
        private const string ADMIN_EXE_RELATIVE_PATH = @"AdminDashboard\EduLog.exe";

        /// <summary>
        /// Launch the Windows Forms Admin Dashboard as a separate process
        /// </summary>
        public static void LaunchAdminDashboard()
        {
            try
            {
                // Get the application's base directory
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string adminExePath = Path.Combine(baseDirectory, ADMIN_EXE_RELATIVE_PATH);

                // Check if file exists
                if (File.Exists(adminExePath))
                {
                    // Launch the admin dashboard as a separate process
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = adminExePath,
                        UseShellExecute = true,
                        WorkingDirectory = Path.GetDirectoryName(adminExePath)
                    });
                }
                else
                {
                    MessageBox.Show(
                        "Admin Dashboard executable not found!\n\n" +
                        $"Expected path: {adminExePath}\n\n" +
                        $"Base directory: {baseDirectory}\n\n" +
                        "The admin dashboard files may not have been copied properly.\n" +
                        "Please rebuild the solution.",
                        "Admin Dashboard Not Found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error launching Admin Dashboard:\n\n{ex.Message}",
                    "Launch Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Alternative: Launch and wait for the dashboard to close
        /// </summary>
        public static void LaunchAdminDashboardAndWait()
        {
            try
            {
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string adminExePath = Path.Combine(baseDirectory, ADMIN_EXE_RELATIVE_PATH);

                if (File.Exists(adminExePath))
                {
                    var process = Process.Start(new ProcessStartInfo
                    {
                        FileName = adminExePath,
                        UseShellExecute = true,
                        WorkingDirectory = Path.GetDirectoryName(adminExePath)
                    });

                    // Wait for the admin dashboard to close
                    process?.WaitForExit();
                }
                else
                {
                    MessageBox.Show(
                        "Admin Dashboard executable not found!\n\n" +
                        $"Expected path: {adminExePath}",
                        "Admin Dashboard Not Found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error launching Admin Dashboard:\n{ex.Message}",
                    "Launch Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}

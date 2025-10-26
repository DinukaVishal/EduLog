using System.Configuration;
using System.Data;
using System.Windows;
using WpfApplication = System.Windows.Application;

namespace EduLog
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : WpfApplication
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                // Load Material Design resources asynchronously to prevent freezing
                var materialDesignThemes = new ResourceDictionary
                {
                    Source = new System.Uri("pack://application:,,,/MaterialDesignThemes.Wpf;component/Themes/MaterialDesignTheme.Defaults.xaml")
                };

                this.Resources.MergedDictionaries.Add(materialDesignThemes);
            }
            catch (System.Exception ex)
            {
                // If Material Design fails to load, continue without it
                System.Diagnostics.Debug.WriteLine($"Material Design not loaded: {ex.Message}");
            }
        }
    }
}

using EduLog.Security;
using EduLog.UI.Login;
using EduLog.UI.Pages.Teacher;
using System;
using System.Windows;

namespace EduLog.UI.Dashboards
{
    public partial class TeacherDashboard : Window
{
        public TeacherDashboard()
  {
        InitializeComponent();
      SetupNavigation();
      LoadHomePage();

      headerBar.LogoutRequested += (s, e) => HandleLogout();
 }

        private void SetupNavigation()
  {
  sidebar.AddNavigationButton("??", "Dashboard", "Home");
            sidebar.AddNavigationButton("??", "Attendance", "Attendance");
  sidebar.AddNavigationButton("??", "Grades", "Grades");
   sidebar.AddNavigationButton("??", "Reports", "Reports");
     sidebar.AddNavigationButton("??", "Settings", "Settings");

  sidebar.NavigationRequested += Sidebar_NavigationRequested;
}

        private void Sidebar_NavigationRequested(object? sender, string page)
   {
       switch (page)
     {
     case "Home":
        LoadHomePage();
   break;
      case "Attendance":
    contentFrame.Navigate(new AttendancePage());
  headerBar.SetPageTitle("Attendance Management");
   break;
  case "Grades":
     contentFrame.Navigate(new GradesPage());
   headerBar.SetPageTitle("Grades Management");
      break;
 case "Reports":
contentFrame.Navigate(new ReportsPage());
        headerBar.SetPageTitle("Reports & Analytics");
       break;
case "Settings":
         contentFrame.Navigate(new SettingsPage());
  headerBar.SetPageTitle("Settings");
       break;
      }
        }

 private void LoadHomePage()
        {
            contentFrame.Navigate(new TeacherHomePage());
       headerBar.SetPageTitle("Dashboard");
sidebar.SetActivePage("Home");
        }

 private void HandleLogout()
 {
            SessionManager.Logout();
        var loginPage = new LoginPage();
 loginPage.Show();
            this.Close();
        }
    }
}

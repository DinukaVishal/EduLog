using EduLog.Security;
using EduLog.UI.Login;
using EduLog.UI.Pages.Student;
using System;
using System.Windows;

namespace EduLog.UI.Dashboards
{
    public partial class StudentDashboard : Window
    {
        public StudentDashboard()
  {
 InitializeComponent();
    SetupNavigation();
LoadHomePage();

  headerBar.LogoutRequested += (s, e) => HandleLogout();
        }

        private void SetupNavigation()
        {
   sidebar.AddNavigationButton("Home", "Dashboard", "Home");
  sidebar.AddNavigationButton("ClipboardText", "My Attendance", "Attendance");
   sidebar.AddNavigationButton("FileDocument", "My Grades", "Grades");
  sidebar.AddNavigationButton("ChartLine", "Performance", "Performance");
            sidebar.AddNavigationButton("BookEducation", "My Courses", "Courses");
sidebar.AddNavigationButton("Cog", "Settings", "Settings");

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
      contentFrame.Navigate(new MyAttendancePage());
   headerBar.SetPageTitle("My Attendance");
   break;
  case "Grades":
       contentFrame.Navigate(new MyGradesPage());
   headerBar.SetPageTitle("My Grades");
    break;
    case "Performance":
      contentFrame.Navigate(new PerformancePage());
     headerBar.SetPageTitle("Performance Overview");
        break;
    case "Courses":
      contentFrame.Navigate(new MyCoursesPage());
      headerBar.SetPageTitle("My Courses");
 break;
     case "Settings":
  contentFrame.Navigate(new StudentSettingsPage());
         headerBar.SetPageTitle("Settings");
      break;
       }
   }

        private void LoadHomePage()
  {
   contentFrame.Navigate(new StudentHomePage());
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

using EduLog.Security;
using EduLog.UI.Login;
using EduLog.UI.Pages.Admin;
using System;
using System.Windows;

namespace EduLog.UI.Dashboards
{
    public partial class AdminDashboard : Window
    {
        public AdminDashboard()
        {
            InitializeComponent();
            SetupNavigation();
            LoadHomePage();

   headerBar.LogoutRequested += (s, e) => HandleLogout();
        }

        private void SetupNavigation()
  {
            sidebar.AddNavigationButton("Home", "Dashboard", "Home");
   sidebar.AddNavigationButton("AccountMultiple", "Manage Students", "Students");
     sidebar.AddNavigationButton("AccountTie", "Manage Teachers", "Teachers");
  sidebar.AddNavigationButton("BookOpenPageVariant", "Manage Courses", "Courses");
            sidebar.AddNavigationButton("ChartBox", "Reports", "Reports");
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
           case "Students":
    contentFrame.Navigate(new ManageStudentsPage());
  headerBar.SetPageTitle("Manage Students");
 break;
         case "Teachers":
        contentFrame.Navigate(new ManageTeachersPage());
    headerBar.SetPageTitle("Manage Teachers");
        break;
     case "Courses":
      contentFrame.Navigate(new ManageCoursesPage());
            headerBar.SetPageTitle("Manage Courses");
         break;
         case "Reports":
   contentFrame.Navigate(new AdminReportsPage());
     headerBar.SetPageTitle("Reports & Analytics");
   break;
             case "Settings":
         contentFrame.Navigate(new AdminSettingsPage());
         headerBar.SetPageTitle("Settings");
   break;
            }
   }

        private void LoadHomePage()
      {
          contentFrame.Navigate(new AdminHomePage());
  headerBar.SetPageTitle("Admin Dashboard");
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

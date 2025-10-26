using EduLog.Database;
using EduLog.Security;
using EduLog.UI.Dashboards;
using MySql.Data.MySqlClient;
using System;
using System.Windows;
using System.Windows.Controls;

namespace EduLog.UI.Pages.Admin
{
    public partial class AdminHomePage : Page
    {
        public AdminHomePage()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    // Total Students
                    string studentsQuery = "SELECT COUNT(*) FROM students";
                    using (var cmd = new MySqlCommand(studentsQuery, connection))
                    {
                        txtTotalStudents.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Total Teachers
                    string teachersQuery = "SELECT COUNT(*) FROM teachers";
                    using (var cmd = new MySqlCommand(teachersQuery, connection))
                    {
                        txtTotalTeachers.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Total Courses
                    string coursesQuery = "SELECT COUNT(*) FROM courses";
                    using (var cmd = new MySqlCommand(coursesQuery, connection))
                    {
                        txtTotalCourses.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Active Users (users who logged in recently - placeholder)
                    txtActiveUsers.Text = "1"; // Current admin
                    txtDbStatus.Text = "Connected";
                    txtDbStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(76, 175, 80)); // Green
                }
            }
            catch (Exception ex)
            {
                txtDbStatus.Text = "Error";
                txtDbStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54));
                Console.WriteLine($"Error loading statistics: {ex.Message}");
            }
        }

        private void btnAddStudent_Click(object sender, RoutedEventArgs e)
        {
            // Navigate to Manage Students page
            var mainWindow = Window.GetWindow(this);
            if (mainWindow is AdminDashboard dashboard)
            {
                var frame = dashboard.FindName("contentFrame") as Frame;
                frame?.Navigate(new ManageStudentsPage());
                var headerBar = dashboard.FindName("headerBar") as dynamic;
                headerBar?.SetPageTitle("Manage Students");
            }
        }

        private void btnAddTeacher_Click(object sender, RoutedEventArgs e)
        {
            // Navigate to Manage Teachers page
            var mainWindow = Window.GetWindow(this);
            if (mainWindow is AdminDashboard dashboard)
            {
                var frame = dashboard.FindName("contentFrame") as Frame;
                frame?.Navigate(new ManageTeachersPage());
                var headerBar = dashboard.FindName("headerBar") as dynamic;
                headerBar?.SetPageTitle("Manage Teachers");
            }
        }

        private void btnAddCourse_Click(object sender, RoutedEventArgs e)
        {
            // Navigate to Manage Courses page
            var mainWindow = Window.GetWindow(this);
            if (mainWindow is AdminDashboard dashboard)
            {
                var frame = dashboard.FindName("contentFrame") as Frame;
                frame?.Navigate(new ManageCoursesPage());
                var headerBar = dashboard.FindName("headerBar") as dynamic;
                headerBar?.SetPageTitle("Manage Courses");
            }
        }
    }
}

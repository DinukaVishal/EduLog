using EduLog.Controllers;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace EduLog.UI.Pages.Teacher
{
    public partial class TeacherHomePage : Page
    {
        public TeacherHomePage()
        {
            InitializeComponent();
            LoadTeacherData();
        }

        private void LoadTeacherData()
        {
            try
            {
                var attendance = TeacherController.GetAllAttendance();
                txtTotalStudents.Text = attendance.Select(a => a.StudentCode).Distinct().Count().ToString();

                var today = DateTime.Today;
                var todayAttendance = attendance.Where(a => a.AttendanceDate.Date == today).ToList();
                txtTodayPresent.Text = todayAttendance.Count(a => a.IsPresent).ToString();
                txtTodayAbsent.Text = todayAttendance.Count(a => !a.IsPresent).ToString();

                var grades = TeacherController.GetAllGrades();
                if (grades.Any())
                {
                    var gradesWithMarks = grades.Where(g => g.Marks.HasValue);
                    if (gradesWithMarks.Any())
                    {
                        decimal avgMarks = gradesWithMarks.Average(g => g.Marks!.Value);
                        txtAvgGrade.Text = $"{avgMarks:F1}";
                    }
                    else
                    {
                        txtAvgGrade.Text = "N/A";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading teacher data: {ex.Message}");
            }
        }

        private void btnMarkAttendance_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Navigate to Attendance page
                var dashboard = Window.GetWindow(this) as UI.Dashboards.TeacherDashboard;
                if (dashboard != null)
                {
                    dashboard.contentFrame.Navigate(new AttendancePage());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to Attendance page: {ex.Message}");
            }
        }

        private void btnAddGrade_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Navigate to Grades page
                var dashboard = Window.GetWindow(this) as UI.Dashboards.TeacherDashboard;
                if (dashboard != null)
                {
                    dashboard.contentFrame.Navigate(new GradesPage());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to Grades page: {ex.Message}");
            }
        }

        private void btnViewReports_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Navigate to Reports page
                var dashboard = Window.GetWindow(this) as UI.Dashboards.TeacherDashboard;
                if (dashboard != null)
                {
                    dashboard.contentFrame.Navigate(new ReportsPage());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to Reports page: {ex.Message}");
            }
        }
    }
}

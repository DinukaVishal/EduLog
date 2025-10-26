using EduLog.Controllers;
using EduLog.Security;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace EduLog.UI.Pages.Student
{
    public partial class StudentHomePage : Page
    {
        public StudentHomePage()
        {
            InitializeComponent();
            LoadStudentData();
        }

        private void LoadStudentData()
        {
            try
            {
                var studentCode = SessionManager.GetUserCode();
                if (string.IsNullOrEmpty(studentCode))
                {
                    txtWelcome.Text = "Welcome! Unable to load student data.";
                    return;
                }

                // Load student info
                var student = StudentController.GetStudentInfo(studentCode);
                if (student != null)
                {
                    txtWelcome.Text = $"Welcome back, {student.FirstName}!";
                    txtStudentName.Text = student.FullName;
                    txtStudentCode.Text = student.StudentCode;
                }

                // Load attendance
                var attendance = StudentController.GetStudentAttendance(studentCode);
                if (attendance.Any())
                {
                    int totalDays = attendance.Count;
                    int presentDays = attendance.Count(a => a.IsPresent);
                    double rate = (double)presentDays / totalDays * 100;
                    txtAttendanceRate.Text = $"{rate:F1}%";
                }
                else
                {
                    txtAttendanceRate.Text = "0%";
                }

                // Load grades
                var grades = StudentController.GetStudentGrades(studentCode);
                txtTotalGrades.Text = grades.Count.ToString();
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
                else
                {
                    txtAvgGrade.Text = "N/A";
                }
            }
            catch (Exception ex)
            {
                txtWelcome.Text = "Error loading student data";
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void btnViewAttendance_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Navigate to Attendance page
                var dashboard = Window.GetWindow(this) as UI.Dashboards.StudentDashboard;
                if (dashboard != null)
                {
                    dashboard.contentFrame.Navigate(new MyAttendancePage());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to Attendance page: {ex.Message}");
            }
        }

        private void btnViewGrades_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Navigate to Grades page
                var dashboard = Window.GetWindow(this) as UI.Dashboards.StudentDashboard;
                if (dashboard != null)
                {
                    dashboard.contentFrame.Navigate(new MyGradesPage());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to Grades page: {ex.Message}");
            }
        }

        private void btnViewPerformance_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Navigate to Performance page
                var dashboard = Window.GetWindow(this) as UI.Dashboards.StudentDashboard;
                if (dashboard != null)
                {
                    dashboard.contentFrame.Navigate(new PerformancePage());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to Performance page: {ex.Message}");
            }
        }
    }
}

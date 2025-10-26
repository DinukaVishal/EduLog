using EduLog.Controllers;
using EduLog.Security;
using System;
using System.Linq;
using System.Windows.Controls;

namespace EduLog.UI.Pages.Student
{
    public partial class MyAttendancePage : Page
    {
        public MyAttendancePage()
        {
            InitializeComponent();
            LoadAttendance();
        }

        private void LoadAttendance()
        {
            try
            {
                var studentCode = SessionManager.GetUserCode();
                if (string.IsNullOrEmpty(studentCode)) return;

                var attendance = StudentController.GetStudentAttendance(studentCode);

                // Group by course and calculate attendance percentage
                var attendanceByCourse = attendance
                    .GroupBy(a => new { a.CourseCode, a.CourseName })
                    .Select(g => new
                    {
                        CourseName = g.Key.CourseName,
                        AttendancePercentage = g.Any()
                            ? (decimal)g.Count(a => a.IsPresent) / g.Count() * 100
                            : 0m
                    })
                    .OrderBy(x => x.CourseName)
                    .ToList();

                dgAttendance.ItemsSource = attendanceByCourse;

                // Calculate overall statistics
                txtTotalDays.Text = attendance.Count.ToString();
                txtPresent.Text = attendance.Count(a => a.IsPresent).ToString();
                txtAbsent.Text = attendance.Count(a => !a.IsPresent).ToString();

                if (attendance.Any())
                {
                    int presentCount = attendance.Count(a => a.IsPresent);
                    double rate = (double)presentCount / attendance.Count * 100;
                    txtAttendanceRate.Text = $"{rate:F1}%";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading attendance: {ex.Message}");
            }
        }
    }
}

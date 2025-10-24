using EduLog.Controllers;
using System;
using System.Linq;
using System.Windows.Controls;

namespace EduLog.UI.Pages.Teacher
{
    public partial class TeacherHomePage : Page
    {
 public TeacherHomePage()
        {
InitializeComponent();
    LoadDashboardData();
        }

private void LoadDashboardData()
        {
  try
     {
   var students = TeacherController.GetAllStudents();
var attendance = TeacherController.GetAllAttendance();
  var grades = TeacherController.GetAllGrades();

     // Total students
    txtTotalStudents.Text = students.Count.ToString();

    // Today's attendance
       var today = DateTime.Today;
    var todayAttendance = attendance.Where(a => a.Date.Date == today).ToList();
   txtPresentToday.Text = todayAttendance.Count(a => a.Status == "Present").ToString();
         txtAbsentToday.Text = todayAttendance.Count(a => a.Status == "Absent").ToString();

   // Average grade
     if (grades.Any())
    {
     var avgPercentage = grades.Average(g => g.Percentage);
    txtAvgGrade.Text = $"{avgPercentage:F1}%";
 }
            }
    catch (Exception ex)
  {
      txtTotalStudents.Text = "Error";
    Console.WriteLine($"Error loading dashboard: {ex.Message}");
       }
        }
    }
}

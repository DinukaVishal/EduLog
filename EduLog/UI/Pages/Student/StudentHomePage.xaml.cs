using EduLog.Controllers;
using EduLog.Security;
using System;
using System.Linq;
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
        if (SessionManager.CurrentStudentId == null)
            {
               txtWelcome.Text = "Welcome! Unable to load student data.";
             return;
     }

  int studentId = SessionManager.CurrentStudentId.Value;

      // Load student info
    var student = StudentController.GetStudentInfo(studentId);
 if (student != null)
         {
   txtWelcome.Text = $"Welcome back, {student.FirstName}!";
                 txtStudentName.Text = student.FullName;
         txtStudentCode.Text = student.StudentCode;
     txtStudentClass.Text = student.Class ?? "Not assigned";
    }

                // Load attendance
       var attendance = StudentController.GetStudentAttendance(studentId);
         if (attendance.Any())
    {
    int totalDays = attendance.Count;
    int presentDays = attendance.Count(a => a.Status == "Present");
           double rate = (double)presentDays / totalDays * 100;
      txtAttendanceRate.Text = $"{rate:F1}%";
 }

   // Load grades
        var grades = StudentController.GetStudentGrades(studentId);
                txtTotalGrades.Text = grades.Count.ToString();
          if (grades.Any())
      {
    double avgPercentage = grades.Average(g => g.Percentage);
              txtAvgGrade.Text = $"{avgPercentage:F1}%";
           }
            }
            catch (Exception ex)
            {
                txtWelcome.Text = "Error loading student data";
            Console.WriteLine($"Error: {ex.Message}");
          }
        }
    }
}

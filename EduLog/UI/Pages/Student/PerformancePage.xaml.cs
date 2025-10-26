using EduLog.Controllers;
using EduLog.Security;
using System;
using System.Linq;
using System.Windows.Controls;

namespace EduLog.UI.Pages.Student
{
    public partial class PerformancePage : Page
    {
 public PerformancePage()
  {
     InitializeComponent();
      LoadPerformanceData();
   }

        private void LoadPerformanceData()
        {
    try
      {
       var studentCode = SessionManager.GetUserCode();
            if (string.IsNullOrEmpty(studentCode)) return;

                // Load attendance data
  var attendance = StudentController.GetStudentAttendance(studentCode);
                if (attendance.Any())
  {
   int totalDays = attendance.Count;
  int presentDays = attendance.Count(a => a.IsPresent);
        double rate = (double)presentDays / totalDays * 100;
          txtAttendanceRate.Text = $"{rate:F1}%";
     }

       // Load grades data
        var grades = StudentController.GetStudentGrades(studentCode);
     if (grades.Any())
    {
     var gradesWithMarks = grades.Where(g => g.Marks.HasValue);
          if (gradesWithMarks.Any())
        {
    decimal avgMarks = gradesWithMarks.Average(g => g.Marks!.Value);
     txtAvgGrade.Text = $"{avgMarks:F1}";
         }
      }

 dgGrades.ItemsSource = grades;

         // Performance by course
    var courseGroups = grades.GroupBy(g => g.CourseName);
  foreach (var group in courseGroups)
      {
 var courseGrades = group.Where(g => g.Marks.HasValue);
      if (courseGrades.Any())
    {
    decimal avg = courseGrades.Average(g => g.Marks!.Value);
         // Could add to chart or list here
  }
    }
   }
      catch (Exception ex)
            {
        Console.WriteLine($"Error loading performance: {ex.Message}");
      }
        }
    }
}

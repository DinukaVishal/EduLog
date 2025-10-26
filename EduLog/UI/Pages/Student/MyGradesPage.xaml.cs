using EduLog.Controllers;
using EduLog.Security;
using System;
using System.Linq;
using System.Windows.Controls;

namespace EduLog.UI.Pages.Student
{
    public partial class MyGradesPage : Page
    {
   public MyGradesPage()
{
    InitializeComponent();
   LoadGrades();
        }

        private void LoadGrades()
 {
   try
  {
    var studentCode = SessionManager.GetUserCode();
   if (string.IsNullOrEmpty(studentCode)) return;

   var grades = StudentController.GetStudentGrades(studentCode);

  dgGrades.ItemsSource = grades;

   // Calculate statistics
    txtTotalGrades.Text = grades.Count.ToString();

   if (grades.Any())
     {
       var gradesWithMarks = grades.Where(g => g.Marks.HasValue);
    if (gradesWithMarks.Any())
       {
      decimal avgMarks = gradesWithMarks.Average(g => g.Marks!.Value);
        txtAvgGrade.Text = $"{avgMarks:F1}";

   decimal highestMarks = gradesWithMarks.Max(g => g.Marks!.Value);
     txtHighest.Text = $"{highestMarks:F1}";
      }
   else
      {
  txtAvgGrade.Text = "N/A";
   txtHighest.Text = "N/A";
  }
 }
     }
      catch (Exception ex)
            {
Console.WriteLine($"Error loading grades: {ex.Message}");
     }
        }
    }
}

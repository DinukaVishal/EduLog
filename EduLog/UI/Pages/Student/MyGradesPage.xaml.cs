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
        if (SessionManager.CurrentStudentId == null) return;

    int studentId = SessionManager.CurrentStudentId.Value;
       var grades = StudentController.GetStudentGrades(studentId);

  dgGrades.ItemsSource = grades;

      // Calculate statistics
       txtTotalGrades.Text = grades.Count.ToString();

   if (grades.Any())
    {
      double avgPercentage = grades.Average(g => g.Percentage);
     txtAvgGrade.Text = $"{avgPercentage:F1}%";

          double highestPercentage = grades.Max(g => g.Percentage);
       txtHighestGrade.Text = $"{highestPercentage:F1}%";
       }
            }
         catch (Exception ex)
  {
    Console.WriteLine($"Error loading grades: {ex.Message}");
   }
     }
    }
}

using EduLog.Controllers;
using System.Windows.Controls;

namespace EduLog.UI.Pages.Teacher
{
    public partial class GradesPage : Page
    {
public GradesPage()
        {
       InitializeComponent();
  LoadGrades();
        }

        private void LoadGrades()
   {
 var grades = TeacherController.GetAllGrades();
   dgGrades.ItemsSource = grades;
 }
    }
}

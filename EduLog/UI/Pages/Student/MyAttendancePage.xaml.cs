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
                if (SessionManager.CurrentStudentId == null) return;

                int studentId = SessionManager.CurrentStudentId.Value;
                var attendance = StudentController.GetStudentAttendance(studentId);

  dgAttendance.ItemsSource = attendance;

  // Calculate statistics
      txtTotalDays.Text = attendance.Count.ToString();
   txtPresent.Text = attendance.Count(a => a.Status == "Present").ToString();
              txtAbsent.Text = attendance.Count(a => a.Status == "Absent").ToString();

    if (attendance.Any())
          {
     int presentCount = attendance.Count(a => a.Status == "Present");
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

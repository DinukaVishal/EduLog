using EduLog.Controllers;
using System.Windows.Controls;

namespace EduLog.UI.Pages.Teacher
{
    public partial class AttendancePage : Page
    {
        public AttendancePage()
   {
 InitializeComponent();
 LoadAttendance();
        }

        private void LoadAttendance()
 {
  var attendance = TeacherController.GetAllAttendance();
      dgAttendance.ItemsSource = attendance;
 }
    }
}

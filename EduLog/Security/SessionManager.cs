using EduLog.Models;

namespace EduLog.Security
{
    public static class SessionManager
    {
        public static User? CurrentUser { get; private set; }
 public static int? CurrentStudentId { get; private set; }

        public static void Login(User user, int? studentId = null)
  {
            CurrentUser = user;
          CurrentStudentId = studentId;
      }

 public static void Logout()
        {
            CurrentUser = null;
        CurrentStudentId = null;
        }

        public static bool IsLoggedIn()
        {
          return CurrentUser != null;
    }

      public static bool IsTeacher()
    {
       return CurrentUser?.Role == "Teacher";
        }

   public static bool IsStudent()
        {
  return CurrentUser?.Role == "Student";
        }
    }
}

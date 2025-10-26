using System;

namespace EduLog.Models
{
    public class Enrollment
 {
      public int Id { get; set; }
     public string StudentCode { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;  // For display
        public int Credits { get; set; }  // For display
        public string TeacherName { get; set; } = string.Empty;  // For display
        public string TeacherEmail { get; set; } = string.Empty;  // For display
      public string Status { get; set; } = "active";
        public DateTime EnrolledDate { get; set; }
    }

    public class AvailableCourse
    {
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public int Credits { get; set; }
        public string TeacherName { get; set; } = string.Empty;
   public string TeacherEmail { get; set; } = string.Empty;
        public string TeacherCode { get; set; } = string.Empty;
    }
}

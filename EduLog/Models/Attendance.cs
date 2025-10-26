using System;

namespace EduLog.Models
{
  public class Attendance
 {
        public int Id { get; set; }
 public string StudentCode { get; set; } = string.Empty;  // FK
        public string CourseCode { get; set; } = string.Empty;   // FK
     public string? CourseName { get; set; }  // For display
 public bool IsPresent { get; set; }
        public DateTime AttendanceDate { get; set; }
 public DateTime? CreatedAt { get; set; }

    public string Status => IsPresent ? "Present" : "Absent";
    }
}

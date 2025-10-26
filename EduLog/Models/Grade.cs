using System;

namespace EduLog.Models
{
    public class Grade
    {
     public int Id { get; set; }
        public string StudentCode { get; set; } = string.Empty;   // FK
  public string CourseCode { get; set; } = string.Empty;    // FK
        public string TeacherCode { get; set; } = string.Empty;   // FK
        public string? GradeValue { get; set; }  // A, B+, C, etc.
        public decimal? Marks { get; set; }      // 85.50, 92.00, etc.
        public string? CourseName { get; set; }  // For display
   public string? TeacherName { get; set; } // For display
public DateTime? CreatedAt { get; set; }
  }
}

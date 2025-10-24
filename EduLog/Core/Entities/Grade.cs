using System;

namespace EduLog.Core.Entities
{
    /// <summary>
    /// Grade Domain Entity
    /// </summary>
  public class Grade
    {
        public int Id { get; set; }
  public int StudentId { get; set; }
        public string Subject { get; set; } = string.Empty;
        public decimal GradeValue { get; set; }
        public decimal MaxGrade { get; set; } = 100;
      public string? ExamType { get; set; }
 public DateTime Date { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

    // Computed property
 public double Percentage => MaxGrade > 0 ? (double)(GradeValue / MaxGrade * 100) : 0;

        // Navigation properties
        public Student? Student { get; set; }
  }
}

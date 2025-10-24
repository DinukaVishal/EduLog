using System;

namespace EduLog.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
   public string Subject { get; set; } = string.Empty;
        public decimal GradeValue { get; set; }
  public decimal MaxGrade { get; set; }
        public string? ExamType { get; set; }
    public DateTime Date { get; set; }
  public DateTime CreatedAt { get; set; }

   // Additional properties for display
        public string? StudentName { get; set; }
     public string? StudentCode { get; set; }
        public double Percentage => MaxGrade > 0 ? (double)(GradeValue / MaxGrade * 100) : 0;
    }
}

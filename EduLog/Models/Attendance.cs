using System;

namespace EduLog.Models
{
    public class Attendance
  {
        public int Id { get; set; }
    public int StudentId { get; set; }
 public DateTime Date { get; set; }
      public string Status { get; set; } = string.Empty;
  public string? Notes { get; set; }
      public DateTime CreatedAt { get; set; }

    // Additional properties for display
        public string? StudentName { get; set; }
     public string? StudentCode { get; set; }
  }
}

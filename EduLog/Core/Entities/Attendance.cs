using System;

namespace EduLog.Core.Entities
{
    /// <summary>
    /// Attendance Domain Entity
    /// </summary>
    public class Attendance
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public DateTime Date { get; set; }
     public AttendanceStatus Status { get; set; }
   public string? Notes { get; set; }
      public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

    // Navigation properties
        public Student? Student { get; set; }
    }

    public enum AttendanceStatus
    {
   Present = 1,
        Absent = 2,
        Late = 3,
        Excused = 4
    }
}

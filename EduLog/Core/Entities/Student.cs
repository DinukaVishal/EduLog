using System;
using System.Collections.Generic;

namespace EduLog.Core.Entities
{
    /// <summary>
    /// Student Domain Entity
    /// </summary>
    public class Student
    {
public int Id { get; set; }
   public int UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string StudentCode { get; set; } = string.Empty;
        public string? Class { get; set; }
   public Gender Gender { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
   public DateTime? Birthdate { get; set; }
        public byte[]? Photo { get; set; }

        // Computed property
     public string FullName => $"{FirstName} {LastName}";

     // Navigation properties
    public User? User { get; set; }
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }

    public enum Gender
    {
        Male = 1,
  Female = 2,
        Other = 3
    }
}

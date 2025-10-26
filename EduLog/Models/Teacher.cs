using System;

namespace EduLog.Models
{
    public class Teacher
    {
        public string TeacherCode { get; set; } = string.Empty;  // Primary key
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Gender { get; set; }
        public string? Phone { get; set; }
        public DateTime? CreatedAt { get; set; }

        // Computed property for full name
        public string FullName => $"{FirstName} {LastName}";
    }
}

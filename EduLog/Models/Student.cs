using System;

namespace EduLog.Models
{
    public class Student
    {
        public string StudentCode { get; set; } = string.Empty;  // Primary key
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public DateTime? CreatedAt { get; set; }

        // Computed property for full name
        public string FullName => $"{FirstName} {LastName}";
    }
}

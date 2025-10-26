using System;

namespace EduLog.Models
{
    public class User
    {
        public string Code { get; set; } = string.Empty;  // student_code, teacher_code, or username
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;  // "Admin", "Teacher", "Student"
 public string? FirstName { get; set; }
     public string? LastName { get; set; }
        public string? Email { get; set; }

     public string FullName => 
            !string.IsNullOrEmpty(FirstName) && !string.IsNullOrEmpty(LastName) 
        ? $"{FirstName} {LastName}" 
  : Code;
  }
}

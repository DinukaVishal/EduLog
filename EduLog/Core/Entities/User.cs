using System;

namespace EduLog.Core.Entities
{
    /// <summary>
    /// User Domain Entity
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public DateTime CreatedAt { get; set; }
      public DateTime? LastLogin { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
      public Student? Student { get; set; }
    }

    public enum UserRole
    {
        Teacher = 1,
      Student = 2
    }
}

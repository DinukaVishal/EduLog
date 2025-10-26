using System;

namespace EduLog.Models
{
    public class Course
    {
        public string CourseCode { get; set; } = string.Empty;  // Primary key
        public string CourseName { get; set; } = string.Empty;
        public int CourseHours { get; set; }
        public string? Description { get; set; }
        public string? AssignedTeacher { get; set; }  // teacher_code FK
        public string? AssignedTeacherName { get; set; } // For display in DataGrid
        public DateTime? CreatedAt { get; set; }
    }
}

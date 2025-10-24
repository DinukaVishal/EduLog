namespace EduLog.Core.Entities
{
    /// <summary>
    /// Course Domain Entity
    /// </summary>
    public class Course
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
   public int Period { get; set; } = 40;
        public string? Description { get; set; }
    }
}

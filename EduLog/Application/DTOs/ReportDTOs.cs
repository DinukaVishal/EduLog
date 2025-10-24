using System;
using System.Collections.Generic;

namespace EduLog.Application.DTOs
{
    /// <summary>
  /// Comprehensive Student Report DTO
    /// </summary>
    public class StudentReportDto
 {
    // Student Info
        public int StudentId { get; set; }
   public string StudentCode { get; set; } = string.Empty;
  public string FullName { get; set; } = string.Empty;
   public string? Class { get; set; }

   // Attendance Statistics
        public int TotalDays { get; set; }
   public int PresentDays { get; set; }
 public int AbsentDays { get; set; }
 public int LateDays { get; set; }
   public double AttendanceRate { get; set; }

        // Grade Statistics
   public int TotalGrades { get; set; }
 public double AverageGrade { get; set; }
  public double HighestGrade { get; set; }
        public double LowestGrade { get; set; }

    // Subject Performance
        public List<SubjectPerformanceDto> SubjectPerformance { get; set; } = new();

        // Trends
  public string AttendanceTrend { get; set; } = string.Empty;
    public string GradeTrend { get; set; } = string.Empty;

     // Metadata
    public DateTime GeneratedAt { get; set; }
    }

    /// <summary>
    /// Subject Performance DTO
    /// </summary>
    public class SubjectPerformanceDto
    {
        public string Subject { get; set; } = string.Empty;
 public double AveragePercentage { get; set; }
 public double HighestPercentage { get; set; }
  public double LowestPercentage { get; set; }
        public int GradeCount { get; set; }
    }

    /// <summary>
  /// Attendance Summary DTO
    /// </summary>
    public class AttendanceSummaryDto
    {
        public int StudentId { get; set; }
        public DateTime StartDate { get; set; }
 public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
   public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
   public int LateCount { get; set; }
        public int ExcusedCount { get; set; }
        public double Rate { get; set; }
    }

    /// <summary>
    /// Grade Summary DTO
    /// </summary>
public class GradeSummaryDto
    {
      public int StudentId { get; set; }
        public string? Subject { get; set; }
        public int TotalGrades { get; set; }
   public double AveragePercentage { get; set; }
    public double HighestPercentage { get; set; }
        public double LowestPercentage { get; set; }
     public List<string> Subjects { get; set; } = new();
    }

    /// <summary>
    /// Class Attendance Report DTO
 /// </summary>
    public class ClassAttendanceReportDto
    {
        public string ClassName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
      public int TotalStudents { get; set; }
   public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
  public int LateCount { get; set; }
      public List<StudentAttendanceDto> Students { get; set; } = new();
    }

  /// <summary>
    /// Student Attendance DTO
    /// </summary>
    public class StudentAttendanceDto
    {
   public int StudentId { get; set; }
   public string StudentName { get; set; } = string.Empty;
        public string StudentCode { get; set; } = string.Empty;
     public Core.Entities.AttendanceStatus Status { get; set; }
    }

    /// <summary>
/// Dashboard Statistics DTO
 /// </summary>
    public class DashboardStatsDto
 {
     public int TotalStudents { get; set; }
        public int MaleStudents { get; set; }
        public int FemaleStudents { get; set; }
        public int TodayPresentCount { get; set; }
   public int TodayAbsentCount { get; set; }
   public double AverageGrade { get; set; }
        public int TotalGrades { get; set; }
    }

    /// <summary>
    /// Login Request DTO
    /// </summary>
    public class LoginRequestDto
    {
    public string UsernameOrEmail { get; set; } = string.Empty;
   public string Password { get; set; } = string.Empty;
      public string Role { get; set; } = string.Empty;
    }

    /// <summary>
    /// Login Response DTO
    /// </summary>
    public class LoginResponseDto
    {
        public bool IsSuccess { get; set; }
   public string Message { get; set; } = string.Empty;
        public int? UserId { get; set; }
   public int? StudentId { get; set; }
  public string? Username { get; set; }
        public string? Role { get; set; }
    }
}

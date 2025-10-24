using EduLog.Application.DTOs;
using EduLog.Core.Entities;
using EduLog.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EduLog.Application.Facades
{
    /// <summary>
    /// Report Facade - Facade Pattern
    /// Simplifies complex report generation by providing a unified interface
    /// </summary>
    public class ReportFacade
 {
        private readonly IUnitOfWork _unitOfWork;

        public ReportFacade(IUnitOfWork unitOfWork)
  {
_unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        #region Student Reports

        /// <summary>
  /// Generate comprehensive student report
   /// Combines data from multiple sources into a single report
        /// </summary>
        public StudentReportDto GenerateStudentReport(int studentId)
        {
       try
   {
  var student = _unitOfWork.Students.GetById(studentId);
   if (student == null)
      throw new InvalidOperationException($"Student with ID {studentId} not found");

       var attendance = _unitOfWork.Attendances.GetByStudentId(studentId).ToList();
      var grades = _unitOfWork.Grades.GetByStudentId(studentId).ToList();

   return new StudentReportDto
  {
    StudentId = student.Id,
        StudentCode = student.StudentCode,
       FullName = student.FullName,
        Class = student.Class,
  
 // Attendance Statistics
   TotalDays = attendance.Count,
        PresentDays = attendance.Count(a => a.Status == AttendanceStatus.Present),
    AbsentDays = attendance.Count(a => a.Status == AttendanceStatus.Absent),
        LateDays = attendance.Count(a => a.Status == AttendanceStatus.Late),
 AttendanceRate = CalculateAttendanceRate(attendance),
          
        // Grade Statistics
  TotalGrades = grades.Count,
        AverageGrade = grades.Any() ? grades.Average(g => g.Percentage) : 0,
        HighestGrade = grades.Any() ? grades.Max(g => g.Percentage) : 0,
  LowestGrade = grades.Any() ? grades.Min(g => g.Percentage) : 0,
  
        // Subject Performance
        SubjectPerformance = GenerateSubjectPerformance(grades),
     
     // Trends
        AttendanceTrend = CalculateAttendanceTrend(attendance),
        GradeTrend = CalculateGradeTrend(grades),
       
        GeneratedAt = DateTime.Now
            };
          }
            catch (Exception ex)
            {
  throw new InvalidOperationException($"Error generating student report: {ex.Message}", ex);
    }
        }

        /// <summary>
/// Generate attendance summary for a student
        /// </summary>
    public AttendanceSummaryDto GenerateAttendanceSummary(int studentId, DateTime? startDate = null, DateTime? endDate = null)
        {
        var attendance = _unitOfWork.Attendances.GetByStudentId(studentId).ToList();

   if (startDate.HasValue)
   attendance = attendance.Where(a => a.Date >= startDate.Value).ToList();
   if (endDate.HasValue)
     attendance = attendance.Where(a => a.Date <= endDate.Value).ToList();

   return new AttendanceSummaryDto
            {
     StudentId = studentId,
 StartDate = startDate ?? attendance.Min(a => a.Date),
           EndDate = endDate ?? attendance.Max(a => a.Date),
     TotalDays = attendance.Count,
     PresentCount = attendance.Count(a => a.Status == AttendanceStatus.Present),
    AbsentCount = attendance.Count(a => a.Status == AttendanceStatus.Absent),
       LateCount = attendance.Count(a => a.Status == AttendanceStatus.Late),
    ExcusedCount = attendance.Count(a => a.Status == AttendanceStatus.Excused),
    Rate = CalculateAttendanceRate(attendance)
   };
     }

     /// <summary>
  /// Generate grade summary for a student
        /// </summary>
    public GradeSummaryDto GenerateGradeSummary(int studentId, string? subject = null)
        {
         var grades = _unitOfWork.Grades.GetByStudentId(studentId).ToList();

   if (!string.IsNullOrEmpty(subject))
     grades = grades.Where(g => g.Subject.Equals(subject, StringComparison.OrdinalIgnoreCase)).ToList();

            return new GradeSummaryDto
        {
    StudentId = studentId,
     Subject = subject,
       TotalGrades = grades.Count,
 AveragePercentage = grades.Any() ? grades.Average(g => g.Percentage) : 0,
    HighestPercentage = grades.Any() ? grades.Max(g => g.Percentage) : 0,
       LowestPercentage = grades.Any() ? grades.Min(g => g.Percentage) : 0,
     Subjects = grades.Select(g => g.Subject).Distinct().ToList()
    };
   }

        #endregion

        #region Class/Teacher Reports

   /// <summary>
   /// Generate class attendance report
 /// </summary>
        public ClassAttendanceReportDto GenerateClassReport(string className, DateTime date)
   {
            var students = _unitOfWork.Students.GetByClass(className).ToList();
 var attendanceRecords = _unitOfWork.Attendances.GetByDate(date).ToList();

   var studentAttendance = students.Select(s => new StudentAttendanceDto
    {
  StudentId = s.Id,
        StudentName = s.FullName,
     StudentCode = s.StudentCode,
      Status = attendanceRecords.FirstOrDefault(a => a.StudentId == s.Id)?.Status ?? AttendanceStatus.Absent
   }).ToList();

return new ClassAttendanceReportDto
   {
                ClassName = className,
                Date = date,
      TotalStudents = students.Count,
   PresentCount = studentAttendance.Count(s => s.Status == AttendanceStatus.Present),
        AbsentCount = studentAttendance.Count(s => s.Status == AttendanceStatus.Absent),
     LateCount = studentAttendance.Count(s => s.Status == AttendanceStatus.Late),
     Students = studentAttendance
       };
     }

        /// <summary>
        /// Generate overall statistics for teacher dashboard
      /// </summary>
     public DashboardStatsDto GenerateDashboardStats()
  {
       var allStudents = _unitOfWork.Students.GetAll().ToList();
  var todayAttendance = _unitOfWork.Attendances.GetByDate(DateTime.Today).ToList();
var allGrades = _unitOfWork.Grades.GetAll().ToList();

          return new DashboardStatsDto
   {
     TotalStudents = allStudents.Count,
       MaleStudents = allStudents.Count(s => s.Gender == Gender.Male),
        FemaleStudents = allStudents.Count(s => s.Gender == Gender.Female),
     TodayPresentCount = todayAttendance.Count(a => a.Status == AttendanceStatus.Present),
     TodayAbsentCount = todayAttendance.Count(a => a.Status == AttendanceStatus.Absent),
       AverageGrade = allGrades.Any() ? allGrades.Average(g => g.Percentage) : 0,
    TotalGrades = allGrades.Count
 };
        }

   #endregion

        #region Private Helper Methods

        private double CalculateAttendanceRate(List<Attendance> attendance)
        {
if (!attendance.Any()) return 0;
        
   int presentCount = attendance.Count(a => a.Status == AttendanceStatus.Present);
     return Math.Round((double)presentCount / attendance.Count * 100, 2);
      }

 private List<SubjectPerformanceDto> GenerateSubjectPerformance(List<Grade> grades)
   {
     return grades
       .GroupBy(g => g.Subject)
      .Select(group => new SubjectPerformanceDto
  {
    Subject = group.Key,
    AveragePercentage = group.Average(g => g.Percentage),
         HighestPercentage = group.Max(g => g.Percentage),
           LowestPercentage = group.Min(g => g.Percentage),
     GradeCount = group.Count()
          })
       .OrderByDescending(s => s.AveragePercentage)
    .ToList();
        }

private string CalculateAttendanceTrend(List<Attendance> attendance)
   {
    if (attendance.Count < 2) return "Insufficient Data";

    var recent = attendance.OrderByDescending(a => a.Date).Take(10).ToList();
   var older = attendance.OrderByDescending(a => a.Date).Skip(10).Take(10).ToList();

   if (!older.Any()) return "Insufficient Data";

   double recentRate = CalculateAttendanceRate(recent);
  double olderRate = CalculateAttendanceRate(older);

   if (recentRate > olderRate + 5) return "Improving";
  if (recentRate < olderRate - 5) return "Declining";
       return "Stable";
        }

        private string CalculateGradeTrend(List<Grade> grades)
   {
            if (grades.Count < 2) return "Insufficient Data";

   var recent = grades.OrderByDescending(g => g.Date).Take(5).ToList();
      var older = grades.OrderByDescending(g => g.Date).Skip(5).Take(5).ToList();

     if (!older.Any()) return "Insufficient Data";

   double recentAvg = recent.Average(g => g.Percentage);
    double olderAvg = older.Average(g => g.Percentage);

   if (recentAvg > olderAvg + 5) return "Improving";
            if (recentAvg < olderAvg - 5) return "Declining";
   return "Stable";
        }

        #endregion
  }
}

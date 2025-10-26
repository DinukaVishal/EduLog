using EduLog.Database;
using EduLog.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace EduLog.Controllers
{
    public class StudentController
    {
    public static List<Attendance> GetStudentAttendance(string studentCode)
        {
       var attendanceList = new List<Attendance>();
       try
    {
     using (var connection = DbConnection.GetConnection())
  {
         connection.Open();
         
         // Only get attendance for courses the student is ENROLLED in
     string query = @"SELECT a.id, a.student_code, a.course_code, a.is_present, a.attendance_date,
     c.course_name
   FROM attendance a
   JOIN courses c ON a.course_code = c.course_code COLLATE utf8mb4_general_ci
            INNER JOIN enrollments e ON a.course_code = e.course_code COLLATE utf8mb4_general_ci
        AND a.student_code = e.student_code COLLATE utf8mb4_general_ci
          WHERE a.student_code = @studentCode COLLATE utf8mb4_general_ci
            AND e.status = 'active'
       ORDER BY a.attendance_date DESC";

          using (var cmd = new MySqlCommand(query, connection))
  {
   cmd.Parameters.AddWithValue("@studentCode", studentCode);
      using (var reader = cmd.ExecuteReader())
    {
  while (reader.Read())
  {
          attendanceList.Add(new Attendance
 {
   Id = reader.GetInt32("id"),
StudentCode = reader.GetString("student_code"),
        CourseCode = reader.GetString("course_code"),
     CourseName = reader.GetString("course_name"),
       IsPresent = reader.GetBoolean("is_present"),
        AttendanceDate = reader.GetDateTime("attendance_date")
      });
   }
        }
     }
         }
 }
     catch (Exception ex)
    {
  Console.WriteLine($"Error getting student attendance: {ex.Message}");
       Console.WriteLine($"Stack trace: {ex.StackTrace}");
   }
     return attendanceList;
     }

     public static List<Grade> GetStudentGrades(string studentCode)
 {
 var gradesList = new List<Grade>();
    try
   {
      using (var connection = DbConnection.GetConnection())
 {
    connection.Open();
    
    // Only get grades for courses the student is ENROLLED in
   string query = @"SELECT g.id, g.student_code, g.course_code, g.teacher_code, 
      g.grade, g.marks,
          c.course_name,
       CONCAT(t.first_name, ' ', t.last_name) as teacher_name
     FROM grades g
      JOIN courses c ON g.course_code = c.course_code COLLATE utf8mb4_general_ci
      JOIN teachers t ON g.teacher_code = t.teacher_code COLLATE utf8mb4_general_ci
          INNER JOIN enrollments e ON g.course_code = e.course_code COLLATE utf8mb4_general_ci
         AND g.student_code = e.student_code COLLATE utf8mb4_general_ci
 WHERE g.student_code = @studentCode COLLATE utf8mb4_general_ci
    AND e.status = 'active'
     ORDER BY g.created_at DESC";

     using (var cmd = new MySqlCommand(query, connection))
  {
  cmd.Parameters.AddWithValue("@studentCode", studentCode);
     using (var reader = cmd.ExecuteReader())
  {
        while (reader.Read())
           {
 gradesList.Add(new Grade
    {
    Id = reader.GetInt32("id"),
  StudentCode = reader.GetString("student_code"),
      CourseCode = reader.GetString("course_code"),
          TeacherCode = reader.GetString("teacher_code"),
GradeValue = reader.IsDBNull(reader.GetOrdinal("grade")) ? null : reader.GetString("grade"),
      Marks = reader.IsDBNull(reader.GetOrdinal("marks")) ? null : (decimal?)reader.GetDecimal("marks"),
      CourseName = reader.GetString("course_name"),
   TeacherName = reader.GetString("teacher_name")
  });
 }
       }
    }
 }
 }
  catch (Exception ex)
     {
           Console.WriteLine($"Error getting student grades: {ex.Message}");
           Console.WriteLine($"Stack trace: {ex.StackTrace}");
       }
     return gradesList;
 }

        public static Student? GetStudentInfo(string studentCode)
  {
try
      {
         using (var connection = DbConnection.GetConnection())
   {
     connection.Open();
   string query = @"SELECT student_code, password, first_name, last_name, gender, address, phone 
      FROM students 
          WHERE student_code = @studentCode";

      using (var cmd = new MySqlCommand(query, connection))
{
    cmd.Parameters.AddWithValue("@studentCode", studentCode);
    using (var reader = cmd.ExecuteReader())
       {
       if (reader.Read())
       {
        return new Student
           {
     StudentCode = reader.GetString("student_code"),
 Password = reader.GetString("password"),
         FirstName = reader.GetString("first_name"),
   LastName = reader.GetString("last_name"),
   Gender = reader.GetString("gender"),
   Address = reader.IsDBNull(reader.GetOrdinal("address")) ? null : reader.GetString("address"),
Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? null : reader.GetString("phone")
 };
 }
   }
  }
    }
    }
          catch (Exception ex)
            {
     Console.WriteLine($"Error: {ex.Message}");
   }
        return null;
      }
    }
}

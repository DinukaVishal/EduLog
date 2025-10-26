using EduLog.Database;
using EduLog.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace EduLog.Controllers
{
    public class TeacherController
    {
  public static List<Student> GetAllStudents()
     {
  var students = new List<Student>();
    try
 {
         using (var connection = DbConnection.GetConnection())
   {
            connection.Open();
        string query = @"SELECT student_code, first_name, last_name, gender, address, phone
FROM students 
            ORDER BY first_name, last_name";

          using (var cmd = new MySqlCommand(query, connection))
{
     using (var reader = cmd.ExecuteReader())
  {
   while (reader.Read())
  {
     students.Add(new Student
      {
     StudentCode = reader.GetString("student_code"),
        FirstName = reader.GetString("first_name"),
     LastName = reader.GetString("last_name"),
      Gender = reader.GetString("gender"),
Address = reader.IsDBNull(reader.GetOrdinal("address")) ? null : reader.GetString("address"),
      Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? null : reader.GetString("phone")
    });
        }
    }
     }
        }
 }
     catch (Exception ex)
    {
       Console.WriteLine($"Error: {ex.Message}");
   }
        return students;
  }

        public static List<Attendance> GetAllAttendance()
{
    var attendanceList = new List<Attendance>();
        try
   {
      using (var connection = DbConnection.GetConnection())
 {
          connection.Open();
          string query = @"SELECT a.id, a.student_code, a.course_code, a.is_present, a.attendance_date,
    CONCAT(s.first_name, ' ', s.last_name) as student_name,
         c.course_name
     FROM attendance a
      JOIN students s ON a.student_code = s.student_code
      JOIN courses c ON a.course_code = c.course_code
 ORDER BY a.attendance_date DESC";

     using (var cmd = new MySqlCommand(query, connection))
      {
     using (var reader = cmd.ExecuteReader())
{
        while (reader.Read())
   {
 attendanceList.Add(new Attendance
    {
Id = reader.GetInt32("id"),
  StudentCode = reader.GetString("student_code"),
 CourseCode = reader.GetString("course_code"),
       IsPresent = reader.GetBoolean("is_present"),
      AttendanceDate = reader.GetDateTime("attendance_date"),
       CourseName = reader.GetString("course_name")
     });
 }
}
    }
 }
 }
  catch (Exception ex)
     {
           Console.WriteLine($"Error: {ex.Message}");
     }
            return attendanceList;
 }

   public static List<Grade> GetAllGrades()
 {
    var gradesList = new List<Grade>();
   try
            {
         using (var connection = DbConnection.GetConnection())
{
       connection.Open();
       string query = @"SELECT g.id, g.student_code, g.course_code, g.teacher_code,
  g.grade, g.marks,
      CONCAT(s.first_name, ' ', s.last_name) as student_name,
   c.course_name
      FROM grades g
      JOIN students s ON g.student_code = s.student_code
      JOIN courses c ON g.course_code = c.course_code
 ORDER BY g.created_at DESC";

       using (var cmd = new MySqlCommand(query, connection))
{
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
     CourseName = reader.GetString("course_name")
     });
   }
    }
   }
     }
    }
          catch (Exception ex)
     {
         Console.WriteLine($"Error: {ex.Message}");
   }
 return gradesList;
 }
    }
}

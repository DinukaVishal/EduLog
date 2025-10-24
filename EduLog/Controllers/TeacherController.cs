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
  string query = @"SELECT id, user_id, first_name, last_name, student_code, class 
 FROM students 
    ORDER BY last_name, first_name";

      using (var cmd = new MySqlCommand(query, connection))
    using (var reader = cmd.ExecuteReader())
               {
   while (reader.Read())
        {
    students.Add(new Student
           {
  Id = reader.GetInt32("id"),
        UserId = reader.GetInt32("user_id"),
         FirstName = reader.GetString("first_name"),
    LastName = reader.GetString("last_name"),
      StudentCode = reader.GetString("student_code"),
    Class = reader.IsDBNull(reader.GetOrdinal("class")) ? null : reader.GetString("class")
   });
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
   string query = @"SELECT a.id, a.student_id, a.date, a.status, a.notes, a.created_at,
         CONCAT(s.first_name, ' ', s.last_name) as student_name,
       s.student_code
     FROM attendance a
      INNER JOIN students s ON a.student_id = s.id
      ORDER BY a.date DESC, student_name";

             using (var cmd = new MySqlCommand(query, connection))
         using (var reader = cmd.ExecuteReader())
   {
    while (reader.Read())
        {
     attendanceList.Add(new Attendance
           {
  Id = reader.GetInt32("id"),
 StudentId = reader.GetInt32("student_id"),
  Date = reader.GetDateTime("date"),
   Status = reader.GetString("status"),
              Notes = reader.IsDBNull(reader.GetOrdinal("notes")) ? null : reader.GetString("notes"),
           CreatedAt = reader.GetDateTime("created_at"),
    StudentName = reader.GetString("student_name"),
       StudentCode = reader.GetString("student_code")
    });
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
    string query = @"SELECT g.id, g.student_id, g.subject, g.grade, g.max_grade, 
   g.exam_type, g.date, g.created_at,
  CONCAT(s.first_name, ' ', s.last_name) as student_name,
   s.student_code
   FROM grades g
      INNER JOIN students s ON g.student_id = s.id
    ORDER BY g.date DESC, student_name";

         using (var cmd = new MySqlCommand(query, connection))
      using (var reader = cmd.ExecuteReader())
      {
   while (reader.Read())
   {
   gradesList.Add(new Grade
     {
   Id = reader.GetInt32("id"),
 StudentId = reader.GetInt32("student_id"),
   Subject = reader.GetString("subject"),
      GradeValue = reader.GetDecimal("grade"),
         MaxGrade = reader.GetDecimal("max_grade"),
         ExamType = reader.IsDBNull(reader.GetOrdinal("exam_type")) ? null : reader.GetString("exam_type"),
   Date = reader.GetDateTime("date"),
CreatedAt = reader.GetDateTime("created_at"),
StudentName = reader.GetString("student_name"),
    StudentCode = reader.GetString("student_code")
    });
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

      public static bool AddAttendance(int studentId, DateTime date, string status, string? notes)
        {
            try
   {
  using (var connection = DbConnection.GetConnection())
   {
      connection.Open();
   string query = @"INSERT INTO attendance (student_id, date, status, notes) 
      VALUES (@studentId, @date, @status, @notes)";

       using (var cmd = new MySqlCommand(query, connection))
            {
    cmd.Parameters.AddWithValue("@studentId", studentId);
    cmd.Parameters.AddWithValue("@date", date);
 cmd.Parameters.AddWithValue("@status", status);
      cmd.Parameters.AddWithValue("@notes", notes ?? (object)DBNull.Value);
          return cmd.ExecuteNonQuery() > 0;
    }
     }
   }
            catch (Exception ex)
  {
            Console.WriteLine($"Error: {ex.Message}");
  return false;
     }
 }

        public static bool AddGrade(int studentId, string subject, decimal grade, decimal maxGrade, string? examType, DateTime date)
        {
  try
            {
     using (var connection = DbConnection.GetConnection())
       {
     connection.Open();
      string query = @"INSERT INTO grades (student_id, subject, grade, max_grade, exam_type, date) 
        VALUES (@studentId, @subject, @grade, @maxGrade, @examType, @date)";

 using (var cmd = new MySqlCommand(query, connection))
    {
    cmd.Parameters.AddWithValue("@studentId", studentId);
  cmd.Parameters.AddWithValue("@subject", subject);
      cmd.Parameters.AddWithValue("@grade", grade);
   cmd.Parameters.AddWithValue("@maxGrade", maxGrade);
     cmd.Parameters.AddWithValue("@examType", examType ?? (object)DBNull.Value);
 cmd.Parameters.AddWithValue("@date", date);
      return cmd.ExecuteNonQuery() > 0;
     }
  }
  }
  catch (Exception ex)
            {
     Console.WriteLine($"Error: {ex.Message}");
     return false;
}
        }
    }
}

using EduLog.Database;
using EduLog.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace EduLog.Controllers
{
    public class StudentController
    {
        public static List<Attendance> GetStudentAttendance(int studentId)
        {
       var attendanceList = new List<Attendance>();
          try
            {
            using (var connection = DbConnection.GetConnection())
                {
         connection.Open();
            string query = @"SELECT id, student_id, date, status, notes, created_at 
    FROM attendance 
          WHERE student_id = @studentId 
       ORDER BY date DESC";

          using (var cmd = new MySqlCommand(query, connection))
    {
             cmd.Parameters.AddWithValue("@studentId", studentId);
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
        CreatedAt = reader.GetDateTime("created_at")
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

        public static List<Grade> GetStudentGrades(int studentId)
        {
        var gradesList = new List<Grade>();
        try
   {
              using (var connection = DbConnection.GetConnection())
   {
             connection.Open();
          string query = @"SELECT id, student_id, subject, grade, max_grade, exam_type, date, created_at 
               FROM grades 
    WHERE student_id = @studentId 
              ORDER BY date DESC";

     using (var cmd = new MySqlCommand(query, connection))
      {
            cmd.Parameters.AddWithValue("@studentId", studentId);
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
            CreatedAt = reader.GetDateTime("created_at")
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

        public static Student? GetStudentInfo(int studentId)
        {
try
      {
         using (var connection = DbConnection.GetConnection())
   {
     connection.Open();
   string query = @"SELECT id, user_id, first_name, last_name, student_code, class 
             FROM students 
             WHERE id = @studentId";

          using (var cmd = new MySqlCommand(query, connection))
              {
        cmd.Parameters.AddWithValue("@studentId", studentId);
                using (var reader = cmd.ExecuteReader())
       {
       if (reader.Read())
       {
        return new Student
           {
        Id = reader.GetInt32("id"),
   UserId = reader.GetInt32("user_id"),
         FirstName = reader.GetString("first_name"),
   LastName = reader.GetString("last_name"),
            StudentCode = reader.GetString("student_code"),
   Class = reader.IsDBNull(reader.GetOrdinal("class")) ? null : reader.GetString("class")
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

     /// <summary>
    /// Get student by ID (alias for GetStudentInfo for consistency)
        /// </summary>
        public static Student? GetStudentById(int studentId)
  {
    return GetStudentInfo(studentId);
}
    }
}

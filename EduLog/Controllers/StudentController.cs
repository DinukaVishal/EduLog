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
              Console.WriteLine($"========== GetStudentAttendance START ==========");
       Console.WriteLine($"StudentCode: '{studentCode}'");
                
                using (var connection = DbConnection.GetConnection())
  {
           connection.Open();
        Console.WriteLine("Database connection: OPENED");
      
          string query = @"SELECT a.id, a.student_code, a.course_code, a.is_present, a.attendance_date,
              c.course_name
     FROM attendance a
   JOIN courses c ON a.course_code = c.course_code
       INNER JOIN enrollments e ON a.course_code = e.course_code
      AND a.student_code = e.student_code
 WHERE a.student_code = @studentCode
         AND e.status = 'active'
       ORDER BY a.attendance_date DESC";

       Console.WriteLine($"SQL Query: {query}");

      using (var cmd = new MySqlCommand(query, connection))
      {
 cmd.Parameters.AddWithValue("@studentCode", studentCode);
       Console.WriteLine($"Parameter @studentCode = '{studentCode}'");
      
    using (var reader = cmd.ExecuteReader())
        {
            int rowCount = 0;
        while (reader.Read())
      {
             rowCount++;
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
    Console.WriteLine($"Rows returned: {rowCount}");
   }
    }
           }
          
      Console.WriteLine($"Total attendance records: {attendanceList.Count}");
       Console.WriteLine($"========== GetStudentAttendance END ==========");
 }
   catch (Exception ex)
          {
     Console.WriteLine($"========== ERROR in GetStudentAttendance ==========");
   Console.WriteLine($"Error message: {ex.Message}");
        Console.WriteLine($"Stack trace: {ex.StackTrace}");
     Console.WriteLine($"========== ERROR END ==========");
       }
       return attendanceList;
        }

     public static List<Grade> GetStudentGrades(string studentCode)
        {
     var gradesList = new List<Grade>();
        try
    {
       Console.WriteLine($"========== GetStudentGrades START ==========");
       Console.WriteLine($"StudentCode: '{studentCode}'");
                
 using (var connection = DbConnection.GetConnection())
    {
          connection.Open();
          Console.WriteLine("Database connection: OPENED");
      
string query = @"SELECT g.id, g.student_code, g.course_code, g.teacher_code, 
        g.grade, g.marks,
         c.course_name,
    CONCAT(t.first_name, ' ', t.last_name) as teacher_name
   FROM grades g
    JOIN courses c ON g.course_code = c.course_code
         JOIN teachers t ON g.teacher_code = t.teacher_code
       INNER JOIN enrollments e ON g.course_code = e.course_code
            AND g.student_code = e.student_code
     WHERE g.student_code = @studentCode
           AND e.status = 'active'
        ORDER BY g.created_at DESC";

Console.WriteLine($"SQL Query: {query}");

     using (var cmd = new MySqlCommand(query, connection))
               {
         cmd.Parameters.AddWithValue("@studentCode", studentCode);
       Console.WriteLine($"Parameter @studentCode = '{studentCode}'");
                 
      using (var reader = cmd.ExecuteReader())
           {
  int rowCount = 0;
  while (reader.Read())
      {
   rowCount++;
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
            Console.WriteLine($"Rows returned: {rowCount}");
            }
      }
                }
        
                Console.WriteLine($"Total grade records: {gradesList.Count}");
        Console.WriteLine($"========== GetStudentGrades END ==========");
     }
            catch (Exception ex)
        {
  Console.WriteLine($"========== ERROR in GetStudentGrades ==========");
     Console.WriteLine($"Error message: {ex.Message}");
        Console.WriteLine($"Stack trace: {ex.StackTrace}");
         Console.WriteLine($"========== ERROR END ==========");
            }
            return gradesList;
        }

        public static Student? GetStudentInfo(string studentCode)
    {
  try
            {
  Console.WriteLine($"========== GetStudentInfo START ==========");
      Console.WriteLine($"StudentCode: '{studentCode}'");
            
    using (var connection = DbConnection.GetConnection())
    {
        connection.Open();
                Console.WriteLine("Database connection: OPENED");
           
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
          Console.WriteLine("Student found!");
       Console.WriteLine($"========== GetStudentInfo END ==========");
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
       else
    {
 Console.WriteLine("Student NOT found!");
     }
    }
       }
         }
         
 Console.WriteLine($"========== GetStudentInfo END ==========");
            }
            catch (Exception ex)
            {
Console.WriteLine($"========== ERROR in GetStudentInfo ==========");
       Console.WriteLine($"Error message: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
    Console.WriteLine($"========== ERROR END ==========");
            }
   return null;
        }
    }
}

using EduLog.Database;
using EduLog.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace EduLog.Controllers
{
    public class CourseEnrollmentController
    {
        // Get all enrolled courses for a student
        public static List<Enrollment> GetEnrolledCourses(string studentCode)
        {
            var enrollments = new List<Enrollment>();
            try
            {
                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();
                    Console.WriteLine($"[MyCoursesPage] Getting enrolled courses for: {studentCode}");

                    string query = @"
            SELECT 
  e.id,
            e.student_code,
         e.course_code,
      c.course_name,
         CONCAT(t.first_name, ' ', t.last_name) AS teacher_name,
     t.email AS teacher_email,
         e.status,
   e.enrolled_date
        FROM enrollments e
JOIN courses c ON e.course_code = c.course_code
         JOIN teachers t ON c.assigned_teacher = t.teacher_code
        WHERE e.student_code = @studentCode
     AND e.status = 'active'
  ORDER BY e.enrolled_date DESC";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentCode", studentCode);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                enrollments.Add(new Enrollment
                                {
                                    Id = reader.GetInt32("id"),
                                    StudentCode = reader.GetString("student_code"),
                                    CourseCode = reader.GetString("course_code"),
                                    CourseName = reader.GetString("course_name"),
                                    Credits = 0,
                                    TeacherName = reader.GetString("teacher_name"),
                                    TeacherEmail = reader.GetString("teacher_email"),
                                    Status = reader.GetString("status"),
                                    EnrolledDate = reader.GetDateTime("enrolled_date")
                                });
                            }
                        }
                    }

                    Console.WriteLine($"[MyCoursesPage] Found {enrollments.Count} enrolled courses");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MyCoursesPage] Error getting enrolled courses: {ex.Message}");
                Console.WriteLine($"[MyCoursesPage] Stack trace: {ex.StackTrace}");
            }
            return enrollments;
        }

        // Get available courses (not enrolled) for a student
        public static List<AvailableCourse> GetAvailableCourses(string studentCode)
        {
            var courses = new List<AvailableCourse>();
            try
            {
                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();
                    Console.WriteLine($"[MyCoursesPage] Getting available courses for: {studentCode}");

                    string query = @"
     SELECT 
          c.course_code,
        c.course_name,
 c.assigned_teacher AS teacher_code,
        CONCAT(t.first_name, ' ', t.last_name) AS teacher_name,
          t.email AS teacher_email
         FROM courses c
      JOIN teachers t ON c.assigned_teacher = t.teacher_code
WHERE c.course_code NOT IN (
       SELECT COALESCE(course_code, '')
      FROM enrollments 
            WHERE student_code = @studentCode
           AND status = 'active'
       )
         ORDER BY c.course_name";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentCode", studentCode);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                courses.Add(new AvailableCourse
                                {
                                    CourseCode = reader.GetString("course_code"),
                                    CourseName = reader.GetString("course_name"),
                                    Credits = 0,
                                    TeacherCode = reader.GetString("teacher_code"),
                                    TeacherName = reader.GetString("teacher_name"),
                                    TeacherEmail = reader.GetString("teacher_email")
                                });
                            }
                        }
                    }

                    Console.WriteLine($"[MyCoursesPage] Found {courses.Count} available courses");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MyCoursesPage] Error getting available courses: {ex.Message}");
                Console.WriteLine($"[MyCoursesPage] Stack trace: {ex.StackTrace}");
            }
            return courses;
        }

        // Enroll in a course
        public static (bool success, string message) EnrollInCourse(string studentCode, string courseCode)
        {
            try
            {
                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    // Check if already enrolled
                    string checkQuery = @"
  SELECT COUNT(*) 
  FROM enrollments 
            WHERE student_code = @studentCode 
    AND course_code = @courseCode 
   AND status = 'active'";

                    using (var checkCmd = new MySqlCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@studentCode", studentCode);
                        checkCmd.Parameters.AddWithValue("@courseCode", courseCode);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            return (false, "You are already enrolled in this course");
                        }
                    }

                    // Enroll in course
                    string insertQuery = @"
      INSERT INTO enrollments (student_code, course_code, status, enrolled_date)
             VALUES (@studentCode, @courseCode, 'active', NOW())";

                    using (var insertCmd = new MySqlCommand(insertQuery, connection))
                    {
                        insertCmd.Parameters.AddWithValue("@studentCode", studentCode);
                        insertCmd.Parameters.AddWithValue("@courseCode", courseCode);
                        int rowsAffected = insertCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            return (true, "Successfully enrolled in course!");
                        }
                        else
                        {
                            return (false, "Failed to enroll in course");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enrolling in course: {ex.Message}");
                return (false, $"Error: {ex.Message}");
            }
        }

        // Unenroll from a course
        public static (bool success, string message) UnenrollFromCourse(string studentCode, string courseCode)
        {
            try
            {
                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    // Update status to 'dropped' instead of deleting
                    string query = @"
         UPDATE enrollments 
 SET status = 'dropped'
    WHERE student_code = @studentCode 
          AND course_code = @courseCode 
      AND status = 'active'";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentCode", studentCode);
                        cmd.Parameters.AddWithValue("@courseCode", courseCode);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            return (true, "Successfully unenrolled from course");
                        }
                        else
                        {
                            return (false, "Failed to unenroll from course");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error unenrolling from course: {ex.Message}");
                return (false, $"Error: {ex.Message}");
            }
        }

        // Get enrollment count for a student
        public static int GetEnrollmentCount(string studentCode)
        {
            try
            {
                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"
          SELECT COUNT(*) 
        FROM enrollments 
   WHERE student_code = @studentCode 
   AND status = 'active'";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentCode", studentCode);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting enrollment count: {ex.Message}");
                return 0;
            }
        }
    }
}

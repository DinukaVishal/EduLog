using EduLog.Database;
using EduLog.Models;
using EduLog.Security;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfMessageBox = System.Windows.MessageBox;

namespace EduLog.UI.Pages.Teacher
{
    public partial class GradesPage : Page
    {
        private List<GradeRecord> allGradeRecords = new List<GradeRecord>();
        private int? editingGradeId = null;

        public GradesPage()
        {
            InitializeComponent();
            LoadTeacherCourses();
            LoadAllGrades();
        }

        private void LoadTeacherCourses()
        {
            try
            {
                string teacherCode = SessionManager.GetUserCode();
                var courses = new List<Course>();

                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT course_code, course_name, course_hours, course_description 
      FROM courses 
    WHERE assigned_teacher = @teacherCode
    ORDER BY course_name";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@teacherCode", teacherCode);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                courses.Add(new Course
                                {
                                    CourseCode = reader.GetString("course_code"),
                                    CourseName = reader.GetString("course_name"),
                                    CourseHours = reader.GetInt32("course_hours"),
                                    Description = reader.IsDBNull(reader.GetOrdinal("course_description")) 
                  ? "" : reader.GetString("course_description")
                                });
                            }
                        }
                    }
                }

                cmbCourse.ItemsSource = courses;
                if (courses.Count > 0)
                {
                    cmbCourse.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading courses: {ex.Message}");
                WpfMessageBox.Show($"Error loading courses: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAllGrades()
        {
            try
            {
                string teacherCode = SessionManager.GetUserCode();
                allGradeRecords.Clear();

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
  WHERE g.teacher_code = @teacherCode
           ORDER BY g.created_at DESC";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@teacherCode", teacherCode);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                allGradeRecords.Add(new GradeRecord
                                {
                                    Id = reader.GetInt32("id"),
                                    StudentCode = reader.GetString("student_code"),
                                    CourseCode = reader.GetString("course_code"),
                                    TeacherCode = reader.GetString("teacher_code"),
                                    GradeValue = reader.IsDBNull(reader.GetOrdinal("grade")) 
        ? "" : reader.GetString("grade"),
                                    Marks = reader.IsDBNull(reader.GetOrdinal("marks")) 
              ? (decimal?)null : reader.GetDecimal("marks"),
                                    StudentName = reader.GetString("student_name"),
                                    CourseName = reader.GetString("course_name")
                                });
                            }
                        }
                    }
                }

                dgGrades.ItemsSource = allGradeRecords;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading grades: {ex.Message}");
            }
        }

        private void cmbCourse_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
 {
      // Load students when course is selected
       if (cmbCourse.SelectedValue != null)
       {
            // Clear student selection first to avoid binding issues
cmbStudent.SelectedIndex = -1;
         cmbStudent.ItemsSource = null;
    
         LoadStudents();
     }

    // Hide grade form
 borderGradeForm.Visibility = Visibility.Collapsed;
          editingGradeId = null;
 }
            catch (Exception ex)
   {
      Console.WriteLine($"Error in course selection changed: {ex.Message}");
        Console.WriteLine($"Stack trace: {ex.StackTrace}");
   }
        }

        private void LoadStudents()
        {
            try
     {
       if (cmbCourse.SelectedValue == null)
       {
cmbStudent.ItemsSource = null;
       return;
   }

  string courseCode = cmbCourse.SelectedValue.ToString() ?? "";
       var students = new List<StudentItem>();

      using (var connection = DbConnection.GetConnection())
     {
         connection.Open();
      
  // Get only students who are ENROLLED in the selected course
   string query = @"SELECT DISTINCT s.student_code, s.first_name, s.last_name 
   FROM students s
         INNER JOIN enrollments e ON s.student_code = e.student_code COLLATE utf8mb4_general_ci
    WHERE e.course_code = @courseCode COLLATE utf8mb4_general_ci
    AND e.status = 'active'
    ORDER BY s.first_name, s.last_name";

       using (var cmd = new MySqlCommand(query, connection))
        {
    cmd.Parameters.AddWithValue("@courseCode", courseCode);
          using (var reader = cmd.ExecuteReader())
 {
     while (reader.Read())
   {
   students.Add(new StudentItem
    {
           StudentCode = reader.GetString("student_code"),
         FirstName = reader.GetString("first_name"),
    LastName = reader.GetString("last_name")
     });
}
   }
     }
                }

         // Use Dispatcher to ensure UI update happens on UI thread
         Dispatcher.Invoke(() =>
         {
    cmbStudent.ItemsSource = null; // Clear first
       cmbStudent.ItemsSource = students;
         });
     
         // Show message if no enrolled students
         if (students.Count == 0)
     {
         Console.WriteLine($"No students enrolled in course {courseCode}");
          }
        else
{
  Console.WriteLine($"Loaded {students.Count} enrolled students for course {courseCode}");
  }
        }
   catch (Exception ex)
  {
        Console.WriteLine($"Error loading students: {ex.Message}");
Console.WriteLine($"Stack trace: {ex.StackTrace}");
  
            // Clear on error
     Dispatcher.Invoke(() =>
{
      cmbStudent.ItemsSource = null;
 });
}
        }

        private void btnShowGradeForm_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbCourse.SelectedValue == null)
                {
                    WpfMessageBox.Show("Please select a course first.", "Validation",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cmbStudent.SelectedValue == null)
                {
                    WpfMessageBox.Show("Please select a student first.", "Validation",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Clear form for new entry
                txtMarks.Text = string.Empty;
                cmbLetterGrade.SelectedIndex = -1;
                editingGradeId = null;

                borderGradeForm.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error showing grade form: {ex.Message}");
            }
        }

        private void btnSaveGrade_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtMarks.Text))
                {
                    WpfMessageBox.Show("Please enter marks obtained.", "Validation",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(txtMarks.Text, out decimal marks))
                {
                    WpfMessageBox.Show("Please enter a valid number for marks.", "Validation",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (marks < 0 || marks > 100)
                {
                    WpfMessageBox.Show("Marks should be between 0 and 100.", "Validation",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string studentCode = cmbStudent.SelectedValue?.ToString() ?? "";
                string courseCode = cmbCourse.SelectedValue?.ToString() ?? "";
                string teacherCode = SessionManager.GetUserCode();
                string letterGrade = (cmbLetterGrade.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "";

                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    if (editingGradeId.HasValue)
                    {
                        // Update existing grade
                        string updateQuery = @"UPDATE grades 
     SET grade = @grade, marks = @marks 
        WHERE id = @id";

                        using (var cmd = new MySqlCommand(updateQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("@grade", string.IsNullOrEmpty(letterGrade) ? DBNull.Value : (object)letterGrade);
                            cmd.Parameters.AddWithValue("@marks", marks);
                            cmd.Parameters.AddWithValue("@id", editingGradeId.Value);
                            cmd.ExecuteNonQuery();
                        }

                        WpfMessageBox.Show("Grade updated successfully!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        // Insert new grade
                        string insertQuery = @"INSERT INTO grades 
             (student_code, course_code, teacher_code, grade, marks) 
         VALUES (@studentCode, @courseCode, @teacherCode, @grade, @marks)";

                        using (var cmd = new MySqlCommand(insertQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("@studentCode", studentCode);
                            cmd.Parameters.AddWithValue("@courseCode", courseCode);
                            cmd.Parameters.AddWithValue("@teacherCode", teacherCode);
                            cmd.Parameters.AddWithValue("@grade", string.IsNullOrEmpty(letterGrade) ? DBNull.Value : (object)letterGrade);
                            cmd.Parameters.AddWithValue("@marks", marks);
                            cmd.ExecuteNonQuery();
                        }

                        WpfMessageBox.Show("Grade saved successfully!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }

                // Refresh grades list
                LoadAllGrades();

                // Hide form
                borderGradeForm.Visibility = Visibility.Collapsed;
                editingGradeId = null;

                // Clear form
                txtMarks.Text = string.Empty;
                cmbLetterGrade.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving grade: {ex.Message}");
                WpfMessageBox.Show($"Error saving grade: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                string searchText = txtSearch.Text.ToLower();

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    dgGrades.ItemsSource = allGradeRecords;
                }
                else
                {
                    var filtered = allGradeRecords.Where(g =>
             g.StudentName.ToLower().Contains(searchText) ||
 g.StudentCode.ToLower().Contains(searchText) ||
 g.CourseName.ToLower().Contains(searchText) ||
      (g.GradeValue != null && g.GradeValue.ToLower().Contains(searchText)))
        .ToList();

                    dgGrades.ItemsSource = filtered;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in search: {ex.Message}");
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            try
     {
         // Reload courses
      LoadTeacherCourses();
    
     // Reload grades
     LoadAllGrades();
       
       // Clear search
    txtSearch.Text = string.Empty;
        
  // Hide grade form
         borderGradeForm.Visibility = Visibility.Collapsed;
 editingGradeId = null;
          
           // Reset selections
 cmbStudent.SelectedIndex = -1;
   txtMarks.Text = string.Empty;
              cmbLetterGrade.SelectedIndex = -1;
 
          Console.WriteLine("[GradesPage] Refresh completed successfully");
    }
      catch (Exception ex)
      {
       Console.WriteLine($"[GradesPage] Error refreshing: {ex.Message}");
       WpfMessageBox.Show($"Error refreshing page: {ex.Message}", "Error",
  MessageBoxButton.OK, MessageBoxImage.Error);
     }
   }

        private void btnEditGrade_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var grade = button?.Tag as GradeRecord;

                if (grade == null)
                {
                    WpfMessageBox.Show("Unable to identify the grade record.", "Error",
             MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Find and select the course
                var course = (cmbCourse.ItemsSource as List<Course>)?.FirstOrDefault(c => c.CourseCode == grade.CourseCode);
                if (course != null)
                {
                    cmbCourse.SelectedItem = course;
                }

                // Wait for students to load, then select student
                LoadStudents();
                var student = (cmbStudent.ItemsSource as List<StudentItem>)?.FirstOrDefault(s => s.StudentCode == grade.StudentCode);
                if (student != null)
                {
                    cmbStudent.SelectedItem = student;
                }

                // Fill form with existing data
                txtMarks.Text = grade.Marks?.ToString() ?? "";
    
          // Select letter grade if exists
    if (!string.IsNullOrEmpty(grade.GradeValue))
          {
     foreach (ComboBoxItem item in cmbLetterGrade.Items)
                    {
             if (item.Content.ToString() == grade.GradeValue)
         {
               cmbLetterGrade.SelectedItem = item;
     break;
      }
       }
    }

     editingGradeId = grade.Id;
                borderGradeForm.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error editing grade: {ex.Message}");
                WpfMessageBox.Show($"Error editing grade: {ex.Message}", "Error",
    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

 private void btnDeleteGrade_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var grade = button?.Tag as GradeRecord;

                if (grade != null)
                {
                    var result = WpfMessageBox.Show(
       $"Are you sure you want to delete grade for {grade.StudentName} in {grade.CourseName}?",
        "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        using (var connection = DbConnection.GetConnection())
                        {
                            connection.Open();
                            string query = "DELETE FROM grades WHERE id = @id";

                            using (var cmd = new MySqlCommand(query, connection))
                            {
                                cmd.Parameters.AddWithValue("@id", grade.Id);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        WpfMessageBox.Show("Grade deleted successfully!", "Success",
     MessageBoxButton.OK, MessageBoxImage.Information);

                        LoadAllGrades();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting grade: {ex.Message}");
                WpfMessageBox.Show($"Error deleting grade: {ex.Message}", "Error",
      MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

      // Helper classes
        public class GradeRecord
        {
  public int Id { get; set; }
  public string StudentCode { get; set; } = string.Empty;
          public string CourseCode { get; set; } = string.Empty;
            public string TeacherCode { get; set; } = string.Empty;
    public string? GradeValue { get; set; }
   public decimal? Marks { get; set; }
     public string StudentName { get; set; } = string.Empty;
     public string CourseName { get; set; } = string.Empty;
        }

        public class StudentItem
      {
            public string StudentCode { get; set; } = string.Empty;
          public string FirstName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string FullName => $"{FirstName} {LastName}";
        }
    }
}

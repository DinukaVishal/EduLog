using EduLog.Controllers;
using EduLog.Database;
using EduLog.Models;
using EduLog.Security;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfMessageBox = System.Windows.MessageBox;

namespace EduLog.UI.Pages.Teacher
{
    public partial class AttendancePage : Page
    {
        private List<AttendanceDateItem> allAttendanceDates = new List<AttendanceDateItem>();
        private List<AttendanceRecord> allAttendanceRecords = new List<AttendanceRecord>();
        private List<AttendanceRecord> currentDateRecords = new List<AttendanceRecord>();
        private List<StudentAttendanceItem> currentStudents = new List<StudentAttendanceItem>();
        private DateTime? currentSelectedDate = null;

        public AttendancePage()
        {
            InitializeComponent();
            LoadTeacherCourses();
            LoadAttendanceDates();

            // Set default date to today
            dpAttendanceDate.SelectedDate = DateTime.Today;
        }

        private void LoadTeacherCourses()
        {
            try
            {
                string teacherCode = SessionManager.GetUserCode();
                Console.WriteLine($"[Attendance] Loading courses for teacher: {teacherCode}");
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

                Console.WriteLine($"[Attendance] Loaded {courses.Count} courses");
                
                cmbCourse.ItemsSource = courses;
                if (courses.Count > 0)
                {
                    cmbCourse.SelectedIndex = 0;
                   Console.WriteLine($"[Attendance] Auto-selected course: {courses[0].CourseName} ({courses[0].CourseCode})");
                }
                else
                {
                   Console.WriteLine("[Attendance] WARNING: No courses found! Teacher may not have assigned courses.");
                    WpfMessageBox.Show("No courses found. Please contact administrator to assign courses to your account.", 
                   "No Courses", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Attendance] Error loading courses: {ex.Message}");
                Console.WriteLine($"[Attendance] Stack trace: {ex.StackTrace}");
                WpfMessageBox.Show($"Error loading courses: {ex.Message}", "Error",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAttendanceDates()
        {
            try
         {
         string teacherCode = SessionManager.GetUserCode();
      allAttendanceDates.Clear();
            allAttendanceRecords.Clear();

        using (var connection = DbConnection.GetConnection())
 {
        connection.Open();
      
            // Get all attendance records first
    string recordsQuery = @"SELECT a.id, a.student_code, a.course_code, a.is_present, 
   a.attendance_date,
        CONCAT(s.first_name, ' ', s.last_name) as student_name,
  c.course_name
             FROM attendance a
                JOIN students s ON a.student_code = s.student_code
            JOIN courses c ON a.course_code = c.course_code
       WHERE c.assigned_teacher = @teacherCode
        ORDER BY a.attendance_date DESC, s.first_name";

     using (var cmd = new MySqlCommand(recordsQuery, connection))
              {
           cmd.Parameters.AddWithValue("@teacherCode", teacherCode);
       using (var reader = cmd.ExecuteReader())
              {
            while (reader.Read())
    {
   allAttendanceRecords.Add(new AttendanceRecord
  {
    Id = reader.GetInt32("id"),
          StudentCode = reader.GetString("student_code"),
       CourseCode = reader.GetString("course_code"),
           IsPresent = reader.GetBoolean("is_present"),
         AttendanceDate = reader.GetDateTime("attendance_date"),
  StudentName = reader.GetString("student_name"),
            CourseName = reader.GetString("course_name")
  });
     }
  }
               }

 // Group by date
           var groupedByDate = allAttendanceRecords
              .GroupBy(a => a.AttendanceDate.Date)
                .OrderByDescending(g => g.Key)
      .Select(g => new AttendanceDateItem
       {
            Date = g.Key,
     TotalRecords = g.Count(),
            CoursesCount = g.Select(a => a.CourseCode).Distinct().Count()
   })
     .ToList();

     allAttendanceDates = groupedByDate;
         icAttendanceDates.ItemsSource = allAttendanceDates;
   }
    }
            catch (Exception ex)
      {
     Console.WriteLine($"Error loading attendance dates: {ex.Message}");
     }
        }

     private void AttendanceDate_Click(object sender, MouseButtonEventArgs e)
     {
   try
          {
 var border = sender as Border;
var dateItem = border?.Tag as AttendanceDateItem;

      if (dateItem != null)
    {
          currentSelectedDate = dateItem.Date;
 LoadAttendanceForDate(dateItem.Date);
   }
 }
       catch (Exception ex)
 {
Console.WriteLine($"Error clicking date: {ex.Message}");
 }
  }

        private void LoadAttendanceForDate(DateTime date)
        {
            try
          {
       // Get selected course code
     string selectedCourseCode = cmbCourse.SelectedValue?.ToString() ?? "";
        
       // Filter records for selected date AND selected course
        if (string.IsNullOrEmpty(selectedCourseCode))
{
            // No course selected, show all courses for this date
         currentDateRecords = allAttendanceRecords
      .Where(a => a.AttendanceDate.Date == date.Date)
    .ToList();
        }
   else
        {
       // Course selected, filter by both date and course
                    currentDateRecords = allAttendanceRecords
                .Where(a => a.AttendanceDate.Date == date.Date && a.CourseCode == selectedCourseCode)
        .ToList();
        }

        dgAttendanceRecords.ItemsSource = currentDateRecords;
        
          // Update header to show course if selected
     if (!string.IsNullOrEmpty(selectedCourseCode))
        {
   var selectedCourse = cmbCourse.SelectedItem as Course;
    txtSelectedDate.Text = $"Attendance for {date:dddd, MMMM dd, yyyy} - {selectedCourse?.CourseName}";
        }
        else
     {
        txtSelectedDate.Text = $"Attendance for {date:dddd, MMMM dd, yyyy}";
            }
   
    Console.WriteLine($"[Attendance] Loaded {currentDateRecords.Count} records for date and course");
          }
   catch (Exception ex)
    {
  Console.WriteLine($"Error loading attendance for date: {ex.Message}");
    }
        }

        private void cmbCourse_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
          // Debug logging
            if (cmbCourse.SelectedItem != null)
 {
        var selected = cmbCourse.SelectedItem as Course;
  Console.WriteLine($"[Attendance] Course selection changed to: {selected?.CourseName} ({selected?.CourseCode})");
                
    // Reload dates and records filtered by selected course
     LoadAttendanceDatesForCourse();
        
            // Clear the selected date view
    currentSelectedDate = null;
         dgAttendanceRecords.ItemsSource = null;
     txtSelectedDate.Text = "Select a date to view attendance";
            }
     else
        {
         Console.WriteLine("[Attendance] Course selection cleared");
            }
    
  // Clear student list when course changes
     borderStudentList.Visibility = Visibility.Collapsed;
        }

     private void LoadAttendanceDatesForCourse()
 {
            try
    {
             if (cmbCourse.SelectedValue == null)
                {
         Console.WriteLine("[Attendance] No course selected, skipping date filtering");
        return;
                }

          string selectedCourseCode = cmbCourse.SelectedValue.ToString() ?? "";
                Console.WriteLine($"[Attendance] Filtering dates for course: {selectedCourseCode}");

    // Filter attendance records by selected course
    var courseRecords = allAttendanceRecords
        .Where(a => a.CourseCode == selectedCourseCode)
               .ToList();

         // Group by date
  var groupedByDate = courseRecords
          .GroupBy(a => a.AttendanceDate.Date)
        .OrderByDescending(g => g.Key)
       .Select(g => new AttendanceDateItem
   {
      Date = g.Key,
   TotalRecords = g.Count(),
   CoursesCount = 1 // Only one course now
      })
          .ToList();

 allAttendanceDates = groupedByDate;
         icAttendanceDates.ItemsSource = allAttendanceDates;
       
        Console.WriteLine($"[Attendance] Found {groupedByDate.Count} dates with attendance for this course");
    }
            catch (Exception ex)
      {
 Console.WriteLine($"[Attendance] Error filtering dates: {ex.Message}");
 }
        }

        private void dpAttendanceDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
     // Clear student list when date changes
      borderStudentList.Visibility = Visibility.Collapsed;
      }

      private void btnLoadStudents_Click(object sender, RoutedEventArgs e)
        {
     try
     {
Console.WriteLine($"[Attendance] Load Students clicked");
    Console.WriteLine($"[Attendance] SelectedValue: {cmbCourse.SelectedValue}");
       Console.WriteLine($"[Attendance] SelectedItem: {cmbCourse.SelectedItem}");
    Console.WriteLine($"[Attendance] Items Count: {cmbCourse.Items.Count}");
        
    if (cmbCourse.SelectedValue == null)
      {
        Console.WriteLine("[Attendance] ERROR: No course selected!");
     WpfMessageBox.Show("Please select a course first.", "Validation",
   MessageBoxButton.OK, MessageBoxImage.Warning);
     return;
       }

  if (dpAttendanceDate.SelectedDate == null)
   {
            Console.WriteLine("[Attendance] ERROR: No date selected!");
     WpfMessageBox.Show("Please select a date first.", "Validation",
          MessageBoxButton.OK, MessageBoxImage.Warning);
     return;
  }

       string courseCode = cmbCourse.SelectedValue.ToString() ?? "";
     DateTime selectedDate = dpAttendanceDate.SelectedDate.Value;
     
    Console.WriteLine($"[Attendance] Loading students for course: {courseCode}, date: {selectedDate:yyyy-MM-dd}");

     // Load students enrolled in this course
      currentStudents = LoadStudentsForCourse(courseCode, selectedDate);

    Console.WriteLine($"[Attendance] Found {currentStudents.Count} students");

  if (currentStudents.Count == 0)
         {
       WpfMessageBox.Show("No students found for this course.", "Information",
    MessageBoxButton.OK, MessageBoxImage.Information);
            borderStudentList.Visibility = Visibility.Collapsed;
  return;
     }

     icStudents.ItemsSource = currentStudents;
        borderStudentList.Visibility = Visibility.Visible;
Console.WriteLine("[Attendance] Student list displayed");
  }
 catch (Exception ex)
   {
        Console.WriteLine($"[Attendance] Error loading students: {ex.Message}");
        Console.WriteLine($"[Attendance] Stack trace: {ex.StackTrace}");
   WpfMessageBox.Show($"Error loading students: {ex.Message}", "Error",
       MessageBoxButton.OK, MessageBoxImage.Error);
    }
      }

        private List<StudentAttendanceItem> LoadStudentsForCourse(string courseCode, DateTime date)
        {
    var students = new List<StudentAttendanceItem>();

         try
            {
     using (var connection = DbConnection.GetConnection())
     {
   connection.Open();

        // Get only students who are ENROLLED in this course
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
               var student = new StudentAttendanceItem
    {
 StudentCode = reader.GetString("student_code"),
       FirstName = reader.GetString("first_name"),
                 LastName = reader.GetString("last_name"),
       CourseCode = courseCode,
         AttendanceDate = date,
        IsPresent = true // Default to present
         };
 students.Add(student);
          }
          }
              }

       // Check if attendance already exists for this date
      string checkQuery = @"SELECT student_code, is_present 
            FROM attendance 
              WHERE course_code = @courseCode 
            AND DATE(attendance_date) = DATE(@date)";

                  using (var cmd = new MySqlCommand(checkQuery, connection))
    {
    cmd.Parameters.AddWithValue("@courseCode", courseCode);
            cmd.Parameters.AddWithValue("@date", date);

      using (var reader = cmd.ExecuteReader())
             {
     while (reader.Read())
        {
             string studentCode = reader.GetString("student_code");
    bool isPresent = reader.GetBoolean("is_present");

 var student = students.FirstOrDefault(s => s.StudentCode == studentCode);
          if (student != null)
           {
      student.IsPresent = isPresent;
 student.IsAbsent = !isPresent;
   student.AlreadyMarked = true;
            }
        }
      }
    }
         }
    }
  catch (Exception ex)
       {
             Console.WriteLine($"Error in LoadStudentsForCourse: {ex.Message}");
        Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }

 return students;
        }

        private void btnSaveAttendance_Click(object sender, RoutedEventArgs e)
   {
   try
            {
       if (currentStudents.Count == 0)
 {
   WpfMessageBox.Show("No students to save attendance for.", "Validation",
  MessageBoxButton.OK, MessageBoxImage.Warning);
          return;
            }

                string courseCode = cmbCourse.SelectedValue?.ToString() ?? "";
   DateTime selectedDate = dpAttendanceDate.SelectedDate.Value;

      int savedCount = 0;

                using (var connection = DbConnection.GetConnection())
        {
         connection.Open();

       foreach (var student in currentStudents)
     {
    // Check if attendance already exists
             string checkQuery = @"SELECT id FROM attendance 
      WHERE student_code = @studentCode 
      AND course_code = @courseCode 
          AND DATE(attendance_date) = DATE(@date)";

      int existingId = 0;
     using (var cmd = new MySqlCommand(checkQuery, connection))
            {
      cmd.Parameters.AddWithValue("@studentCode", student.StudentCode);
        cmd.Parameters.AddWithValue("@courseCode", courseCode);
   cmd.Parameters.AddWithValue("@date", selectedDate);

   var result = cmd.ExecuteScalar();
               if (result != null)
           {
      existingId = Convert.ToInt32(result);
  }
             }

    if (existingId > 0)
        {
// Update existing record
   string updateQuery = @"UPDATE attendance 
          SET is_present = @isPresent 
    WHERE id = @id";

          using (var cmd = new MySqlCommand(updateQuery, connection))
       {
    cmd.Parameters.AddWithValue("@isPresent", student.IsPresent);
         cmd.Parameters.AddWithValue("@id", existingId);
    cmd.ExecuteNonQuery();
         savedCount++;
        }
       }
  else
      {
         // Insert new record
 string insertQuery = @"INSERT INTO attendance 
  (student_code, course_code, is_present, attendance_date) 
          VALUES (@studentCode, @courseCode, @isPresent, @date)";

   using (var cmd = new MySqlCommand(insertQuery, connection))
     {
                cmd.Parameters.AddWithValue("@studentCode", student.StudentCode);
        cmd.Parameters.AddWithValue("@courseCode", courseCode);
    cmd.Parameters.AddWithValue("@isPresent", student.IsPresent);
               cmd.Parameters.AddWithValue("@date", selectedDate);
             cmd.ExecuteNonQuery();
           savedCount++;
  }
    }
          }
    }

      WpfMessageBox.Show($"Attendance saved successfully for {savedCount} students!", "Success",
              MessageBoxButton.OK, MessageBoxImage.Information);

          // Refresh attendance dates and records
              LoadAttendanceDates();

            // Hide student list
  borderStudentList.Visibility = Visibility.Collapsed;

   // If a date was previously selected, reload it
      if (currentSelectedDate.HasValue)
       {
   LoadAttendanceForDate(currentSelectedDate.Value);
           }
     }
         catch (Exception ex)
      {
     Console.WriteLine($"Error saving attendance: {ex.Message}");
     WpfMessageBox.Show($"Error saving attendance: {ex.Message}", "Error",
            MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void txtSearchDates_TextChanged(object sender, TextChangedEventArgs e)
   {
   try
            {
    string searchText = txtSearchDates.Text.ToLower();

    if (string.IsNullOrWhiteSpace(searchText))
       {
       icAttendanceDates.ItemsSource = allAttendanceDates;
    }
        else
  {
      var filtered = allAttendanceDates.Where(d =>
  d.DateFormatted.ToLower().Contains(searchText))
     .ToList();

    icAttendanceDates.ItemsSource = filtered;
                }
            }
catch (Exception ex)
            {
              Console.WriteLine($"Error in date search: {ex.Message}");
          }
        }

        private void txtSearchRecords_TextChanged(object sender, TextChangedEventArgs e)
        {
  try
   {
          string searchText = txtSearchRecords.Text.ToLower();

           if (string.IsNullOrWhiteSpace(searchText))
         {
 dgAttendanceRecords.ItemsSource = currentDateRecords;
        }
     else
      {
  var filtered = currentDateRecords.Where(a =>
                a.StudentName.ToLower().Contains(searchText) ||
  a.StudentCode.ToLower().Contains(searchText) ||
        a.CourseName.ToLower().Contains(searchText))
    .ToList();

         dgAttendanceRecords.ItemsSource = filtered;
    }
          }
     catch (Exception ex)
            {
        Console.WriteLine($"Error in records search: {ex.Message}");
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            try
       {
 // Reload all data
 LoadTeacherCourses();
  LoadAttendanceDates();
 
  // Apply course filter if a course is selected
                if (cmbCourse.SelectedValue != null)
   {
       LoadAttendanceDatesForCourse();
     }
 
   // Clear search
          txtSearchDates.Text = string.Empty;
        txtSearchRecords.Text = string.Empty;
 
     // Hide student list
     borderStudentList.Visibility = Visibility.Collapsed;
       
     // Reset date to today
       dpAttendanceDate.SelectedDate = DateTime.Today;
       
     // Clear selected date
        currentSelectedDate = null;
   dgAttendanceRecords.ItemsSource = null;
     txtSelectedDate.Text = "Select a date to view attendance";
    
    Console.WriteLine("[AttendancePage] Refresh completed successfully");
  }
      catch (Exception ex)
        {
   Console.WriteLine($"[AttendancePage] Error refreshing: {ex.Message}");
      WpfMessageBox.Show($"Error refreshing page: {ex.Message}", "Error",
    MessageBoxButton.OK, MessageBoxImage.Error);
}
        }

private void btnEditAttendance_Click(object sender, RoutedEventArgs e)
     {
            try
          {
       var button = sender as Button;
      var attendance = button?.Tag as AttendanceRecord;

        if (attendance == null)
    {
        WpfMessageBox.Show("Unable to identify the attendance record.", "Error",
        MessageBoxButton.OK, MessageBoxImage.Error);
      return;
                }

         // Toggle the status
          bool newStatus = !attendance.IsPresent;

          using (var connection = DbConnection.GetConnection())
     {
          connection.Open();
  string query = @"UPDATE attendance 
              SET is_present = @isPresent 
          WHERE id = @id";

            using (var cmd = new MySqlCommand(query, connection))
            {
         cmd.Parameters.AddWithValue("@isPresent", newStatus);
            cmd.Parameters.AddWithValue("@id", attendance.Id);
        int rowsAffected = cmd.ExecuteNonQuery();

       if (rowsAffected == 0)
          {
        WpfMessageBox.Show("Failed to update attendance record.", "Error",
            MessageBoxButton.OK, MessageBoxImage.Error);
      return;
      }
                }
     }

          // Show success message
  WpfMessageBox.Show($"Attendance updated successfully!\n\nStudent: {attendance.StudentName}\nNew Status: {(newStatus ? "Present" : "Absent")}", 
              "Success", MessageBoxButton.OK, MessageBoxImage.Information);

             // Reload attendance
       LoadAttendanceDates();

      // Reload selected date if applicable
      if (currentSelectedDate.HasValue)
         {
   LoadAttendanceForDate(currentSelectedDate.Value);
       }
            }
    catch (Exception ex)
    {
         Console.WriteLine($"Error editing attendance: {ex.Message}");
         WpfMessageBox.Show($"Error editing attendance: {ex.Message}", "Error",
          MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDeleteAttendance_Click(object sender, RoutedEventArgs e)
  {
            try
    {
       var button = sender as Button;
   var attendance = button?.Tag as AttendanceRecord;

                if (attendance != null)
    {
    var result = WpfMessageBox.Show(
       $"Are you sure you want to delete attendance record for {attendance.StudentName}?",
 "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

    if (result == MessageBoxResult.Yes)
        {
     using (var connection = DbConnection.GetConnection())
            {
         connection.Open();
   string query = "DELETE FROM attendance WHERE id = @id";

       using (var cmd = new MySqlCommand(query, connection))
              {
       cmd.Parameters.AddWithValue("@id", attendance.Id);
        cmd.ExecuteNonQuery();
  }
  }

   WpfMessageBox.Show("Attendance record deleted successfully!", "Success",
      MessageBoxButton.OK, MessageBoxImage.Information);

           // Reload attendance
         LoadAttendanceDates();

            // Reload selected date if applicable
       if (currentSelectedDate.HasValue)
       {
    LoadAttendanceForDate(currentSelectedDate.Value);
      }
          }
 }
            }
     catch (Exception ex)
     {
      Console.WriteLine($"Error deleting attendance: {ex.Message}");
      WpfMessageBox.Show($"Error deleting attendance: {ex.Message}", "Error",
         MessageBoxButton.OK, MessageBoxImage.Error);
     }
        }

        // Helper classes
      public class AttendanceDateItem
      {
            public DateTime Date { get; set; }
    public int TotalRecords { get; set; }
            public int CoursesCount { get; set; }
            public string DateFormatted => Date.ToString("dddd, MMMM dd, yyyy");
        }

 public class AttendanceRecord
        {
     public int Id { get; set; }
       public string StudentCode { get; set; } = string.Empty;
            public string CourseCode { get; set; } = string.Empty;
  public bool IsPresent { get; set; }
            public DateTime AttendanceDate { get; set; }
            public string StudentName { get; set; } = string.Empty;
   public string CourseName { get; set; } = string.Empty;
       public string Status => IsPresent ? "Present" : "Absent";
  }

 public class StudentAttendanceItem
        {
            public string StudentCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
      public string LastName { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
     public DateTime AttendanceDate { get; set; }
            public bool IsPresent { get; set; } = true;
            public bool IsAbsent
            {
             get => !IsPresent;
   set => IsPresent = !value;
 }
   public bool AlreadyMarked { get; set; }
    public string FullName => $"{FirstName} {LastName}";
   }
    }
}

using EduLog.Controllers;
using EduLog.Models;
using EduLog.Security;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfMessageBox = System.Windows.MessageBox;

namespace EduLog.UI.Pages.Student
{
    public partial class MyCoursesPage : Page
    {
        private string studentCode = string.Empty;

        public MyCoursesPage()
   {
 InitializeComponent();
            LoadData();
        }

private void LoadData()
      {
   try
  {
    studentCode = SessionManager.GetUserCode();
   Console.WriteLine($"[MyCoursesPage] Current student code: {studentCode}");
     
          if (string.IsNullOrEmpty(studentCode))
  {
        Console.WriteLine("[MyCoursesPage] ERROR: Student code is null or empty!");
        WpfMessageBox.Show("Unable to identify current user. Please login again.",
      "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    return;
     }

    Console.WriteLine("[MyCoursesPage] Loading enrolled courses...");
    LoadEnrolledCourses();
    
    Console.WriteLine("[MyCoursesPage] Loading available courses...");
  LoadAvailableCourses();
        
  Console.WriteLine("[MyCoursesPage] Data loading complete");
   }
            catch (Exception ex)
    {
    Console.WriteLine($"[MyCoursesPage] Error loading data: {ex.Message}");
    Console.WriteLine($"[MyCoursesPage] Stack trace: {ex.StackTrace}");
    WpfMessageBox.Show($"Error loading courses: {ex.Message}",
      "Error", MessageBoxButton.OK, MessageBoxImage.Error);
   }
     }

        private void LoadEnrolledCourses()
    {
      try
         {
    var enrolledCourses = CourseEnrollmentController.GetEnrolledCourses(studentCode);
  Console.WriteLine($"[MyCoursesPage] Setting {enrolledCourses.Count} enrolled courses to DataGrid");
        dgEnrolledCourses.ItemsSource = enrolledCourses;
     txtEnrolledCount.Text = $"({enrolledCourses.Count})";
  }
        catch (Exception ex)
    {
Console.WriteLine($"[MyCoursesPage] Error loading enrolled courses: {ex.Message}");
    Console.WriteLine($"[MyCoursesPage] Stack trace: {ex.StackTrace}");
  }
     }

        private void LoadAvailableCourses()
  {
  try
            {
          var availableCourses = CourseEnrollmentController.GetAvailableCourses(studentCode);
           Console.WriteLine($"[MyCoursesPage] Setting {availableCourses.Count} available courses to DataGrid");
        dgAvailableCourses.ItemsSource = availableCourses;
      txtAvailableCount.Text = $"({availableCourses.Count})";
      }
  catch (Exception ex)
      {
    Console.WriteLine($"[MyCoursesPage] Error loading available courses: {ex.Message}");
   Console.WriteLine($"[MyCoursesPage] Stack trace: {ex.StackTrace}");
  }
        }

        private void btnEnroll_Click(object sender, RoutedEventArgs e)
     {
       try
   {
     var button = sender as Button;
 if (button?.Tag is string courseCode)
       {
    // Get course details for confirmation
           var course = (dgAvailableCourses.ItemsSource as System.Collections.Generic.List<AvailableCourse>)?
  .FirstOrDefault(c => c.CourseCode == courseCode);

         if (course == null) return;

    var result = WpfMessageBox.Show(
             $"Do you want to enroll in this course?\n\n" +
          $"Course: {course.CourseName}\n" +
  $"Code: {course.CourseCode}\n" +
          $"Credits: {course.Credits}\n" +
               $"Teacher: {course.TeacherName}",
       "Confirm Enrollment",
              MessageBoxButton.YesNo,
         MessageBoxImage.Question);

   if (result == MessageBoxResult.Yes)
           {
   var (success, message) = CourseEnrollmentController.EnrollInCourse(studentCode, courseCode);

     if (success)
 {
                WpfMessageBox.Show(message, "Success", 
            MessageBoxButton.OK, MessageBoxImage.Information);
        
       // Refresh both lists
           LoadEnrolledCourses();
                LoadAvailableCourses();
             }
            else
           {
     WpfMessageBox.Show(message, "Error", 
   MessageBoxButton.OK, MessageBoxImage.Error);
   }
     }
                }
    }
       catch (Exception ex)
  {
        Console.WriteLine($"Error enrolling in course: {ex.Message}");
                WpfMessageBox.Show($"Error: {ex.Message}", "Error", 
   MessageBoxButton.OK, MessageBoxImage.Error);
      }
        }

        private void btnUnenroll_Click(object sender, RoutedEventArgs e)
        {
        try
            {
     var button = sender as Button;
         if (button?.Tag is string courseCode)
                {
      // Get course details for confirmation
           var course = (dgEnrolledCourses.ItemsSource as System.Collections.Generic.List<Enrollment>)?
                .FirstOrDefault(c => c.CourseCode == courseCode);

     if (course == null) return;

    var result = WpfMessageBox.Show(
        $"Are you sure you want to unenroll from this course?\n\n" +
      $"Course: {course.CourseName}\n" +
        $"Code: {course.CourseCode}\n\n" +
       $"Note: This will remove you from all related activities (attendance, grades, etc.)",
   "Confirm Unenrollment",
               MessageBoxButton.YesNo,
        MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
       {
       var (success, message) = CourseEnrollmentController.UnenrollFromCourse(studentCode, courseCode);

  if (success)
   {
       WpfMessageBox.Show(message, "Success", 
          MessageBoxButton.OK, MessageBoxImage.Information);
        
          // Refresh both lists
  LoadEnrolledCourses();
  LoadAvailableCourses();
          }
    else
      {
     WpfMessageBox.Show(message, "Error", 
         MessageBoxButton.OK, MessageBoxImage.Error);
   }
       }
  }
            }
 catch (Exception ex)
        {
       Console.WriteLine($"Error unenrolling from course: {ex.Message}");
        WpfMessageBox.Show($"Error: {ex.Message}", "Error", 
    MessageBoxButton.OK, MessageBoxImage.Error);
   }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
 LoadData();
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
            string searchText = txtSearch.Text.ToLower().Trim();
  
      var allCourses = CourseEnrollmentController.GetAvailableCourses(studentCode);
          
             if (string.IsNullOrWhiteSpace(searchText))
      {
         dgAvailableCourses.ItemsSource = allCourses;
          }
  else
 {
                    var filtered = allCourses.Where(c => 
          c.CourseCode.ToLower().Contains(searchText) ||
          c.CourseName.ToLower().Contains(searchText) ||
        c.TeacherName.ToLower().Contains(searchText)
 ).ToList();
            
dgAvailableCourses.ItemsSource = filtered;
        }

  txtAvailableCount.Text = $"({dgAvailableCourses.Items.Count})";
            }
         catch (Exception ex)
            {
        Console.WriteLine($"Error filtering courses: {ex.Message}");
   }
        }
    }
}

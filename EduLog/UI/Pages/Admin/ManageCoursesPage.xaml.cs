using EduLog.Database;
using EduLog.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfMessageBox = System.Windows.MessageBox;
using WpfButton = System.Windows.Controls.Button;
using CourseModel = EduLog.Models.Course;

namespace EduLog.UI.Pages.Admin
{
    public partial class ManageCoursesPage : Page
    {
        private List<CourseModel> allCourses = new List<CourseModel>();

        public ManageCoursesPage()
        {
            InitializeComponent();
            LoadCourses();
        }

        private void LoadCourses()
        {
            try
            {
                allCourses.Clear();
                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT c.course_code, c.course_name, c.course_hours, 
       c.course_description, c.assigned_teacher,
   CONCAT(t.first_name, ' ', t.last_name) as teacher_name
       FROM courses c
     LEFT JOIN teachers t ON c.assigned_teacher = t.teacher_code
 ORDER BY c.course_code";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                allCourses.Add(new CourseModel
                                {
                                    CourseCode = reader.GetString("course_code"),
                                    CourseName = reader.GetString("course_name"),
                                    CourseHours = reader.GetInt32("course_hours"),
                                    Description = reader.IsDBNull(reader.GetOrdinal("course_description")) ? "" : reader.GetString("course_description"),
                                    AssignedTeacher = reader.IsDBNull(reader.GetOrdinal("assigned_teacher")) ? null : reader.GetString("assigned_teacher"),
                                    AssignedTeacherName = reader.IsDBNull(reader.GetOrdinal("teacher_name")) ? "Not Assigned" : reader.GetString("teacher_name")
                                });
                            }
                        }
                    }
                }
                RefreshDataGrid();
            }
            catch (Exception ex)
            {
                WpfMessageBox.Show($"Error loading courses: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshDataGrid()
        {
            var filteredCourses = allCourses.AsEnumerable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string search = txtSearch.Text.ToLower();
                filteredCourses = filteredCourses.Where(c =>
                 c.CourseCode.ToLower().Contains(search) ||
               c.CourseName.ToLower().Contains(search) ||
                     (c.Description?.ToLower().Contains(search) ?? false) ||
                  (c.AssignedTeacherName?.ToLower().Contains(search) ?? false)
                     );
            }

            dgCourses.ItemsSource = filteredCourses.ToList();
        }

        private void btnAddCourse_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddEditCourseDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadCourses();
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshDataGrid();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as WpfButton;
            if (button?.Tag != null)
            {
                string courseCode = button.Tag.ToString();
                var course = allCourses.FirstOrDefault(c => c.CourseCode == courseCode);
                if (course != null)
                {
                    var dialog = new AddEditCourseDialog(course);
                    if (dialog.ShowDialog() == true)
                    {
                        LoadCourses();
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as WpfButton;
            if (button?.Tag != null)
            {
                string courseCode = button.Tag.ToString();
                var course = allCourses.FirstOrDefault(c => c.CourseCode == courseCode);
                if (course != null)
                {
                    var result = WpfMessageBox.Show(
  $"Are you sure you want to delete course:\n{course.CourseName} ({course.CourseCode})?",
 "Confirm Delete",
                        MessageBoxButton.YesNo,
       MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        DeleteCourse(courseCode);
                    }
                }
            }
        }

        private void DeleteCourse(string courseCode)
        {
            try
            {
                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();

                    // Delete course
                    string deleteCourseQuery = "DELETE FROM courses WHERE course_code = @code";
                    using (var cmd = new MySqlCommand(deleteCourseQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@code", courseCode);
                        cmd.ExecuteNonQuery();
                    }
                }

                WpfMessageBox.Show("Course deleted successfully!", "Success",
                MessageBoxButton.OK, MessageBoxImage.Information);
                LoadCourses();
            }
            catch (Exception ex)
            {
                WpfMessageBox.Show($"Error deleting course: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

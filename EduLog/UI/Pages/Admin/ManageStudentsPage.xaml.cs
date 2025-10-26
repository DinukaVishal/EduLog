using EduLog.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using EduLog.Database;
using WpfMessageBox = System.Windows.MessageBox;
using WpfButton = System.Windows.Controls.Button;

namespace EduLog.UI.Pages.Admin
{
  public partial class ManageStudentsPage : Page
    {
private List<Models.Student> allStudents = new List<Models.Student>();

        public ManageStudentsPage()
{
   InitializeComponent();
   LoadStudents();
}

   private void LoadStudents()
     {
  try
      {
 allStudents.Clear();
   using (var connection = DbConnection.GetConnection())
       {
         connection.Open();
 string query = @"SELECT student_code, password, first_name, last_name, gender, address, phone
 FROM students
       ORDER BY student_code";

   using (var cmd = new MySqlCommand(query, connection))
    {
     using (var reader = cmd.ExecuteReader())
       {
        while (reader.Read())
     {
      allStudents.Add(new Models.Student
    {
       StudentCode = reader.GetString("student_code"),
Password = reader.GetString("password"),
    FirstName = reader.GetString("first_name"),
     LastName = reader.GetString("last_name"),
   Gender = reader.GetString("gender"),
  Address = reader.IsDBNull(reader.GetOrdinal("address")) ? "" : reader.GetString("address"),
 Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? "" : reader.GetString("phone")
  });
  }
    }
     }
   }
   RefreshDataGrid();
  }
     catch (Exception ex)
   {
      WpfMessageBox.Show($"Error loading students: {ex.Message}", "Error",
 MessageBoxButton.OK, MessageBoxImage.Error);
   }
        }

      private void RefreshDataGrid()
 {
    var filteredStudents = allStudents.AsEnumerable();

   // Apply search filter
   if (!string.IsNullOrWhiteSpace(txtSearch.Text))
      {
 string search = txtSearch.Text.ToLower();
    filteredStudents = filteredStudents.Where(s =>
   s.FirstName.ToLower().Contains(search) ||
    s.LastName.ToLower().Contains(search) ||
   s.StudentCode.ToLower().Contains(search) ||
     (s.Address?.ToLower().Contains(search) ?? false) ||
     (s.Phone?.ToLower().Contains(search) ?? false)
      );
     }

  dgStudents.ItemsSource = filteredStudents.ToList();
 }

     private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
   {
       RefreshDataGrid();
        }

     private void btnAddStudent_Click(object sender, RoutedEventArgs e)
{
  var dialog = new AddEditStudentDialog();
    if (dialog.ShowDialog() == true)
      {
         LoadStudents();
    }
     }

     private void btnEdit_Click(object sender, RoutedEventArgs e)
  {
   var button = sender as WpfButton;
 if (button?.Tag != null)
    {
       string studentCode = button.Tag.ToString();
  var student = allStudents.FirstOrDefault(s => s.StudentCode == studentCode);
if (student != null)
   {
        var dialog = new AddEditStudentDialog(student);
  if (dialog.ShowDialog() == true)
   {
    LoadStudents();
           }
   }
  }
        }

      private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as WpfButton;
  if (button?.Tag != null)
       {
      string studentCode = button.Tag.ToString();
   var student = allStudents.FirstOrDefault(s => s.StudentCode == studentCode);
  if (student != null)
     {
 var result = WpfMessageBox.Show(
     $"Are you sure you want to delete student:\n{student.FirstName} {student.LastName} ({student.StudentCode})?",
       "Confirm Delete",
     MessageBoxButton.YesNo,
  MessageBoxImage.Warning);

     if (result == MessageBoxResult.Yes)
{
    DeleteStudent(studentCode);
  }
   }
  }
}

        private void DeleteStudent(string studentCode)
        {
   try
   {
    using (var connection = DbConnection.GetConnection())
    {
     connection.Open();

    // Delete student (cascades to attendance and grades due to FK constraints)
   string deleteQuery = "DELETE FROM students WHERE student_code = @code";
  using (var cmd = new MySqlCommand(deleteQuery, connection))
     {
  cmd.Parameters.AddWithValue("@code", studentCode);
     cmd.ExecuteNonQuery();
}
   }

     WpfMessageBox.Show("Student deleted successfully!", "Success",
MessageBoxButton.OK, MessageBoxImage.Information);
      LoadStudents();
        }
catch (Exception ex)
      {
     WpfMessageBox.Show($"Error deleting student: {ex.Message}", "Error",
        MessageBoxButton.OK, MessageBoxImage.Error);
     }
    }
    }
}

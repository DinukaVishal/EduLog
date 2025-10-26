using EduLog.Database;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfMessageBox = System.Windows.MessageBox;
using WpfButton = System.Windows.Controls.Button;
using TeacherModel = EduLog.Models.Teacher;

namespace EduLog.UI.Pages.Admin
{
    public partial class ManageTeachersPage : Page
    {
 private List<TeacherModel> allTeachers = new List<TeacherModel>();

        public ManageTeachersPage()
 {
   InitializeComponent();
  LoadTeachers();
    }

        private void LoadTeachers()
     {
  try
      {
 allTeachers.Clear();
   using (var connection = DbConnection.GetConnection())
   {
         connection.Open();
 string query = @"SELECT teacher_code, password, first_name, last_name, email, gender, phone
      FROM teachers
          ORDER BY teacher_code";

   using (var cmd = new MySqlCommand(query, connection))
    {
     using (var reader = cmd.ExecuteReader())
   {
        while (reader.Read())
  {
   allTeachers.Add(new TeacherModel
        {
       TeacherCode = reader.GetString("teacher_code"),
       Password = reader.GetString("password"),
   FirstName = reader.GetString("first_name"),
     LastName = reader.GetString("last_name"),
    Email = reader.IsDBNull(reader.GetOrdinal("email")) ? "" : reader.GetString("email"),
Gender = reader.IsDBNull(reader.GetOrdinal("gender")) ? "" : reader.GetString("gender"),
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
      WpfMessageBox.Show($"Error loading teachers: {ex.Message}", "Error",
           MessageBoxButton.OK, MessageBoxImage.Error);
   }
        }

  private void RefreshDataGrid()
      {
      var filteredTeachers = allTeachers.AsEnumerable();

  // Apply search filter
if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
 string search = txtSearch.Text.ToLower();
  filteredTeachers = filteredTeachers.Where(t =>
    t.FirstName.ToLower().Contains(search) ||
       t.LastName.ToLower().Contains(search) ||
         t.TeacherCode.ToLower().Contains(search) ||
       (t.Email?.ToLower().Contains(search) ?? false) ||
   (t.Phone?.ToLower().Contains(search) ?? false)
      );
  }

      dgTeachers.ItemsSource = filteredTeachers.ToList();
  }

  private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
{
  RefreshDataGrid();
  }

  private void btnAddTeacher_Click(object sender, RoutedEventArgs e)
        {
   var dialog = new AddEditTeacherDialog();
      if (dialog.ShowDialog() == true)
  {
         LoadTeachers();
   }
 }

  private void btnEdit_Click(object sender, RoutedEventArgs e)
   {
        var button = sender as WpfButton;
  if (button?.Tag != null)
    {
        string teacherCode = button.Tag.ToString();
        var teacher = allTeachers.FirstOrDefault(t => t.TeacherCode == teacherCode);
if (teacher != null)
         {
                    var dialog = new AddEditTeacherDialog(teacher);
  if (dialog.ShowDialog() == true)
   {
    LoadTeachers();
           }
   }
  }
     }

      private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as WpfButton;
  if (button?.Tag != null)
       {
   string teacherCode = button.Tag.ToString();
   var teacher = allTeachers.FirstOrDefault(t => t.TeacherCode == teacherCode);
  if (teacher != null)
  {
         var result = WpfMessageBox.Show(
     $"Are you sure you want to delete teacher:\n{teacher.FirstName} {teacher.LastName} ({teacher.TeacherCode})?",
       "Confirm Delete",
     MessageBoxButton.YesNo,
  MessageBoxImage.Warning);

 if (result == MessageBoxResult.Yes)
         {
    DeleteTeacher(teacherCode);
  }
   }
  }
}

 private void DeleteTeacher(string teacherCode)
        {
      try
 {
           using (var connection = DbConnection.GetConnection())
  {
       connection.Open();

     // Delete teacher (cascades handled by DB if needed)
string deleteQuery = "DELETE FROM teachers WHERE teacher_code = @code";
  using (var cmd = new MySqlCommand(deleteQuery, connection))
     {
      cmd.Parameters.AddWithValue("@code", teacherCode);
       cmd.ExecuteNonQuery();
  }
   }

     WpfMessageBox.Show("Teacher deleted successfully!", "Success",
 MessageBoxButton.OK, MessageBoxImage.Information);
      LoadTeachers();
    }
catch (Exception ex)
      {
       WpfMessageBox.Show($"Error deleting teacher: {ex.Message}", "Error",
        MessageBoxButton.OK, MessageBoxImage.Error);
     }
     }
    }
}

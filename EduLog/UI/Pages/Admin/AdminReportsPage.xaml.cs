using EduLog.Database;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WpfMessageBox = System.Windows.MessageBox;

namespace EduLog.UI.Pages.Admin
{
    public partial class AdminReportsPage : Page
    {
        public AdminReportsPage()
     {
          InitializeComponent();
        LoadStatistics();
      
     // Configure QuestPDF to use free Community license
   QuestPDF.Settings.License = LicenseType.Community;
  }

        private void LoadStatistics()
   {
          try
            {
    using (var connection = DbConnection.GetConnection())
    {
 connection.Open();

             // Count students
              string studentQuery = "SELECT COUNT(*) FROM students";
   using (var cmd = new MySqlCommand(studentQuery, connection))
       {
  txtTotalStudents.Text = cmd.ExecuteScalar().ToString();
      }

      // Count teachers
         string teacherQuery = "SELECT COUNT(*) FROM teachers";
           using (var cmd = new MySqlCommand(teacherQuery, connection))
        {
         txtTotalTeachers.Text = cmd.ExecuteScalar().ToString();
    }

     // Count courses
             string courseQuery = "SELECT COUNT(*) FROM courses";
     using (var cmd = new MySqlCommand(courseQuery, connection))
               {
    txtTotalCourses.Text = cmd.ExecuteScalar().ToString();
 }
}
            }
            catch (Exception ex)
            {
       Console.WriteLine($"Error loading statistics: {ex.Message}");
      }
     }

   private void btnDownloadStudents_Click(object sender, RoutedEventArgs e)
    {
      try
     {
  var students = GetStudentsData();
      if (students.Count == 0)
    {
   WpfMessageBox.Show("No student data available to export.", "No Data",
 MessageBoxButton.OK, MessageBoxImage.Information);
          return;
}

     SaveFileDialog saveDialog = new SaveFileDialog
      {
          Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*",
           FileName = $"Students_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
   DefaultExt = "pdf"
 };

            if (saveDialog.ShowDialog() == true)
    {
    ExportStudentsToPdf(saveDialog.FileName, students);
  WpfMessageBox.Show($"Students report exported successfully!\n\nLocation: {saveDialog.FileName}\n\nTotal Records: {students.Count}",
   "Export Successful", MessageBoxButton.OK, MessageBoxImage.Information);
        
          // Open the file location
      System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{saveDialog.FileName}\"");
       }
   }
       catch (Exception ex)
   {
      WpfMessageBox.Show($"Error exporting students report: {ex.Message}",
  "Export Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
        }

        private void btnDownloadTeachers_Click(object sender, RoutedEventArgs e)
  {
          try
 {
     var teachers = GetTeachersData();
      if (teachers.Count == 0)
{
     WpfMessageBox.Show("No teacher data available to export.", "No Data",
       MessageBoxButton.OK, MessageBoxImage.Information);
   return;
         }

    SaveFileDialog saveDialog = new SaveFileDialog
       {
 Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*",
 FileName = $"Teachers_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
DefaultExt = "pdf"
        };

  if (saveDialog.ShowDialog() == true)
   {
             ExportTeachersToPdf(saveDialog.FileName, teachers);
   WpfMessageBox.Show($"Teachers report exported successfully!\n\nLocation: {saveDialog.FileName}\n\nTotal Records: {teachers.Count}",
    "Export Successful", MessageBoxButton.OK, MessageBoxImage.Information);
            
      // Open the file location
    System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{saveDialog.FileName}\"");
        }
 }
    catch (Exception ex)
            {
  WpfMessageBox.Show($"Error exporting teachers report: {ex.Message}",
      "Export Error", MessageBoxButton.OK, MessageBoxImage.Error);
     }
        }

    private void btnDownloadCourses_Click(object sender, RoutedEventArgs e)
        {
   try
{
        var courses = GetCoursesData();
  if (courses.Count == 0)
 {
   WpfMessageBox.Show("No course data available to export.", "No Data",
   MessageBoxButton.OK, MessageBoxImage.Information);
      return;
 }

     SaveFileDialog saveDialog = new SaveFileDialog
     {
     Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*",
     FileName = $"Courses_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
   DefaultExt = "pdf"
      };

   if (saveDialog.ShowDialog() == true)
  {
            ExportCoursesToPdf(saveDialog.FileName, courses);
 WpfMessageBox.Show($"Courses report exported successfully!\n\nLocation: {saveDialog.FileName}\n\nTotal Records: {courses.Count}",
       "Export Successful", MessageBoxButton.OK, MessageBoxImage.Information);
            
     // Open the file location
   System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{saveDialog.FileName}\"");
   }
      }
     catch (Exception ex)
 {
    WpfMessageBox.Show($"Error exporting courses report: {ex.Message}",
        "Export Error", MessageBoxButton.OK, MessageBoxImage.Error);
  }
    }

        private void ExportStudentsToPdf(string filename, List<StudentReportModel> students)
{
   Document.Create(container =>
{
     container.Page(page =>
       {
         page.Size(PageSizes.A4);
  page.Margin(2, Unit.Centimetre);
       page.PageColor(Colors.White);
  page.DefaultTextStyle(x => x.FontSize(10));

  page.Header().Element(c => ComposeStudentsHeader(c));
   page.Content().Element(c => ComposeStudentsContent(c, students));
      page.Footer().AlignCenter().Text(x =>
         {
         x.Span("EduLog - Student Attendance System | Page ");
       x.CurrentPageNumber();
      x.Span(" of ");
      x.TotalPages();
    });
    });
   }).GeneratePdf(filename);
}

        private void ComposeStudentsHeader(IContainer container)
  {
        container.Row(row =>
   {
    row.RelativeItem().Column(column =>
      {
           column.Item().Text("Students Report")
     .FontSize(20)
      .SemiBold()
     .FontColor(Colors.Orange.Medium);

    column.Item().Text($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
   .FontSize(8)
    .FontColor(Colors.Grey.Medium);
       });
   });
  }

        private void ComposeStudentsContent(IContainer container, List<StudentReportModel> students)
        {
   container.PaddingVertical(10).Table(table =>
       {
  table.ColumnsDefinition(columns =>
    {
         columns.RelativeColumn(2); // Student Code
   columns.RelativeColumn(2); // First Name
 columns.RelativeColumn(2); // Last Name
      columns.RelativeColumn(1); // Gender
     columns.RelativeColumn(3); // Address
  columns.RelativeColumn(2); // Phone
  columns.RelativeColumn(2); // Date
});

   // Header
table.Header(header =>
   {
  header.Cell().Element(CellStyle).Text("Student Code").SemiBold();
   header.Cell().Element(CellStyle).Text("First Name").SemiBold();
 header.Cell().Element(CellStyle).Text("Last Name").SemiBold();
  header.Cell().Element(CellStyle).Text("Gender").SemiBold();
  header.Cell().Element(CellStyle).Text("Address").SemiBold();
        header.Cell().Element(CellStyle).Text("Phone").SemiBold();
  header.Cell().Element(CellStyle).Text("Registration Date").SemiBold();

         static IContainer CellStyle(IContainer container) =>
  container.DefaultTextStyle(x => x.SemiBold())
.PaddingVertical(5)
   .BorderBottom(1)
     .BorderColor(Colors.Orange.Medium)
.Background(Colors.Orange.Lighten3);
  });

    // Content
       foreach (var student in students)
  {
         table.Cell().Element(CellStyle).Text(student.StudentCode).FontSize(8);
 table.Cell().Element(CellStyle).Text(student.FirstName).FontSize(8);
      table.Cell().Element(CellStyle).Text(student.LastName).FontSize(8);
      table.Cell().Element(CellStyle).Text(student.Gender).FontSize(8);
   table.Cell().Element(CellStyle).Text(student.Address).FontSize(8);
   table.Cell().Element(CellStyle).Text(student.Phone).FontSize(8);
table.Cell().Element(CellStyle).Text(student.CreatedAt.ToString("yyyy-MM-dd")).FontSize(8);

 static IContainer CellStyle(IContainer container) =>
      container.BorderBottom(1)
     .BorderColor(Colors.Grey.Lighten2)
 .PaddingVertical(5);
   }
  });
}

        private void ExportTeachersToPdf(string filename, List<TeacherReportModel> teachers)
     {
     Document.Create(container =>
       {
       container.Page(page =>
    {
       page.Size(PageSizes.A4);
    page.Margin(2, Unit.Centimetre);
 page.PageColor(Colors.White);
      page.DefaultTextStyle(x => x.FontSize(10));

     page.Header().Element(c => ComposeTeachersHeader(c));
     page.Content().Element(c => ComposeTeachersContent(c, teachers));
      page.Footer().AlignCenter().Text(x =>
           {
         x.Span("EduLog - Student Attendance System | Page ");
      x.CurrentPageNumber();
      x.Span(" of ");
       x.TotalPages();
       });
      });
   }).GeneratePdf(filename);
        }

        private void ComposeTeachersHeader(IContainer container)
  {
   container.Row(row =>
 {
    row.RelativeItem().Column(column =>
      {
     column.Item().Text("Teachers Report")
    .FontSize(20)
       .SemiBold()
      .FontColor(Colors.Green.Medium);

      column.Item().Text($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
        .FontSize(8)
        .FontColor(Colors.Grey.Medium);
     });
        });
        }

        private void ComposeTeachersContent(IContainer container, List<TeacherReportModel> teachers)
  {
   container.PaddingVertical(10).Table(table =>
 {
      table.ColumnsDefinition(columns =>
  {
    columns.RelativeColumn(2); // Teacher Code
        columns.RelativeColumn(2); // First Name
  columns.RelativeColumn(2); // Last Name
   columns.RelativeColumn(3); // Email
    columns.RelativeColumn(1); // Gender
    columns.RelativeColumn(2); // Phone
   columns.RelativeColumn(2); // Date
      });

 // Header
    table.Header(header =>
  {
        header.Cell().Element(CellStyle).Text("Teacher Code").SemiBold();
      header.Cell().Element(CellStyle).Text("First Name").SemiBold();
   header.Cell().Element(CellStyle).Text("Last Name").SemiBold();
      header.Cell().Element(CellStyle).Text("Email").SemiBold();
   header.Cell().Element(CellStyle).Text("Gender").SemiBold();
   header.Cell().Element(CellStyle).Text("Phone").SemiBold();
      header.Cell().Element(CellStyle).Text("Registration Date").SemiBold();

     static IContainer CellStyle(IContainer container) =>
         container.DefaultTextStyle(x => x.SemiBold())
 .PaddingVertical(5)
      .BorderBottom(1)
       .BorderColor(Colors.Green.Medium)
  .Background(Colors.Green.Lighten3);
          });

  // Content
foreach (var teacher in teachers)
       {
    table.Cell().Element(CellStyle).Text(teacher.TeacherCode).FontSize(8);
        table.Cell().Element(CellStyle).Text(teacher.FirstName).FontSize(8);
        table.Cell().Element(CellStyle).Text(teacher.LastName).FontSize(8);
     table.Cell().Element(CellStyle).Text(teacher.Email).FontSize(8);
   table.Cell().Element(CellStyle).Text(teacher.Gender).FontSize(8);
   table.Cell().Element(CellStyle).Text(teacher.Phone).FontSize(8);
   table.Cell().Element(CellStyle).Text(teacher.CreatedAt.ToString("yyyy-MM-dd")).FontSize(8);

  static IContainer CellStyle(IContainer container) =>
   container.BorderBottom(1)
   .BorderColor(Colors.Grey.Lighten2)
.PaddingVertical(5);
 }
        });
        }

        private void ExportCoursesToPdf(string filename, List<CourseReportModel> courses)
 {
   Document.Create(container =>
{
    container.Page(page =>
     {
 page.Size(PageSizes.A4);
  page.Margin(2, Unit.Centimetre);
          page.PageColor(Colors.White);
     page.DefaultTextStyle(x => x.FontSize(10));

page.Header().Element(c => ComposeCoursesHeader(c));
            page.Content().Element(c => ComposeCoursesContent(c, courses));
       page.Footer().AlignCenter().Text(x =>
     {
       x.Span("EduLog - Student Attendance System | Page ");
        x.CurrentPageNumber();
     x.Span(" of ");
       x.TotalPages();
            });
  });
   }).GeneratePdf(filename);
   }

     private void ComposeCoursesHeader(IContainer container)
     {
 container.Row(row =>
    {
    row.RelativeItem().Column(column =>
     {
    column.Item().Text("Courses Report")
  .FontSize(20)
  .SemiBold()
         .FontColor(Colors.Blue.Medium);

   column.Item().Text($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
    .FontSize(8)
  .FontColor(Colors.Grey.Medium);
  });
  });
}

      private void ComposeCoursesContent(IContainer container, List<CourseReportModel> courses)
 {
container.PaddingVertical(10).Table(table =>
     {
    table.ColumnsDefinition(columns =>
  {
   columns.RelativeColumn(2); // Course Code
    columns.RelativeColumn(3); // Course Name
 columns.RelativeColumn(1); // Hours
     columns.RelativeColumn(3); // Description
  columns.RelativeColumn(3); // Teacher Name
    columns.RelativeColumn(2); // Date
 });

// Header
   table.Header(header =>
  {
   header.Cell().Element(CellStyle).Text("Course Code").SemiBold();
   header.Cell().Element(CellStyle).Text("Course Name").SemiBold();
   header.Cell().Element(CellStyle).Text("Hours").SemiBold();
  header.Cell().Element(CellStyle).Text("Description").SemiBold();
  header.Cell().Element(CellStyle).Text("Assigned Teacher").SemiBold();
  header.Cell().Element(CellStyle).Text("Registration Date").SemiBold();

      static IContainer CellStyle(IContainer container) =>
 container.DefaultTextStyle(x => x.SemiBold())
.PaddingVertical(5)
  .BorderBottom(1)
   .BorderColor(Colors.Blue.Medium)
  .Background(Colors.Blue.Lighten3);
  });

  // Content
      foreach (var course in courses)
 {
      table.Cell().Element(CellStyle).Text(course.CourseCode).FontSize(8);
    table.Cell().Element(CellStyle).Text(course.CourseName).FontSize(8);
   table.Cell().Element(CellStyle).Text(course.CourseHours.ToString()).FontSize(8);
        table.Cell().Element(CellStyle).Text(course.Description).FontSize(8);
   table.Cell().Element(CellStyle).Text(course.TeacherName).FontSize(8);
   table.Cell().Element(CellStyle).Text(course.CreatedAt.ToString("yyyy-MM-dd")).FontSize(8);

    static IContainer CellStyle(IContainer container) =>
   container.BorderBottom(1)
   .BorderColor(Colors.Grey.Lighten2)
   .PaddingVertical(5);
   }
   });
  }

        private List<StudentReportModel> GetStudentsData()
   {
         var students = new List<StudentReportModel>();
      try
   {
      using (var connection = DbConnection.GetConnection())
      {
         connection.Open();
  string query = @"SELECT student_code, first_name, last_name, gender, 
     address, phone, created_at
       FROM students 
   ORDER BY student_code";

       using (var cmd = new MySqlCommand(query, connection))
        {
 using (var reader = cmd.ExecuteReader())
{
        while (reader.Read())
       {
           students.Add(new StudentReportModel
{
       StudentCode = reader.GetString("student_code"),
 FirstName = reader.GetString("first_name"),
   LastName = reader.GetString("last_name"),
     Gender = reader.GetString("gender"),
               Address = reader.IsDBNull(reader.GetOrdinal("address")) ? "" : reader.GetString("address"),
            Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? "" : reader.GetString("phone"),
  CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ? DateTime.Now : reader.GetDateTime("created_at")
        });
  }
 }
     }
  }
            }
  catch (Exception ex)
   {
              Console.WriteLine($"Error fetching students: {ex.Message}");
       }
         return students;
   }

        private List<TeacherReportModel> GetTeachersData()
   {
    var teachers = new List<TeacherReportModel>();
     try
 {
     using (var connection = DbConnection.GetConnection())
   {
     connection.Open();
   string query = @"SELECT teacher_code, first_name, last_name, email, 
           gender, phone, created_at
  FROM teachers 
       ORDER BY teacher_code";

      using (var cmd = new MySqlCommand(query, connection))
      {
      using (var reader = cmd.ExecuteReader())
  {
 while (reader.Read())
   {
  teachers.Add(new TeacherReportModel
          {
       TeacherCode = reader.GetString("teacher_code"),
    FirstName = reader.GetString("first_name"),
      LastName = reader.GetString("last_name"),
       Email = reader.IsDBNull(reader.GetOrdinal("email")) ? "" : reader.GetString("email"),
       Gender = reader.GetString("gender"),
  Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? "" : reader.GetString("phone"),
   CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ? DateTime.Now : reader.GetDateTime("created_at")
      });
           }
}
           }
     }
   }
 catch (Exception ex)
        {
    Console.WriteLine($"Error fetching teachers: {ex.Message}");
     }
          return teachers;
   }

        private List<CourseReportModel> GetCoursesData()
        {
        var courses = new List<CourseReportModel>();
       try
   {
 using (var connection = DbConnection.GetConnection())
           {
           connection.Open();
   string query = @"SELECT c.course_code, c.course_name, c.course_hours, 
      c.course_description, c.created_at,
    CONCAT(t.first_name, ' ', t.last_name) as teacher_name,
      t.email as teacher_email
    FROM courses c
 LEFT JOIN teachers t ON c.assigned_teacher = t.teacher_code
        ORDER BY c.course_code";

      using (var cmd = new MySqlCommand(query, connection))
  {
  using (var reader = cmd.ExecuteReader())
           {
     while (reader.Read())
             {
 courses.Add(new CourseReportModel
       {
          CourseCode = reader.GetString("course_code"),
    CourseName = reader.GetString("course_name"),
    CourseHours = reader.GetInt32("course_hours"),
    Description = reader.IsDBNull(reader.GetOrdinal("course_description")) ? "" : reader.GetString("course_description"),
     TeacherName = reader.IsDBNull(reader.GetOrdinal("teacher_name")) ? "Not Assigned" : reader.GetString("teacher_name"),
TeacherEmail = reader.IsDBNull(reader.GetOrdinal("teacher_email")) ? "" : reader.GetString("teacher_email"),
            CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ? DateTime.Now : reader.GetDateTime("created_at")
   });
     }
        }
            }
   }
         }
   catch (Exception ex)
    {
        Console.WriteLine($"Error fetching courses: {ex.Message}");
 }
       return courses;
        }

        // Report Models
        private class StudentReportModel
{
        public string StudentCode { get; set; } = string.Empty;
          public string FirstName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
     public string Gender { get; set; } = string.Empty;
   public string Address { get; set; } = string.Empty;
       public string Phone { get; set; } = string.Empty;
     public DateTime CreatedAt { get; set; }
     }

     private class TeacherReportModel
   {
            public string TeacherCode { get; set; } = string.Empty;
  public string FirstName { get; set; } = string.Empty;
         public string LastName { get; set; } = string.Empty;
          public string Email { get; set; } = string.Empty;
     public string Gender { get; set; } = string.Empty;
     public string Phone { get; set; } = string.Empty;
 public DateTime CreatedAt { get; set; }
    }

      private class CourseReportModel
 {
        public string CourseCode { get; set; } = string.Empty;
       public string CourseName { get; set; } = string.Empty;
      public int CourseHours { get; set; }
         public string Description { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty;
  public string TeacherEmail { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
   }
    }
}

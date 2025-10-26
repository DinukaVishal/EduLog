using EduLog.Database;
using EduLog.Models;
using EduLog.Security;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WpfMessageBox = System.Windows.MessageBox;

namespace EduLog.UI.Pages.Teacher
{
    public partial class ReportsPage : Page
    {
        private List<object> allReportData = new List<object>();
        private string currentReportType = "";

        public ReportsPage()
        {
   InitializeComponent();
       LoadTeacherCourses();
          
            // Set default report type
            if (cmbReportType.Items.Count > 0)
         {
cmbReportType.SelectedIndex = 0;
            }
     
       // Configure QuestPDF to use free license
      QuestPDF.Settings.License = LicenseType.Community;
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

        private void cmbReportType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
         // Clear previous report
    dgReport.Columns.Clear();
    dgReport.ItemsSource = null;
  borderReportSummary.Visibility = Visibility.Collapsed;
            btnExportReport.Visibility = Visibility.Collapsed;
        }

        private void btnGenerateReport_Click(object sender, RoutedEventArgs e)
     {
    try
 {
 if (cmbReportType.SelectedItem == null)
        {
          WpfMessageBox.Show("Please select a report type.", "Validation",
            MessageBoxButton.OK, MessageBoxImage.Warning);
              return;
      }

 if (cmbCourse.SelectedValue == null)
  {
           WpfMessageBox.Show("Please select a course.", "Validation",
   MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
     }

    string courseCode = cmbCourse.SelectedValue.ToString() ?? "";
   var selectedItem = cmbReportType.SelectedItem as ComboBoxItem;
      string reportType = selectedItem?.Tag?.ToString() ?? "";
   currentReportType = reportType;

        // Clear DataGrid
      dgReport.Columns.Clear();
         allReportData.Clear();

      switch (reportType)
        {
           case "attendance":
            GenerateAttendanceReport(courseCode);
      break;
   case "grades":
         GenerateGradesReport(courseCode);
            break;
   case "performance":
    GeneratePerformanceReport(courseCode);
            break;
        }

             // Show export button if data exists
                btnExportReport.Visibility = allReportData.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
      Console.WriteLine($"Error generating report: {ex.Message}");
                WpfMessageBox.Show($"Error generating report: {ex.Message}", "Error",
          MessageBoxButton.OK, MessageBoxImage.Error);
          }
        }

        private void GenerateAttendanceReport(string courseCode)
 {
            try
      {
     var reportData = new List<AttendanceReportItem>();

              using (var connection = DbConnection.GetConnection())
 {
      connection.Open();
                
         // Get attendance data with percentage calculation
        string query = @"SELECT 
   s.student_code,
         CONCAT(s.first_name, ' ', s.last_name) as student_name,
    COUNT(a.id) as total_classes,
          SUM(CASE WHEN a.is_present = 1 THEN 1 ELSE 0 END) as classes_attended,
          ROUND((SUM(CASE WHEN a.is_present = 1 THEN 1 ELSE 0 END) / COUNT(a.id)) * 100, 2) as attendance_percentage
        FROM students s
                  LEFT JOIN attendance a ON s.student_code = a.student_code 
AND a.course_code = @courseCode
 WHERE a.id IS NOT NULL
         GROUP BY s.student_code, s.first_name, s.last_name
           ORDER BY attendance_percentage DESC";

       using (var cmd = new MySqlCommand(query, connection))
        {
          cmd.Parameters.AddWithValue("@courseCode", courseCode);
            using (var reader = cmd.ExecuteReader())
    {
      while (reader.Read())
        {
                 reportData.Add(new AttendanceReportItem
                 {
         StudentCode = reader.GetString("student_code"),
      StudentName = reader.GetString("student_name"),
    TotalClasses = reader.GetInt32("total_classes"),
     ClassesAttended = reader.GetInt32("classes_attended"),
     AttendancePercentage = reader.GetDecimal("attendance_percentage")
          });
            }
 }
        }
            }

    // Configure DataGrid columns
      dgReport.Columns.Add(new DataGridTextColumn 
           { 
                 Header = "Student Code", 
         Binding = new System.Windows.Data.Binding("StudentCode"), 
     Width = 120 
          });
      dgReport.Columns.Add(new DataGridTextColumn 
  { 
    Header = "Student Name", 
Binding = new System.Windows.Data.Binding("StudentName"), 
            Width = 200 
         });
      dgReport.Columns.Add(new DataGridTextColumn 
     { 
     Header = "Total Classes", 
         Binding = new System.Windows.Data.Binding("TotalClasses"), 
 Width = 120 
        });
                dgReport.Columns.Add(new DataGridTextColumn 
     { 
       Header = "Classes Attended", 
         Binding = new System.Windows.Data.Binding("ClassesAttended"), 
       Width = 150 
     });
      dgReport.Columns.Add(new DataGridTextColumn 
        { 
            Header = "Attendance %", 
          Binding = new System.Windows.Data.Binding("AttendancePercentage") 
           { 
            StringFormat = "{0:F2}%" 
             }, 
 Width = 120 
                });

   allReportData = reportData.Cast<object>().ToList();
              dgReport.ItemsSource = reportData;

            // Update summary
      UpdateAttendanceSummary(reportData);
   borderReportSummary.Visibility = Visibility.Visible;
            }
  catch (Exception ex)
            {
      Console.WriteLine($"Error generating attendance report: {ex.Message}");
       WpfMessageBox.Show($"Error generating attendance report: {ex.Message}", "Error",
         MessageBoxButton.OK, MessageBoxImage.Error);
            }
   }

        private void GenerateGradesReport(string courseCode)
    {
    try
       {
              var reportData = new List<GradesReportItem>();

          using (var connection = DbConnection.GetConnection())
     {
           connection.Open();
                    
   string query = @"SELECT 
               s.student_code,
          CONCAT(s.first_name, ' ', s.last_name) as student_name,
           g.marks,
          g.grade
            FROM students s
      LEFT JOIN grades g ON s.student_code = g.student_code 
        AND g.course_code = @courseCode
       WHERE g.id IS NOT NULL
           ORDER BY g.marks DESC";

  using (var cmd = new MySqlCommand(query, connection))
        {
        cmd.Parameters.AddWithValue("@courseCode", courseCode);
       using (var reader = cmd.ExecuteReader())
  {
           while (reader.Read())
         {
   reportData.Add(new GradesReportItem
    {
             StudentCode = reader.GetString("student_code"),
        StudentName = reader.GetString("student_name"),
      Marks = reader.IsDBNull(reader.GetOrdinal("marks")) 
? (decimal?)null : reader.GetDecimal("marks"),
Grade = reader.IsDBNull(reader.GetOrdinal("grade")) 
? "" : reader.GetString("grade")
     });
        }
          }
      }
          }

       // Configure DataGrid columns
     dgReport.Columns.Add(new DataGridTextColumn 
        { 
      Header = "Student Code", 
            Binding = new System.Windows.Data.Binding("StudentCode"), 
           Width = 120 
       });
  dgReport.Columns.Add(new DataGridTextColumn 
  { 
        Header = "Student Name", 
   Binding = new System.Windows.Data.Binding("StudentName"), 
          Width = 250 
   });
  dgReport.Columns.Add(new DataGridTextColumn 
 { 
      Header = "Marks", 
          Binding = new System.Windows.Data.Binding("Marks") 
         { 
    StringFormat = "{0:F2}" 
     }, 
Width = 100 
     });
      dgReport.Columns.Add(new DataGridTextColumn 
             { 
 Header = "Grade", 
      Binding = new System.Windows.Data.Binding("Grade"), 
        Width = 100 
    });

     allReportData = reportData.Cast<object>().ToList();
 dgReport.ItemsSource = reportData;

  // Update summary
    UpdateGradesSummary(reportData);
 borderReportSummary.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
      Console.WriteLine($"Error generating grades report: {ex.Message}");
  WpfMessageBox.Show($"Error generating grades report: {ex.Message}", "Error",
               MessageBoxButton.OK, MessageBoxImage.Error);
          }
        }

      private void GeneratePerformanceReport(string courseCode)
        {
          try
      {
   var reportData = new List<PerformanceReportItem>();

    using (var connection = DbConnection.GetConnection())
          {
  connection.Open();
       
 string query = @"SELECT 
          s.student_code,
            CONCAT(s.first_name, ' ', s.last_name) as student_name,
   COUNT(DISTINCT a.id) as total_classes,
           SUM(CASE WHEN a.is_present = 1 THEN 1 ELSE 0 END) as classes_attended,
            ROUND((SUM(CASE WHEN a.is_present = 1 THEN 1 ELSE 0 END) / 
              COUNT(DISTINCT a.id)) * 100, 2) as attendance_percentage,
         AVG(g.marks) as average_marks,
   MAX(g.grade) as letter_grade
       FROM students s
  LEFT JOIN attendance a ON s.student_code = a.student_code 
            AND a.course_code = @courseCode
           LEFT JOIN grades g ON s.student_code = g.student_code 
               AND g.course_code = @courseCode
    WHERE (a.id IS NOT NULL OR g.id IS NOT NULL)
                GROUP BY s.student_code, s.first_name, s.last_name
                  ORDER BY average_marks DESC";

  using (var cmd = new MySqlCommand(query, connection))
         {
             cmd.Parameters.AddWithValue("@courseCode", courseCode);
      using (var reader = cmd.ExecuteReader())
         {
         while (reader.Read())
           {
           reportData.Add(new PerformanceReportItem
     {
            StudentCode = reader.GetString("student_code"),
       StudentName = reader.GetString("student_name"),
               TotalClasses = reader.IsDBNull(reader.GetOrdinal("total_classes")) 
             ? 0 : reader.GetInt32("total_classes"),
          AttendancePercentage = reader.IsDBNull(reader.GetOrdinal("attendance_percentage")) 
    ? 0 : reader.GetDecimal("attendance_percentage"),
      AverageMarks = reader.IsDBNull(reader.GetOrdinal("average_marks")) 
   ? (decimal?)null : reader.GetDecimal("average_marks"),
               LetterGrade = reader.IsDBNull(reader.GetOrdinal("letter_grade")) 
          ? "" : reader.GetString("letter_grade")
     });
      }
   }
         }
        }

                // Configure DataGrid columns
  dgReport.Columns.Add(new DataGridTextColumn 
        { 
      Header = "Student Code", 
           Binding = new System.Windows.Data.Binding("StudentCode"), 
        Width = 120 
    });
       dgReport.Columns.Add(new DataGridTextColumn 
   { 
        Header = "Student Name", 
         Binding = new System.Windows.Data.Binding("StudentName"), 
         Width = 180 
                });
    dgReport.Columns.Add(new DataGridTextColumn 
       { 
   Header = "Attendance %", 
              Binding = new System.Windows.Data.Binding("AttendancePercentage") 
         { 
    StringFormat = "{0:F2}%" 
  }, 
             Width = 120 
                });
  dgReport.Columns.Add(new DataGridTextColumn 
{ 
      Header = "Avg. Marks", 
        Binding = new System.Windows.Data.Binding("AverageMarks") 
  { 
          StringFormat = "{0:F2}" 
             }, 
       Width = 120 
           });
    dgReport.Columns.Add(new DataGridTextColumn 
    { 
     Header = "Grade", 
            Binding = new System.Windows.Data.Binding("LetterGrade"), 
        Width = 100 
      });

           allReportData = reportData.Cast<object>().ToList();
      dgReport.ItemsSource = reportData;

// Update summary
 UpdatePerformanceSummary(reportData);
  borderReportSummary.Visibility = Visibility.Visible;
          }
  catch (Exception ex)
            {
                Console.WriteLine($"Error generating performance report: {ex.Message}");
          WpfMessageBox.Show($"Error generating performance report: {ex.Message}", "Error",
       MessageBoxButton.OK, MessageBoxImage.Error);
     }
        }

        private void UpdateAttendanceSummary(List<AttendanceReportItem> data)
        {
     txtTotalStudents.Text = data.Count.ToString();
            txtAverageLabel.Text = "Avg. Attendance";
   txtAverageValue.Text = data.Count > 0 
       ? $"{data.Average(d => d.AttendancePercentage):F2}%" 
    : "0%";
          txtHighestLabel.Text = "Highest";
       txtHighestValue.Text = data.Count > 0 
         ? $"{data.Max(d => d.AttendancePercentage):F2}%" 
    : "-";
   txtRecordsLabel.Text = "Total Records";
       txtRecordsValue.Text = data.Sum(d => d.TotalClasses).ToString();
   }

        private void UpdateGradesSummary(List<GradesReportItem> data)
        {
var gradesWithMarks = data.Where(d => d.Marks.HasValue).ToList();
       
    txtTotalStudents.Text = data.Count.ToString();
     txtAverageLabel.Text = "Avg. Marks";
            txtAverageValue.Text = gradesWithMarks.Count > 0 
                ? $"{gradesWithMarks.Average(d => d.Marks.Value):F2}" 
                : "0";
            txtHighestLabel.Text = "Highest";
    txtHighestValue.Text = gradesWithMarks.Count > 0 
          ? $"{gradesWithMarks.Max(d => d.Marks.Value):F2}" 
                : "-";
 txtRecordsLabel.Text = "Total Grades";
     txtRecordsValue.Text = data.Count.ToString();
        }

     private void UpdatePerformanceSummary(List<PerformanceReportItem> data)
        {
            var withMarks = data.Where(d => d.AverageMarks.HasValue).ToList();

         txtTotalStudents.Text = data.Count.ToString();
  txtAverageLabel.Text = "Avg. Performance";
            txtAverageValue.Text = withMarks.Count > 0 
         ? $"{withMarks.Average(d => d.AverageMarks.Value):F2}" 
     : "0";
        txtHighestLabel.Text = "Top Performance";
        txtHighestValue.Text = withMarks.Count > 0 
           ? $"{withMarks.Max(d => d.AverageMarks.Value):F2}" 
          : "-";
 txtRecordsLabel.Text = "Total Records";
        txtRecordsValue.Text = data.Count.ToString();
        }

        private void txtSearchReport_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
       {
        string searchText = txtSearchReport.Text.ToLower();

       if (string.IsNullOrWhiteSpace(searchText))
     {
         dgReport.ItemsSource = allReportData;
        return;
                }

 // Filter based on current report type
    if (currentReportType == "attendance")
          {
 var filtered = allReportData.Cast<AttendanceReportItem>()
   .Where(r => r.StudentCode.ToLower().Contains(searchText) ||
        r.StudentName.ToLower().Contains(searchText))
     .ToList();
      dgReport.ItemsSource = filtered;
         }
    else if (currentReportType == "grades")
      {
    var filtered = allReportData.Cast<GradesReportItem>()
      .Where(r => r.StudentCode.ToLower().Contains(searchText) ||
     r.StudentName.ToLower().Contains(searchText) ||
(r.Grade != null && r.Grade.ToLower().Contains(searchText)))
         .ToList();
    dgReport.ItemsSource = filtered;
          }
           else if (currentReportType == "performance")
    {
      var filtered = allReportData.Cast<PerformanceReportItem>()
    .Where(r => r.StudentCode.ToLower().Contains(searchText) ||
    r.StudentName.ToLower().Contains(searchText))
             .ToList();
      dgReport.ItemsSource = filtered;
       }
            }
   catch (Exception ex)
    {
        Console.WriteLine($"Error in search: {ex.Message}");
     }
 }

        private void btnExportReport_Click(object sender, RoutedEventArgs e)
        {
            try
    {
     if (allReportData.Count == 0)
    {
    WpfMessageBox.Show("No data to export.", "Information",
  MessageBoxButton.OK, MessageBoxImage.Information);
           return;
   }

      // Show save file dialog for PDF
    SaveFileDialog saveDialog = new SaveFileDialog
        {
              Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*",
   FileName = $"{currentReportType}_report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
             DefaultExt = "pdf"
        };

     if (saveDialog.ShowDialog() == true)
  {
     ExportToPdf(saveDialog.FileName);
 WpfMessageBox.Show($"Report exported successfully to:\n{saveDialog.FileName}", 
    "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
          }
         catch (Exception ex)
     {
          Console.WriteLine($"Error exporting report: {ex.Message}");
     Console.WriteLine($"Stack Trace: {ex.StackTrace}");
       WpfMessageBox.Show($"Error exporting report:\n{ex.Message}", "Error",
       MessageBoxButton.OK, MessageBoxImage.Error);
  }
        }

        private void ExportToPdf(string filename)
        {
          try
        {
              Console.WriteLine($"[PDF Export] Starting export to: {filename}");
    Console.WriteLine($"[PDF Export] Report type: {currentReportType}");
    Console.WriteLine($"[PDF Export] Data count: {allReportData.Count}");

      string courseName = (cmbCourse.SelectedItem as Course)?.CourseName ?? "All Courses";

           Document.Create(container =>
      {
              container.Page(page =>
            {
         page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
       page.PageColor(Colors.White);
       page.DefaultTextStyle(x => x.FontSize(10));

      page.Header().Element(c => ComposeHeader(c, courseName));
      page.Content().Element(ComposeContent);
   page.Footer().AlignCenter().Text(x =>
             {
   x.Span("EduLog - Student Attendance System | Page ");
        x.CurrentPageNumber();
            x.Span(" of ");
       x.TotalPages();
      });
  });
       }).GeneratePdf(filename);

        Console.WriteLine("[PDF Export] PDF export completed successfully");
        }
       catch (Exception ex)
    {
                Console.WriteLine($"[PDF Export] Error creating PDF: {ex.Message}");
                Console.WriteLine($"[PDF Export] Stack trace: {ex.StackTrace}");
                if (ex.InnerException != null)
          {
                    Console.WriteLine($"[PDF Export] Inner exception: {ex.InnerException.Message}");
      }
    throw;
      }
}

   private void ComposeHeader(IContainer container, string courseName)
      {
   container.Row(row =>
        {
          row.RelativeItem().Column(column =>
 {
          column.Item().Text($"{GetReportTitle()} Report")
              .FontSize(20)
          .SemiBold()
      .FontColor(Colors.Orange.Medium);

         column.Item().Text($"Course: {courseName}")
.FontSize(10);

                column.Item().Text($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
       .FontSize(8)
    .FontColor(Colors.Grey.Medium);
      });
            });
        }

        private void ComposeContent(IContainer container)
        {
         container.PaddingVertical(10).Column(column =>
   {
column.Spacing(5);

     if (currentReportType == "attendance")
        {
         ComposeAttendanceTable(column);
          }
   else if (currentReportType == "grades")
    {
          ComposeGradesTable(column);
}
            else if (currentReportType == "performance")
  {
             ComposePerformanceTable(column);
   }
      });
      }

        private void ComposeAttendanceTable(ColumnDescriptor column)
        {
      column.Item().Table(table =>
    {
   // Define columns
      table.ColumnsDefinition(columns =>
      {
        columns.RelativeColumn(2); // Student Code
  columns.RelativeColumn(3); // Student Name
           columns.RelativeColumn(2); // Total Classes
        columns.RelativeColumn(2); // Attended
           columns.RelativeColumn(2); // Percentage
  });

      // Header
        table.Header(header =>
                {
        header.Cell().Element(CellStyle).Text("Student Code").SemiBold();
        header.Cell().Element(CellStyle).Text("Student Name").SemiBold();
         header.Cell().Element(CellStyle).Text("Total Classes").SemiBold();
           header.Cell().Element(CellStyle).Text("Attended").SemiBold();
          header.Cell().Element(CellStyle).Text("Attendance %").SemiBold();

       static IContainer CellStyle(IContainer container) =>
      container.DefaultTextStyle(x => x.SemiBold())
          .PaddingVertical(5)
       .BorderBottom(1)
     .BorderColor(Colors.Orange.Medium)
       .Background(Colors.Orange.Lighten3);
     });

   // Content
     foreach (var item in allReportData.Cast<AttendanceReportItem>())
              {
               table.Cell().Element(CellStyle).Text(item.StudentCode);
          table.Cell().Element(CellStyle).Text(item.StudentName);
   table.Cell().Element(CellStyle).Text(item.TotalClasses.ToString());
               table.Cell().Element(CellStyle).Text(item.ClassesAttended.ToString());
      table.Cell().Element(CellStyle).Text($"{item.AttendancePercentage:F2}%");

        static IContainer CellStyle(IContainer container) =>
     container.BorderBottom(1)
    .BorderColor(Colors.Grey.Lighten2)
        .PaddingVertical(5);
   }
     });
    }

        private void ComposeGradesTable(ColumnDescriptor column)
        {
          column.Item().Table(table =>
            {
     // Define columns
         table.ColumnsDefinition(columns =>
         {
columns.RelativeColumn(2); // Student Code
          columns.RelativeColumn(4); // Student Name
        columns.RelativeColumn(2); // Marks
 columns.RelativeColumn(2); // Grade
        });

          // Header
        table.Header(header =>
     {
          header.Cell().Element(CellStyle).Text("Student Code").SemiBold();
         header.Cell().Element(CellStyle).Text("Student Name").SemiBold();
        header.Cell().Element(CellStyle).Text("Marks").SemiBold();
         header.Cell().Element(CellStyle).Text("Grade").SemiBold();

            static IContainer CellStyle(IContainer container) =>
   container.DefaultTextStyle(x => x.SemiBold())
  .PaddingVertical(5)
     .BorderBottom(1)
     .BorderColor(Colors.Orange.Medium)
         .Background(Colors.Orange.Lighten3);
        });

    // Content
     foreach (var item in allReportData.Cast<GradesReportItem>())
    {
           table.Cell().Element(CellStyle).Text(item.StudentCode);
   table.Cell().Element(CellStyle).Text(item.StudentName);
          table.Cell().Element(CellStyle).Text(item.Marks?.ToString("F2") ?? "N/A");
          table.Cell().Element(CellStyle).Text(item.Grade);

        static IContainer CellStyle(IContainer container) =>
      container.BorderBottom(1)
   .BorderColor(Colors.Grey.Lighten2)
       .PaddingVertical(5);
   }
     });
    }

        private void ComposePerformanceTable(ColumnDescriptor column)
     {
  column.Item().Table(table =>
            {
 // Define columns
      table.ColumnsDefinition(columns =>
        {
   columns.RelativeColumn(2); // Student Code
                    columns.RelativeColumn(3); // Student Name
         columns.RelativeColumn(2); // Attendance %
         columns.RelativeColumn(2); // Avg. Marks
      columns.RelativeColumn(2); // Grade
          });

   // Header
         table.Header(header =>
           {
   header.Cell().Element(CellStyle).Text("Student Code").SemiBold();
           header.Cell().Element(CellStyle).Text("Student Name").SemiBold();
        header.Cell().Element(CellStyle).Text("Attendance %").SemiBold();
    header.Cell().Element(CellStyle).Text("Avg. Marks").SemiBold();
        header.Cell().Element(CellStyle).Text("Grade").SemiBold();

    static IContainer CellStyle(IContainer container) =>
          container.DefaultTextStyle(x => x.SemiBold())
  .PaddingVertical(5)
         .BorderBottom(1)
           .BorderColor(Colors.Orange.Medium)
  .Background(Colors.Orange.Lighten3);
     });

       // Content
   foreach (var item in allReportData.Cast<PerformanceReportItem>())
                {
 table.Cell().Element(CellStyle).Text(item.StudentCode);
        table.Cell().Element(CellStyle).Text(item.StudentName);
        table.Cell().Element(CellStyle).Text($"{item.AttendancePercentage:F2}%");
             table.Cell().Element(CellStyle).Text(item.AverageMarks?.ToString("F2") ?? "N/A");
         table.Cell().Element(CellStyle).Text(item.LetterGrade);

      static IContainer CellStyle(IContainer container) =>
            container.BorderBottom(1)
  .BorderColor(Colors.Grey.Lighten2)
    .PaddingVertical(5);
   }
   });
        }

        private string GetReportTitle()
        {
            return currentReportType switch
     {
          "attendance" => "Attendance",
      "grades" => "Grades",
 "performance" => "Student Performance",
   _ => "Report"
          };
        }

        // Helper classes for report data
        public class AttendanceReportItem
        {
  public string StudentCode { get; set; } = string.Empty;
     public string StudentName { get; set; } = string.Empty;
            public int TotalClasses { get; set; }
     public int ClassesAttended { get; set; }
            public decimal AttendancePercentage { get; set; }
        }

        public class GradesReportItem
      {
        public string StudentCode { get; set; } = string.Empty;
            public string StudentName { get; set; } = string.Empty;
        public decimal? Marks { get; set; }
            public string Grade { get; set; } = string.Empty;
        }

        public class PerformanceReportItem
  {
      public string StudentCode { get; set; } = string.Empty;
            public string StudentName { get; set; } = string.Empty;
     public int TotalClasses { get; set; }
            public decimal AttendancePercentage { get; set; }
       public decimal? AverageMarks { get; set; }
            public string LetterGrade { get; set; } = string.Empty;
      }
    }
}

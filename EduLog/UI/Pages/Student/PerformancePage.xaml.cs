using EduLog.Controllers;
using EduLog.Security;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfColor = System.Windows.Media.Color;
using WpfColorConverter = System.Windows.Media.ColorConverter;

namespace EduLog.UI.Pages.Student
{
    public partial class PerformancePage : Page
    {
        public PerformancePage()
{
   InitializeComponent();
      LoadPerformanceData();
        }

  private void LoadPerformanceData()
   {
  try
  {
   if (SessionManager.CurrentStudentId == null) return;

    int studentId = SessionManager.CurrentStudentId.Value;

  // Load attendance performance
  var attendance = StudentController.GetStudentAttendance(studentId);
     if (attendance.Any())
    {
    int presentCount = attendance.Count(a => a.Status == "Present");
     double rate = (double)presentCount / attendance.Count * 100;
    txtAttendancePerf.Text = $"{rate:F1}%";
        }

   // Load academic performance
        var grades = StudentController.GetStudentGrades(studentId);
       if (grades.Any())
  {
      double avgPercentage = grades.Average(g => g.Percentage);
     txtAcademicPerf.Text = $"{avgPercentage:F1}%";

     // Load subject performance
   LoadSubjectPerformance(grades);
  }
   }
   catch (Exception ex)
   {
 Console.WriteLine($"Error loading performance: {ex.Message}");
         }
 }

     private void LoadSubjectPerformance(System.Collections.Generic.List<Models.Grade> grades)
        {
   subjectPerformancePanel.Children.Clear();

 var subjectGroups = grades.GroupBy(g => g.Subject);

  foreach (var group in subjectGroups)
   {
    var avgGrade = group.Average(g => g.Percentage);
var maxGrade = group.Max(g => g.Percentage);
var minGrade = group.Min(g => g.Percentage);

var subjectPanel = new StackPanel { Margin = new Thickness(0, 0, 0, 15) };

    // Subject name
    var nameBlock = new TextBlock
    {
      Text = group.Key,
   FontSize = 16,
     FontWeight = FontWeights.SemiBold,
 Foreground = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#FFFFFF")),
 Margin = new Thickness(0, 0, 0, 8)
   };
  subjectPanel.Children.Add(nameBlock);

            // Stats grid
     var statsGrid = new Grid();
   statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
 statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
   statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

       var avgBorder = CreateStatBorder("Average", $"{avgGrade:F1}%", 0);
   var maxBorder = CreateStatBorder("Highest", $"{maxGrade:F1}%", 1);
   var minBorder = CreateStatBorder("Lowest", $"{minGrade:F1}%", 2);

   statsGrid.Children.Add(avgBorder);
   statsGrid.Children.Add(maxBorder);
   statsGrid.Children.Add(minBorder);

    subjectPanel.Children.Add(statsGrid);
    subjectPerformancePanel.Children.Add(subjectPanel);
     }
 }

  private Border CreateStatBorder(string label, string value, int column)
 {
      var border = new Border
 {
   Background = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#1e1e1e")),
   CornerRadius = new CornerRadius(6),
Padding = new Thickness(10),
  Margin = new Thickness(column < 2 ? 0 : 0, 0, column < 2 ? 5 : 0, 0)
   };
 Grid.SetColumn(border, column);

   var stack = new StackPanel();
     var valueBlock = new TextBlock
   {
   Text = value,
        FontSize = 18,
 FontWeight = FontWeights.Bold,
 Foreground = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#F9B233"))
   };
            var labelBlock = new TextBlock
    {
Text = label,
    FontSize = 11,
   Foreground = new SolidColorBrush((WpfColor)WpfColorConverter.ConvertFromString("#B0B0B0"))
   };

  stack.Children.Add(valueBlock);
   stack.Children.Add(labelBlock);
   border.Child = stack;

      return border;
     }
    }
}

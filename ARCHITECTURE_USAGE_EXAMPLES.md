# ?? EduLog Clean Architecture - Usage Examples

## ?? How to Use the New Architecture

### 1. **Singleton Database Connection**

```csharp
// Old way (creating new connections everywhere)
var connection = new MySqlConnection(connectionString);
connection.Open();
// ... use connection ...
connection.Close();

// New way (Singleton pattern)
var context = DatabaseContext.Instance; // Always returns same instance
var connection = context.GetOpenConnection();
// ... use connection ...
connection.Close();

// Test connection
if (DatabaseContext.Instance.TestConnection())
{
    Console.WriteLine("Database connected!");
}
```

### 2. **Repository Pattern Usage**

```csharp
// Old way (direct SQL in controllers)
public static List<Student> GetAllStudents()
{
    var students = new List<Student>();
    var query = "SELECT * FROM students";
    using (var connection = DbConnection.GetConnection())
    {
        connection.Open();
        using (var command = new MySqlCommand(query, connection))
        using (var reader = command.ExecuteReader())
        {
 while (reader.Read())
        {
          // manual mapping...
     }
   }
    }
    return students;
}

// New way (Repository pattern)
using (var unitOfWork = new UnitOfWork())
{
    var students = unitOfWork.Students.GetAll();
    // Students are already mapped to Student entities
}
```

### 3. **Unit of Work Pattern Usage**

```csharp
// Example: Adding a student with transaction
using (var unitOfWork = new UnitOfWork())
{
    try
    {
      unitOfWork.BeginTransaction();
        
        // Create user
      var user = new User
        {
            Username = "newstudent",
      Email = "student@email.com",
            PasswordHash = HashingHelper.HashPassword("password"),
    Role = UserRole.Student
        };
        unitOfWork.Users.Add(user);
        
        // Get the user ID (would need to retrieve after insert)
        var createdUser = unitOfWork.Users.GetByUsername("newstudent");
    
     // Create student profile
        var student = new Student
        {
      UserId = createdUser.Id,
    FirstName = "John",
      LastName = "Doe",
 StudentCode = "STU123",
            Class = "Grade 10-A",
            Gender = Gender.Male
        };
   unitOfWork.Students.Add(student);
        
        // Commit transaction
        unitOfWork.Commit();
        unitOfWork.Complete();
        
        Console.WriteLine("Student created successfully!");
    }
    catch (Exception ex)
    {
     unitOfWork.Rollback();
        Console.WriteLine($"Error: {ex.Message}");
    }
}
```

### 4. **Observer Pattern Usage**

```csharp
// Setup observers (typically done at application startup)
public class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
   
        // Attach observers
        var attendanceSubject = AttendanceSubject.Instance;
        attendanceSubject.Attach(new DashboardObserver());
  attendanceSubject.Attach(new NotificationObserver());
        attendanceSubject.Attach(new AnalyticsObserver());
    }
}

// When marking attendance
public void MarkAttendance(int studentId, AttendanceStatus status)
{
    using (var unitOfWork = new UnitOfWork())
    {
        var attendance = new Attendance
        {
       StudentId = studentId,
      Date = DateTime.Today,
            Status = status,
         Notes = "Marked by teacher"
        };
        
      unitOfWork.Attendances.Add(attendance);
        unitOfWork.Complete();
  
        // Notify all observers
   AttendanceSubject.Instance.Notify(new AttendanceChangedEventArgs
        {
    StudentId = studentId,
            Status = status,
            Date = DateTime.Today,
 ChangeType = ChangeType.Added
     });
     
        // All observers will automatically:
        // - Update dashboard statistics
        // - Send notifications
        // - Update analytics
    }
}

// In ViewModel or View, subscribe to observer events
public class DashboardViewModel
{
    public DashboardViewModel()
    {
  var observer = new DashboardObserver();
        observer.DashboardRefreshRequested += OnDashboardRefresh;
      AttendanceSubject.Instance.Attach(observer);
    }
    
    private void OnDashboardRefresh(object sender, AttendanceChangedEventArgs e)
    {
        // Refresh dashboard data
        LoadDashboardStats();
 }
}
```

### 5. **Facade Pattern Usage**

```csharp
// Old way (complex logic scattered everywhere)
public StudentReport GetStudentReport(int studentId)
{
    var student = StudentController.GetStudentById(studentId);
    var attendance = StudentController.GetStudentAttendance(studentId);
    var grades = StudentController.GetStudentGrades(studentId);
    
    // Calculate attendance rate
    int present = attendance.Count(a => a.Status == "Present");
    double rate = (double)present / attendance.Count * 100;
    
    // Calculate grade average
    double avgGrade = grades.Average(g => g.Percentage);
    
    // Group by subject
    var subjectPerf = grades.GroupBy(g => g.Subject)
        .Select(g => new { Subject = g.Key, Avg = g.Average(x => x.Percentage) })
        .ToList();
    
    // ... more complex calculations ...
    
    return new StudentReport { /* ... */ };
}

// New way (Facade pattern - clean and simple)
using (var unitOfWork = new UnitOfWork())
{
    var reportFacade = new ReportFacade(unitOfWork);
    var report = reportFacade.GenerateStudentReport(studentId);
    
    // That's it! Everything is handled internally
    Console.WriteLine($"Student: {report.FullName}");
    Console.WriteLine($"Attendance Rate: {report.AttendanceRate}%");
    Console.WriteLine($"Average Grade: {report.AverageGrade}%");
    Console.WriteLine($"Trend: {report.GradeTrend}");
}

// Generate other reports easily
var attendanceSummary = reportFacade.GenerateAttendanceSummary(studentId);
var gradeSummary = reportFacade.GenerateGradeSummary(studentId, "Mathematics");
var classReport = reportFacade.GenerateClassReport("Grade 10-A", DateTime.Today);
var dashboardStats = reportFacade.GenerateDashboardStats();
```

## ?? Complete Examples

### Example 1: Login Process

```csharp
public class AuthenticationService
{
 public LoginResponseDto Login(LoginRequestDto request)
    {
using (var unitOfWork = new UnitOfWork())
     {
      // Hash the password
            var passwordHash = HashingHelper.HashPassword(request.Password);
    
            // Find user
  var user = unitOfWork.Users.GetByUsernameOrEmail(request.UsernameOrEmail);
         
         if (user == null)
      {
      return new LoginResponseDto
      {
         IsSuccess = false,
 Message = "User not found"
                };
  }
       
 // Validate credentials
            if (!user.PasswordHash.Equals(passwordHash, StringComparison.OrdinalIgnoreCase))
        {
             return new LoginResponseDto
        {
         IsSuccess = false,
           Message = "Invalid password"
 };
          }
            
         // Validate role
    var requestedRole = Enum.Parse<UserRole>(request.Role);
            if (user.Role != requestedRole)
{
          return new LoginResponseDto
              {
  IsSuccess = false,
       Message = $"User is not a {request.Role}"
  };
            }
          
            // Get student ID if student
 int? studentId = null;
         if (user.Role == UserRole.Student)
         {
     var student = unitOfWork.Students.GetByUserId(user.Id);
            studentId = student?.Id;
}
            
       return new LoginResponseDto
{
                IsSuccess = true,
     Message = "Login successful",
UserId = user.Id,
  StudentId = studentId,
          Username = user.Username,
     Role = user.Role.ToString()
            };
   }
    }
}
```

### Example 2: Student Dashboard Data

```csharp
public class StudentDashboardService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ReportFacade _reportFacade;
    
    public StudentDashboardService()
    {
        _unitOfWork = new UnitOfWork();
     _reportFacade = new ReportFacade(_unitOfWork);
 }
    
    public DashboardDataDto GetDashboardData(int studentId)
    {
        // Use facade to get comprehensive data
        var report = _reportFacade.GenerateStudentReport(studentId);
 var attendanceSummary = _reportFacade.GenerateAttendanceSummary(studentId);
        
    return new DashboardDataDto
        {
            StudentName = report.FullName,
            StudentCode = report.StudentCode,
            Class = report.Class,
  AttendanceRate = report.AttendanceRate,
            AverageGrade = report.AverageGrade,
            TotalGrades = report.TotalGrades,
       PresentDays = attendanceSummary.PresentCount,
  AbsentDays = attendanceSummary.AbsentCount,
    SubjectPerformance = report.SubjectPerformance,
        AttendanceTrend = report.AttendanceTrend,
      GradeTrend = report.GradeTrend
   };
    }
    
    public void Dispose()
    {
        _unitOfWork?.Dispose();
    }
}

// Usage in ViewModel
public class StudentDashboardViewModel : ViewModelBase
{
    private readonly StudentDashboardService _service;
    
    public StudentDashboardViewModel()
{
        _service = new StudentDashboardService();
        LoadData();
        
 // Subscribe to real-time updates
        var observer = new DashboardObserver();
        observer.DashboardRefreshRequested += (s, e) => LoadData();
        AttendanceSubject.Instance.Attach(observer);
    }
  
    private void LoadData()
    {
   var studentId = SessionManager.CurrentStudentId.Value;
        var data = _service.GetDashboardData(studentId);
        
      // Update properties (triggers UI update via INotifyPropertyChanged)
        StudentName = data.StudentName;
        AttendanceRate = data.AttendanceRate;
        AverageGrade = data.AverageGrade;
 // ... etc
    }
}
```

### Example 3: Teacher Marking Attendance with Real-time Updates

```csharp
public class AttendanceService
{
    public void MarkAttendance(int studentId, DateTime date, AttendanceStatus status, string notes)
    {
        using (var unitOfWork = new UnitOfWork())
     {
         try
         {
           unitOfWork.BeginTransaction();
     
  // Check if attendance already exists
           var existing = unitOfWork.Attendances
   .Find(a => a.StudentId == studentId && a.Date.Date == date.Date)
          .FirstOrDefault();
         
   if (existing != null)
    {
        // Update existing
       existing.Status = status;
           existing.Notes = notes;
            existing.UpdatedAt = DateTime.Now;
  unitOfWork.Attendances.Update(existing);
        
    // Notify observers
          AttendanceSubject.Instance.Notify(new AttendanceChangedEventArgs
    {
      AttendanceId = existing.Id,
  StudentId = studentId,
     Status = status,
         Date = date,
  Notes = notes,
              ChangeType = ChangeType.Updated
             });
        }
      else
                {
           // Add new
         var attendance = new Attendance
{
       StudentId = studentId,
           Date = date,
          Status = status,
         Notes = notes,
      CreatedAt = DateTime.Now
       };
      unitOfWork.Attendances.Add(attendance);
                
    // Notify observers
                    AttendanceSubject.Instance.Notify(new AttendanceChangedEventArgs
            {
             StudentId = studentId,
     Status = status,
     Date = date,
       Notes = notes,
  ChangeType = ChangeType.Added
        });
       }
          
         unitOfWork.Commit();
         unitOfWork.Complete();
    
            Console.WriteLine("Attendance marked successfully!");
    // All attached observers automatically updated!
       }
    catch (Exception ex)
            {
         unitOfWork.Rollback();
          throw new Exception($"Error marking attendance: {ex.Message}", ex);
            }
        }
    }
}
```

## ?? Migration Strategy

### Phase 1: Use New Architecture Alongside Old Code

```csharp
// Old controller still works
public static List<Student> GetAllStudents()
{
    // Old implementation
}

// New service uses new architecture
public class StudentService
{
    public List<Student> GetAllStudents()
    {
        using (var unitOfWork = new UnitOfWork())
        {
            return unitOfWork.Students.GetAll().ToList();
   }
    }
}

// In your code, you can use either:
var students1 = OldStudentController.GetAllStudents(); // Old way
var students2 = new StudentService().GetAllStudents(); // New way
```

### Phase 2: Gradually Replace Old Code

```csharp
// Step 1: Create new service
public class AuthenticationService
{
    public LoginResponseDto Login(LoginRequestDto dto) { /* ... */ }
}

// Step 2: Update LoginPage to use new service
private readonly AuthenticationService _authService = new();

private void btnLogin_Click(object sender, RoutedEventArgs e)
{
    var request = new LoginRequestDto
    {
        UsernameOrEmail = txtUsername.Text,
        Password = txtPassword.Password,
        Role = cmbRole.SelectedValue.ToString()
    };
    
    var response = _authService.Login(request); // Using new architecture
    
    if (response.IsSuccess)
    {
        // Navigate...
    }
}

// Step 3: Remove old AuthController.Login() when ready
```

## ?? Benefits Demonstrated

### 1. **Testability**

```csharp
// Easy to mock for unit testing
[TestMethod]
public void Login_WithValidCredentials_ReturnsSuccess()
{
    // Arrange
    var mockUnitOfWork = new Mock<IUnitOfWork>();
    mockUnitOfWork.Setup(u => u.Users.GetByUsernameOrEmail("test"))
     .Returns(new User { /* ... */ });
    
    var service = new AuthenticationService(mockUnitOfWork.Object);
    
    // Act
    var result = service.Login(new LoginRequestDto { /* ... */ });
    
    // Assert
    Assert.IsTrue(result.IsSuccess);
}
```

### 2. **Separation of Concerns**

```
UI (View) 
  ? only knows about
ViewModel
  ? only knows about
Service/Facade
  ? only knows about
Repository/UnitOfWork
  ? only knows about
Database

Each layer is independent and can be changed without affecting others!
```

### 3. **Reusability**

```csharp
// Same service can be used in:
// - WPF Student Dashboard
// - WPF Teacher Dashboard  
// - Windows Forms Admin Dashboard
// - Web API (if you add one later)
// - Console app for testing

var service = new StudentService();
var students = service.GetAllStudents();
// Works everywhere!
```

---

**The new architecture is production-ready and follows industry best practices!** ??

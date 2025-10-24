# EduLog - Student Performance & Attendance Tracker

A modern desktop application built with **C# .NET 8 WPF** following the **MVVM pattern** for tracking student attendance, grades, and performance analytics.

## ?? Features

### For Teachers:
- **Dashboard** - Overview of students, attendance, and grades
- **Attendance Management** - View and track student attendance
- **Grades Management** - View and manage student grades
- **Reports & Analytics** - Performance reports (Coming Soon)
- **Settings** - Application preferences

### For Students:
- **Dashboard** - Personal overview with statistics
- **My Attendance** - View attendance record and statistics
- **My Grades** - View grades by subject with performance metrics
- **Performance Overview** - Detailed academic and attendance performance
- **Settings** - User preferences

## ??? Technology Stack

- **.NET 8** (Windows Desktop)
- **WPF** (Windows Presentation Foundation)
- **MySQL** (Database)
- **MySql.Data** NuGet Package
- **SHA256** (Password Hashing)

## ?? Prerequisites

Before running the application, ensure you have:

1. **Visual Studio 2022** (or later) with .NET 8 SDK
2. **MySQL Server** (version 5.7 or higher)
3. **MySQL Workbench** (optional, for database management)

## ?? Installation & Setup

### Step 1: Database Setup

1. **Start MySQL Server**
   - Make sure MySQL is running on your machine (default port: 3306)

2. **Create Database**
   - Open MySQL Workbench or command line
   - Run the SQL script located at: `EduLog\Database\edulog_db.sql`
   
   ```sql
   mysql -u root -p < EduLog\Database\edulog_db.sql
 ```
 
   Or manually:
   - Open `edulog_db.sql` in MySQL Workbench
   - Execute the entire script

3. **Verify Database**
   - The script creates:
     - Database: `edulog_db`
     - Tables: `users`, `students`, `attendance`, `grades`
     - Sample data for testing

### Step 2: Configure Database Connection

1. Open `EduLog\Database\DbConnection.cs`
2. Update the connection string with your MySQL credentials:

```csharp
private static readonly string connectionString = 
    "Server=localhost;Database=edulog_db;Uid=root;Pwd=YOUR_PASSWORD;";
```

Replace `YOUR_PASSWORD` with your MySQL root password.

### Step 3: Build and Run

1. **Open Solution**
   - Open `EduLog.sln` in Visual Studio 2022

2. **Restore NuGet Packages**
   - Right-click solution ? Restore NuGet Packages
   - Or run: `dotnet restore`

3. **Build Solution**
   - Press `Ctrl+Shift+B` or
   - Build ? Build Solution

4. **Run Application**
   - Press `F5` or click "Start"
   - The login page should appear

## ?? Default Login Credentials

The sample database includes two default users:

### Teacher Account
- **Username:** `teacher1`
- **Email:** `teacher@edulog.com`
- **Password:** `password123`
- **Role:** Teacher

### Student Account
- **Username:** `student1`
- **Email:** `student@edulog.com`
- **Password:** `password123`
- **Role:** Student

## ?? Project Structure

```
EduLog/
?
??? Database/
?   ??? DbConnection.cs    # MySQL connection handler
?   ??? edulog_db.sql            # Database schema & sample data
?
??? Security/
?   ??? Hashing.cs             # SHA256 password hashing
?   ??? SessionManager.cs        # User session management
?
??? Models/
?   ??? User.cs              # User entity
?   ??? Student.cs # Student entity
?   ??? Attendance.cs   # Attendance entity
?   ??? Grade.cs                 # Grade entity
?
??? Controllers/
?   ??? AuthController.cs    # Authentication logic
?   ??? TeacherController.cs     # Teacher operations
?   ??? StudentController.cs     # Student operations
?
??? UI/
?   ??? Login/
?   ?   ??? LoginPage.xaml       # Login interface
?   ?   ??? LoginPage.xaml.cs
?   ?
? ??? Components/
?   ?   ??? Sidebar.xaml         # Reusable sidebar
?   ?   ??? HeaderBar.xaml       # Reusable header
?   ?   ??? *.xaml.cs files
?   ?
?   ??? Dashboards/
?   ?   ??? TeacherDashboard.xaml
?   ?   ??? StudentDashboard.xaml
?   ?   ??? *.xaml.cs files
?   ?
?   ??? Pages/
?       ??? Teacher/             # Teacher pages
?       ??? Student/    # Student pages
?
??? App.xaml    # Application resources & styling
```

## ?? UI Design

- **Dark Theme** - Modern dark background (#1e1e1e)
- **Accent Color** - Orange (#F9B233)
- **Rounded Corners** - Smooth, modern appearance
- **Responsive Layout** - Optimized for 1366×768 and higher
- **Role-Based Navigation** - Separate interfaces for teachers and students

## ?? Configuration

### Changing Database Connection

Edit `DbConnection.cs`:
```csharp
private static readonly string connectionString = 
    "Server=YOUR_SERVER;Database=edulog_db;Uid=YOUR_USER;Pwd=YOUR_PASSWORD;";
```

### Adding New Users

Run this SQL in MySQL:
```sql
-- Password is SHA256 hash of your password
INSERT INTO users (username, email, password, role) 
VALUES ('newuser', 'user@email.com', 'HASHED_PASSWORD', 'Student');
```

To generate SHA256 hash for password, you can use the `Hashing.HashPassword()` method in the application.

## ?? Troubleshooting

### Database Connection Issues
- Verify MySQL is running
- Check connection string credentials
- Ensure `edulog_db` database exists
- Test connection with MySQL Workbench

### Login Issues
- Verify user exists in database
- Ensure passwords are hashed with SHA256
- Check role matches selection (Teacher/Student)

### Build Errors
- Ensure .NET 8 SDK is installed
- Restore NuGet packages
- Clean and rebuild solution

### MySQL Connection Error
```
Error: Unable to connect to any of the specified MySQL hosts
```
**Solution:** 
- Ensure MySQL service is running
- Check firewall settings
- Verify connection string

## ?? Database Schema

### users
- `id` (INT, PK, AUTO_INCREMENT)
- `username` (VARCHAR, UNIQUE)
- `email` (VARCHAR, UNIQUE)
- `password` (VARCHAR) - SHA256 hashed
- `role` (ENUM: 'Teacher', 'Student')
- `created_at` (TIMESTAMP)

### students
- `id` (INT, PK, AUTO_INCREMENT)
- `user_id` (INT, FK ? users.id)
- `first_name` (VARCHAR)
- `last_name` (VARCHAR)
- `student_code` (VARCHAR, UNIQUE)
- `class` (VARCHAR)

### attendance
- `id` (INT, PK, AUTO_INCREMENT)
- `student_id` (INT, FK ? students.id)
- `date` (DATE)
- `status` (ENUM: 'Present', 'Absent', 'Late', 'Excused')
- `notes` (TEXT)
- `created_at` (TIMESTAMP)

### grades
- `id` (INT, PK, AUTO_INCREMENT)
- `student_id` (INT, FK ? students.id)
- `subject` (VARCHAR)
- `grade` (DECIMAL)
- `max_grade` (DECIMAL)
- `exam_type` (VARCHAR)
- `date` (DATE)
- `created_at` (TIMESTAMP)

## ?? Security Features

- **Password Hashing** - SHA256 encryption
- **Session Management** - Secure user sessions
- **SQL Parameterization** - Protection against SQL injection
- **Role-Based Access** - Separate permissions for teachers and students

## ?? Future Enhancements

- Advanced analytics and charts
- Export reports to PDF/Excel
- Email notifications
- Student profile management
- Multiple teacher support
- Class and semester management
- Parent portal

## ?? License

This project is created for educational purposes.

## ????? Author

Created with ?? using C# .NET 8 and WPF

## ?? Support

For issues or questions:
1. Check the Troubleshooting section
2. Verify database setup
3. Review error logs in Visual Studio Output window

---

**Note:** This is a desktop application designed for Windows. Make sure all prerequisites are installed before running the application.

# Admin Dashboard Integration Guide

## ??? Architecture Overview

EduLog now uses a **hybrid architecture**:
- **Teachers**: Windows Forms Admin Dashboard (.NET Framework 4.7.2)
- **Students**: WPF Dashboard (.NET 8)

## ?? How It Works

### Login Flow

```
Login Page (WPF)
       ?
  [Authenticate]
       ?
???????????????
?   ?
Teacher       Student
  ?       ?
Windows Forms  WPF Dashboard
Admin Dashboard
(.NET Fx 4.7.2) (.NET 8)
```

### Teacher Login
1. User logs in as "Teacher" role
2. WPF application validates credentials
3. SessionManager stores user info
4. **Windows Forms Admin Dashboard launches as separate process**
5. WPF login window closes

### Student Login
1. User logs in as "Student" role
2. WPF application validates credentials
3. SessionManager stores user info
4. **WPF Student Dashboard opens**
5. Login window closes

## ?? Project Structure

```
EduLog (WPF .NET 8)
??? UI/
?   ??? Login/    # WPF Login (shared)
?   ??? Dashboards/
?   ?   ??? StudentDashboard.xaml  # WPF Student Dashboard
?   ??? Pages/Student/    # WPF Student Pages
?   ??? Admin/
?       ??? AdminDashboardLauncher.cs  # Bridge to WinForms
??? WindowsForms/ # Windows Forms classes
?   ??? DBconnect.cs
?   ??? StudentClass.cs
?   ??? CourseClass.cs
?   ??? ScoreClass.cs
??? (other WPF files...)

EduLog Admin Parts (Windows Forms .NET Fx 4.7.2)
??? DashboardForm.cs      # Main Admin Dashboard
??? ManageStudentForm.cs
??? ManageCourseForm.cs
??? ManageScoreForm.cs
??? (other forms...)
```

## ?? Setup Instructions

### 1. Build Windows Forms Project

**First time setup:**

```sh
# Navigate to Windows Forms project
cd "D:\Project\EduLog Final\EduLog-admin_parts\EduLog"

# Restore NuGet packages
nuget restore

# Build the project
msbuild EduLog.csproj /p:Configuration=Debug
```

**Or in Visual Studio:**
1. Open `EduLog-admin_parts\EduLog\EduLog.sln`
2. Build ? Build Solution (Ctrl+Shift+B)
3. Verify `EduLog.exe` exists in `bin\Debug\` folder

### 2. Update Admin Dashboard Path (if needed)

If your Windows Forms project is in a different location, update:

**File:** `EduLog\UI\Admin\AdminDashboardLauncher.cs`

```csharp
private const string ADMIN_EXE_PATH = @"YOUR_PATH\EduLog.exe";
```

### 3. Run the Application

1. Set WPF project (`EduLog.csproj`) as startup project
2. Press F5
3. Login as Teacher ? Admin Dashboard launches
4. Login as Student ? Student Dashboard opens

## ?? Configuration

### Admin Dashboard Path

**Important:** The admin dashboard is now **bundled with your application** in the `AdminDashboard` folder.

**Current Setup:**
- Admin dashboard files are located in: `EduLog\AdminDashboard\`
- Files are automatically copied to output directory on build
- No external dependencies or paths needed
- **The external Windows Forms project folder can be deleted!**

### Deployment:

When you build/publish the application:
1. Admin dashboard files are automatically included in output
2. Everything is self-contained
3. Just distribute the `bin` folder

### If You Want to Update Admin Dashboard:

**Option 1: Update files directly**
```
EduLog\AdminDashboard\
??? EduLog.exe (and other files)
```

**Option 2: Copy from separate project**
```powershell
# If you maintain a separate Windows Forms project for updates
Copy-Item "YourPath\EduLog\bin\Debug\*" -Destination "EduLog\AdminDashboard\" -Recurse -Force
# Then rebuild WPF project
```

### ? External Folder No Longer Needed:

The folder `D:\Project\EduLog Final\EduLog-admin_parts\` can be **safely deleted**.

All admin dashboard files are now bundled with your WPF application in:
```
EduLog\AdminDashboard\
```

**See `EXTERNAL_FOLDER_REMOVAL.md` for detailed information.**

### If MySQL password is different:

**Windows Forms Admin Dashboard:** Update in `EduLog\AdminDashboard\EduLog.exe.config`
```xml
<connectionStrings>
  <add name="edulog_db" 
       connectionString="server=localhost;port=3306;username=root;password=YOUR_PASSWORD;database=edulog_db" 
       providerName="MySql.Data.MySqlClient"/>
</connectionStrings>
```

**WPF:** Update in `EduLog\Database\DbConnection.cs`
```csharp
private static readonly string connectionString = 
    "Server=localhost;Database=edulog_db;Uid=root;Pwd=YOUR_PASSWORD;";
```

## ?? Database Schema Updates

The database now supports both dashboards:

### New Columns in `students` table:
- `gender` - ENUM('Male', 'Female', 'Other')
- `phone` - VARCHAR(20)
- `address` - TEXT
- `birthdate` - DATE
- `photo` - LONGBLOB

### New `course` table:
- `id` - INT AUTO_INCREMENT PRIMARY KEY
- `CourseName` - VARCHAR(100) NOT NULL UNIQUE
- `period` - INT DEFAULT 40
- `description` - TEXT
- `created_at` - TIMESTAMP

**Run updated SQL:**
```sql
DROP DATABASE IF EXISTS edulog_db;
-- Then run edulog_db.sql
```

## ?? Login Credentials

Both dashboards use the same authentication:

**Teacher Account:**
- Username: `teacher1` or `teacher@edulog.com`
- Password: `password123`
- **Opens:** Windows Forms Admin Dashboard

**Student Account:**
- Username: `student1` or `student@edulog.com`
- Password: `password123`
- **Opens:** WPF Student Dashboard

## ?? Features by Dashboard

### Windows Forms Admin Dashboard (Teacher)
- ? Student Management (Add, Edit, Delete, Print)
- ? Course Management
- ? Score/Grade Management
- ? Detailed Reports
- ? Print Functionality
- ? Statistics Dashboard
- ? Gender-based Analytics

### WPF Student Dashboard
- ? View Personal Attendance
- ? View Personal Grades
- ? Performance Analytics
- ? Subject-wise Performance
- ? Modern UI/UX
- ? Real-time Statistics

## ?? Integration Details

### How Windows Forms Launches

The `AdminDashboardLauncher` class:

```csharp
// Launches Windows Forms EXE as separate process
Process.Start(new ProcessStartInfo
{
    FileName = adminExePath,
    UseShellExecute = true,
    WorkingDirectory = Path.GetDirectoryName(adminExePath)
});

// Then shuts down WPF application
Application.Current.Shutdown();
```

### Shared Database

Both applications connect to the same MySQL database:
- **Connection String:** `server=localhost;port=3306;username=root;password=;database=edulog_db`
- **Database:** `edulog_db`
- **Tables:** Shared schema (users, students, attendance, grades, course)

## ?? Important Notes

1. **Build Order**: Always build Windows Forms project before running WPF app
2. **Path Dependency**: Admin EXE path is hardcoded - update if moved
3. **Database Schema**: Both projects must use updated schema
4. **Separate Processes**: Admin dashboard runs independently of WPF app
5. **.NET Framework Required**: Windows Forms project needs .NET Framework 4.7.2

## ?? Troubleshooting

### "Admin Dashboard executable not found"

**Problem:** Windows Forms EXE not found

**Solutions:**
1. Build the Windows Forms project
2. Check path in `AdminDashboardLauncher.cs`
3. Verify EXE exists at specified location

```sh
# Check if file exists
dir "D:\Project\EduLog Final\EduLog-admin_parts\EduLog\bin\Debug\EduLog.exe"
```

### "Error launching Admin Dashboard"

**Problem:** Launch fails

**Solutions:**
1. Ensure .NET Framework 4.7.2 is installed
2. Check Windows Forms project dependencies
3. Run Windows Forms project standalone to test
4. Check antivirus isn't blocking

### Database Connection Errors

**Problem:** One or both dashboards can't connect

**Solutions:**
1. Verify MySQL is running
2. Check both connection strings match
3. Ensure database schema is updated
4. Test connection in MySQL Workbench

### Gender/Course Errors in Admin Dashboard

**Problem:** Null reference or missing data

**Solutions:**
1. Run updated `edulog_db.sql` script
2. Verify `gender` column exists in `students` table
3. Verify `course` table exists
4. Check sample data was inserted

## ?? UI Comparison

| Feature | WPF Student | WinForms Admin |
|---------|-------------|----------------|
| Theme | Modern Dark | Windows Classic |
| Framework | .NET 8 | .NET Fx 4.7.2 |
| Purpose | Student View | Admin Management |
| Navigation | Frame-based | Panel-based |
| Components | WPF Controls | Guna UI Controls |

## ?? Development Notes

### Adding New Features

**For Teacher (Windows Forms):**
1. Edit files in `EduLog Final\EduLog-admin_parts\EduLog\`
2. Rebuild Windows Forms project
3. Test standalone first
4. Then test via WPF launcher

**For Student (WPF):**
1. Edit files in `EduLog\UI\Pages\Student\`
2. Build WPF project
3. Test directly

### Updating Database Connection

**Windows Forms:** Update in `DBconnect.cs`
```csharp
private MySqlConnection connection = new MySqlConnection("YOUR_CONNECTION_STRING");
```

**WPF:** Update in `Database\DbConnection.cs`
```csharp
private static readonly string connectionString = "YOUR_CONNECTION_STRING";
```

## ?? Deployment

### Development Build
1. Build Windows Forms project (Debug)
2. Build WPF project (Debug)
3. Run from Visual Studio

### Production Build
1. Build Windows Forms project (Release)
2. Update path in `AdminDashboardLauncher.cs` to Release folder
3. Build WPF project (Release)
4. Distribute both executables together
5. Include MySQL connection configuration

---

**This hybrid architecture allows you to leverage the existing Windows Forms admin dashboard while providing a modern WPF experience for students!** ??

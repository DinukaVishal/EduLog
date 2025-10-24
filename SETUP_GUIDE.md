# EduLog - Quick Setup Guide

## ? Quick Start (5 Minutes)

### 1. Database Setup

**Option A: Using MySQL Workbench**
1. Open MySQL Workbench
2. Connect to your local MySQL server
3. File ? Open SQL Script ? Select `EduLog\Database\edulog_db.sql`
4. Click Execute (? icon)
5. Verify database `edulog_db` is created

**Option B: Using Command Line**
```bash
mysql -u root -p
# Enter your password
source D:/Project/EDUTEST/ChatGPT/EduLog/EduLog/Database/edulog_db.sql
```

### 2. Update Connection String

Open `EduLog\Database\DbConnection.cs` and update:

```csharp
private static readonly string connectionString = 
    "Server=localhost;Database=edulog_db;Uid=root;Pwd=YOUR_PASSWORD;";
```

Replace `YOUR_PASSWORD` with your MySQL password.

### 3. Run the Application

1. Open `EduLog.sln` in Visual Studio
2. Press **F5** to run
3. Login with default credentials

## ?? Test Accounts

### Teacher Login
- Username: `teacher1` or `teacher@edulog.com`
- Password: `password123`

### Student Login
- Username: `student1` or `student@edulog.com`
- Password: `password123`

## ? Verify Installation

After logging in:

**As Teacher:**
- ? See dashboard with statistics (1 student)
- ? Navigate to Attendance page (5 records)
- ? Navigate to Grades page (5 records)

**As Student:**
- ? See dashboard with attendance rate (80%)
- ? View attendance records (5 days)
- ? View grades (5 subjects)
- ? See performance analytics

## ?? Common Issues

### "Unable to connect to MySQL"
**Fix:** Ensure MySQL service is running
```bash
# Windows
net start MySQL80

# Or check Services (services.msc)
```

### "Database edulog_db does not exist"
**Fix:** Run the SQL script again
```sql
CREATE DATABASE IF NOT EXISTS edulog_db;
USE edulog_db;
-- Then run rest of script
```

### "Access denied for user 'root'"
**Fix:** Update connection string with correct password
```csharp
Pwd=your_actual_password;
```

## ?? Application Features Tour

### 1. Login Page
- Modern dark theme
- Role selection (Teacher/Student)
- Password visibility toggle
- Form validation

### 2. Teacher Dashboard
- **Dashboard**: Overview statistics
- **Attendance**: View/manage attendance
- **Grades**: View/manage grades
- **Reports**: Analytics (Coming soon)
- **Settings**: Preferences

### 3. Student Dashboard
- **Dashboard**: Personal statistics
- **My Attendance**: Attendance history
- **My Grades**: Grade records
- **Performance**: Detailed analytics
- **Settings**: Preferences

## ?? Next Steps

1. **Add More Students**
```sql
-- Add user
INSERT INTO users (username, email, password, role) 
VALUES ('student2', 'student2@edulog.com', 
'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student');

-- Add student profile
INSERT INTO students (user_id, first_name, last_name, student_code, class) 
VALUES (LAST_INSERT_ID(), 'Jane', 'Smith', 'STU002', 'Grade 10-A');
```

2. **Add Attendance Records**
```sql
INSERT INTO attendance (student_id, date, status, notes) 
VALUES (1, CURDATE(), 'Present', 'On time');
```

3. **Add Grades**
```sql
INSERT INTO grades (student_id, subject, grade, max_grade, exam_type, date) 
VALUES (1, 'Biology', 90.0, 100, 'Midterm', CURDATE());
```

## ?? Customization

### Change Color Theme
Edit `App.xaml`:
```xml
<SolidColorBrush x:Key="AccentOrange" Color="#YOUR_COLOR"/>
```

### Change Database Server
Edit `DbConnection.cs`:
```csharp
Server=your_server;Database=edulog_db;Uid=your_user;Pwd=your_pwd;
```

## ?? Sample Data Overview

**Default Database Contains:**
- 2 Users (1 Teacher, 1 Student)
- 1 Student Profile (John Doe)
- 5 Attendance Records (Last 5 days)
- 5 Grade Records (5 Different subjects)

## ?? Tips

1. **Password is:** `password123` for all default accounts
2. **Password Hash:** The SQL script uses pre-hashed passwords (SHA256)
3. **Role Selection:** Must match the user's actual role in database
4. **Session:** Logout to switch between accounts

## ?? Understanding the App

### Authentication Flow
```
Login Page ? AuthController ? Verify Credentials ? SessionManager ? Dashboard
```

### Navigation
```
Dashboard ? Sidebar ? Frame (Content Area) ? Pages
```

### Data Flow
```
Page ? Controller ? Database ? Models ? UI Update
```

## ?? Need Help?

1. Check README.md for detailed documentation
2. Review error messages in Visual Studio Output
3. Verify database connection with MySQL Workbench
4. Ensure all NuGet packages are restored

---

**Enjoy using EduLog! ??**

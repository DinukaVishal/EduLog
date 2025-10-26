# ?? **QUICK START - CORRECTED DATABASE**

## ? **30-Second Setup**

### **Step 1: Open MySQL**
```
Open MySQL Workbench ? Connect to localhost
```

### **Step 2: Drop Old Database (if exists)**
```sql
DROP DATABASE IF EXISTS edulog_db;
```

### **Step 3: Create Schema**
```
File ? Open SQL Script ? Select:
EduLog\Database\edulog_db.sql
Execute (?)
```

### **Step 4: Load Test Data**
```
File ? Open SQL Script ? Select:
EduLog\Database\test_data.sql
Execute (?)
```

### **Done! ?**

---

## ?? **Quick Login:**

```
Admin:    admin / admin123
Teacher:  TEA001 / password123
Student:  STU001 / password123
```

---

## ? **Verify:**

```sql
-- Should show 7 tables
SHOW TABLES;

-- Should show counts
SELECT 'Admins' as T, COUNT(*) FROM admins        -- 1
UNION ALL SELECT 'Teachers', COUNT(*) FROM teachers      -- 5
UNION ALL SELECT 'Students', COUNT(*) FROM students      -- 20
UNION ALL SELECT 'Courses', COUNT(*) FROM courses        -- 10
UNION ALL SELECT 'Enrollments', COUNT(*) FROM enrollments  -- 100+
UNION ALL SELECT 'Attendance', COUNT(*) FROM attendance   -- 70+
UNION ALL SELECT 'Grades', COUNT(*) FROM grades;     -- 30+
```

---

## ?? **Quick Test:**

### **Admin Test:**
```
1. Login: admin / admin123
2. View students (20 listed)
3. View teachers (5 listed)
4. View courses (10 listed)
? Works!
```

### **Teacher Test:**
```
1. Login: TEA001 / password123
2. Attendance ? Select "Mathematics"
3. See 15 enrolled students
4. View attendance history
? Works!
```

### **Student Test:**
```
1. Login: STU001 / password123
2. View My Courses (6 courses)
3. View My Grades (6 grades, A+ avg)
4. View My Attendance (95%)
? Works!
```

---

## ?? **What You Get:**

```
? 1 Admin
? 5 Teachers (2 courses each)
? 20 Students (4-6 courses each)
? 10 Courses (various subjects)
? 100+ Enrollments
? 70+ Attendance records (Dec-Jan)
? 30+ Grade records (A+ to C+)
```

---

## ?? **Key Differences:**

### **Table Structure:**
- ? `admins` table (not users)
- ? `teachers` has `password` field
- ? `students` has `password` field
- ? `grades` has `grade` + `marks` + `teacher_code`
- ? `enrollments` uses `enrolled_date`

### **Authentication:**
```csharp
// Admin
SELECT * FROM admins WHERE username = @username

// Teacher
SELECT * FROM teachers WHERE teacher_code = @code

// Student
SELECT * FROM students WHERE student_code = @code
```

---

## ?? **Pro Tips:**

- ? All passwords are: **password123**
- ? Password hash: `EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F`
- ? STU001 = Best student (A+ average)
- ? TEA001 = Teaches Math & History
- ? Use TEA001 for attendance testing

---

## ?? **Reset Data:**

```sql
SET FOREIGN_KEY_CHECKS = 0;
DELETE FROM grades;
DELETE FROM attendance;
DELETE FROM enrollments;
DELETE FROM courses;
DELETE FROM teachers;
DELETE FROM students;
DELETE FROM admins WHERE username != 'admin';
SET FOREIGN_KEY_CHECKS = 1;

-- Then run test_data.sql again
```

---

## ?? **Files:**

```
EduLog\Database\
??? edulog_db.sql   ? Schema (run first)
??? test_data.sql      ? Data (run second)
??? TEST_DATA_GUIDE.md ? Full documentation
```

---

**? SETUP TIME: 30 SECONDS!** ?  
**?? 200+ TEST RECORDS!** ??  
**?? READY TO TEST!** ??  

**Just run the 2 SQL files and you're done!** ??

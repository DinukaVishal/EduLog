# ?? **TEST DATA GUIDE - EDULOG (UPDATED)**

## ?? **Overview - Version 2.0**

The corrected `test_data.sql` file contains comprehensive test data matching your actual database structure:
- **1 Admin** (in admins table)
- **5 Teachers** (with password field)
- **20 Students** (with password field)
- **10 Courses** across various subjects
- **100+ Enrollments** (students enrolled in 4-6 courses each)
- **70+ Attendance records** (spanning 3 months)
- **30+ Grade records** (various courses)

## ? **Key Differences from Previous Version:**

### **Database Structure Changes:**
1. **Separate admins table** (not in users table)
2. **Teachers table** includes `password` field directly
3. **Students table** includes `password` field directly
4. **Grades table** has different structure:
   - Uses `grade` (letter grade) and `marks` (numerical)
   - Uses `teacher_code` instead of generic teacher reference
   - No `exam_type` field - one grade per student per course
5. **Enrollments table** has `enrolled_date` instead of `enrollment_date`

---

## ?? **File Location**

```
EduLog\Database\test_data.sql
EduLog\Database\edulog_db.sql (schema)
```

---

## ?? **How to Load Test Data**

### **Step 1: Create Database Schema**

```sql
-- In MySQL Workbench or command line
source D:/Project/EDUTEST/ChatGPT/EduLog/EduLog/Database/edulog_db.sql;
```

### **Step 2: Load Test Data**

```sql
-- Then load test data
source D:/Project/EDUTEST/ChatGPT/EduLog/EduLog/Database/test_data.sql;
```

### **Quick Method (MySQL Workbench):**
1. Open MySQL Workbench
2. Connect to your local server
3. File ? Open SQL Script ? Select `edulog_db.sql`
4. Execute (?)
5. File ? Open SQL Script ? Select `test_data.sql`
6. Execute (?)
7. Done!

---

## ?? **Default Login Credentials**

### **Admin Account:**
```
Username: admin
Password: admin123
Access: Full system control
```

### **Teacher Accounts:**
```
TEA001 / password123 - John Smith (Mathematics, History)
TEA002 / password123 - Sarah Johnson (Physics, Computer Science)
TEA003 / password123 - Michael Brown (Chemistry, Art & Design)
TEA004 / password123 - Emily Davis (Biology, Physical Education)
TEA005 / password123 - David Wilson (English Literature, Music)
```

### **Student Accounts:**
```
STU001 / password123 - Alice Anderson (Excellent - 95.5% avg)
STU002 / password123 - Bob Martinez (Good - 84% avg)
STU003 / password123 - Charlie Garcia (Average - 75% avg)
STU004 / password123 - Diana Rodriguez (Excellent - 90% avg)
STU005 / password123 - Emma Lopez (Good - 82% avg)
... (STU006 to STU020 also available)
```

**Password Hash (SHA-256):** `EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F`

---

## ?? **Data Summary**

### **Admins Table (1 record):**
- Admin account with full system access

### **Teachers Table (5 records):**
| Code | Name | Email | Courses |
|------|------|-------|---------|
| TEA001 | John Smith | john.smith@edulog.com | Math, History |
| TEA002 | Sarah Johnson | sarah.johnson@edulog.com | Physics, CS |
| TEA003 | Michael Brown | michael.brown@edulog.com | Chemistry, Art |
| TEA004 | Emily Davis | emily.davis@edulog.com | Biology, PE |
| TEA005 | David Wilson | david.wilson@edulog.com | English, Music |

### **Students Table (20 records):**
| Code | Name | Gender | Courses |
|------|------|--------|---------|
| STU001 | Alice Anderson | Female | 6 courses |
| STU002 | Bob Martinez | Male | 5 courses |
| STU003 | Charlie Garcia | Male | 5 courses |
| STU004 | Diana Rodriguez | Female | 6 courses |
| ... | ... | ... | ... |
| STU020 | Tina Allen | Female | 5 courses |

### **Courses Table (10 records):**
| Code | Course Name | Hours | Teacher |
|------|-------------|-------|---------|
| CU001 | Mathematics | 120 | TEA001 |
| CU002 | Physics | 100 | TEA002 |
| CU003 | Chemistry | 100 | TEA003 |
| CU004 | Biology | 90 | TEA004 |
| CU005 | English Literature | 80 | TEA005 |
| CU006 | History | 70 | TEA001 |
| CU007 | Computer Science | 110 | TEA002 |
| CU008 | Art & Design | 60 | TEA003 |
| CU009 | Physical Education | 50 | TEA004 |
| CU010 | Music | 60 | TEA005 |

### **Enrollments (100+ records):**
- Each student enrolled in 4-6 courses
- All enrollments have status 'active'
- Uses `enrolled_date` timestamp

### **Attendance Records (70+ records):**
- Date range: December 2024 - January 2025
- Various attendance patterns (present/absent)
- Covers multiple courses and dates
- Uses `is_present` (tinyint 0/1)

### **Grades (30+ records):**
- One grade per student per course
- Letter grades: A+, A, A-, B+, B, B-, C+, C
- Marks range: 73.50 - 97.00
- Each grade linked to teacher who assigned it

---

## ?? **Verification Queries**

After loading data, run these queries to verify:

### **Check Total Records:**
```sql
SELECT 'Admins' as Table_Name, COUNT(*) as Count FROM admins
UNION ALL
SELECT 'Teachers', COUNT(*) FROM teachers
UNION ALL
SELECT 'Students', COUNT(*) FROM students
UNION ALL
SELECT 'Courses', COUNT(*) FROM courses
UNION ALL
SELECT 'Enrollments', COUNT(*) FROM enrollments
UNION ALL
SELECT 'Attendance', COUNT(*) FROM attendance
UNION ALL
SELECT 'Grades', COUNT(*) FROM grades;
```

**Expected Results:**
```
Admins: 1
Teachers: 5
Students: 20
Courses: 10
Enrollments: 100+
Attendance: 70+
Grades: 30+
```

### **Check Student Enrollments:**
```sql
SELECT s.student_code, s.first_name, s.last_name, COUNT(e.course_code) as enrolled_courses
FROM students s
LEFT JOIN enrollments e ON s.student_code = e.student_code
GROUP BY s.student_code
ORDER BY enrolled_courses DESC;
```

### **Check Grades with Teacher:**
```sql
SELECT s.first_name, s.last_name, c.course_name, g.grade, g.marks, 
       CONCAT(t.first_name, ' ', t.last_name) as teacher
FROM grades g
JOIN students s ON g.student_code = s.student_code
JOIN courses c ON g.course_code = c.course_code
JOIN teachers t ON g.teacher_code = t.teacher_code
ORDER BY s.student_code, c.course_name;
```

### **Check Attendance Records:**
```sql
SELECT DATE(attendance_date) as date, 
     c.course_name,
       COUNT(*) as total_records,
       SUM(CASE WHEN is_present = 1 THEN 1 ELSE 0 END) as present,
       SUM(CASE WHEN is_present = 0 THEN 1 ELSE 0 END) as absent
FROM attendance a
JOIN courses c ON a.course_code = c.course_code
GROUP BY DATE(attendance_date), c.course_code
ORDER BY date DESC;
```

---

## ?? **Testing Scenarios**

### **Scenario 1: Teacher Marking Attendance**

**Login as:** TEA001 (password123)

**Test:**
1. Go to Attendance page
2. Select course: "Mathematics"
3. Select date: Today
4. Click "Load Students"
5. Mark attendance for students (STU001-STU005 enrolled)
6. Save attendance

**Expected Students in Math:**
- STU001, STU002, STU003, STU004, STU005, STU007, STU008, STU009, STU011, STU012, STU013, STU015, STU017, STU018, STU020

---

### **Scenario 2: Teacher Managing Grades**

**Login as:** TEA002 (password123)

**Test:**
1. Go to Grades page
2. Select course: "Physics"
3. View existing grades for STU001 (A - 93.00), STU002 (B- - 78.50), STU004 (B+ - 87.00)
4. Add new grade
5. Edit existing grade

---

### **Scenario 3: Student Viewing Performance**

**Login as:** STU001 (password123)

**Test:**
1. View Dashboard
2. Check attendance rate (~95%)
3. View My Attendance page
4. View My Grades page:
   - Math: A+ (95.50)
   - Physics: A (93.00)
   - Chemistry: A (94.00)
   - English: A (94.00)
- CS: A+ (97.00)
   - Music: A (93.00)
5. Check Performance analytics

---

## ?? **Grade Distribution:**

```
A+ grades: 10%
A grades: 25%
A- grades: 15%
B+ grades: 20%
B grades: 15%
B- grades: 10%
C+ grades: 5%
```

---

## ?? **Student Performance Profiles:**

### **Top Performers:**
- **STU001 (Alice Anderson)** - 94.7% average
  - Math: A+ (95.50)
  - Physics: A (93.00)
  - Chemistry: A (94.00)
  - English: A (94.00)
  - CS: A+ (97.00)
  - Music: A (93.00)

- **STU004 (Diana Rodriguez)** - 89.2% average
  - Math: A- (90.00)
  - Physics: B+ (87.00)
  - Biology: A- (91.00)
  - English: B+ (89.00)
  - History: A- (91.00)
  - Music: B (85.00)

### **Average Performers:**
- **STU002 (Bob Martinez)** - 83.3% average
  - Math: B+ (87.00)
  - Physics: B- (78.50)
  - Biology: B (84.00)
  - History: B- (79.00)
  - PE: B+ (88.00)

- **STU003 (Charlie Garcia)** - 79.6% average
  - Math: C+ (73.50)
  - Chemistry: C+ (74.00)
  - English: B- (79.00)
  - CS: B (84.00)
  - Art: B+ (87.00)

---

## ? **Checklist After Loading**

- [ ] Admins table has 1 record
- [ ] Teachers table has 5 records with passwords
- [ ] Students table has 20 records with passwords
- [ ] Courses table has 10 records
- [ ] 100+ enrollments exist
- [ ] 70+ attendance records exist
- [ ] 30+ grade records exist
- [ ] Can login as admin
- [ ] Can login as any teacher
- [ ] Can login as any student
- [ ] All features work with data
- [ ] Reports generate correctly
- [ ] PDF export works

---

## ?? **Resetting Test Data**

If you need to reset and reload:

```sql
-- Method 1: Delete all data
SET FOREIGN_KEY_CHECKS = 0;
DELETE FROM grades;
DELETE FROM attendance;
DELETE FROM enrollments;
DELETE FROM courses;
DELETE FROM teachers;
DELETE FROM students;
DELETE FROM admins WHERE username != 'admin';
SET FOREIGN_KEY_CHECKS = 1;

-- Then reload test_data.sql

-- Method 2: Drop and recreate database
DROP DATABASE edulog_db;
-- Then run edulog_db.sql and test_data.sql
```

---

## ?? **Important Notes:**

1. **Password Field:** Students and teachers now have `password` field directly in their tables
2. **No Users Table:** Authentication uses separate admins, teachers, students tables
3. **Grade Structure:** One grade per student per course (no exam_type)
4. **Enrollment Date:** Field is `enrolled_date` not `enrollment_date`
5. **All passwords:** SHA-256 hash of "password123"

---

**?? CORRECTED TEST DATA IS READY!** ?  
**?? MATCHES YOUR ACTUAL DATABASE STRUCTURE!** ??  
**?? LOAD AND START TESTING!** ??

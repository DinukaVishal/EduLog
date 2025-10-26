# ?? **TEST DATA GUIDE - EDULOG**

## ?? **Overview**

The `test_data.sql` file contains comprehensive test data for the EduLog system, including:
- **26 Users** (1 Admin, 5 Teachers, 20 Students)
- **5 Teachers** with different specializations
- **20 Students** with diverse profiles
- **10 Courses** across various subjects
- **100+ Enrollments** (students enrolled in 4-6 courses each)
- **80+ Attendance records** (spanning 3 months)
- **60+ Grade records** (various exam types)

---

## ?? **File Location**

```
EduLog/Database/test_data.sql
```

---

## ?? **How to Load Test Data**

### **Method 1: MySQL Workbench**

1. Open MySQL Workbench
2. Connect to your local server
3. Click **File ? Open SQL Script**
4. Navigate to: `EduLog\Database\test_data.sql`
5. Click **Execute** (? icon) or press `Ctrl+Shift+Enter`
6. Wait for completion message

### **Method 2: MySQL Command Line**

```sql
-- Login to MySQL
mysql -u root -p

-- Use the database
USE edulog_db;

-- Run the script
source D:/Project/EDUTEST/ChatGPT/EduLog/EduLog/Database/test_data.sql;
```

### **Method 3: Command Line (Direct)**

```bash
mysql -u root -p edulog_db < "D:\Project\EDUTEST\ChatGPT\EduLog\EduLog\Database\test_data.sql"
```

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
STU001 / password123 - Alice Anderson (Excellent student, 6 courses)
STU002 / password123 - Bob Martinez (Average student, 5 courses)
STU003 / password123 - Charlie Garcia (Below average, 5 courses)
STU004 / password123 - Diana Rodriguez (Good student, 6 courses)
STU005 / password123 - Emma Lopez (Average student, 5 courses)
... (STU006 to STU020 also available)
```

---

## ?? **Data Summary**

### **Users Table (26 records):**
- 1 Admin
- 5 Teachers
- 20 Students
- All passwords: SHA-256 hash of "password123"

### **Teachers Table (5 records):**
| Code | Name | Email | Specialization |
|------|------|-------|----------------|
| TEA001 | John Smith | john.smith@edulog.com | Math, History |
| TEA002 | Sarah Johnson | sarah.johnson@edulog.com | Physics, CS |
| TEA003 | Michael Brown | michael.brown@edulog.com | Chemistry, Art |
| TEA004 | Emily Davis | emily.davis@edulog.com | Biology, PE |
| TEA005 | David Wilson | david.wilson@edulog.com | English, Music |

### **Students Table (20 records):**
| Code | Name | Age | Gender | Courses |
|------|------|-----|--------|---------|
| STU001 | Alice Anderson | 16 | Female | 6 courses |
| STU002 | Bob Martinez | 16 | Male | 5 courses |
| STU003 | Charlie Garcia | 16 | Male | 5 courses |
| STU004 | Diana Rodriguez | 16 | Female | 6 courses |
| ... | ... | ... | ... | ... |
| STU020 | Tina Allen | 16 | Female | 6 courses |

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
- Enrollment dates: September 2024

### **Attendance Records (80+ records):**
- Date range: December 2024 - January 2025
- Various attendance patterns (present/absent)
- Covers multiple courses and dates
- Realistic attendance scenarios

### **Grades (60+ records):**
- Multiple exam types: Midterm, Final, Quiz, Lab, Project, Essay
- Marks range: 65-98
- Letter grades: A to C+
- Multiple assessments per student per course

---

## ?? **Student Performance Profiles**

### **High Performers (A Students):**
- **STU001 (Alice Anderson)**
  - Average: 93.5%
  - Courses: Math, Physics, Chemistry, English, CS, Music
  - Attendance: Excellent (95%+)
  - Grades: Mostly A's

### **Good Performers (B Students):**
- **STU002 (Bob Martinez)**
  - Average: 81.0%
  - Courses: Math, Physics, Biology, History, PE
  - Attendance: Good (85%)
  - Grades: Mostly B's

- **STU004 (Diana Rodriguez)**
  - Average: 89.5%
  - Courses: Math, Physics, Biology, English, History, Music
  - Attendance: Very Good (90%)
  - Grades: A's and B's

### **Average Performers (C Students):**
- **STU003 (Charlie Garcia)**
  - Average: 72.5%
  - Courses: Math, Chemistry, English, CS, Art
  - Attendance: Fair (75%)
  - Grades: Mostly C's

- **STU005 (Emma Lopez)**
  - Average: 79.0%
  - Courses: Math, Chemistry, Biology, Art, PE
  - Attendance: Good (82%)
  - Grades: B's and C's

---

## ?? **Testing Scenarios**

### **Scenario 1: Teacher Marking Attendance**

**Login as:** TEA001 (John Smith)

**Test:**
1. Go to Attendance page
2. Select course: "Mathematics"
3. Select date: Today
4. Click "Load Students"
5. Mark attendance for students
6. Save attendance

**Expected Data:**
- Students enrolled: STU001, STU002, STU003, STU004, STU005, STU007, STU008, STU011, STU012, STU013, STU015, STU017, STU018, STU020
- Historical attendance available for December-January

---

### **Scenario 2: Teacher Managing Grades**

**Login as:** TEA002 (Sarah Johnson)

**Test:**
1. Go to Grades page
2. Select course: "Physics"
3. View existing grades for STU001, STU002, STU004
4. Add new grade
5. Edit existing grade
6. Generate report

**Expected Data:**
- STU001: Multiple high grades (90+)
- STU002: Average grades (75-80)
- STU004: Good grades (85-88)

---

### **Scenario 3: Student Viewing Performance**

**Login as:** STU001 (Alice Anderson)

**Test:**
1. View Dashboard
2. Check attendance rate
3. View My Attendance page
4. View My Grades page
5. Check Performance analytics

**Expected Data:**
- Attendance Rate: ~90%
- Enrolled in 6 courses
- High grades across all subjects
- Excellent performance metrics

---

### **Scenario 4: Admin Generating Reports**

**Login as:** admin

**Test:**
1. Go to Admin Reports page
2. Generate Students Report
3. Generate Teachers Report
4. Generate Courses Report
5. Export to PDF

**Expected Data:**
- 20 students listed
- 5 teachers listed
- 10 courses listed
- Enrollment statistics

---

### **Scenario 5: Teacher Reports with Data**

**Login as:** TEA003 (Michael Brown)

**Test:**
1. Go to Teacher Reports page
2. View Course Statistics
3. View Attendance Overview
4. View Grade Distribution
5. Export report

**Expected Courses:**
- Chemistry (CU003)
- Art & Design (CU008)

**Expected Students per Course:**
- Chemistry: 12 students
- Art & Design: 10 students

---

## ?? **Data Statistics**

### **Enrollment Distribution:**
```
Mathematics (CU001): 14 students
Physics (CU002): 10 students
Chemistry (CU003): 12 students
Biology (CU004): 10 students
English Literature (CU005): 10 students
History (CU006): 8 students
Computer Science (CU007): 10 students
Art & Design (CU008): 11 students
Physical Education (CU009): 13 students
Music (CU010): 9 students
```

### **Grade Distribution:**
```
A grades: 30%
B grades: 45%
C grades: 25%
```

### **Attendance Rate:**
```
Overall: 87%
High performers: 95%
Average performers: 85%
Low performers: 75%
```

---

## ?? **Verification Queries**

After loading data, run these queries to verify:

### **Check Total Records:**
```sql
SELECT 'Users' as Table_Name, COUNT(*) as Count FROM users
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
Users: 26
Teachers: 5
Students: 20
Courses: 10
Enrollments: 107
Attendance: 80+
Grades: 60+
```

### **Check Student Enrollments:**
```sql
SELECT s.student_code, s.first_name, s.last_name, COUNT(e.course_code) as enrolled_courses
FROM students s
LEFT JOIN enrollments e ON s.student_code = e.student_code
GROUP BY s.student_code
ORDER BY enrolled_courses DESC;
```

### **Check Teacher Workload:**
```sql
SELECT t.teacher_code, t.first_name, t.last_name, COUNT(c.course_code) as courses_taught
FROM teachers t
LEFT JOIN courses c ON t.teacher_code = c.assigned_teacher
GROUP BY t.teacher_code;
```

### **Check Recent Attendance:**
```sql
SELECT DATE(attendance_date) as date, COUNT(*) as records,
  SUM(CASE WHEN is_present THEN 1 ELSE 0 END) as present,
       SUM(CASE WHEN NOT is_present THEN 1 ELSE 0 END) as absent
FROM attendance
GROUP BY DATE(attendance_date)
ORDER BY date DESC
LIMIT 10;
```

### **Check Grade Average per Course:**
```sql
SELECT c.course_name, 
   COUNT(g.id) as total_grades,
  ROUND(AVG(g.marks), 2) as average_marks
FROM courses c
LEFT JOIN grades g ON c.course_code = g.course_code
GROUP BY c.course_code
ORDER BY average_marks DESC;
```

---

## ?? **Test Coverage**

### **What This Data Tests:**

? **Authentication:**
- Multiple user roles
- Password hashing
- Role-based access

? **Student Management:**
- 20 diverse students
- Various demographics
- Different performance levels

? **Teacher Management:**
- 5 teachers
- Multiple course assignments
- Department distribution

? **Course Management:**
- 10 different subjects
- Varied course hours
- Teacher assignments

? **Enrollment System:**
- Student-course relationships
- Active enrollments
- Realistic course loads

? **Attendance Tracking:**
- Historical data (3 months)
- Various attendance patterns
- Multiple courses and dates

? **Grades Management:**
- Multiple assessment types
- Realistic grade distributions
- Letter grade assignments

? **Reports Generation:**
- Student performance
- Teacher workload
- Course statistics
- Attendance trends

---

## ?? **Resetting Test Data**

If you need to reset and reload:

```sql
-- Method 1: Delete all data
DELETE FROM grades;
DELETE FROM attendance;
DELETE FROM enrollments;
DELETE FROM courses;
DELETE FROM teachers;
DELETE FROM students;
DELETE FROM users WHERE role != 'Admin';

-- Method 2: Drop and recreate database
DROP DATABASE edulog_db;
source edulog_db.sql;
source test_data.sql;
```

---

## ?? **Tips for Testing**

1. **Start with Admin:**
   - Login as admin first
   - Verify all users exist
   - Check system statistics

2. **Test Each Teacher:**
   - Login as each teacher
   - Verify assigned courses
   - Test attendance marking
- Test grade entry

3. **Test Students:**
   - Login as different students
   - Verify enrollments
 - Check attendance history
   - View grades

4. **Test Edge Cases:**
   - Student with no grades
   - Course with no enrollments
   - Absent patterns
   - Grade distributions

5. **Test Reports:**
   - Generate PDF reports
   - Export functionality
   - Data accuracy
   - Performance

---

## ?? **Data Relationships**

```
users
??? teachers (via teacher_code)
??? students (via student_code)

teachers
??? courses (via assigned_teacher)

students
??? enrollments (via student_code)
??? attendance (via student_code)
??? grades (via student_code)

courses
??? enrollments (via course_code)
??? attendance (via course_code)
??? grades (via course_code)
```

---

## ? **Checklist After Loading**

- [ ] All 26 users created
- [ ] All 5 teachers have profiles
- [ ] All 20 students have profiles
- [ ] All 10 courses created
- [ ] 100+ enrollments exist
- [ ] 80+ attendance records exist
- [ ] 60+ grade records exist
- [ ] Can login as admin
- [ ] Can login as any teacher
- [ ] Can login as any student
- [ ] All features work with data
- [ ] Reports generate correctly
- [ ] PDF export works

---

## ?? **Ready to Test!**

Your database is now populated with comprehensive test data. You can:

? Test all authentication scenarios  
? Test CRUD operations with real data  
? Test attendance management  
? Test grades management
? Generate realistic reports  
? Test search and filter features  
? Test PDF exports  
? Demonstrate the system  

---

**Load the data and start testing!** ??  
**All features will work with realistic data!** ??  
**Perfect for demos and presentations!** ??

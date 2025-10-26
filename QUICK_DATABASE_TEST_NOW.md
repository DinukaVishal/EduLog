# ?? **QUICK DATABASE TEST - RUN THIS NOW!**

## ? **Test Student Data**

Open MySQL Workbench and run these queries **right now**:

### **1. Check if STU001 exists:**
```sql
SELECT * FROM students WHERE student_code = 'STU001';
```

**Expected:** 1 row with Alice Anderson

---

### **2. Check STU001 enrollments:**
```sql
SELECT * FROM enrollments 
WHERE student_code = 'STU001' AND status = 'active';
```

**Expected:** 6 rows (6 courses)

---

### **3. Check STU001 grades:**
```sql
SELECT * FROM grades 
WHERE student_code = 'STU001';
```

**Expected:** 6 rows

---

### **4. Check STU001 attendance:**
```sql
SELECT * FROM attendance 
WHERE student_code = 'STU001';
```

**Expected:** 20+ rows

---

### **5. Test the ACTUAL query used by the app:**
```sql
-- This is what GetStudentGrades() runs:
SELECT g.id, g.student_code, g.course_code, g.teacher_code, 
    g.grade, g.marks,
    c.course_name,
    CONCAT(t.first_name, ' ', t.last_name) as teacher_name
FROM grades g
JOIN courses c ON g.course_code = c.course_code
JOIN teachers t ON g.teacher_code = t.teacher_code
INNER JOIN enrollments e ON g.course_code = e.course_code
    AND g.student_code = e.student_code
WHERE g.student_code = 'STU001'
AND e.status = 'active'
ORDER BY g.created_at DESC;
```

**Expected:** 6 rows with all course names and teacher names

---

### **6. Test attendance query:**
```sql
-- This is what GetStudentAttendance() runs:
SELECT a.id, a.student_code, a.course_code, a.is_present, a.attendance_date,
    c.course_name
FROM attendance a
JOIN courses c ON a.course_code = c.course_code
INNER JOIN enrollments e ON a.course_code = e.course_code
    AND a.student_code = e.student_code
WHERE a.student_code = 'STU001'
AND e.status = 'active'
ORDER BY a.attendance_date DESC;
```

**Expected:** 20+ rows

---

### **7. Test enrollments query:**
```sql
-- This is what GetEnrolledCourses() runs:
SELECT 
    e.id,
    e.student_code,
    e.course_code,
    c.course_name,
    CONCAT(t.first_name, ' ', t.last_name) AS teacher_name,
    t.email AS teacher_email,
    e.status,
    e.enrolled_date
FROM enrollments e
JOIN courses c ON e.course_code = c.course_code
JOIN teachers t ON c.assigned_teacher = t.teacher_code
WHERE e.student_code = 'STU001'
AND e.status = 'active'
ORDER BY e.enrolled_date DESC;
```

**Expected:** 6 rows

---

## ? **What Results Did You Get?**

Please tell me:
1. Did query #1 return Alice Anderson? **YES / NO**
2. Did query #2 return 6 rows? **YES / NO**  
3. Did query #3 return 6 rows? **YES / NO**
4. Did query #4 return 20+ rows? **YES / NO**
5. Did query #5 return 6 rows? **YES / NO**
6. Did query #6 return 20+ rows? **YES / NO**
7. Did query #7 return 6 rows? **YES / NO**

---

## ?? **If ANY query returns 0 rows:**

The problem is **DATABASE DATA**, not code!

Run this to re-populate:
```sql
DELETE FROM grades;
DELETE FROM attendance;
DELETE FROM enrollments;
DELETE FROM courses;
DELETE FROM teachers;
DELETE FROM students;

-- Then run test_data.sql again!
source D:/Project/EDUTEST/ChatGPT/EduLog/EduLog/Database/test_data.sql;
```

---

## ? **If ALL queries return data:**

The problem is **CHARACTER ENCODING** or **CONNECTION STRING**!

Tell me exact error message from Visual Studio Output window when you login as STU001!

---

**RUN THESE QUERIES NOW AND TELL ME RESULTS!** ??

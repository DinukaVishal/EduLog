# ?? **QUICK START - TEST DATA**

## ? **Load Test Data in 30 Seconds**

### **Step 1: Open MySQL Workbench**
```
Open MySQL Workbench ? Connect to localhost
```

### **Step 2: Load Script**
```
File ? Open SQL Script ? Select:
EduLog\Database\test_data.sql
```

### **Step 3: Execute**
```
Click Execute (?) or press Ctrl+Shift+Enter
Wait 10 seconds ? Done!
```

---

## ?? **Quick Login Guide**

### **Admin:**
```
Username: admin
Password: admin123
```

### **Teachers (5):**
```
TEA001 / password123 - John Smith (Math, History)
TEA002 / password123 - Sarah Johnson (Physics, CS)
TEA003 / password123 - Michael Brown (Chemistry, Art)
TEA004 / password123 - Emily Davis (Biology, PE)
TEA005 / password123 - David Wilson (English, Music)
```

### **Students (20):**
```
STU001 / password123 - Alice (Excellent - A's)
STU002 / password123 - Bob (Good - B's)
STU003 / password123 - Charlie (Average - C's)
STU004 / password123 - Diana (Good - A's & B's)
STU005 / password123 - Emma (Average - B's & C's)
... (STU006 to STU020 also available)
```

---

## ?? **What You Get:**

```
? 26 Users (1 Admin, 5 Teachers, 20 Students)
? 10 Courses (Math, Physics, Chemistry, etc.)
? 107 Enrollments
? 80+ Attendance Records
? 60+ Grade Records
```

---

## ?? **Quick Test:**

### **1. Login as Teacher (30 sec)**
```
1. Login: TEA001 / password123
2. Go to: Attendance page
3. Select: Mathematics
4. See: 14 enrolled students
5. View: Historical attendance data
```

### **2. Login as Student (30 sec)**
```
1. Login: STU001 / password123
2. View: Dashboard
3. See: 6 enrolled courses
4. Check: 95% attendance rate
5. View: Excellent grades (A's)
```

### **3. Login as Admin (30 sec)**
```
1. Login: admin / admin123
2. Go to: Reports
3. Generate: Students Report
4. See: 20 students listed
5. Export: PDF
```

---

## ? **Verify Data Loaded:**

```sql
SELECT COUNT(*) FROM users; -- Should be 26
SELECT COUNT(*) FROM students; -- Should be 20
SELECT COUNT(*) FROM teachers; -- Should be 5
SELECT COUNT(*) FROM courses; -- Should be 10
SELECT COUNT(*) FROM enrollments; -- Should be 107
SELECT COUNT(*) FROM attendance; -- Should be 80+
SELECT COUNT(*) FROM grades; -- Should be 60+
```

---

## ?? **Quick Reference:**

### **Files:**
- `test_data.sql` - The actual data
- `TEST_DATA_GUIDE.md` - Complete guide

### **Location:**
```
EduLog\Database\test_data.sql
```

### **Password (All Users):**
```
password123
```

### **Password Hash (SHA-256):**
```
EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F
```

---

## ?? **Best Test Scenarios:**

1. **Teacher Attendance:** TEA001 + Mathematics
2. **Student Performance:** STU001 (High achiever)
3. **Admin Reports:** Generate all reports
4. **PDF Export:** Test with loaded data
5. **Search Features:** Filter by various criteria

---

## ?? **Pro Tips:**

- ? Load data AFTER schema is created
- ? Use TEA001 for most teacher testing
- ? Use STU001 for best student experience
- ? Use STU003 for average performance
- ? Admin has access to everything

---

## ?? **Reset Data:**

```sql
DELETE FROM grades;
DELETE FROM attendance;
DELETE FROM enrollments;
DELETE FROM courses;
DELETE FROM teachers;
DELETE FROM students;
DELETE FROM users WHERE role != 'Admin';

-- Then reload test_data.sql
```

---

**? THAT'S IT!** ??  
**Load ? Login ? Test ? Done!** ?  
**All features work with real data!** ??

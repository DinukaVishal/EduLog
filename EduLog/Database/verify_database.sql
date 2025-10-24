-- EduLog Database Verification Script
-- Run this script to verify your database setup

-- 1. Check if database exists
SHOW DATABASES LIKE 'edulog_db';

-- 2. Use the database
USE edulog_db;

-- 3. Check all tables exist
SHOW TABLES;

-- 4. Verify users table
SELECT COUNT(*) as total_users FROM users;
SELECT username, email, role FROM users;

-- 5. Verify students table
SELECT COUNT(*) as total_students FROM students;
SELECT s.id, s.first_name, s.last_name, s.student_code, s.class, u.username 
FROM students s 
INNER JOIN users u ON s.user_id = u.id;

-- 6. Verify attendance table
SELECT COUNT(*) as total_attendance FROM attendance;
SELECT a.date, a.status, a.notes, 
       CONCAT(s.first_name, ' ', s.last_name) as student_name
FROM attendance a
INNER JOIN students s ON a.student_id = s.id
ORDER BY a.date DESC
LIMIT 10;

-- 7. Verify grades table
SELECT COUNT(*) as total_grades FROM grades;
SELECT g.subject, g.grade, g.max_grade, g.exam_type, g.date,
 CONCAT(s.first_name, ' ', s.last_name) as student_name
FROM grades g
INNER JOIN students s ON g.student_id = s.id
ORDER BY g.date DESC
LIMIT 10;

-- 8. Calculate attendance statistics
SELECT 
    s.first_name,
  s.last_name,
    COUNT(*) as total_days,
    SUM(CASE WHEN a.status = 'Present' THEN 1 ELSE 0 END) as present_days,
    SUM(CASE WHEN a.status = 'Absent' THEN 1 ELSE 0 END) as absent_days,
    ROUND((SUM(CASE WHEN a.status = 'Present' THEN 1 ELSE 0 END) / COUNT(*)) * 100, 2) as attendance_rate
FROM students s
LEFT JOIN attendance a ON s.id = a.student_id
GROUP BY s.id, s.first_name, s.last_name;

-- 9. Calculate grade statistics
SELECT 
    s.first_name,
 s.last_name,
    COUNT(*) as total_grades,
    ROUND(AVG((g.grade / g.max_grade) * 100), 2) as average_percentage,
ROUND(MAX((g.grade / g.max_grade) * 100), 2) as highest_percentage,
    ROUND(MIN((g.grade / g.max_grade) * 100), 2) as lowest_percentage
FROM students s
LEFT JOIN grades g ON s.id = g.student_id
GROUP BY s.id, s.first_name, s.last_name;

-- 10. Test login credentials (password hashes)
-- Password: password123
-- Expected Hash: EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F
SELECT 
    username,
    email,
    role,
    CASE 
        WHEN password = 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F' 
        THEN 'Valid (password123)' 
     ELSE 'Invalid Hash' 
    END as password_status
FROM users;

-- Expected Results:
-- ? edulog_db database exists
-- ? 4 tables: users, students, attendance, grades
-- ? 2 users (1 teacher, 1 student)
-- ? 1 student profile
-- ? 5 attendance records
-- ? 5 grade records
-- ? All passwords hash correctly
-- ? Attendance rate: 80%
-- ? Average grade: ~85%

-- If any of these fail, re-run the edulog_db.sql script

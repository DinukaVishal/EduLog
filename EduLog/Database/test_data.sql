-- =============================================
-- EduLog Test Data Script (FIXED FOR STUDENT DASHBOARD)
-- Version: 2.1
-- Generated: January 27, 2025
-- Purpose: Complete test data with proper enrollments
-- =============================================

USE edulog_db;

-- Disable foreign key checks temporarily
SET FOREIGN_KEY_CHECKS = 0;

-- =============================================
-- CLEAR EXISTING DATA (OPTIONAL - UNCOMMENT TO USE)
-- =============================================

DELETE FROM grades;
DELETE FROM attendance;
DELETE FROM enrollments;
DELETE FROM courses;
DELETE FROM teachers;
DELETE FROM students;
-- Don't delete admin

-- =============================================
-- SECTION 1: TEACHERS (5 teachers)
-- =============================================

INSERT INTO `teachers` (`teacher_code`, `password`, `first_name`, `last_name`, `email`, `gender`, `phone`, `created_at`, `updated_at`) VALUES
('TEA001', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'John', 'Smith', 'john.smith@edulog.com', 'Male', '555-1001', NOW(), NOW()),
('TEA002', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Sarah', 'Johnson', 'sarah.johnson@edulog.com', 'Female', '555-1002', NOW(), NOW()),
('TEA003', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Michael', 'Brown', 'michael.brown@edulog.com', 'Male', '555-1003', NOW(), NOW()),
('TEA004', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Emily', 'Davis', 'emily.davis@edulog.com', 'Female', '555-1004', NOW(), NOW()),
('TEA005', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'David', 'Wilson', 'david.wilson@edulog.com', 'Male', '555-1005', NOW(), NOW());

-- =============================================
-- SECTION 2: STUDENTS (20 students)
-- =============================================

INSERT INTO `students` (`student_code`, `password`, `first_name`, `last_name`, `gender`, `address`, `phone`, `created_at`, `updated_at`) VALUES
('STU001', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Alice', 'Anderson', 'Female', '123 Maple Street, Springfield', '555-2001', NOW(), NOW()),
('STU002', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Bob', 'Martinez', 'Male', '456 Oak Avenue, Springfield', '555-2002', NOW(), NOW()),
('STU003', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Charlie', 'Garcia', 'Male', '789 Pine Road, Springfield', '555-2003', NOW(), NOW()),
('STU004', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Diana', 'Rodriguez', 'Female', '321 Elm Street, Springfield', '555-2004', NOW(), NOW()),
('STU005', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Emma', 'Lopez', 'Female', '654 Birch Lane, Springfield', '555-2005', NOW(), NOW()),
('STU006', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Frank', 'Hernandez', 'Male', '987 Cedar Drive, Springfield', '555-2006', NOW(), NOW()),
('STU007', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Grace', 'Gonzalez', 'Female', '147 Willow Court, Springfield', '555-2007', NOW(), NOW()),
('STU008', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Henry', 'Wilson', 'Male', '258 Spruce Way, Springfield', '555-2008', NOW(), NOW()),
('STU009', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Iris', 'Moore', 'Female', '369 Ash Boulevard, Springfield', '555-2009', NOW(), NOW()),
('STU010', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Jack', 'Taylor', 'Male', '741 Poplar Street, Springfield', '555-2010', NOW(), NOW()),
('STU011', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Kate', 'Thomas', 'Female', '852 Hickory Avenue, Springfield', '555-2011', NOW(), NOW()),
('STU012', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Liam', 'Jackson', 'Male', '963 Walnut Road, Springfield', '555-2012', NOW(), NOW()),
('STU013', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Mia', 'White', 'Female', '159 Magnolia Lane, Springfield', '555-2013', NOW(), NOW()),
('STU014', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Noah', 'Harris', 'Male', '357 Sycamore Drive, Springfield', '555-2014', NOW(), NOW()),
('STU015', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Olivia', 'Martin', 'Female', '486 Dogwood Court, Springfield', '555-2015', NOW(), NOW()),
('STU016', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Paul', 'Thompson', 'Male', '753 Redwood Way, Springfield', '555-2016', NOW(), NOW()),
('STU017', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Quinn', 'Lee', 'Other', '864 Sequoia Boulevard, Springfield', '555-2017', NOW(), NOW()),
('STU018', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Rachel', 'Walker', 'Female', '975 Cypress Street, Springfield', '555-2018', NOW(), NOW()),
('STU019', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Sam', 'Hall', 'Male', '213 Fir Avenue, Springfield', '555-2019', NOW(), NOW()),
('STU020', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Tina', 'Allen', 'Female', '426 Juniper Road, Springfield', '555-2020', NOW(), NOW());

-- =============================================
-- SECTION 3: COURSES (10 courses)
-- =============================================

INSERT INTO `courses` (`course_code`, `course_name`, `course_hours`, `course_description`, `assigned_teacher`, `created_at`, `updated_at`) VALUES
('CU001', 'Mathematics', 120, 'Comprehensive mathematics course covering algebra, geometry, and calculus fundamentals.', 'TEA001', NOW(), NOW()),
('CU002', 'Physics', 100, 'Introduction to classical mechanics, thermodynamics, and basic quantum concepts.', 'TEA002', NOW(), NOW()),
('CU003', 'Chemistry', 100, 'General chemistry including atomic structure, chemical reactions, and laboratory techniques.', 'TEA003', NOW(), NOW()),
('CU004', 'Biology', 90, 'Study of living organisms, cell biology, genetics, and ecology.', 'TEA004', NOW(), NOW()),
('CU005', 'English Literature', 80, 'Analysis of classic and contemporary literature, writing skills, and critical thinking.', 'TEA005', NOW(), NOW()),
('CU006', 'History', 70, 'World history from ancient civilizations to modern times.', 'TEA001', NOW(), NOW()),
('CU007', 'Computer Science', 110, 'Programming fundamentals, algorithms, and introduction to software development.', 'TEA002', NOW(), NOW()),
('CU008', 'Art & Design', 60, 'Creative expression through various artistic mediums and design principles.', 'TEA003', NOW(), NOW()),
('CU009', 'Physical Education', 50, 'Sports, fitness, and health education.', 'TEA004', NOW(), NOW()),
('CU010', 'Music', 60, 'Music theory, appreciation, and performance skills.', 'TEA005', NOW(), NOW());

-- =============================================
-- SECTION 4: ENROLLMENTS (CRITICAL FOR STUDENT DASHBOARD!)
-- =============================================

-- STU001 - 6 courses (Top student)
INSERT INTO `enrollments` (`student_code`, `course_code`, `enrolled_date`, `status`) VALUES
('STU001', 'CU001', NOW(), 'active'),
('STU001', 'CU002', NOW(), 'active'),
('STU001', 'CU003', NOW(), 'active'),
('STU001', 'CU005', NOW(), 'active'),
('STU001', 'CU007', NOW(), 'active'),
('STU001', 'CU010', NOW(), 'active');

-- STU002 - 5 courses
INSERT INTO `enrollments` (`student_code`, `course_code`, `enrolled_date`, `status`) VALUES
('STU002', 'CU001', NOW(), 'active'),
('STU002', 'CU002', NOW(), 'active'),
('STU002', 'CU004', NOW(), 'active'),
('STU002', 'CU006', NOW(), 'active'),
('STU002', 'CU009', NOW(), 'active');

-- STU003 - 5 courses
INSERT INTO `enrollments` (`student_code`, `course_code`, `enrolled_date`, `status`) VALUES
('STU003', 'CU001', NOW(), 'active'),
('STU003', 'CU003', NOW(), 'active'),
('STU003', 'CU005', NOW(), 'active'),
('STU003', 'CU007', NOW(), 'active'),
('STU003', 'CU008', NOW(), 'active');

-- STU004 - 6 courses
INSERT INTO `enrollments` (`student_code`, `course_code`, `enrolled_date`, `status`) VALUES
('STU004', 'CU001', NOW(), 'active'),
('STU004', 'CU002', NOW(), 'active'),
('STU004', 'CU004', NOW(), 'active'),
('STU004', 'CU005', NOW(), 'active'),
('STU004', 'CU006', NOW(), 'active'),
('STU004', 'CU010', NOW(), 'active');

-- STU005 - 5 courses
INSERT INTO `enrollments` (`student_code`, `course_code`, `enrolled_date`, `status`) VALUES
('STU005', 'CU001', NOW(), 'active'),
('STU005', 'CU003', NOW(), 'active'),
('STU005', 'CU004', NOW(), 'active'),
('STU005', 'CU008', NOW(), 'active'),
('STU005', 'CU009', NOW(), 'active');

-- STU006-STU010
INSERT INTO `enrollments` (`student_code`, `course_code`, `enrolled_date`, `status`) VALUES
('STU006', 'CU002', NOW(), 'active'),
('STU006', 'CU003', NOW(), 'active'),
('STU006', 'CU006', NOW(), 'active'),
('STU006', 'CU007', NOW(), 'active'),
('STU006', 'CU009', NOW(), 'active'),

('STU007', 'CU001', NOW(), 'active'),
('STU007', 'CU004', NOW(), 'active'),
('STU007', 'CU005', NOW(), 'active'),
('STU007', 'CU008', NOW(), 'active'),
('STU007', 'CU009', NOW(), 'active'),
('STU007', 'CU010', NOW(), 'active'),

('STU008', 'CU001', NOW(), 'active'),
('STU008', 'CU002', NOW(), 'active'),
('STU008', 'CU003', NOW(), 'active'),
('STU008', 'CU007', NOW(), 'active'),
('STU008', 'CU009', NOW(), 'active'),

('STU009', 'CU001', NOW(), 'active'),
('STU009', 'CU004', NOW(), 'active'),
('STU009', 'CU005', NOW(), 'active'),
('STU009', 'CU006', NOW(), 'active'),
('STU009', 'CU010', NOW(), 'active'),

('STU010', 'CU002', NOW(), 'active'),
('STU010', 'CU003', NOW(), 'active'),
('STU010', 'CU006', NOW(), 'active'),
('STU010', 'CU007', NOW(), 'active'),
('STU010', 'CU008', NOW(), 'active'),
('STU010', 'CU009', NOW(), 'active');

-- STU011-STU020
INSERT INTO `enrollments` (`student_code`, `course_code`, `enrolled_date`, `status`) VALUES
('STU011', 'CU001', NOW(), 'active'),
('STU011', 'CU004', NOW(), 'active'),
('STU011', 'CU005', NOW(), 'active'),
('STU011', 'CU008', NOW(), 'active'),
('STU011', 'CU010', NOW(), 'active'),

('STU012', 'CU001', NOW(), 'active'),
('STU012', 'CU002', NOW(), 'active'),
('STU012', 'CU003', NOW(), 'active'),
('STU012', 'CU006', NOW(), 'active'),
('STU012', 'CU009', NOW(), 'active'),

('STU013', 'CU001', NOW(), 'active'),
('STU013', 'CU004', NOW(), 'active'),
('STU013', 'CU005', NOW(), 'active'),
('STU013', 'CU007', NOW(), 'active'),
('STU013', 'CU010', NOW(), 'active'),

('STU014', 'CU002', NOW(), 'active'),
('STU014', 'CU003', NOW(), 'active'),
('STU014', 'CU006', NOW(), 'active'),
('STU014', 'CU007', NOW(), 'active'),
('STU014', 'CU009', NOW(), 'active'),

('STU015', 'CU001', NOW(), 'active'),
('STU015', 'CU004', NOW(), 'active'),
('STU015', 'CU005', NOW(), 'active'),
('STU015', 'CU006', NOW(), 'active'),
('STU015', 'CU010', NOW(), 'active'),

('STU016', 'CU002', NOW(), 'active'),
('STU016', 'CU003', NOW(), 'active'),
('STU016', 'CU007', NOW(), 'active'),
('STU016', 'CU008', NOW(), 'active'),
('STU016', 'CU009', NOW(), 'active'),

('STU017', 'CU001', NOW(), 'active'),
('STU017', 'CU005', NOW(), 'active'),
('STU017', 'CU006', NOW(), 'active'),
('STU017', 'CU008', NOW(), 'active'),
('STU017', 'CU010', NOW(), 'active'),

('STU018', 'CU001', NOW(), 'active'),
('STU018', 'CU002', NOW(), 'active'),
('STU018', 'CU004', NOW(), 'active'),
('STU018', 'CU007', NOW(), 'active'),
('STU018', 'CU009', NOW(), 'active'),

('STU019', 'CU002', NOW(), 'active'),
('STU019', 'CU003', NOW(), 'active'),
('STU019', 'CU006', NOW(), 'active'),
('STU019', 'CU007', NOW(), 'active'),
('STU019', 'CU009', NOW(), 'active'),

('STU020', 'CU001', NOW(), 'active'),
('STU020', 'CU004', NOW(), 'active'),
('STU020', 'CU005', NOW(), 'active'),
('STU020', 'CU008', NOW(), 'active'),
('STU020', 'CU010', NOW(), 'active');

-- =============================================
-- SECTION 5: GRADES (For enrolled students only!)
-- =============================================

INSERT INTO `grades` (`student_code`, `course_code`, `teacher_code`, `grade`, `marks`, `created_at`, `updated_at`) VALUES
-- STU001 grades (6 courses - all have grades)
('STU001', 'CU001', 'TEA001', 'A+', 95.50, NOW(), NOW()),
('STU001', 'CU002', 'TEA002', 'A', 93.00, NOW(), NOW()),
('STU001', 'CU003', 'TEA003', 'A', 94.00, NOW(), NOW()),
('STU001', 'CU005', 'TEA005', 'A', 94.00, NOW(), NOW()),
('STU001', 'CU007', 'TEA002', 'A+', 97.00, NOW(), NOW()),
('STU001', 'CU010', 'TEA005', 'A', 93.00, NOW(), NOW()),

-- STU002 grades (5 courses)
('STU002', 'CU001', 'TEA001', 'B+', 87.00, NOW(), NOW()),
('STU002', 'CU002', 'TEA002', 'B-', 78.50, NOW(), NOW()),
('STU002', 'CU004', 'TEA004', 'B', 84.00, NOW(), NOW()),
('STU002', 'CU006', 'TEA001', 'B-', 79.00, NOW(), NOW()),
('STU002', 'CU009', 'TEA004', 'B+', 88.00, NOW(), NOW()),

-- STU003 grades (5 courses)
('STU003', 'CU001', 'TEA001', 'C+', 73.50, NOW(), NOW()),
('STU003', 'CU003', 'TEA003', 'C+', 74.00, NOW(), NOW()),
('STU003', 'CU005', 'TEA005', 'B-', 79.00, NOW(), NOW()),
('STU003', 'CU007', 'TEA002', 'B', 84.00, NOW(), NOW()),
('STU003', 'CU008', 'TEA003', 'B+', 87.00, NOW(), NOW()),

-- STU004 grades (6 courses)
('STU004', 'CU001', 'TEA001', 'A-', 90.00, NOW(), NOW()),
('STU004', 'CU002', 'TEA002', 'B+', 87.00, NOW(), NOW()),
('STU004', 'CU004', 'TEA004', 'A-', 91.00, NOW(), NOW()),
('STU004', 'CU005', 'TEA005', 'B+', 89.00, NOW(), NOW()),
('STU004', 'CU006', 'TEA001', 'A-', 91.00, NOW(), NOW()),
('STU004', 'CU010', 'TEA005', 'B', 85.00, NOW(), NOW()),

-- STU005 grades (5 courses)
('STU005', 'CU001', 'TEA001', 'B', 82.00, NOW(), NOW()),
('STU005', 'CU003', 'TEA003', 'B', 82.00, NOW(), NOW()),
('STU005', 'CU004', 'TEA004', 'C+', 77.00, NOW(), NOW()),
('STU005', 'CU008', 'TEA003', 'A-', 91.00, NOW(), NOW()),
('STU005', 'CU009', 'TEA004', 'A-', 90.00, NOW(), NOW()),

-- STU007 and STU009 (for Biology and English)
('STU007', 'CU004', 'TEA004', 'B+', 86.00, NOW(), NOW()),
('STU007', 'CU005', 'TEA005', 'B', 84.00, NOW(), NOW()),
('STU009', 'CU004', 'TEA004', 'A-', 89.00, NOW(), NOW()),
('STU009', 'CU005', 'TEA005', 'A-', 90.00, NOW(), NOW());

-- =============================================
-- SECTION 6: ATTENDANCE (For enrolled students only!)
-- =============================================

-- Mathematics (CU001) - Dec 2024 to Jan 2025
INSERT INTO `attendance` (`student_code`, `course_code`, `is_present`, `attendance_date`, `created_at`) VALUES
-- Dec 2024
('STU001', 'CU001', 1, '2024-12-02', NOW()),
('STU002', 'CU001', 1, '2024-12-02', NOW()),
('STU003', 'CU001', 0, '2024-12-02', NOW()),
('STU004', 'CU001', 1, '2024-12-02', NOW()),
('STU005', 'CU001', 1, '2024-12-02', NOW()),

('STU001', 'CU001', 1, '2024-12-09', NOW()),
('STU002', 'CU001', 0, '2024-12-09', NOW()),
('STU003', 'CU001', 1, '2024-12-09', NOW()),
('STU004', 'CU001', 1, '2024-12-09', NOW()),
('STU005', 'CU001', 1, '2024-12-09', NOW()),

('STU001', 'CU001', 0, '2024-12-16', NOW()),
('STU002', 'CU001', 1, '2024-12-16', NOW()),
('STU003', 'CU001', 1, '2024-12-16', NOW()),
('STU004', 'CU001', 1, '2024-12-16', NOW()),
('STU005', 'CU001', 1, '2024-12-16', NOW()),

-- Jan 2025
('STU001', 'CU001', 1, '2025-01-06', NOW()),
('STU002', 'CU001', 1, '2025-01-06', NOW()),
('STU003', 'CU001', 1, '2025-01-06', NOW()),
('STU004', 'CU001', 0, '2025-01-06', NOW()),
('STU005', 'CU001', 1, '2025-01-06', NOW()),

('STU001', 'CU001', 1, '2025-01-13', NOW()),
('STU002', 'CU001', 1, '2025-01-13', NOW()),
('STU003', 'CU001', 0, '2025-01-13', NOW()),
('STU004', 'CU001', 1, '2025-01-13', NOW()),
('STU005', 'CU001', 1, '2025-01-13', NOW()),

('STU001', 'CU001', 1, '2025-01-20', NOW()),
('STU002', 'CU001', 1, '2025-01-20', NOW()),
('STU003', 'CU001', 1, '2025-01-20', NOW()),
('STU004', 'CU001', 1, '2025-01-20', NOW()),
('STU005', 'CU001', 1, '2025-01-20', NOW()),

-- Physics (CU002) - STU001, STU002, STU004
('STU001', 'CU002', 1, '2024-12-03', NOW()),
('STU002', 'CU002', 1, '2024-12-03', NOW()),
('STU004', 'CU002', 1, '2024-12-03', NOW()),
('STU001', 'CU002', 1, '2024-12-10', NOW()),
('STU002', 'CU002', 0, '2024-12-10', NOW()),
('STU004', 'CU002', 1, '2024-12-10', NOW()),
('STU001', 'CU002', 1, '2025-01-07', NOW()),
('STU002', 'CU002', 1, '2025-01-07', NOW()),
('STU004', 'CU002', 1, '2025-01-07', NOW()),
('STU001', 'CU002', 0, '2025-01-14', NOW()),
('STU002', 'CU002', 1, '2025-01-14', NOW()),
('STU004', 'CU002', 1, '2025-01-14', NOW()),

-- Chemistry (CU003) - STU001, STU003, STU005
('STU001', 'CU003', 1, '2024-12-04', NOW()),
('STU003', 'CU003', 1, '2024-12-04', NOW()),
('STU005', 'CU003', 0, '2024-12-04', NOW()),
('STU001', 'CU003', 1, '2024-12-11', NOW()),
('STU003', 'CU003', 1, '2024-12-11', NOW()),
('STU005', 'CU003', 1, '2024-12-11', NOW()),
('STU001', 'CU003', 1, '2025-01-08', NOW()),
('STU003', 'CU003', 0, '2025-01-08', NOW()),
('STU005', 'CU003', 1, '2025-01-08', NOW()),

-- Biology (CU004) - STU002, STU004, STU005, STU007, STU009
('STU002', 'CU004', 1, '2025-01-10', NOW()),
('STU004', 'CU004', 1, '2025-01-10', NOW()),
('STU005', 'CU004', 0, '2025-01-10', NOW()),
('STU007', 'CU004', 1, '2025-01-10', NOW()),
('STU009', 'CU004', 1, '2025-01-10', NOW()),
('STU002', 'CU004', 1, '2025-01-17', NOW()),
('STU004', 'CU004', 0, '2025-01-17', NOW()),
('STU005', 'CU004', 1, '2025-01-17', NOW()),
('STU007', 'CU004', 1, '2025-01-17', NOW()),
('STU009', 'CU004', 1, '2025-01-17', NOW()),

-- English Literature (CU005) - STU001, STU003, STU004, STU007, STU009
('STU001', 'CU005', 1, '2025-01-11', NOW()),
('STU003', 'CU005', 1, '2025-01-11', NOW()),
('STU004', 'CU005', 1, '2025-01-11', NOW()),
('STU007', 'CU005', 0, '2025-01-11', NOW()),
('STU009', 'CU005', 1, '2025-01-11', NOW()),
('STU001', 'CU005', 1, '2025-01-18', NOW()),
('STU003', 'CU005', 0, '2025-01-18', NOW()),
('STU004', 'CU005', 1, '2025-01-18', NOW()),
('STU007', 'CU005', 1, '2025-01-18', NOW()),
('STU009', 'CU005', 1, '2025-01-18', NOW());

-- Re-enable foreign key checks
SET FOREIGN_KEY_CHECKS = 1;

-- =============================================
-- VERIFICATION QUERIES
-- =============================================

SELECT '=====================================' as Info;
SELECT 'DATA VERIFICATION' as Info;
SELECT '=====================================' as Info;

-- Count records
SELECT 'Admins' as TableName, COUNT(*) as RecordCount FROM admins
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

SELECT '' as Info;
SELECT '=====================================' as Info;
SELECT 'STU001 ENROLLMENT CHECK:' as Info;
SELECT '=====================================' as Info;

-- Critical check for STU001
SELECT 
    e.student_code,
    e.course_code,
    c.course_name,
    'ENROLLED' as enrollment_status
FROM enrollments e
JOIN courses c ON e.course_code = c.course_code
WHERE e.student_code = 'STU001' AND e.status = 'active';

SELECT '' as Info;
SELECT 'STU001 should have 6 courses enrolled!' as Note;
SELECT '' as Info;

SELECT '=====================================' as Info;
SELECT 'Test Data Successfully Inserted!' as Message;
SELECT '=====================================' as Info;
SELECT '' as Info;
SELECT 'Login Credentials:' as Info;
SELECT '  Admin: admin / admin123' as Info;
SELECT '  Teachers: TEA001-TEA005 / password123' as Info;
SELECT '  Students: STU001-STU020 / password123' as Info;
SELECT '' as Info;
SELECT 'TEST WITH STU001 to see 6 courses!' as Important;
SELECT 'Database is ready for testing!' as Status;

COMMIT;

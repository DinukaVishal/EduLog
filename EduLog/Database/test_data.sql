-- =============================================
-- EduLog Test Data Script
-- Generated: January 26, 2025
-- Purpose: Populate database with comprehensive test data
-- =============================================

USE edulog_db;

-- Disable foreign key checks temporarily for easier insertion
SET FOREIGN_KEY_CHECKS = 0;

-- =============================================
-- SECTION 1: USERS & AUTHENTICATION
-- =============================================

-- Clear existing data (optional - comment out if you want to keep existing data)
-- DELETE FROM grades;
-- DELETE FROM attendance;
-- DELETE FROM enrollments;
-- DELETE FROM courses;
-- DELETE FROM teachers;
-- DELETE FROM students;
-- DELETE FROM users;

-- Insert Admin User (password: admin123)
INSERT INTO users (username, email, password, role, created_at) VALUES
('admin', 'admin@edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Admin', NOW());

-- Insert Teacher Users (password: password123)
INSERT INTO users (username, email, password, role, created_at) VALUES
('TEA001', 'john.smith@edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Teacher', NOW()),
('TEA002', 'sarah.johnson@edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Teacher', NOW()),
('TEA003', 'michael.brown@edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Teacher', NOW()),
('TEA004', 'emily.davis@edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Teacher', NOW()),
('TEA005', 'david.wilson@edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Teacher', NOW());

-- Insert Student Users (password: password123)
INSERT INTO users (username, email, password, role, created_at) VALUES
('STU001', 'alice.anderson@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU002', 'bob.martinez@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU003', 'charlie.garcia@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU004', 'diana.rodriguez@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU005', 'emma.lopez@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU006', 'frank.hernandez@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU007', 'grace.gonzalez@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU008', 'henry.wilson@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU009', 'iris.moore@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU010', 'jack.taylor@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU011', 'kate.thomas@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU012', 'liam.jackson@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU013', 'mia.white@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU014', 'noah.harris@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU015', 'olivia.martin@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU016', 'paul.thompson@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU017', 'quinn.lee@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU018', 'rachel.walker@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU019', 'sam.hall@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW()),
('STU020', 'tina.allen@student.edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student', NOW());

-- =============================================
-- SECTION 2: TEACHERS
-- =============================================

INSERT INTO teachers (teacher_code, first_name, last_name, email, phone, gender, registration_date) VALUES
('TEA001', 'John', 'Smith', 'john.smith@edulog.com', '555-0101', 'Male', '2024-08-15'),
('TEA002', 'Sarah', 'Johnson', 'sarah.johnson@edulog.com', '555-0102', 'Female', '2024-08-16'),
('TEA003', 'Michael', 'Brown', 'michael.brown@edulog.com', '555-0103', 'Male', '2024-08-17'),
('TEA004', 'Emily', 'Davis', 'emily.davis@edulog.com', '555-0104', 'Female', '2024-08-18'),
('TEA005', 'David', 'Wilson', 'david.wilson@edulog.com', '555-0105', 'Male', '2024-08-19');

-- =============================================
-- SECTION 3: STUDENTS
-- =============================================

INSERT INTO students (student_code, first_name, last_name, date_of_birth, gender, address, phone, registration_date) VALUES
('STU001', 'Alice', 'Anderson', '2008-03-15', 'Female', '123 Maple Street, Springfield', '555-1001', '2024-09-01'),
('STU002', 'Bob', 'Martinez', '2008-07-22', 'Male', '456 Oak Avenue, Springfield', '555-1002', '2024-09-01'),
('STU003', 'Charlie', 'Garcia', '2008-11-08', 'Male', '789 Pine Road, Springfield', '555-1003', '2024-09-01'),
('STU004', 'Diana', 'Rodriguez', '2008-05-30', 'Female', '321 Elm Street, Springfield', '555-1004', '2024-09-01'),
('STU005', 'Emma', 'Lopez', '2008-09-14', 'Female', '654 Birch Lane, Springfield', '555-1005', '2024-09-01'),
('STU006', 'Frank', 'Hernandez', '2008-02-28', 'Male', '987 Cedar Drive, Springfield', '555-1006', '2024-09-02'),
('STU007', 'Grace', 'Gonzalez', '2008-06-19', 'Female', '147 Willow Court, Springfield', '555-1007', '2024-09-02'),
('STU008', 'Henry', 'Wilson', '2008-10-05', 'Male', '258 Spruce Way, Springfield', '555-1008', '2024-09-02'),
('STU009', 'Iris', 'Moore', '2008-04-12', 'Female', '369 Ash Boulevard, Springfield', '555-1009', '2024-09-02'),
('STU010', 'Jack', 'Taylor', '2008-08-26', 'Male', '741 Poplar Street, Springfield', '555-1010', '2024-09-02'),
('STU011', 'Kate', 'Thomas', '2008-12-03', 'Female', '852 Hickory Avenue, Springfield', '555-1011', '2024-09-03'),
('STU012', 'Liam', 'Jackson', '2008-01-17', 'Male', '963 Walnut Road, Springfield', '555-1012', '2024-09-03'),
('STU013', 'Mia', 'White', '2008-05-24', 'Female', '159 Magnolia Lane, Springfield', '555-1013', '2024-09-03'),
('STU014', 'Noah', 'Harris', '2008-09-09', 'Male', '357 Sycamore Drive, Springfield', '555-1014', '2024-09-03'),
('STU015', 'Olivia', 'Martin', '2008-03-27', 'Female', '486 Dogwood Court, Springfield', '555-1015', '2024-09-03'),
('STU016', 'Paul', 'Thompson', '2008-07-11', 'Male', '753 Redwood Way, Springfield', '555-1016', '2024-09-04'),
('STU017', 'Quinn', 'Lee', '2008-11-18', 'Non-Binary', '864 Sequoia Boulevard, Springfield', '555-1017', '2024-09-04'),
('STU018', 'Rachel', 'Walker', '2008-02-06', 'Female', '975 Cypress Street, Springfield', '555-1018', '2024-09-04'),
('STU019', 'Sam', 'Hall', '2008-06-20', 'Male', '213 Fir Avenue, Springfield', '555-1019', '2024-09-04'),
('STU020', 'Tina', 'Allen', '2008-10-15', 'Female', '426 Juniper Road, Springfield', '555-1020', '2024-09-04');

-- =============================================
-- SECTION 4: COURSES
-- =============================================

INSERT INTO courses (course_code, course_name, course_hours, course_description, assigned_teacher) VALUES
('CU001', 'Mathematics', 120, 'Comprehensive mathematics course covering algebra, geometry, and calculus fundamentals.', 'TEA001'),
('CU002', 'Physics', 100, 'Introduction to classical mechanics, thermodynamics, and basic quantum concepts.', 'TEA002'),
('CU003', 'Chemistry', 100, 'General chemistry including atomic structure, chemical reactions, and laboratory techniques.', 'TEA003'),
('CU004', 'Biology', 90, 'Study of living organisms, cell biology, genetics, and ecology.', 'TEA004'),
('CU005', 'English Literature', 80, 'Analysis of classic and contemporary literature, writing skills, and critical thinking.', 'TEA005'),
('CU006', 'History', 70, 'World history from ancient civilizations to modern times.', 'TEA001'),
('CU007', 'Computer Science', 110, 'Programming fundamentals, algorithms, and introduction to software development.', 'TEA002'),
('CU008', 'Art & Design', 60, 'Creative expression through various artistic mediums and design principles.', 'TEA003'),
('CU009', 'Physical Education', 50, 'Sports, fitness, and health education.', 'TEA004'),
('CU010', 'Music', 60, 'Music theory, appreciation, and performance skills.', 'TEA005');

-- =============================================
-- SECTION 5: ENROLLMENTS
-- =============================================

-- Each student enrolled in 4-6 courses
INSERT INTO enrollments (student_code, course_code, enrollment_date, status) VALUES
-- Alice (STU001) - 6 courses
('STU001', 'CU001', '2024-09-05', 'active'),
('STU001', 'CU002', '2024-09-05', 'active'),
('STU001', 'CU003', '2024-09-05', 'active'),
('STU001', 'CU005', '2024-09-05', 'active'),
('STU001', 'CU007', '2024-09-05', 'active'),
('STU001', 'CU010', '2024-09-05', 'active'),

-- Bob (STU002) - 5 courses
('STU002', 'CU001', '2024-09-05', 'active'),
('STU002', 'CU002', '2024-09-05', 'active'),
('STU002', 'CU004', '2024-09-05', 'active'),
('STU002', 'CU006', '2024-09-05', 'active'),
('STU002', 'CU009', '2024-09-05', 'active'),

-- Charlie (STU003) - 5 courses
('STU003', 'CU001', '2024-09-05', 'active'),
('STU003', 'CU003', '2024-09-05', 'active'),
('STU003', 'CU005', '2024-09-05', 'active'),
('STU003', 'CU007', '2024-09-05', 'active'),
('STU003', 'CU008', '2024-09-05', 'active'),

-- Diana (STU004) - 6 courses
('STU004', 'CU001', '2024-09-05', 'active'),
('STU004', 'CU002', '2024-09-05', 'active'),
('STU004', 'CU004', '2024-09-05', 'active'),
('STU004', 'CU005', '2024-09-05', 'active'),
('STU004', 'CU006', '2024-09-05', 'active'),
('STU004', 'CU010', '2024-09-05', 'active'),

-- Emma (STU005) - 5 courses
('STU005', 'CU001', '2024-09-06', 'active'),
('STU005', 'CU003', '2024-09-06', 'active'),
('STU005', 'CU004', '2024-09-06', 'active'),
('STU005', 'CU008', '2024-09-06', 'active'),
('STU005', 'CU009', '2024-09-06', 'active'),

-- Frank (STU006) - 5 courses
('STU006', 'CU002', '2024-09-06', 'active'),
('STU006', 'CU003', '2024-09-06', 'active'),
('STU006', 'CU006', '2024-09-06', 'active'),
('STU006', 'CU007', '2024-09-06', 'active'),
('STU006', 'CU009', '2024-09-06', 'active'),

-- Grace (STU007) - 6 courses
('STU007', 'CU001', '2024-09-06', 'active'),
('STU007', 'CU004', '2024-09-06', 'active'),
('STU007', 'CU005', '2024-09-06', 'active'),
('STU007', 'CU008', '2024-09-06', 'active'),
('STU007', 'CU009', '2024-09-06', 'active'),
('STU007', 'CU010', '2024-09-06', 'active'),

-- Henry (STU008) - 5 courses
('STU008', 'CU001', '2024-09-06', 'active'),
('STU008', 'CU002', '2024-09-06', 'active'),
('STU008', 'CU003', '2024-09-06', 'active'),
('STU008', 'CU007', '2024-09-06', 'active'),
('STU008', 'CU009', '2024-09-06', 'active'),

-- Iris (STU009) - 5 courses
('STU009', 'CU001', '2024-09-06', 'active'),
('STU009', 'CU004', '2024-09-06', 'active'),
('STU009', 'CU005', '2024-09-06', 'active'),
('STU009', 'CU006', '2024-09-06', 'active'),
('STU009', 'CU010', '2024-09-06', 'active'),

-- Jack (STU010) - 6 courses
('STU010', 'CU002', '2024-09-07', 'active'),
('STU010', 'CU003', '2024-09-07', 'active'),
('STU010', 'CU006', '2024-09-07', 'active'),
('STU010', 'CU007', '2024-09-07', 'active'),
('STU010', 'CU008', '2024-09-07', 'active'),
('STU010', 'CU009', '2024-09-07', 'active'),

-- Kate (STU011) - 5 courses
('STU011', 'CU001', '2024-09-07', 'active'),
('STU011', 'CU004', '2024-09-07', 'active'),
('STU011', 'CU005', '2024-09-07', 'active'),
('STU011', 'CU008', '2024-09-07', 'active'),
('STU011', 'CU010', '2024-09-07', 'active'),

-- Liam (STU012) - 5 courses
('STU012', 'CU001', '2024-09-07', 'active'),
('STU012', 'CU002', '2024-09-07', 'active'),
('STU012', 'CU003', '2024-09-07', 'active'),
('STU012', 'CU006', '2024-09-07', 'active'),
('STU012', 'CU009', '2024-09-07', 'active'),

-- Mia (STU013) - 6 courses
('STU013', 'CU001', '2024-09-07', 'active'),
('STU013', 'CU004', '2024-09-07', 'active'),
('STU013', 'CU005', '2024-09-07', 'active'),
('STU013', 'CU007', '2024-09-07', 'active'),
('STU013', 'CU008', '2024-09-07', 'active'),
('STU013', 'CU010', '2024-09-07', 'active'),

-- Noah (STU014) - 5 courses
('STU014', 'CU002', '2024-09-07', 'active'),
('STU014', 'CU003', '2024-09-07', 'active'),
('STU014', 'CU006', '2024-09-07', 'active'),
('STU014', 'CU007', '2024-09-07', 'active'),
('STU014', 'CU009', '2024-09-07', 'active'),

-- Olivia (STU015) - 6 courses
('STU015', 'CU001', '2024-09-08', 'active'),
('STU015', 'CU004', '2024-09-08', 'active'),
('STU015', 'CU005', '2024-09-08', 'active'),
('STU015', 'CU006', '2024-09-08', 'active'),
('STU015', 'CU008', '2024-09-08', 'active'),
('STU015', 'CU010', '2024-09-08', 'active'),

-- Paul (STU016) - 5 courses
('STU016', 'CU002', '2024-09-08', 'active'),
('STU016', 'CU003', '2024-09-08', 'active'),
('STU016', 'CU007', '2024-09-08', 'active'),
('STU016', 'CU008', '2024-09-08', 'active'),
('STU016', 'CU009', '2024-09-08', 'active'),

-- Quinn (STU017) - 5 courses
('STU017', 'CU001', '2024-09-08', 'active'),
('STU017', 'CU005', '2024-09-08', 'active'),
('STU017', 'CU006', '2024-09-08', 'active'),
('STU017', 'CU008', '2024-09-08', 'active'),
('STU017', 'CU010', '2024-09-08', 'active'),

-- Rachel (STU018) - 6 courses
('STU018', 'CU001', '2024-09-08', 'active'),
('STU018', 'CU002', '2024-09-08', 'active'),
('STU018', 'CU004', '2024-09-08', 'active'),
('STU018', 'CU005', '2024-09-08', 'active'),
('STU018', 'CU007', '2024-09-08', 'active'),
('STU018', 'CU009', '2024-09-08', 'active'),

-- Sam (STU019) - 5 courses
('STU019', 'CU002', '2024-09-08', 'active'),
('STU019', 'CU003', '2024-09-08', 'active'),
('STU019', 'CU006', '2024-09-08', 'active'),
('STU019', 'CU007', '2024-09-08', 'active'),
('STU019', 'CU009', '2024-09-08', 'active'),

-- Tina (STU020) - 6 courses
('STU020', 'CU001', '2024-09-09', 'active'),
('STU020', 'CU004', '2024-09-09', 'active'),
('STU020', 'CU005', '2024-09-09', 'active'),
('STU020', 'CU008', '2024-09-09', 'active'),
('STU020', 'CU009', '2024-09-09', 'active'),
('STU020', 'CU010', '2024-09-09', 'active');

-- =============================================
-- SECTION 6: ATTENDANCE RECORDS
-- =============================================

-- Generate attendance for the past 3 months
-- Mathematics (CU001) - TEA001 - Last 30 days
INSERT INTO attendance (student_code, course_code, attendance_date, is_present) VALUES
-- December 2024
('STU001', 'CU001', '2024-12-02', TRUE),
('STU002', 'CU001', '2024-12-02', TRUE),
('STU003', 'CU001', '2024-12-02', FALSE),
('STU004', 'CU001', '2024-12-02', TRUE),
('STU001', 'CU001', '2024-12-09', TRUE),
('STU002', 'CU001', '2024-12-09', FALSE),
('STU003', 'CU001', '2024-12-09', TRUE),
('STU004', 'CU001', '2024-12-09', TRUE),
('STU001', 'CU001', '2024-12-16', FALSE),
('STU002', 'CU001', '2024-12-16', TRUE),
('STU003', 'CU001', '2024-12-16', TRUE),
('STU004', 'CU001', '2024-12-16', TRUE),

-- January 2025
('STU001', 'CU001', '2025-01-06', TRUE),
('STU002', 'CU001', '2025-01-06', TRUE),
('STU003', 'CU001', '2025-01-06', TRUE),
('STU004', 'CU001', '2025-01-06', FALSE),
('STU001', 'CU001', '2025-01-13', TRUE),
('STU002', 'CU001', '2025-01-13', TRUE),
('STU003', 'CU001', '2025-01-13', FALSE),
('STU004', 'CU001', '2025-01-13', TRUE),
('STU001', 'CU001', '2025-01-20', TRUE),
('STU002', 'CU001', '2025-01-20', TRUE),
('STU003', 'CU001', '2025-01-20', TRUE),
('STU004', 'CU001', '2025-01-20', TRUE);

-- Physics (CU002) - TEA002
INSERT INTO attendance (student_code, course_code, attendance_date, is_present) VALUES
('STU001', 'CU002', '2024-12-03', TRUE),
('STU002', 'CU002', '2024-12-03', TRUE),
('STU004', 'CU002', '2024-12-03', TRUE),
('STU001', 'CU002', '2024-12-10', TRUE),
('STU002', 'CU002', '2024-12-10', FALSE),
('STU004', 'CU002', '2024-12-10', TRUE),
('STU001', 'CU002', '2025-01-07', TRUE),
('STU002', 'CU002', '2025-01-07', TRUE),
('STU004', 'CU002', '2025-01-07', TRUE),
('STU001', 'CU002', '2025-01-14', FALSE),
('STU002', 'CU002', '2025-01-14', TRUE),
('STU004', 'CU002', '2025-01-14', TRUE),
('STU001', 'CU002', '2025-01-21', TRUE),
('STU002', 'CU002', '2025-01-21', TRUE),
('STU004', 'CU002', '2025-01-21', FALSE);

-- Chemistry (CU003) - TEA003
INSERT INTO attendance (student_code, course_code, attendance_date, is_present) VALUES
('STU001', 'CU003', '2024-12-04', TRUE),
('STU003', 'CU003', '2024-12-04', TRUE),
('STU005', 'CU003', '2024-12-04', FALSE),
('STU001', 'CU003', '2024-12-11', TRUE),
('STU003', 'CU003', '2024-12-11', TRUE),
('STU005', 'CU003', '2024-12-11', TRUE),
('STU001', 'CU003', '2025-01-08', TRUE),
('STU003', 'CU003', '2025-01-08', FALSE),
('STU005', 'CU003', '2025-01-08', TRUE),
('STU001', 'CU003', '2025-01-15', TRUE),
('STU003', 'CU003', '2025-01-15', TRUE),
('STU005', 'CU003', '2025-01-15', TRUE),
('STU001', 'CU003', '2025-01-22', TRUE),
('STU003', 'CU003', '2025-01-22', TRUE),
('STU005', 'CU003', '2025-01-22', FALSE);

-- More attendance records for other courses and students
-- Biology (CU004)
INSERT INTO attendance (student_code, course_code, attendance_date, is_present) VALUES
('STU002', 'CU004', '2025-01-10', TRUE),
('STU004', 'CU004', '2025-01-10', TRUE),
('STU005', 'CU004', '2025-01-10', FALSE),
('STU007', 'CU004', '2025-01-10', TRUE),
('STU009', 'CU004', '2025-01-10', TRUE),
('STU002', 'CU004', '2025-01-17', TRUE),
('STU004', 'CU004', '2025-01-17', FALSE),
('STU005', 'CU004', '2025-01-17', TRUE),
('STU007', 'CU004', '2025-01-17', TRUE),
('STU009', 'CU004', '2025-01-17', TRUE),
('STU002', 'CU004', '2025-01-24', TRUE),
('STU004', 'CU004', '2025-01-24', TRUE),
('STU005', 'CU004', '2025-01-24', TRUE),
('STU007', 'CU004', '2025-01-24', TRUE),
('STU009', 'CU004', '2025-01-24', FALSE);

-- English Literature (CU005)
INSERT INTO attendance (student_code, course_code, attendance_date, is_present) VALUES
('STU001', 'CU005', '2025-01-11', TRUE),
('STU003', 'CU005', '2025-01-11', TRUE),
('STU004', 'CU005', '2025-01-11', TRUE),
('STU007', 'CU005', '2025-01-11', FALSE),
('STU009', 'CU005', '2025-01-11', TRUE),
('STU001', 'CU005', '2025-01-18', TRUE),
('STU003', 'CU005', '2025-01-18', FALSE),
('STU004', 'CU005', '2025-01-18', TRUE),
('STU007', 'CU005', '2025-01-18', TRUE),
('STU009', 'CU005', '2025-01-18', TRUE),
('STU001', 'CU005', '2025-01-25', TRUE),
('STU003', 'CU005', '2025-01-25', TRUE),
('STU004', 'CU005', '2025-01-25', TRUE),
('STU007', 'CU005', '2025-01-25', TRUE),
('STU009', 'CU005', '2025-01-25', FALSE);

-- =============================================
-- SECTION 7: GRADES
-- =============================================

-- Mathematics (CU001) Grades
INSERT INTO grades (student_code, course_code, exam_type, marks, letter_grade, grade_date) VALUES
('STU001', 'CU001', 'Midterm', 92.5, 'A', '2024-11-15'),
('STU001', 'CU001', 'Quiz', 88.0, 'B+', '2024-10-20'),
('STU001', 'CU001', 'Final', 95.0, 'A', '2025-01-10'),
('STU002', 'CU001', 'Midterm', 78.5, 'B-', '2024-11-15'),
('STU002', 'CU001', 'Quiz', 82.0, 'B', '2024-10-20'),
('STU002', 'CU001', 'Final', 85.0, 'B', '2025-01-10'),
('STU003', 'CU001', 'Midterm', 65.0, 'C', '2024-11-15'),
('STU003', 'CU001', 'Quiz', 70.0, 'C+', '2024-10-20'),
('STU003', 'CU001', 'Final', 72.0, 'C+', '2025-01-10'),
('STU004', 'CU001', 'Midterm', 88.0, 'B+', '2024-11-15'),
('STU004', 'CU001', 'Quiz', 90.0, 'A-', '2024-10-20'),
('STU004', 'CU001', 'Final', 91.0, 'A-', '2025-01-10');

-- Physics (CU002) Grades
INSERT INTO grades (student_code, course_code, exam_type, marks, letter_grade, grade_date) VALUES
('STU001', 'CU002', 'Midterm', 90.0, 'A-', '2024-11-18'),
('STU001', 'CU002', 'Lab Report', 95.0, 'A', '2024-10-25'),
('STU001', 'CU002', 'Final', 93.0, 'A', '2025-01-12'),
('STU002', 'CU002', 'Midterm', 75.0, 'C+', '2024-11-18'),
('STU002', 'CU002', 'Lab Report', 80.0, 'B-', '2024-10-25'),
('STU002', 'CU002', 'Final', 78.0, 'B-', '2025-01-12'),
('STU004', 'CU002', 'Midterm', 85.0, 'B', '2024-11-18'),
('STU004', 'CU002', 'Lab Report', 88.0, 'B+', '2024-10-25'),
('STU004', 'CU002', 'Final', 87.0, 'B+', '2025-01-12');

-- Chemistry (CU003) Grades
INSERT INTO grades (student_code, course_code, exam_type, marks, letter_grade, grade_date) VALUES
('STU001', 'CU003', 'Midterm', 94.0, 'A', '2024-11-20'),
('STU001', 'CU003', 'Lab Practical', 92.0, 'A', '2024-11-05'),
('STU001', 'CU003', 'Final', 96.0, 'A', '2025-01-15'),
('STU003', 'CU003', 'Midterm', 72.0, 'C+', '2024-11-20'),
('STU003', 'CU003', 'Lab Practical', 75.0, 'C+', '2024-11-05'),
('STU003', 'CU003', 'Final', 74.0, 'C+', '2025-01-15'),
('STU005', 'CU003', 'Midterm', 80.0, 'B-', '2024-11-20'),
('STU005', 'CU003', 'Lab Practical', 83.0, 'B', '2024-11-05'),
('STU005', 'CU003', 'Final', 82.0, 'B', '2025-01-15');

-- Biology (CU004) Grades
INSERT INTO grades (student_code, course_code, exam_type, marks, letter_grade, grade_date) VALUES
('STU002', 'CU004', 'Midterm', 82.0, 'B', '2024-11-22'),
('STU002', 'CU004', 'Project', 85.0, 'B', '2024-12-10'),
('STU002', 'CU004', 'Final', 84.0, 'B', '2025-01-18'),
('STU004', 'CU004', 'Midterm', 90.0, 'A-', '2024-11-22'),
('STU004', 'CU004', 'Project', 92.0, 'A', '2024-12-10'),
('STU004', 'CU004', 'Final', 91.0, 'A-', '2025-01-18'),
('STU005', 'CU004', 'Midterm', 76.0, 'C+', '2024-11-22'),
('STU005', 'CU004', 'Project', 78.0, 'B-', '2024-12-10'),
('STU005', 'CU004', 'Final', 77.0, 'C+', '2025-01-18');

-- English Literature (CU005) Grades
INSERT INTO grades (student_code, course_code, exam_type, marks, letter_grade, grade_date) VALUES
('STU001', 'CU005', 'Essay', 95.0, 'A', '2024-11-25'),
('STU001', 'CU005', 'Midterm', 93.0, 'A', '2024-12-05'),
('STU001', 'CU005', 'Final', 94.0, 'A', '2025-01-20'),
('STU003', 'CU005', 'Essay', 78.0, 'B-', '2024-11-25'),
('STU003', 'CU005', 'Midterm', 80.0, 'B-', '2024-12-05'),
('STU003', 'CU005', 'Final', 79.0, 'B-', '2025-01-20'),
('STU004', 'CU005', 'Essay', 88.0, 'B+', '2024-11-25'),
('STU004', 'CU005', 'Midterm', 90.0, 'A-', '2024-12-05'),
('STU004', 'CU005', 'Final', 89.0, 'B+', '2025-01-20');

-- Additional grades for more students and courses
INSERT INTO grades (student_code, course_code, exam_type, marks, letter_grade, grade_date) VALUES
-- Computer Science (CU007)
('STU001', 'CU007', 'Programming Project', 98.0, 'A', '2024-12-01'),
('STU001', 'CU007', 'Midterm', 96.0, 'A', '2024-11-28'),
('STU001', 'CU007', 'Final', 97.0, 'A', '2025-01-22'),
('STU003', 'CU007', 'Programming Project', 85.0, 'B', '2024-12-01'),
('STU003', 'CU007', 'Midterm', 82.0, 'B', '2024-11-28'),
('STU003', 'CU007', 'Final', 84.0, 'B', '2025-01-22'),

-- History (CU006)
('STU002', 'CU006', 'Essay', 80.0, 'B-', '2024-12-08'),
('STU002', 'CU006', 'Midterm', 78.0, 'B-', '2024-11-30'),
('STU002', 'CU006', 'Final', 79.0, 'B-', '2025-01-24'),
('STU004', 'CU006', 'Essay', 92.0, 'A', '2024-12-08'),
('STU004', 'CU006', 'Midterm', 90.0, 'A-', '2024-11-30'),
('STU004', 'CU006', 'Final', 91.0, 'A-', '2025-01-24'),

-- Art & Design (CU008)
('STU003', 'CU008', 'Portfolio', 88.0, 'B+', '2024-12-12'),
('STU003', 'CU008', 'Midterm', 85.0, 'B', '2024-12-03'),
('STU003', 'CU008', 'Final', 87.0, 'B+', '2025-01-25'),
('STU005', 'CU008', 'Portfolio', 92.0, 'A', '2024-12-12'),
('STU005', 'CU008', 'Midterm', 90.0, 'A-', '2024-12-03'),
('STU005', 'CU008', 'Final', 91.0, 'A-', '2025-01-25'),

-- Physical Education (CU009)
('STU002', 'CU009', 'Fitness Test', 85.0, 'B', '2024-12-15'),
('STU002', 'CU009', 'Skills Assessment', 88.0, 'B+', '2025-01-05'),
('STU005', 'CU009', 'Fitness Test', 92.0, 'A', '2024-12-15'),
('STU005', 'CU009', 'Skills Assessment', 90.0, 'A-', '2025-01-05'),

-- Music (CU010)
('STU001', 'CU010', 'Performance', 95.0, 'A', '2024-12-18'),
('STU001', 'CU010', 'Theory Test', 93.0, 'A', '2025-01-08'),
('STU004', 'CU010', 'Performance', 88.0, 'B+', '2024-12-18'),
('STU004', 'CU010', 'Theory Test', 85.0, 'B', '2025-01-08');

-- Re-enable foreign key checks
SET FOREIGN_KEY_CHECKS = 1;

-- =============================================
-- VERIFICATION QUERIES
-- =============================================

-- Count records in each table
SELECT 'Users' as TableName, COUNT(*) as RecordCount FROM users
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

-- Show sample data
SELECT '=== SAMPLE STUDENTS ===' as Info;
SELECT student_code, first_name, last_name, gender, registration_date 
FROM students 
LIMIT 5;

SELECT '=== SAMPLE COURSES ===' as Info;
SELECT course_code, course_name, course_hours, assigned_teacher 
FROM courses 
LIMIT 5;

SELECT '=== SAMPLE ENROLLMENTS ===' as Info;
SELECT e.student_code, s.first_name, s.last_name, c.course_name, e.enrollment_date
FROM enrollments e
JOIN students s ON e.student_code = s.student_code
JOIN courses c ON e.course_code = c.course_code
LIMIT 10;

SELECT '=== SAMPLE ATTENDANCE ===' as Info;
SELECT a.student_code, s.first_name, c.course_name, a.attendance_date, 
       CASE WHEN a.is_present THEN 'Present' ELSE 'Absent' END as status
FROM attendance a
JOIN students s ON a.student_code = s.student_code
JOIN courses c ON a.course_code = c.course_code
ORDER BY a.attendance_date DESC
LIMIT 10;

SELECT '=== SAMPLE GRADES ===' as Info;
SELECT g.student_code, s.first_name, c.course_name, g.exam_type, g.marks, g.letter_grade
FROM grades g
JOIN students s ON g.student_code = s.student_code
JOIN courses c ON g.course_code = c.course_code
ORDER BY g.grade_date DESC
LIMIT 10;

-- =============================================
-- END OF TEST DATA SCRIPT
-- =============================================

-- Summary
SELECT '=====================================' as Summary;
SELECT 'Test Data Successfully Inserted!' as Message;
SELECT '=====================================' as Summary;
SELECT '' as Info;
SELECT 'Default Login Credentials:' as Info;
SELECT '  Admin: admin / admin123' as Info;
SELECT '  Teachers: TEA001-TEA005 / password123' as Info;
SELECT '  Students: STU001-STU020 / password123' as Info;
SELECT '' as Info;
SELECT 'Database is ready for testing!' as Status;

-- EduLog Database Schema
-- MySQL Database Setup Script

CREATE DATABASE IF NOT EXISTS edulog_db;
USE edulog_db;

-- Users Table
CREATE TABLE IF NOT EXISTS users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    email VARCHAR(100) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    role ENUM('Teacher', 'Student') NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

-- Students Table (Extended info for students)
CREATE TABLE IF NOT EXISTS students (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    first_name VARCHAR(50) NOT NULL,
    last_name VARCHAR(50) NOT NULL,
    student_code VARCHAR(20) NOT NULL UNIQUE,
    class VARCHAR(50),
    gender ENUM('Male', 'Female', 'Other') DEFAULT 'Male',
    phone VARCHAR(20),
    address TEXT,
    birthdate DATE,
    photo LONGBLOB,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
);

-- Attendance Table
CREATE TABLE IF NOT EXISTS attendance (
    id INT AUTO_INCREMENT PRIMARY KEY,
    student_id INT NOT NULL,
    date DATE NOT NULL,
    status ENUM('Present', 'Absent', 'Late', 'Excused') NOT NULL,
    notes TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (student_id) REFERENCES students(id) ON DELETE CASCADE
);

-- Grades Table
CREATE TABLE IF NOT EXISTS grades (
    id INT AUTO_INCREMENT PRIMARY KEY,
    student_id INT NOT NULL,
    subject VARCHAR(100) NOT NULL,
    grade DECIMAL(5,2) NOT NULL,
    max_grade DECIMAL(5,2) DEFAULT 100,
    exam_type VARCHAR(50),
    date DATE NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (student_id) REFERENCES students(id) ON DELETE CASCADE
);

-- Course Table (for Windows Forms compatibility)
CREATE TABLE IF NOT EXISTS course (
    id INT AUTO_INCREMENT PRIMARY KEY,
    CourseName VARCHAR(100) NOT NULL UNIQUE,
    period INT DEFAULT 40,
    description TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Sample Data
-- Password: 'password123' hashed with SHA256
INSERT INTO users (username, email, password, role) VALUES
('teacher1', 'teacher@edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Teacher'),
('student1', 'student@edulog.com', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 'Student');

-- Sample student data with gender
INSERT INTO students (user_id, first_name, last_name, student_code, class, gender, phone, birthdate) VALUES
(2, 'John', 'Doe', 'STU001', 'Grade 10-A', 'Male', '123-456-7890', '2008-05-15');

-- Sample attendance records
INSERT INTO attendance (student_id, date, status, notes) VALUES
(1, '2025-01-10', 'Present', 'On time'),
(1, '2025-01-11', 'Present', 'On time'),
(1, '2025-01-12', 'Late', 'Arrived 15 minutes late'),
(1, '2025-01-13', 'Present', 'On time'),
(1, '2025-01-14', 'Absent', 'Sick leave');

-- Sample grades
INSERT INTO grades (student_id, subject, grade, max_grade, exam_type, date) VALUES
(1, 'Mathematics', 85.5, 100, 'Midterm', '2025-01-15'),
(1, 'Physics', 78.0, 100, 'Quiz', '2025-01-16'),
(1, 'Chemistry', 92.0, 100, 'Lab Report', '2025-01-17'),
(1, 'English', 88.5, 100, 'Essay', '2025-01-18'),
(1, 'History', 81.0, 100, 'Final', '2025-01-19');

-- Sample courses (for Windows Forms compatibility)
INSERT INTO course (CourseName, period, description) VALUES
('Mathematics', 40, 'Advanced Mathematics'),
('Physics', 40, 'General Physics'),
('Chemistry', 40, 'Organic Chemistry'),
('English', 40, 'English Literature'),
('History', 40, 'World History');

-- Create indexes for better performance
CREATE INDEX idx_attendance_student ON attendance(student_id);
CREATE INDEX idx_attendance_date ON attendance(date);
CREATE INDEX idx_grades_student ON grades(student_id);
CREATE INDEX idx_grades_subject ON grades(subject);
CREATE INDEX idx_students_gender ON students(gender);
CREATE INDEX idx_students_user ON students(user_id);
CREATE INDEX idx_users_username ON users(username);
CREATE INDEX idx_users_email ON users(email);

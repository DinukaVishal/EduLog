-- =============================================
-- EduLog Database Schema
-- Version: 2.0 (Corrected)
-- Date: January 27, 2025
-- Database: edulog_db
-- =============================================

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

-- =============================================
-- Create Database
-- =============================================

CREATE DATABASE IF NOT EXISTS `edulog_db` 
DEFAULT CHARACTER SET utf8mb4 
COLLATE utf8mb4_unicode_ci;

USE `edulog_db`;

-- =============================================
-- Table: admins
-- Description: Administrator accounts
-- =============================================

DROP TABLE IF EXISTS `admins`;

CREATE TABLE `admins` (
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL COMMENT 'SHA-256 hashed password',
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`username`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Insert default admin (password: admin123)
INSERT INTO `admins` (`username`, `password`, `created_at`, `updated_at`) VALUES
('admin', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', NOW(), NOW());

-- =============================================
-- Table: teachers
-- Description: Teacher profiles and credentials
-- =============================================

DROP TABLE IF EXISTS `teachers`;

CREATE TABLE `teachers` (
  `teacher_code` varchar(20) NOT NULL,
  `password` varchar(255) NOT NULL COMMENT 'SHA-256 hashed password',
  `first_name` varchar(100) NOT NULL,
  `last_name` varchar(100) NOT NULL,
  `email` varchar(255) DEFAULT NULL,
  `gender` enum('Male','Female','Other') DEFAULT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`teacher_code`),
  UNIQUE KEY `email` (`email`),
  KEY `idx_name` (`first_name`,`last_name`),
  KEY `idx_email` (`email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: students
-- Description: Student profiles and credentials
-- =============================================

DROP TABLE IF EXISTS `students`;

CREATE TABLE `students` (
  `student_code` varchar(20) NOT NULL,
  `password` varchar(255) NOT NULL COMMENT 'SHA-256 hashed password',
  `first_name` varchar(100) NOT NULL,
  `last_name` varchar(100) NOT NULL,
  `gender` enum('Male','Female','Other') NOT NULL,
  `address` text DEFAULT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`student_code`),
  KEY `idx_name` (`first_name`,`last_name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: courses
-- Description: Course catalog and details
-- =============================================

DROP TABLE IF EXISTS `courses`;

CREATE TABLE `courses` (
  `course_code` varchar(20) NOT NULL,
  `course_name` varchar(200) NOT NULL,
  `course_hours` int(11) NOT NULL,
  `course_description` text DEFAULT NULL,
  `assigned_teacher` varchar(20) DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`course_code`),
  KEY `idx_course_name` (`course_name`),
  KEY `idx_teacher` (`assigned_teacher`),
  CONSTRAINT `courses_ibfk_1` FOREIGN KEY (`assigned_teacher`) REFERENCES `teachers` (`teacher_code`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: enrollments
-- Description: Student course enrollments
-- =============================================

DROP TABLE IF EXISTS `enrollments`;

CREATE TABLE `enrollments` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `student_code` varchar(20) NOT NULL,
  `course_code` varchar(20) NOT NULL,
  `enrolled_date` timestamp NOT NULL DEFAULT current_timestamp(),
  `status` enum('active','completed','dropped') DEFAULT 'active',
  PRIMARY KEY (`id`),
  UNIQUE KEY `unique_enrollment` (`student_code`,`course_code`),
  KEY `idx_student_code` (`student_code`),
  KEY `idx_course_code` (`course_code`),
  CONSTRAINT `enrollments_ibfk_1` FOREIGN KEY (`student_code`) REFERENCES `students` (`student_code`) ON DELETE CASCADE,
  CONSTRAINT `enrollments_ibfk_2` FOREIGN KEY (`course_code`) REFERENCES `courses` (`course_code`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- =============================================
-- Table: attendance
-- Description: Daily student attendance records
-- =============================================

DROP TABLE IF EXISTS `attendance`;

CREATE TABLE `attendance` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `student_code` varchar(20) NOT NULL,
  `course_code` varchar(20) NOT NULL,
  `is_present` tinyint(1) NOT NULL DEFAULT 0,
  `attendance_date` date NOT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`id`),
  UNIQUE KEY `unique_attendance` (`student_code`,`course_code`,`attendance_date`),
  KEY `idx_student` (`student_code`),
  KEY `idx_course` (`course_code`),
  KEY `idx_date` (`attendance_date`),
  CONSTRAINT `attendance_ibfk_1` FOREIGN KEY (`student_code`) REFERENCES `students` (`student_code`) ON DELETE CASCADE,
  CONSTRAINT `attendance_ibfk_2` FOREIGN KEY (`course_code`) REFERENCES `courses` (`course_code`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: grades
-- Description: Student grades and assessment records
-- =============================================

DROP TABLE IF EXISTS `grades`;

CREATE TABLE `grades` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `student_code` varchar(20) NOT NULL,
  `course_code` varchar(20) NOT NULL,
  `teacher_code` varchar(20) NOT NULL,
`grade` varchar(5) DEFAULT NULL COMMENT 'Letter grade (A+, A, A-, B+, etc.)',
  `marks` decimal(5,2) DEFAULT NULL COMMENT 'Numerical marks',
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`id`),
  UNIQUE KEY `unique_grade` (`student_code`,`course_code`),
  KEY `idx_student` (`student_code`),
  KEY `idx_course` (`course_code`),
  KEY `idx_teacher` (`teacher_code`),
  CONSTRAINT `grades_ibfk_1` FOREIGN KEY (`student_code`) REFERENCES `students` (`student_code`) ON DELETE CASCADE,
  CONSTRAINT `grades_ibfk_2` FOREIGN KEY (`course_code`) REFERENCES `courses` (`course_code`) ON DELETE CASCADE,
  CONSTRAINT `grades_ibfk_3` FOREIGN KEY (`teacher_code`) REFERENCES `teachers` (`teacher_code`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Database Structure Summary
-- =============================================

SELECT '=====================================' as Summary;
SELECT 'Database Schema Created Successfully!' as Message;
SELECT '=====================================' as Summary;
SELECT '' as Info;
SELECT 'Tables Created:' as Info;
SELECT '  1. admins - Administrator accounts' as Info;
SELECT '  2. teachers - Teacher profiles' as Info;
SELECT '  3. students - Student profiles' as Info;
SELECT '  4. courses - Course catalog' as Info;
SELECT '  5. enrollments - Student enrollments' as Info;
SELECT '  6. attendance - Attendance records' as Info;
SELECT '  7. grades - Grade records' as Info;
SELECT '' as Info;
SELECT 'Default Admin Created:' as Info;
SELECT '  Username: admin' as Info;
SELECT '  Password: admin123' as Info;
SELECT '' as Info;
SELECT 'Database is ready for data!' as Status;

COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

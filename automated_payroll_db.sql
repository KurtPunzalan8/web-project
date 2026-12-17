-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 11, 2026 at 06:10 PM
-- Server version: 10.11.16-MariaDB
-- PHP Version: 8.3.36

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `automated_payroll_db`
--

-- --------------------------------------------------------

--
-- Table structure for table `attendance`
--

CREATE TABLE `attendance` (
  `attendance_id` int(11) NOT NULL,
  `employee_id` int(11) NOT NULL,
  `attendance_date` date NOT NULL,
  `time_in` time DEFAULT NULL,
  `time_out` time DEFAULT NULL,
  `attendance_status` enum('Present','Late','Absent','Half Day','On Leave') DEFAULT 'Present',
  `remarks` text DEFAULT NULL,
  `created_at` timestamp NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `attendance`
--

INSERT INTO `attendance` (`attendance_id`, `employee_id`, `attendance_date`, `time_in`, `time_out`, `attendance_status`, `remarks`, `created_at`) VALUES
(9, 5, '2026-12-11', '08:00:00', '18:00:00', 'Present', NULL, '2026-12-11 15:23:02');

-- --------------------------------------------------------

--
-- Table structure for table `audit_logs`
--

CREATE TABLE `audit_logs` (
  `log_id` int(11) NOT NULL,
  `user_id` int(11) DEFAULT NULL,
  `action` varchar(100) NOT NULL,
  `description` text DEFAULT NULL,
  `ip_address` varchar(45) DEFAULT NULL,
  `created_at` timestamp NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `departments`
--

CREATE TABLE `departments` (
  `department_id` int(11) NOT NULL,
  `department_name` varchar(100) NOT NULL,
  `description` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `employees`
--

CREATE TABLE `employees` (
  `employee_id` int(11) NOT NULL,
  `employee_code` varchar(30) NOT NULL,
  `user_id` int(11) DEFAULT NULL,
  `first_name` varchar(100) NOT NULL,
  `last_name` varchar(100) NOT NULL,
  `email` varchar(150) DEFAULT NULL,
  `phone` varchar(30) DEFAULT NULL,
  `address` text DEFAULT NULL,
  `department_id` int(11) DEFAULT NULL,
  `position_id` int(11) DEFAULT NULL,
  `hire_date` date DEFAULT NULL,
  `employment_status` enum('Active','Inactive','Resigned','Terminated') DEFAULT 'Active'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `employees`
--

INSERT INTO `employees` (`employee_id`, `employee_code`, `user_id`, `first_name`, `last_name`, `email`, `phone`, `address`, `department_id`, `position_id`, `hire_date`, `employment_status`) VALUES
(1, 'EMP20261204012247645', 8, 'Juan', 'Dela Cruz', NULL, '09123456789', 'bataan', NULL, 7, NULL, 'Inactive'),
(2, 'EMP20261204123709510', NULL, 'joshua', 'relos', NULL, '091233456677', 'ahdjadksd', NULL, 4, NULL, 'Active'),
(5, 'EMP20261205235612828', 7, 'claire', 'umali', NULL, '0912345678', 'sccvsdvddv', NULL, 5, NULL, 'Active'),
(8, 'EMP20261206170511717', NULL, 'norie', 'sanantonio', NULL, '09111111112', '', NULL, 7, NULL, 'Inactive'),
(10, 'EMP20261211020242151', NULL, 'reneboy', 'salinel', NULL, '09222222223', '', NULL, 5, NULL, 'Inactive'),
(11, 'EMP20261211093848982', 11, 'wong', 'guy', NULL, '09111111111', '', NULL, 7, NULL, 'Inactive'),
(12, 'EMP20261211094525004', NULL, 'punzalan', 'kurt', NULL, '09999999999', '', NULL, 6, NULL, 'Inactive'),
(13, 'EMP20261211105641242', 14, 'Ian', 'Ponayo', NULL, '09123456789', '', NULL, 5, NULL, 'Active'),
(14, 'EMP20261211110320869', NULL, 'Ian', 'Hilario', NULL, '09112331312', '', NULL, 7, NULL, 'Active'),
(15, 'EMP20261211110458373', NULL, 'brody', 'one', NULL, '09111111111', '', NULL, 4, NULL, 'Active'),
(16, 'EMP20261211110520092', NULL, 'layla', 'one', NULL, '09222222222', '', NULL, 4, NULL, 'Inactive'),
(17, 'EMP20261211200914373', NULL, 'Jen', 'Oliveros', NULL, '09333333333', 'wahahaha', NULL, 7, NULL, 'Active'),
(18, 'EMP20261211221436538', NULL, 'derick', 'morales', NULL, '09444444444', '', NULL, 5, NULL, 'Active');

-- --------------------------------------------------------

--
-- Table structure for table `employee_salaries`
--

CREATE TABLE `employee_salaries` (
  `salary_id` int(11) NOT NULL,
  `employee_id` int(11) NOT NULL,
  `pay_basis` enum('Monthly','Daily','Hourly') NOT NULL,
  `basic_rate` decimal(12,2) NOT NULL,
  `overtime_multiplier` decimal(5,2) DEFAULT 1.25,
  `standard_hours_per_day` decimal(4,2) DEFAULT 8.00,
  `effective_date` date NOT NULL,
  `end_date` date DEFAULT NULL,
  `salary_status` enum('Active','Inactive') DEFAULT 'Active',
  `created_at` timestamp NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `employee_salaries`
--

INSERT INTO `employee_salaries` (`salary_id`, `employee_id`, `pay_basis`, `basic_rate`, `overtime_multiplier`, `standard_hours_per_day`, `effective_date`, `end_date`, `salary_status`, `created_at`) VALUES
(1, 1, 'Monthly', 19693.00, 1.25, 8.00, '2026-12-06', NULL, 'Active', '2026-12-06 04:39:55'),
(2, 2, 'Monthly', 19693.00, 1.25, 8.00, '2026-12-06', NULL, 'Active', '2026-12-06 04:39:55'),
(3, 5, 'Monthly', 19693.00, 1.25, 8.00, '2026-12-06', NULL, 'Active', '2026-12-06 04:39:55'),
(4, 8, 'Monthly', 19693.00, 1.25, 8.00, '2026-12-06', NULL, 'Active', '2026-12-06 09:20:10'),
(6, 10, 'Monthly', 19693.00, 1.25, 8.00, '2026-12-11', NULL, 'Active', '2026-12-10 18:02:42'),
(7, 11, 'Monthly', 19693.00, 1.25, 8.00, '2026-12-11', NULL, 'Active', '2026-12-11 01:38:49'),
(8, 12, 'Monthly', 19693.00, 1.25, 8.00, '2026-12-11', NULL, 'Active', '2026-12-11 01:45:25'),
(9, 13, 'Monthly', 19693.00, 1.25, 8.00, '2026-12-11', NULL, 'Active', '2026-12-11 02:56:41'),
(10, 14, 'Monthly', 19693.00, 1.25, 8.00, '2026-12-11', NULL, 'Active', '2026-12-11 03:03:20'),
(11, 15, 'Monthly', 19693.00, 1.25, 8.00, '2026-12-11', NULL, 'Active', '2026-12-11 03:04:58'),
(12, 16, 'Monthly', 19693.00, 1.25, 8.00, '2026-12-11', NULL, 'Active', '2026-12-11 03:05:20'),
(13, 17, 'Monthly', 19693.00, 1.25, 8.00, '2026-12-11', NULL, 'Active', '2026-12-11 12:09:14'),
(14, 18, 'Monthly', 19693.00, 1.25, 8.00, '2026-12-11', NULL, 'Active', '2026-12-11 14:14:36');

-- --------------------------------------------------------

--
-- Table structure for table `leave_requests`
--

CREATE TABLE `leave_requests` (
  `leave_id` int(11) NOT NULL,
  `employee_id` int(11) NOT NULL,
  `leave_type` enum('Vacation Leave','Sick Leave','Emergency Leave','Maternity Leave','Paternity Leave','Other') NOT NULL,
  `start_date` date NOT NULL,
  `end_date` date NOT NULL,
  `reason` text DEFAULT NULL,
  `leave_status` enum('Pending','Approved','Rejected') DEFAULT 'Pending',
  `reviewed_by` int(11) DEFAULT NULL,
  `review_remarks` text DEFAULT NULL,
  `date_requested` timestamp NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `payroll_deductions`
--

CREATE TABLE `payroll_deductions` (
  `deduction_id` int(11) NOT NULL,
  `payroll_id` int(11) NOT NULL,
  `deduction_name` varchar(100) NOT NULL,
  `deduction_amount` decimal(12,2) NOT NULL DEFAULT 0.00,
  `description` text DEFAULT NULL,
  `created_at` timestamp NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `payroll_records`
--

CREATE TABLE `payroll_records` (
  `payroll_id` int(11) NOT NULL,
  `employee_id` int(11) NOT NULL,
  `period_start` date NOT NULL,
  `period_end` date NOT NULL,
  `basic_pay` decimal(12,2) DEFAULT 0.00,
  `overtime_pay` decimal(12,2) DEFAULT 0.00,
  `other_allowances` decimal(12,2) DEFAULT 0.00,
  `gross_pay` decimal(12,2) DEFAULT 0.00,
  `total_deductions` decimal(12,2) DEFAULT 0.00,
  `net_pay` decimal(12,2) DEFAULT 0.00,
  `payment_date` date DEFAULT NULL,
  `payroll_status` enum('Draft','Approved','Paid') DEFAULT 'Draft',
  `generated_at` timestamp NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `payroll_records`
--

INSERT INTO `payroll_records` (`payroll_id`, `employee_id`, `period_start`, `period_end`, `basic_pay`, `overtime_pay`, `other_allowances`, `gross_pay`, `total_deductions`, `net_pay`, `payment_date`, `payroll_status`, `generated_at`) VALUES
(4, 8, '2026-12-01', '2026-12-15', 9846.50, 0.00, 500.00, 10346.50, 0.00, 10346.50, NULL, 'Paid', '2026-12-06 09:30:09'),
(5, 5, '2026-12-01', '2026-12-15', 9846.50, 279.73, 500.00, 10626.23, 400.00, 10226.23, NULL, 'Approved', '2026-12-10 15:18:30'),
(6, 1, '2026-12-01', '2026-12-15', 9846.50, 200.00, 300.00, 10346.50, 100.00, 10246.50, NULL, 'Draft', '2026-12-10 16:02:42'),
(8, 2, '2026-12-01', '2026-12-15', 9846.50, 500.00, 1000.00, 11346.50, 300.00, 11046.50, NULL, 'Draft', '2026-12-10 17:59:59'),
(9, 12, '2026-12-01', '2026-12-15', 9846.50, 279.73, 0.00, 10126.23, 0.00, 10126.23, NULL, 'Draft', '2026-12-11 01:48:50');

-- --------------------------------------------------------

--
-- Table structure for table `positions`
--

CREATE TABLE `positions` (
  `position_id` int(11) NOT NULL,
  `position_name` varchar(100) NOT NULL,
  `department_id` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `positions`
--

INSERT INTO `positions` (`position_id`, `position_name`, `department_id`) VALUES
(1, 'Manager', NULL),
(2, 'HR Staff', NULL),
(3, 'Payroll Officer', NULL),
(4, 'Accountant', NULL),
(5, 'IT Staff', NULL),
(6, 'Administrative Assistant', NULL),
(7, 'Employee', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `roles`
--

CREATE TABLE `roles` (
  `role_id` int(11) NOT NULL,
  `role_name` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `roles`
--

INSERT INTO `roles` (`role_id`, `role_name`) VALUES
(1, 'Administrator'),
(4, 'Employee'),
(2, 'HR Staff'),
(7, 'IT Support'),
(3, 'Payroll Officer'),
(5, 'SUPERADMIN'),
(6, 'USER');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `user_id` int(11) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password_hash` varchar(255) NOT NULL,
  `role_id` int(11) NOT NULL,
  `account_status` enum('Active','Inactive') DEFAULT 'Active',
  `created_at` timestamp NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`user_id`, `username`, `password_hash`, `role_id`, `account_status`, `created_at`) VALUES
(1, 'admin', '$2a$11$ZSi2CqanwRns12XpbPxmB.cDptL0PnqxaLZ93jqtdeegflsnL.0n2', 1, 'Active', '2026-12-03 06:16:06'),
(3, 'superadmin', '$2a$11$14JnRYkeL4Ld7D5hRZ.Zhet3iiAFRl9AC.bjvG181vqV2H4RDKl.G', 5, 'Active', '2026-12-06 18:43:01'),
(7, 'User', '$2a$11$w.YavsZLgENpKTcTAoYyF.dpT.xVUOfEYfNd4TJIb.pdppI.wj4si', 6, 'Active', '2026-12-08 17:11:36'),
(8, 'JuanDelaCruz', '$2a$11$hPqRDBSTe03PncYjpIp0m.5.euyMqMpPiwHBOvahsKzu2Ji2tHGAG', 6, 'Active', '2026-12-10 16:05:42'),
(11, 'wong1', '$2a$11$N5/eRxqoF2SYnVrmgwWU1.4fOXIXyNEg2Q0nJdygC8Zme0qc5skBq', 6, 'Active', '2026-12-11 01:40:37'),
(13, 'punzalan1', '$2a$11$L1f1KTIeqgHCWifOPC8wceJyuH3DBbvNyAouxJCnsY6mV5HxjyHzK', 1, 'Active', '2026-12-11 01:47:33'),
(14, 'Ianpopo', '$2a$11$ESlI.WZ1ruSsoSgqtAzB/OQeIgUTdurrEZ/IC55/U/xyTlsmNUfQW', 1, 'Active', '2026-12-11 02:57:59');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `attendance`
--
ALTER TABLE `attendance`
  ADD PRIMARY KEY (`attendance_id`),
  ADD UNIQUE KEY `employee_id` (`employee_id`,`attendance_date`);

--
-- Indexes for table `audit_logs`
--
ALTER TABLE `audit_logs`
  ADD PRIMARY KEY (`log_id`),
  ADD KEY `user_id` (`user_id`);

--
-- Indexes for table `departments`
--
ALTER TABLE `departments`
  ADD PRIMARY KEY (`department_id`),
  ADD UNIQUE KEY `department_name` (`department_name`);

--
-- Indexes for table `employees`
--
ALTER TABLE `employees`
  ADD PRIMARY KEY (`employee_id`),
  ADD UNIQUE KEY `employee_code` (`employee_code`),
  ADD UNIQUE KEY `user_id` (`user_id`),
  ADD UNIQUE KEY `email` (`email`),
  ADD KEY `department_id` (`department_id`),
  ADD KEY `position_id` (`position_id`);

--
-- Indexes for table `employee_salaries`
--
ALTER TABLE `employee_salaries`
  ADD PRIMARY KEY (`salary_id`),
  ADD KEY `idx_employee_salary` (`employee_id`),
  ADD KEY `idx_effective_date` (`effective_date`);

--
-- Indexes for table `leave_requests`
--
ALTER TABLE `leave_requests`
  ADD PRIMARY KEY (`leave_id`),
  ADD KEY `employee_id` (`employee_id`),
  ADD KEY `reviewed_by` (`reviewed_by`);

--
-- Indexes for table `payroll_deductions`
--
ALTER TABLE `payroll_deductions`
  ADD PRIMARY KEY (`deduction_id`),
  ADD KEY `payroll_id` (`payroll_id`);

--
-- Indexes for table `payroll_records`
--
ALTER TABLE `payroll_records`
  ADD PRIMARY KEY (`payroll_id`),
  ADD UNIQUE KEY `employee_id` (`employee_id`,`period_start`,`period_end`);

--
-- Indexes for table `positions`
--
ALTER TABLE `positions`
  ADD PRIMARY KEY (`position_id`),
  ADD KEY `department_id` (`department_id`);

--
-- Indexes for table `roles`
--
ALTER TABLE `roles`
  ADD PRIMARY KEY (`role_id`),
  ADD UNIQUE KEY `role_name` (`role_name`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`user_id`),
  ADD UNIQUE KEY `username` (`username`),
  ADD KEY `role_id` (`role_id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `attendance`
--
ALTER TABLE `attendance`
  MODIFY `attendance_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT for table `audit_logs`
--
ALTER TABLE `audit_logs`
  MODIFY `log_id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `departments`
--
ALTER TABLE `departments`
  MODIFY `department_id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `employees`
--
ALTER TABLE `employees`
  MODIFY `employee_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=19;

--
-- AUTO_INCREMENT for table `employee_salaries`
--
ALTER TABLE `employee_salaries`
  MODIFY `salary_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=15;

--
-- AUTO_INCREMENT for table `leave_requests`
--
ALTER TABLE `leave_requests`
  MODIFY `leave_id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `payroll_deductions`
--
ALTER TABLE `payroll_deductions`
  MODIFY `deduction_id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `payroll_records`
--
ALTER TABLE `payroll_records`
  MODIFY `payroll_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT for table `positions`
--
ALTER TABLE `positions`
  MODIFY `position_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `roles`
--
ALTER TABLE `roles`
  MODIFY `role_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `user_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=16;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `attendance`
--
ALTER TABLE `attendance`
  ADD CONSTRAINT `attendance_ibfk_1` FOREIGN KEY (`employee_id`) REFERENCES `employees` (`employee_id`);

--
-- Constraints for table `audit_logs`
--
ALTER TABLE `audit_logs`
  ADD CONSTRAINT `audit_logs_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE SET NULL;

--
-- Constraints for table `employees`
--
ALTER TABLE `employees`
  ADD CONSTRAINT `employees_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`),
  ADD CONSTRAINT `employees_ibfk_2` FOREIGN KEY (`department_id`) REFERENCES `departments` (`department_id`),
  ADD CONSTRAINT `employees_ibfk_3` FOREIGN KEY (`position_id`) REFERENCES `positions` (`position_id`);

--
-- Constraints for table `employee_salaries`
--
ALTER TABLE `employee_salaries`
  ADD CONSTRAINT `employee_salaries_ibfk_1` FOREIGN KEY (`employee_id`) REFERENCES `employees` (`employee_id`);

--
-- Constraints for table `leave_requests`
--
ALTER TABLE `leave_requests`
  ADD CONSTRAINT `leave_requests_ibfk_1` FOREIGN KEY (`employee_id`) REFERENCES `employees` (`employee_id`),
  ADD CONSTRAINT `leave_requests_ibfk_2` FOREIGN KEY (`reviewed_by`) REFERENCES `users` (`user_id`);

--
-- Constraints for table `payroll_deductions`
--
ALTER TABLE `payroll_deductions`
  ADD CONSTRAINT `payroll_deductions_ibfk_1` FOREIGN KEY (`payroll_id`) REFERENCES `payroll_records` (`payroll_id`) ON DELETE CASCADE;

--
-- Constraints for table `payroll_records`
--
ALTER TABLE `payroll_records`
  ADD CONSTRAINT `payroll_records_ibfk_1` FOREIGN KEY (`employee_id`) REFERENCES `employees` (`employee_id`);

--
-- Constraints for table `positions`
--
ALTER TABLE `positions`
  ADD CONSTRAINT `positions_ibfk_1` FOREIGN KEY (`department_id`) REFERENCES `departments` (`department_id`);

--
-- Constraints for table `users`
--
ALTER TABLE `users`
  ADD CONSTRAINT `users_ibfk_1` FOREIGN KEY (`role_id`) REFERENCES `roles` (`role_id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

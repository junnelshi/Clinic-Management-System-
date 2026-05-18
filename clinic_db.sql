-- ============================================================
--  Simple Clinic Management System - Database Schema
--  Run this in MySQL Workbench or phpMyAdmin
-- ============================================================

CREATE DATABASE IF NOT EXISTS clinic_db;
USE clinic_db;

-- USERS (Admin & Receptionist)
CREATE TABLE IF NOT EXISTS users (
    user_id     INT AUTO_INCREMENT PRIMARY KEY,
    username    VARCHAR(50)  NOT NULL UNIQUE,
    password    VARCHAR(255) NOT NULL,
    full_name   VARCHAR(100) NOT NULL,
    role        ENUM('Admin','Receptionist') NOT NULL DEFAULT 'Receptionist',
    is_active   TINYINT(1) NOT NULL DEFAULT 1,
    created_at  DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- PATIENTS
CREATE TABLE IF NOT EXISTS patients (
    patient_id   INT AUTO_INCREMENT PRIMARY KEY,
    first_name   VARCHAR(50)  NOT NULL,
    last_name    VARCHAR(50)  NOT NULL,
    birthdate    DATE,
    gender       ENUM('Male','Female','Other'),
    address      VARCHAR(255),
    contact_no   VARCHAR(20),
    email        VARCHAR(100),
    created_at   DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- DOCTORS
CREATE TABLE IF NOT EXISTS doctors (
    doctor_id    INT AUTO_INCREMENT PRIMARY KEY,
    first_name   VARCHAR(50)  NOT NULL,
    last_name    VARCHAR(50)  NOT NULL,
    specialization VARCHAR(100),
    contact_no   VARCHAR(20),
    email        VARCHAR(100),
    schedule     VARCHAR(255),
    is_active    TINYINT(1) NOT NULL DEFAULT 1,
    created_at   DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- APPOINTMENTS
CREATE TABLE IF NOT EXISTS appointments (
    appointment_id  INT AUTO_INCREMENT PRIMARY KEY,
    patient_id      INT NOT NULL,
    doctor_id       INT NOT NULL,
    appt_date       DATE NOT NULL,
    appt_time       TIME NOT NULL,
    reason          VARCHAR(255),
    status          ENUM('Pending','Done','Cancelled') NOT NULL DEFAULT 'Pending',
    notes           TEXT,
    created_at      DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (patient_id) REFERENCES patients(patient_id),
    FOREIGN KEY (doctor_id)  REFERENCES doctors(doctor_id)
);

-- BILLING
CREATE TABLE IF NOT EXISTS billing (
    bill_id         INT AUTO_INCREMENT PRIMARY KEY,
    appointment_id  INT NOT NULL UNIQUE,
    consultation_fee DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    other_charges   DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    discount        DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    total_amount    DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    payment_status  ENUM('Unpaid','Paid') NOT NULL DEFAULT 'Unpaid',
    payment_date    DATETIME,
    remarks         VARCHAR(255),
    created_at      DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (appointment_id) REFERENCES appointments(appointment_id)
);

-- ============================================================
--  SEED DATA
-- ============================================================

-- Default admin account  (password: admin123)
INSERT INTO users (username, password, full_name, role) VALUES
('admin', 'admin123', 'System Administrator', 'Admin'),
('receptionist1', 'recept123', 'Maria Santos', 'Receptionist');

-- Sample doctors
INSERT INTO doctors (first_name, last_name, specialization, contact_no, schedule) VALUES
('Juan', 'Dela Cruz', 'General Practitioner', '09171234567', 'Mon-Fri 8AM-5PM'),
('Ana', 'Reyes', 'Pediatrician', '09181234567', 'Mon-Wed-Fri 9AM-4PM');

-- Sample patients
INSERT INTO patients (first_name, last_name, birthdate, gender, contact_no) VALUES
('Jose', 'Rizal', '1990-01-15', 'Male', '09191234567'),
('Maria', 'Clara', '1995-06-20', 'Female', '09201234567');

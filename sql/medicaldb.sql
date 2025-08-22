-- Always start from master to avoid being inside the DB
USE master;
GO

-- Drop database if it already exists
IF DB_ID('MedicalDB') IS NOT NULL
BEGIN
    ALTER DATABASE MedicalDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE MedicalDB;
END;
GO

-- Create fresh database
CREATE DATABASE MedicalDB;
GO

USE MedicalDB;
GO

-- Create Doctors table
CREATE TABLE Doctors
(
    DoctorId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Specialty NVARCHAR(100) NOT NULL
);

-- Create Patients table
CREATE TABLE Patients
(
    PatientId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    DateOfBirth DATE NOT NULL
);

-- Create Appointments table
CREATE TABLE Appointments
(
    AppointmentId INT PRIMARY KEY IDENTITY(1,1),
    DoctorId INT NOT NULL,
    PatientId INT NOT NULL,
    AppointmentDate DATETIME NOT NULL,
    FOREIGN KEY (DoctorId) REFERENCES Doctors(DoctorId),
    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId)
);

-- Seed with sample data
INSERT INTO Doctors
    (Name, Specialty)
VALUES
    ('Dr. Alice Johnson', 'Cardiologist'),
    ('Dr. Michael Smith', 'Dermatologist');

INSERT INTO Patients
    (Name, DateOfBirth)
VALUES
    ('John Doe', '1990-05-15'),
    ('Jane Roe', '1985-03-22');

INSERT INTO Appointments
    (DoctorId, PatientId, AppointmentDate)
VALUES
    (1, 1, '2025-09-01 10:00'),
    (2, 2, '2025-09-02 14:30');

-- ✅ Verification queries
SELECT *
FROM Doctors;
SELECT *
FROM Patients;
SELECT *
FROM Appointments;

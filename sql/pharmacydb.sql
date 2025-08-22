-- Always start from master to avoid being inside the DB
USE master;
GO

-- Drop the database if it exists
IF DB_ID('PharmacyDB') IS NOT NULL
BEGIN
    ALTER DATABASE PharmacyDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE PharmacyDB;
END;
GO

-- Create the database
CREATE DATABASE PharmacyDB;
GO

-- Switch to the database
USE PharmacyDB;
GO

-- Create Medicines table
IF OBJECT_ID('Medicines', 'U') IS NOT NULL
    DROP TABLE Medicines;
GO

CREATE TABLE Medicines
(
    MedicineId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL
);
GO

-- Insert some sample medicines
INSERT INTO Medicines
    (Name, Price, Stock)
VALUES
    ('Paracetamol', 5.50, 100),
    ('Amoxicillin', 12.75, 50),
    ('Ibuprofen', 8.25, 75);
GO

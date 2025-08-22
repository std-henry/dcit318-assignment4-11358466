CREATE DATABASE PharmacyDB;
GO

USE PharmacyDB;
GO

-- Medicines table
CREATE TABLE Medicines
(
    MedicineId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Category NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Quantity INT NOT NULL
);
GO

-- Sales table
CREATE TABLE Sales
(
    SaleId INT PRIMARY KEY IDENTITY(1,1),
    MedicineId INT NOT NULL,
    QuantitySold INT NOT NULL,
    SaleDate DATETIME NOT NULL,
    FOREIGN KEY (MedicineId) REFERENCES Medicines(MedicineId)
);
GO

-- Sample data
INSERT INTO Medicines
    (Name, Category, Price, Quantity)
VALUES
    ('Paracetamol', 'Analgesic', 5.50, 100),
    ('Amoxicillin', 'Antibiotic', 12.75, 50);
GO

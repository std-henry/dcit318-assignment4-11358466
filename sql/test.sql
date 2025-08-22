USE PharmacyDB;
GO

IF OBJECT_ID('dbo.AddMedicine', 'P') IS NOT NULL
    DROP PROCEDURE dbo.AddMedicine;
GO

CREATE PROCEDURE dbo.AddMedicine
    @Name VARCHAR(100),
    @Category VARCHAR(100),
    @Price DECIMAL(10,2),
    @Quantity INT
AS
BEGIN
    INSERT INTO Medicines
        (Name, Category, Price, Quantity)
    VALUES
        (@Name, @Category, @Price, @Quantity);
END
GO

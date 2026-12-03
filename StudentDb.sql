-- ============================================================================
-- Student Manager — Part 3: Database Setup Script (StudentDb)
-- Compatible with both .\SQLEXPRESS and (localdb)\MSSQLLocalDB
-- ============================================================================

IF DB_ID('StudentDb') IS NULL
BEGIN
    CREATE DATABASE StudentDb;
END
GO

USE StudentDb;
GO

IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
        Id    INT IDENTITY(1,1) PRIMARY KEY,
        Name  NVARCHAR(50) NOT NULL,
        Age   INT,
        Major NVARCHAR(30),
        Grade DECIMAL(5,2)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (Name, Age, Major, Grade) VALUES
        ('Ali Hassan', 20, 'CS', 88.50),
        ('Lina Samir', 21, 'IT', 92.00),
        ('Omar Khaled', 19, 'Business', 58.25);
END
GO

SELECT * FROM dbo.Students;
GO

-- 1. Force the script to use your specific database
CREATE DATABASE [CarRecoveryDB]
GO

USE [CarRecoveryDB];
GO

CREATE TABLE dbo.CarRecoveries ( ... );

-- 2. Delete the table if it already exists so we can start fresh
IF OBJECT_ID('dbo.CarRecoveries', 'U') IS NOT NULL
    DROP TABLE dbo.CarRecoveries;
GO

-- 3. Create the table with all necessary attributes
CREATE TABLE dbo.CarRecoveries (
    -- The Number Plate is our unique "Key" for the Binary Search Tree [cite: 18, 72]
    NumberPlate VARCHAR(15) NOT NULL PRIMARY KEY,
    
    -- Vehicle and Customer Details
    CarModel VARCHAR(50) NOT NULL,
    
    -- Breakdown Information
    Issue TEXT,
    Location VARCHAR(255) NOT NULL,
    
    -- Date and Time of the incident
    BreakdownTime DATETIME DEFAULT GETDATE(),
    
    -- Status: Pending, In Progress, or Completed
    Status VARCHAR(20) DEFAULT 'Pending'
);
GO

-- 4. Add test records to verify your C# Search functionality [cite: 20, 80]
INSERT INTO dbo.CarRecoveries (NumberPlate, CarModel, Issue, Location, Status)
VALUES ('TEST-123', 'Tesla Model 3', 'Flat Battery', 'Hendon Way, London', 'Pending');

INSERT INTO dbo.CarRecoveries (NumberPlate, CarModel, Issue, Location, Status)
VALUES ('LDN-999', 'Ford Fiesta', 'Engine Overheating', 'M1 Motorway, J4', 'In Progress');
GO
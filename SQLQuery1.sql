-- =====================================================================
-- Vehicle Repair Workshop System — Database Schema
-- Spec requirements: NVARCHAR-based primary keys, NO foreign key
-- constraints at the database level (relationships are enforced in
-- the application/service layer instead).
-- =====================================================================

CREATE DATABASE WorkshopDB;
GO
USE WorkshopDB;
GO

-- =====================================================================
-- 1. CUSTOMERS
-- =====================================================================
CREATE TABLE Customers (
    CustomerId    NVARCHAR(20)  NOT NULL PRIMARY KEY,
    FullName      NVARCHAR(100) NOT NULL,
    Phone         NVARCHAR(20)  NULL,
    Email         NVARCHAR(100) NULL,
    RegisteredAt  DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- =====================================================================
-- 2. VEHICLES  (CustomerId references Customers.CustomerId — no FK)
-- =====================================================================
CREATE TABLE Vehicles (
    VehicleId     NVARCHAR(20)  NOT NULL PRIMARY KEY,
    CustomerId    NVARCHAR(20)  NOT NULL,
    Make          NVARCHAR(50)  NOT NULL,
    Model         NVARCHAR(50)  NOT NULL,
    Year          INT           NOT NULL,
    LicensePlate  NVARCHAR(20)  NOT NULL,
    Color         NVARCHAR(30)  NULL
);
GO

-- =====================================================================
-- 3. TECHNICIANS
-- =====================================================================
CREATE TABLE Technicians (
    TechnicianId    NVARCHAR(20)  NOT NULL PRIMARY KEY,
    FullName        NVARCHAR(100) NOT NULL,
    Specialization  NVARCHAR(100) NULL,
    Phone           NVARCHAR(20)  NULL,
    IsActive        BIT           NOT NULL DEFAULT 1
);
GO

-- =====================================================================
-- 4. SPARE PARTS
-- =====================================================================
CREATE TABLE SpareParts (
    PartId             NVARCHAR(20)   NOT NULL PRIMARY KEY,
    PartName           NVARCHAR(100)  NOT NULL,
    PartNumber         NVARCHAR(50)   NULL,
    QuantityInStock    INT            NOT NULL DEFAULT 0,
    LowStockThreshold  INT            NOT NULL DEFAULT 5,
    UnitPrice          DECIMAL(10,2)  NOT NULL DEFAULT 0
);
GO

-- =====================================================================
-- 5. JOB CARDS  (VehicleId / TechnicianId reference other tables — no FK)
-- =====================================================================
CREATE TABLE JobCards (
    JobCardId      NVARCHAR(20)   NOT NULL PRIMARY KEY,
    VehicleId      NVARCHAR(20)   NOT NULL,
    TechnicianId   NVARCHAR(20)   NULL,
    Description    NVARCHAR(500)  NOT NULL,
    Status         NVARCHAR(20)   NOT NULL DEFAULT 'Received',
    ReceivedAt     DATETIME       NOT NULL DEFAULT GETDATE(),
    CompletedAt    DATETIME       NULL,
    LabourCost     DECIMAL(10,2)  NOT NULL DEFAULT 0
);
GO

-- =====================================================================
-- Sample seed data
-- =====================================================================
INSERT INTO Customers (CustomerId, FullName, Phone, Email, RegisteredAt) VALUES
('CUS-000001', 'Ahmed Ali',  '0300-1234567', 'ahmed@gmail.com', GETDATE()),
('CUS-000002', 'Sara Khan',  '0301-9876543', 'sara@gmail.com',  GETDATE()),
('CUS-000003', 'Bilal Raza', '0302-5554321', 'bilal@gmail.com', GETDATE());

INSERT INTO Vehicles (VehicleId, CustomerId, Make, Model, Year, LicensePlate, Color) VALUES
('VEH-000001', 'CUS-000001', 'Toyota', 'Corolla', 2018, 'ABC-123', 'White'),
('VEH-000002', 'CUS-000001', 'Honda',  'Civic',   2020, 'XYZ-456', 'Black'),
('VEH-000003', 'CUS-000002', 'Suzuki', 'Alto',    2019, 'DEF-789', 'Red');

INSERT INTO Technicians (TechnicianId, FullName, Specialization, Phone, IsActive) VALUES
('TEC-000001', 'Usman Raza',  'Engine',     '0303-1112222', 1),
('TEC-000002', 'Ali Hassan',  'Electrical', '0304-3334444', 1),
('TEC-000003', 'Kamran Baig', 'Bodywork',   '0305-5556666', 1);

INSERT INTO SpareParts (PartId, PartName, PartNumber, QuantityInStock, LowStockThreshold, UnitPrice) VALUES
('PRT-000001', 'Engine Oil Filter',  'EF-001', 20, 5, 450.00),
('PRT-000002', 'Brake Pads (Front)', 'BP-101', 8,  3, 1200.00),
('PRT-000003', 'Air Filter',         'AF-202', 3,  5, 350.00),
('PRT-000004', 'Spark Plug Set',     'SP-303', 15, 4, 800.00),
('PRT-000005', 'Timing Belt',        'TB-404', 6,  2, 2500.00);

INSERT INTO JobCards (JobCardId, VehicleId, TechnicianId, Description, Status, ReceivedAt, CompletedAt, LabourCost) VALUES
('JOB-000001', 'VEH-000001', 'TEC-000001', 'Engine oil change and filter replacement', 'Done',       DATEADD(day, -20, GETDATE()), DATEADD(day, -19, GETDATE()), 500.00),
('JOB-000002', 'VEH-000002', 'TEC-000002', 'Electrical fault in headlights',           'InProgress', DATEADD(day, -5,  GETDATE()), NULL,                          800.00),
('JOB-000003', 'VEH-000003', 'TEC-000003', 'Brake pads replacement',                   'Received',   GETDATE(),                     NULL,                          600.00),
('JOB-000004', 'VEH-000001', 'TEC-000001', 'Timing belt replacement',                  'Done',       DATEADD(day, -45, GETDATE()), DATEADD(day, -44, GETDATE()), 1500.00);
GO

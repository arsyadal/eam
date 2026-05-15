-- EAM Lite - Database Schema
-- PostgreSQL 18

CREATE TABLE IF NOT EXISTS M_Categories (
    Id SERIAL PRIMARY KEY,
    CategoryName VARCHAR(100) NOT NULL,
    UsefulLifeYears INT NOT NULL DEFAULT 5,
    ResidualValuePercent DECIMAL(5,2) NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS T_Assets (
    Id SERIAL PRIMARY KEY,
    CategoryId INT NOT NULL REFERENCES M_Categories(Id),
    AssetCode VARCHAR(50) NOT NULL UNIQUE,
    Name VARCHAR(200) NOT NULL,
    SerialNumber VARCHAR(100),
    PurchaseDate DATE NOT NULL,
    PurchasePrice DECIMAL(18,2) NOT NULL DEFAULT 0,
    Location VARCHAR(200) NOT NULL DEFAULT '',
    Status VARCHAR(20) NOT NULL DEFAULT 'Active',
    QRCodeUrl VARCHAR(500),
    NextMaintenance DATE,
    CreatedAt TIMESTAMP NOT NULL DEFAULT NOW(),
    UpdatedAt TIMESTAMP
);

CREATE TABLE IF NOT EXISTS T_Maintenance (
    Id SERIAL PRIMARY KEY,
    AssetId INT NOT NULL REFERENCES T_Assets(Id) ON DELETE CASCADE,
    ServiceDate DATE NOT NULL,
    Description TEXT NOT NULL DEFAULT '',
    Cost DECIMAL(18,2) NOT NULL DEFAULT 0,
    PerformedBy VARCHAR(100) NOT NULL DEFAULT '',
    NextServiceDate DATE
);

-- Seed data
INSERT INTO M_Categories (CategoryName, UsefulLifeYears, ResidualValuePercent) VALUES
    ('Laptop', 4, 5),
    ('Mesin Pabrik', 10, 10),
    ('Elektronik', 5, 0),
    ('Furniture', 7, 5),
    ('Kendaraan', 8, 10)
ON CONFLICT DO NOTHING;

INSERT INTO T_Assets (CategoryId, AssetCode, Name, SerialNumber, PurchaseDate, PurchasePrice, Location, Status, NextMaintenance) VALUES
    (1, 'AST-001', 'MacBook Pro M3', 'SN-MBP-001', '2024-01-15', 25000000, 'IT Dept - Floor 2', 'Active', '2026-06-15'),
    (1, 'AST-002', 'ThinkPad X1 Carbon', 'SN-TP-002', '2024-03-20', 22000000, 'IT Dept - Floor 3', 'Active', '2026-07-20'),
    (2, 'AST-003', 'CNC Machine Model X', 'SN-CNC-003', '2023-06-01', 150000000, 'Workshop A', 'Active', '2026-05-15'),
    (2, 'AST-004', 'Hydraulic Press 500T', 'SN-HP-004', '2022-11-10', 200000000, 'Workshop B', 'InRepair', '2026-05-01'),
    (3, 'AST-005', 'Samsung 65" TV', 'SN-TV-005', '2025-02-01', 15000000, 'Meeting Room 1', 'Active', NULL)
ON CONFLICT DO NOTHING;

INSERT INTO T_Maintenance (AssetId, ServiceDate, Description, Cost, PerformedBy, NextServiceDate) VALUES
    (3, '2025-11-15', 'Routine lubrication and calibration', 2500000, 'Andi', '2026-05-15'),
    (4, '2026-04-28', 'Hydraulic fluid replacement', 5000000, 'Budi', '2026-10-28');

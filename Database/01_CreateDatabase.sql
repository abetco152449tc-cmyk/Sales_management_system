-- 01_CreateDatabase.sql
-- Creates the PharmacyInventoryDB database for the Inventory and Sales Management System.
-- Target: SQL Server Express (offline, single-instance academic prototype).
-- This script runs top-to-bottom on a fresh instance with NO manual steps.
USE master;
GO

-- Drop database if exists (for clean, repeatable setup)
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'PharmacyInventoryDB')
BEGIN
    ALTER DATABASE PharmacyInventoryDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE PharmacyInventoryDB;
END
GO

-- Create database
CREATE DATABASE PharmacyInventoryDB;
GO

USE PharmacyInventoryDB;
GO

-- ---------------------------------------------------------------------------
-- NOTE (encryption): A previous version ran `ALTER DATABASE ... SET ENCRYPTION ON`.
-- Transparent Data Encryption (TDE) requires a Database Master Key + a server
-- certificate, and is not supported on SQL Server Express. That statement
-- therefore FAILED on a clean instance and aborted setup. For this offline
-- academic prototype no data at rest is sensitive beyond passwords, which are
-- already BCrypt-hashed in the Users table, so TDE is intentionally omitted.
-- Encryption-at-rest is documented as future scope in docs/ROADMAP.md.
--
-- NOTE (reporting database): appsettings previously referenced a separate
-- "PharmacyInventoryDB_Reporting" database intended for an ETL / reporting
-- pipeline. That pipeline is designed but NOT implemented (see docs/ROADMAP.md),
-- so no reporting database is created here and the dangling ReportingConnection
-- string has been removed from appsettings.json. This is future scope.
-- ---------------------------------------------------------------------------

PRINT 'Database PharmacyInventoryDB created successfully!';
GO

-- Additive, repeatable upgrade. Back up database before executing.
USE [BepThanBBQDb];
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH('dbo.Orders','QrBankId') IS NULL ALTER TABLE dbo.Orders ADD QrBankId nvarchar(6) NULL;
IF COL_LENGTH('dbo.Orders','QrAccountNumber') IS NULL ALTER TABLE dbo.Orders ADD QrAccountNumber nvarchar(25) NULL;
IF COL_LENGTH('dbo.Orders','QrAccountHolder') IS NULL ALTER TABLE dbo.Orders ADD QrAccountHolder nvarchar(150) NULL;
IF COL_LENGTH('dbo.Orders','SePayTransactionId') IS NULL ALTER TABLE dbo.Orders ADD SePayTransactionId nvarchar(80) NULL;
IF COL_LENGTH('dbo.Orders','SePayPaidAt') IS NULL ALTER TABLE dbo.Orders ADD SePayPaidAt datetime2 NULL;
COMMIT;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Orders_SePayTransactionId' AND object_id = OBJECT_ID('dbo.Orders'))
CREATE UNIQUE INDEX IX_Orders_SePayTransactionId ON dbo.Orders(SePayTransactionId) WHERE SePayTransactionId IS NOT NULL;
GO

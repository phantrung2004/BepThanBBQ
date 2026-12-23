-- Chạy cho database BepThanBBQDb đã có dữ liệu. Không xóa dữ liệu cũ.
USE [BepThanBBQDb];
GO
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
BEGIN TRY
    BEGIN TRANSACTION;
    IF OBJECT_ID(N'dbo.DishReviews', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.DishReviews (
            Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_DishReviews PRIMARY KEY,
            DishId int NOT NULL,
            UserId nvarchar(450) NOT NULL,
            Rating int NOT NULL,
            Comment nvarchar(1000) NOT NULL,
            IsVisible bit NOT NULL,
            CreatedAt datetime2 NOT NULL,
            CONSTRAINT CK_DishReviews_Rating CHECK (Rating BETWEEN 1 AND 5),
            CONSTRAINT FK_DishReviews_Dishes_DishId FOREIGN KEY (DishId) REFERENCES dbo.Dishes(Id) ON DELETE CASCADE,
            CONSTRAINT FK_DishReviews_AspNetUsers_UserId FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE
        );
        CREATE UNIQUE INDEX IX_DishReviews_DishId_UserId ON dbo.DishReviews(DishId, UserId);
        CREATE INDEX IX_DishReviews_UserId ON dbo.DishReviews(UserId);
    END;
    IF OBJECT_ID(N'dbo.__EFMigrationsHistory', N'U') IS NOT NULL
        IF NOT EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId = N'20261130090000_AddDishReviews')
            INSERT INTO dbo.__EFMigrationsHistory(MigrationId, ProductVersion) VALUES (N'20261130090000_AddDishReviews', N'10.0.15');
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

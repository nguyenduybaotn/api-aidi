-- =========================================================================
-- Script: Tạo bảng Products và Index phục vụ dự án ASP.NET Core Web API
-- Database: BK_egmf_08092026
-- Lưu ý: Thực thi script này trong SQL Server Management Studio (SSMS) 
--        hoặc Azure Data Studio trước khi thực hiện CRUD sản phẩm.
-- =========================================================================

USE [BK_egmf_08092026];
GO

-- 1. Kiểm tra và tạo bảng Products
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Products]
    (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [ProductCode] NVARCHAR(50) NOT NULL,
        [ProductName] NVARCHAR(200) NOT NULL,
        [Price] DECIMAL(18,2) NOT NULL DEFAULT (0.00),
        [IsActive] BIT NOT NULL DEFAULT (1),
        [CreatedAt] DATETIME2(7) NOT NULL DEFAULT (SYSDATETIME()),
        CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    PRINT 'Đã tạo bảng [dbo].[Products] thành công.';
END
ELSE
BEGIN
    PRINT 'Bảng [dbo].[Products] đã tồn tại sẵn.';
END
GO

-- 2. Tạo Unique Index cho ProductCode để đảm bảo không bị trùng mã và tối ưu tốc độ tìm kiếm
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'UQ_Products_ProductCode' AND object_id = OBJECT_ID(N'[dbo].[Products]'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_Products_ProductCode] 
    ON [dbo].[Products] ([ProductCode] ASC);
    PRINT 'Đã tạo Unique Index [UQ_Products_ProductCode].';
END
GO

-- 3. Tạo Index cho ProductName và IsActive, CreatedAt để tối ưu tìm kiếm LIKE và phân trang
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_Products_Search' AND object_id = OBJECT_ID(N'[dbo].[Products]'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Products_Search] 
    ON [dbo].[Products] ([IsActive] ASC, [CreatedAt] DESC)
    INCLUDE ([ProductCode], [ProductName], [Price]);
    PRINT 'Đã tạo Index [IX_Products_Search].';
END
GO

-- 4. Chèn dữ liệu mẫu (Sample Seed Data) nếu bảng đang trống
IF NOT EXISTS (SELECT 1 FROM [dbo].[Products])
BEGIN
    INSERT INTO [dbo].[Products] ([ProductCode], [ProductName], [Price], [IsActive], [CreatedAt])
    VALUES
    (N'SP-DELL-01', N'Laptop Dell XPS 15 9530 Core i7-13700H', 38500000.00, 1, SYSDATETIME()),
    (N'SP-APPL-02', N'Apple MacBook Pro 16 inch M3 Max 36GB RAM', 89900000.00, 1, DATEADD(MINUTE, -10, SYSDATETIME())),
    (N'SP-THNK-03', N'Lenovo ThinkPad X1 Carbon Gen 11 Core i7', 42000000.00, 1, DATEADD(MINUTE, -20, SYSDATETIME())),
    (N'SP-ASUS-04', N'ASUS ROG Zephyrus G14 Gaming OLED', 48500000.00, 1, DATEADD(MINUTE, -30, SYSDATETIME())),
    (N'SP-LOGI-05', N'Chuột không dây Logitech MX Master 3S', 2250000.00, 1, DATEADD(MINUTE, -40, SYSDATETIME())),
    (N'SP-KEYB-06', N'Bàn phím cơ Keychron Q1 Pro Wireless Custom', 4390000.00, 0, DATEADD(MINUTE, -50, SYSDATETIME()));

    PRINT 'Đã chèn 6 bản ghi dữ liệu mẫu ban đầu vào bảng [dbo].[Products].';
END
GO


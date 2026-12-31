-- =========================================================================
-- Script: Tạo các Stored Procedure mẫu minh họa cho kiến trúc Web API
-- Database: BK_egmf_08092026
-- =========================================================================

USE [BK_egmf_08092026];
GO

-- 1. Stored Procedure lấy danh sách sản phẩm phân trang
CREATE OR ALTER PROCEDURE [dbo].[sp_GetProductsPaged]
    @PageIndex INT = 1,
    @PageSize INT = 10,
    @Keyword NVARCHAR(100) = NULL,
    @IsActive BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Offset INT = (@PageIndex - 1) * @PageSize;

    -- Query 1: Đếm tổng số bản ghi
    SELECT COUNT(1) AS TotalCount
    FROM [dbo].[Products]
    WHERE (@Keyword IS NULL OR [ProductCode] LIKE N'%' + @Keyword + N'%' OR [ProductName] LIKE N'%' + @Keyword + N'%')
      AND (@IsActive IS NULL OR [IsActive] = @IsActive);

    -- Query 2: Lấy dữ liệu theo phân trang
    SELECT [Id], [ProductCode], [ProductName], [Price], [IsActive], [CreatedAt]
    FROM [dbo].[Products]
    WHERE (@Keyword IS NULL OR [ProductCode] LIKE N'%' + @Keyword + N'%' OR [ProductName] LIKE N'%' + @Keyword + N'%')
      AND (@IsActive IS NULL OR [IsActive] = @IsActive)
    ORDER BY [CreatedAt] DESC
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END
GO

-- 2. Stored Procedure lấy chi tiết sản phẩm theo Id
CREATE OR ALTER PROCEDURE [dbo].[sp_GetProductById]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT [Id], [ProductCode], [ProductName], [Price], [IsActive], [CreatedAt]
    FROM [dbo].[Products]
    WHERE [Id] = @Id;
END
GO

-- 3. Stored Procedure thêm mới sản phẩm có trả về Id mới và mã lỗi
CREATE OR ALTER PROCEDURE [dbo].[sp_CreateProduct]
    @ProductCode NVARCHAR(50),
    @ProductName NVARCHAR(200),
    @Price DECIMAL(18,2),
    @IsActive BIT = 1,
    @NewId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra trùng mã
    IF EXISTS (SELECT 1 FROM [dbo].[Products] WHERE [ProductCode] = @ProductCode)
    BEGIN
        SET @NewId = -1; -- Mã lỗi trùng
        RETURN;
    END

    INSERT INTO [dbo].[Products] ([ProductCode], [ProductName], [Price], [IsActive], [CreatedAt])
    VALUES (@ProductCode, @ProductName, @Price, @IsActive, SYSDATETIME());

    SET @NewId = SCOPE_IDENTITY();
END
GO


-- =========================================================================
-- Script: Tạo bảng TaiKhoan_API và chỉ mục xác thực API
-- =========================================================================

-- 1. Tạo bảng TaiKhoan_API nếu chưa tồn tại
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TaiKhoan_API]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[TaiKhoan_API]
    (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [TenDangNhap] NVARCHAR(100) NOT NULL,
        [MatKhauHash] NVARCHAR(255) NOT NULL,
        [MatKhauSalt] NVARCHAR(100) NOT NULL,
        [HoTen] NVARCHAR(200) NOT NULL,
        [Email] NVARCHAR(150) NULL,
        [SoDienThoai] VARCHAR(20) NULL,
        [ApiKey] NVARCHAR(128) NULL,
        [VaiTro] NVARCHAR(50) NOT NULL DEFAULT (N'User'),
        [IsActive] BIT NOT NULL DEFAULT (1),
        [NgayHetHan] DATETIME2(7) NULL,
        [LanDangNhapCuoi] DATETIME2(7) NULL,
        [NgayTao] DATETIME2(7) NOT NULL DEFAULT (SYSDATETIME()),
        [GhiChu] NVARCHAR(500) NULL,
        CONSTRAINT [PK_TaiKhoan_API] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UQ_TaiKhoan_API_TenDangNhap] UNIQUE NONCLUSTERED ([TenDangNhap] ASC)
    );
    PRINT 'Đã tạo bảng [dbo].[TaiKhoan_API] thành công.';
END
ELSE
BEGIN
    PRINT 'Bảng [dbo].[TaiKhoan_API] đã tồn tại.';
END
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- 2. Tạo chỉ mục duy nhất cho ApiKey (áp dụng khi ApiKey khác NULL)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'UQ_TaiKhoan_API_ApiKey' AND object_id = OBJECT_ID(N'[dbo].[TaiKhoan_API]'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_TaiKhoan_API_ApiKey]
    ON [dbo].[TaiKhoan_API] ([ApiKey] ASC)
    WHERE [ApiKey] IS NOT NULL;
    PRINT 'Đã tạo Unique Index [UQ_TaiKhoan_API_ApiKey].';
END
GO

-- 3. Tạo tài khoản quản trị viên mặc định nếu bảng đang trống
-- Tài khoản: admin
-- Mật khẩu mặc định: Admin@123
-- ApiKey mặc định: ITSC-APIKEY-ADMIN-SECURE-2026
IF NOT EXISTS (SELECT 1 FROM [dbo].[TaiKhoan_API] WHERE [TenDangNhap] = N'admin')
BEGIN
    INSERT INTO [dbo].[TaiKhoan_API]
    (
        [TenDangNhap],
        [MatKhauHash],
        [MatKhauSalt],
        [HoTen],
        [Email],
        [SoDienThoai],
        [ApiKey],
        [VaiTro],
        [IsActive],
        [NgayTao],
        [GhiChu]
    )
    VALUES
    (
        N'admin',
        N'wpBf1VHcuICriGlRfRbxe5JzWhS7N8e0M1w1i3GZN5I=',
        N'RKXm1krWjrUkua2Aw1QzWg==',
        N'Quản trị viên Hệ thống',
        N'admin@itsc.vn',
        '0901234567',
        N'ITSC-APIKEY-ADMIN-SECURE-2026',
        N'Admin',
        1,
        SYSDATETIME(),
        N'Tài khoản quản trị mặc định khởi tạo ban đầu.'
    );
    PRINT 'Đã khởi tạo tài khoản quản trị viên mặc định: admin / Admin@123.';
END
GO


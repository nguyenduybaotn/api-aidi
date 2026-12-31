using System.Data;
using API_AIDI.Data;
using API_AIDI.Models;
using API_AIDI.Repositories.Interfaces;
using Dapper;

namespace API_AIDI.Repositories.Implementations;

/// <summary>
/// Triển khai truy xuất dữ liệu tài khoản từ bảng TaiKhoan_API trong SQL Server bằng Dapper.
/// </summary>
public class TaiKhoanApiRepository : ITaiKhoanApiRepository
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ILogger<TaiKhoanApiRepository> _logger;

    public TaiKhoanApiRepository(IDbConnectionFactory connectionFactory, ILogger<TaiKhoanApiRepository> logger)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<TaiKhoanApi?> GetByTenDangNhapAsync(string tenDangNhap, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = @"
            SELECT Id, TenDangNhap, MatKhauHash, MatKhauSalt, HoTen, Email, SoDienThoai, 
                   ApiKey, VaiTro, IsActive, NgayHetHan, LanDangNhapCuoi, NgayTao, GhiChu
            FROM [dbo].[TaiKhoan_API]
            WHERE TenDangNhap = @TenDangNhap;
        ";

        var command = new CommandDefinition(sql, new { TenDangNhap = tenDangNhap.Trim() }, cancellationToken: cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<TaiKhoanApi>(command);
    }

    /// <inheritdoc />
    public async Task<TaiKhoanApi?> GetByApiKeyAsync(string apiKey, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = @"
            SELECT Id, TenDangNhap, MatKhauHash, MatKhauSalt, HoTen, Email, SoDienThoai, 
                   ApiKey, VaiTro, IsActive, NgayHetHan, LanDangNhapCuoi, NgayTao, GhiChu
            FROM [dbo].[TaiKhoan_API]
            WHERE ApiKey = @ApiKey;
        ";

        var command = new CommandDefinition(sql, new { ApiKey = apiKey.Trim() }, cancellationToken: cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<TaiKhoanApi>(command);
    }

    /// <inheritdoc />
    public async Task<TaiKhoanApi?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = @"
            SELECT Id, TenDangNhap, MatKhauHash, MatKhauSalt, HoTen, Email, SoDienThoai, 
                   ApiKey, VaiTro, IsActive, NgayHetHan, LanDangNhapCuoi, NgayTao, GhiChu
            FROM [dbo].[TaiKhoan_API]
            WHERE Id = @Id;
        ";

        var command = new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<TaiKhoanApi>(command);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByTenDangNhapAsync(string tenDangNhap, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = @"
            SELECT CASE WHEN EXISTS (SELECT 1 FROM [dbo].[TaiKhoan_API] WHERE TenDangNhap = @TenDangNhap) 
                        THEN 1 ELSE 0 END;
        ";

        var command = new CommandDefinition(sql, new { TenDangNhap = tenDangNhap.Trim() }, cancellationToken: cancellationToken);
        var result = await connection.ExecuteScalarAsync<int>(command);
        return result == 1;
    }

    /// <inheritdoc />
    public async Task<int> CreateAsync(TaiKhoanApi taiKhoan, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = @"
            INSERT INTO [dbo].[TaiKhoan_API] 
            (
                TenDangNhap, MatKhauHash, MatKhauSalt, HoTen, Email, SoDienThoai, 
                ApiKey, VaiTro, IsActive, NgayHetHan, NgayTao, GhiChu
            )
            VALUES
            (
                @TenDangNhap, @MatKhauHash, @MatKhauSalt, @HoTen, @Email, @SoDienThoai, 
                @ApiKey, @VaiTro, @IsActive, @NgayHetHan, SYSDATETIME(), @GhiChu
            );
            SELECT CAST(SCOPE_IDENTITY() AS INT);
        ";

        var command = new CommandDefinition(sql, new
        {
            taiKhoan.TenDangNhap,
            taiKhoan.MatKhauHash,
            taiKhoan.MatKhauSalt,
            taiKhoan.HoTen,
            taiKhoan.Email,
            taiKhoan.SoDienThoai,
            taiKhoan.ApiKey,
            taiKhoan.VaiTro,
            taiKhoan.IsActive,
            taiKhoan.NgayHetHan,
            taiKhoan.GhiChu
        }, cancellationToken: cancellationToken);

        var newId = await connection.ExecuteScalarAsync<int>(command);
        return newId;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateLastLoginAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = "UPDATE [dbo].[TaiKhoan_API] SET LanDangNhapCuoi = SYSDATETIME() WHERE Id = @Id;";
        var command = new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken);

        var affected = await connection.ExecuteAsync(command);
        return affected > 0;
    }
}


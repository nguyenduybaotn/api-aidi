using System.Data;
using Microsoft.Data.SqlClient;

namespace API_AIDI.Data;

/// <summary>
/// Triển khai khởi tạo kết nối SQL Server thông qua Microsoft.Data.SqlClient.
/// Quản lý ConnectionString từ cấu hình ứng dụng (appsettings.json / Environment variables).
/// </summary>
public class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly IConfiguration _configuration;
    private readonly string _defaultConnectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));

        var connStr = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connStr))
        {
            throw new InvalidOperationException(
                "Chuỗi kết nối cơ sở dữ liệu 'DefaultConnection' chưa được cấu hình trong appsettings.json hoặc biến môi trường.");
        }

        _defaultConnectionString = connStr;
    }

    /// <summary>
    /// Tạo mới một kết nối SqlConnection theo tên connectionString (hoặc DefaultConnection nếu không truyền).
    /// </summary>
    public IDbConnection CreateConnection(string? connectionName = null)
    {
        var connStr = string.IsNullOrWhiteSpace(connectionName) || connectionName.Equals("DefaultConnection", StringComparison.OrdinalIgnoreCase)
            ? _defaultConnectionString
            : _configuration.GetConnectionString(connectionName)
              ?? throw new InvalidOperationException($"Chuỗi kết nối '{connectionName}' chưa được cấu hình trong appsettings.json.");

        return new SqlConnection(connStr);
    }

    /// <summary>
    /// Tạo mới và mở bất đồng bộ kết nối SqlConnection theo tên connectionString.
    /// </summary>
    public async Task<IDbConnection> CreateOpenConnectionAsync(string? connectionName = null, CancellationToken cancellationToken = default)
    {
        var connection = (SqlConnection)CreateConnection(connectionName);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}


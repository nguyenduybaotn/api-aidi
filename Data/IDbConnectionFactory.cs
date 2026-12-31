using System.Data;

namespace API_AIDI.Data;

/// <summary>
/// Interface cung cấp cơ chế khởi tạo kết nối cơ sở dữ liệu.
/// Giúp tách biệt logic kết nối khỏi Repository và dễ dàng viết Unit Test (mock).
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Tạo đối tượng kết nối IDbConnection đồng bộ theo tên connectionString (mặc định: DefaultConnection).
    /// </summary>
    /// <param name="connectionName">Tên ConnectionString cấu hình trong appsettings (mặc định: null hoặc DefaultConnection).</param>
    /// <returns>Đối tượng IDbConnection đã được gán ConnectionString.</returns>
    IDbConnection CreateConnection(string? connectionName = null);

    /// <summary>
    /// Tạo và mở kết nối IDbConnection bất đồng bộ theo tên connectionString.
    /// </summary>
    /// <param name="connectionName">Tên ConnectionString cấu hình trong appsettings (mặc định: null hoặc DefaultConnection).</param>
    /// <param name="cancellationToken">CancellationToken để hủy thao tác nếu cần.</param>
    /// <returns>Đối tượng IDbConnection đã được mở sẵn sàng truy vấn.</returns>
    Task<IDbConnection> CreateOpenConnectionAsync(string? connectionName = null, CancellationToken cancellationToken = default);
}


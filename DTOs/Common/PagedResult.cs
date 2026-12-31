namespace API_AIDI.DTOs.Common;

/// <summary>
/// Cấu trúc phân trang dữ liệu trả về cho danh sách.
/// </summary>
/// <typeparam name="T">Kiểu phần tử danh sách.</typeparam>
public class PagedResult<T>
{
    /// <summary>
    /// Số thứ tự trang hiện tại (bắt đầu từ 1).
    /// </summary>
    /// <example>1</example>
    public int PageIndex { get; set; } = 1;

    /// <summary>
    /// Số lượng bản ghi trên một trang.
    /// </summary>
    /// <example>10</example>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Tổng số lượng bản ghi thỏa mãn điều kiện lọc trong toàn bộ database.
    /// </summary>
    /// <example>100</example>
    public int TotalCount { get; set; }

    /// <summary>
    /// Tổng số trang tính toán được.
    /// </summary>
    /// <example>10</example>
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;

    /// <summary>
    /// Cho biết có trang trước hay không.
    /// </summary>
    /// <example>false</example>
    public bool HasPreviousPage => PageIndex > 1;

    /// <summary>
    /// Cho biết có trang kế tiếp hay không.
    /// </summary>
    /// <example>true</example>
    public bool HasNextPage => PageIndex < TotalPages;

    /// <summary>
    /// Danh sách bản ghi trên trang hiện tại.
    /// </summary>
    public IReadOnlyList<T> Items { get; set; } = [];
}


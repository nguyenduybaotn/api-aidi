namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Tham số tìm kiếm và phân trang danh sách văn bản trình ký (API_VanBan_GetList)
/// </summary>
public class VanBanFilterRequest
{
    public string? IdNguoiTao { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
    public string? IdLoaiVanBan { get; set; }
    public DateTime? TuNgay { get; set; }
    public DateTime? DenNgay { get; set; }
    public string? Keyword { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}


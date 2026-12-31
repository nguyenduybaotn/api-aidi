namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Chi tiết nhân sự tham gia xét duyệt trong cấp duyệt
/// </summary>
public class ChiTietXetDuyetDetailDto
{
    public string IdChiTietXetDuyet { get; set; } = string.Empty;
    public string Id_VB_CD { get; set; } = string.Empty;
    public string IdNhanVien { get; set; } = string.Empty;
    public string? TenNhanVien { get; set; }
    public string? IdPhongBan { get; set; }
    public string? TenPhong { get; set; }
    public int? ThuTuDuyet { get; set; }
    public bool? LaNguoiThucHien { get; set; }
    public int? Duyet { get; set; }
    public string? TenTrangThaiDuyet { get; set; }
    public string? GhiChu { get; set; }
}


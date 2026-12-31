namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Bản ghi dữ liệu trong danh sách văn bản (API_VanBan_GetList)
/// </summary>
public class VanBanListItemDto
{
    public string IdVanBan { get; set; } = string.Empty;
    public string? IdLoaiVanBan { get; set; }
    public string? TenLoaiVanBan { get; set; }
    public string? IdNguoiTao { get; set; }
    public string? TenNguoiTao { get; set; }
    public string? TieuDe { get; set; }
    public DateTime? NgayTao { get; set; }
    public string? LoaiFile { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
    public string? TenTinhTrangXetDuyet { get; set; }
    public int? DoUuTien { get; set; }
    public long? CapDangDuyet { get; set; }
    public string? IdNguoiDangDuyet { get; set; }
    public string? TenNguoiDangDuyet { get; set; }
    public int? Version { get; set; }
    public DateTime? NgayCapNhat { get; set; }
    public string? MoTa { get; set; }
}


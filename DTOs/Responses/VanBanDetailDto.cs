namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Chi tiết văn bản trình ký (API_VanBan_GetByID)
/// </summary>
public class VanBanDetailDto
{
    public string IdVanBan { get; set; } = string.Empty;
    public string? IdLoaiVanBan { get; set; }
    public string? TenLoaiVanBan { get; set; }
    public bool? DongMoc { get; set; }
    public string? LoaiGiaoDich { get; set; }
    public string? IdNguoiTao { get; set; }
    public string? TenNguoiTao { get; set; }
    public string? IdPhongBan { get; set; }
    public string? TieuDe { get; set; }
    public DateTime? NgayTao { get; set; }
    public string? DuongDanGoc { get; set; }
    public string? DuongDanXuLy { get; set; }
    public string? LoaiFile { get; set; }
    public bool? BiXoa { get; set; }
    public bool? CoDungQuyTrinhMau { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
    public int? DoUuTien { get; set; }
    public long? CapDangDuyet { get; set; }
    public string? IdNguoiDangDuyet { get; set; }
    public string? TenNguoiDangDuyet { get; set; }
    public DateTime? ThoiGianHetHan { get; set; }
    public int? Version { get; set; }
    public string? ChuKySo { get; set; }
    public int? SoLanIn { get; set; }
    public string? MoTa { get; set; }
    public DateTime? NgayCapNhat { get; set; }
    public string? Text1 { get; set; }
}


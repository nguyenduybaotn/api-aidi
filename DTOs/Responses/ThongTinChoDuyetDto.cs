namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Thông tin chờ duyệt hiện tại của văn bản (API_XetDuyet_GetThongTinChoDuyet)
/// </summary>
public class ThongTinChoDuyetDto
{
    public string IdVanBan { get; set; } = string.Empty;
    public string? TieuDe { get; set; }
    public string? IdLoaiVanBan { get; set; }
    public string? TenLoaiVanBan { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
    public long? CapDangDuyet { get; set; }
    public string? IdNguoiDangDuyet { get; set; }
    public string? TenNguoiDangDuyet { get; set; }
    public int? Version { get; set; }
    public string? ChuKySo { get; set; }
    public List<NguoiDuyetCapHienTaiDto> NguoiDuyetCapHienTai { get; set; } = [];
}

public class NguoiDuyetCapHienTaiDto
{
    public string IdChiTietXetDuyet { get; set; } = string.Empty;
    public string Id_VB_CD { get; set; } = string.Empty;
    public string? TenChucVuCapDuyet { get; set; }
    public bool? CoThuTu { get; set; }
    public bool? IsDongVanBan { get; set; }
    public string IdNhanVien { get; set; } = string.Empty;
    public string? TenNhanVien { get; set; }
    public int? ThuTuDuyet { get; set; }
    public bool? LaNguoiThucHien { get; set; }
    public int? Duyet { get; set; }
    public string? GhiChu { get; set; }
}


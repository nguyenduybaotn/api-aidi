namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Một dòng danh sách bảng định mức BOM (API_BOM_GetList RS1)
/// </summary>
public class BomListItemDto
{
    public long BangDinhMucId { get; set; }
    public string? MaPhieu { get; set; }
    public string? StyleNo { get; set; }
    public int? CategoryID { get; set; }
    public string? CategoryName { get; set; }
    public int? CusId { get; set; }
    public string? KhachHang { get; set; }
    public string? DiaChi { get; set; }
    public int? HopDongId { get; set; }
    public string? SoHopDong { get; set; }
    public int? IDTrimList { get; set; }
    public double? SanLuong { get; set; }
    public string? GhiChu { get; set; }
    public DateTime? NgayTao { get; set; }
    public long? NguoiLap { get; set; }
    public string? NguoiLapERP { get; set; }
    public int? BoPhanId { get; set; }
    public string? BoPhan { get; set; }
    public string? NguoiCapNhat { get; set; }
    public string? NgayCapNhat { get; set; }
    public string? NguoiTinhDinhMuc { get; set; }
    public int TrangThaiYeuCau { get; set; }
    public string? TrangThaiYeuCauText { get; set; }
    public bool Confrimed { get; set; }
    public int Status { get; set; }
    public string? TrangThaiDuyet { get; set; }
    public string? IdVanBan { get; set; }
    public string? OrderNoOMM { get; set; }
    public string? StyleNoChiTiet { get; set; }
    public bool HasBangCanDoi { get; set; }
}

/// <summary>
/// Thông tin Header chi tiết của bảng định mức BOM kèm các cờ phân quyền UI (API_BOM_GetById RS1)
/// </summary>
public class BomHeaderDto
{
    public long BangDinhMucId { get; set; }
    public string? MaPhieu { get; set; }
    public string? StyleNo { get; set; }
    public int? CategoryID { get; set; }
    public string? CategoryName { get; set; }
    public int? CusId { get; set; }
    public string? KhachHang { get; set; }
    public string? DiaChi { get; set; }
    public int? HopDongId { get; set; }
    public string? SoHopDong { get; set; }
    public int? IDTrimList { get; set; }
    public string? TrimListNo { get; set; }
    public double? SanLuong { get; set; }
    public string? GhiChu { get; set; }
    public DateTime? NgayTao { get; set; }
    public long? NguoiLap { get; set; }
    public string? NguoiLapERP { get; set; }
    public int? BoPhanId { get; set; }
    public string? BoPhan { get; set; }
    public string? NguoiLapPhieu { get; set; }
    public string? NguoiCapNhat { get; set; }
    public string? NgayCapNhat { get; set; }
    public string? NguoiTinhDinhMuc { get; set; }
    public int TrangThaiYeuCau { get; set; }
    public bool Confrimed { get; set; }
    public int Status { get; set; }
    public string? TrangThaiDuyet { get; set; }
    public string? IdVanBan { get; set; }
    public bool HasBangCanDoi { get; set; }
    public bool CanEdit { get; set; }
    public bool CanRequestKCS { get; set; }
    public bool CanLock { get; set; }
    public bool CanUnlock { get; set; }
    public bool CanSubmitApproval { get; set; }
    public bool CanCancel { get; set; }
    public bool CanDelete { get; set; }
}

/// <summary>
/// Một dòng chi tiết vật tư của bảng định mức BOM (API_BOM_GetById RS2)
/// </summary>
public class BomDetailItemDto
{
    public long IDChiTiet { get; set; }
    public long BangDinhMucId { get; set; }
    public int? IDTrimList { get; set; }
    public long? IDTrimListDetails { get; set; }
    public long? IDNPL { get; set; }
    public string? MaVatTu { get; set; }
    public string? TenVatTu { get; set; }
    public string? ThanhPhan { get; set; }
    public string? Mau { get; set; }
    public string? Kho { get; set; }
    public double? KhoTruBien { get; set; }
    public string? Art { get; set; }
    public string? Size { get; set; }
    public string? NhomNPL { get; set; }
    public string? TenNhomNPL { get; set; }
    public string? SortTenNhom { get; set; }
    public string? DonViTinh { get; set; }
    public int? ViTriSuDungId { get; set; }
    public string? TenViTri { get; set; }
    public string? ViTriSuDung { get; set; }
    public long? NhaCungCapId { get; set; }
    public string? NhaCungCap { get; set; }
    public double? DinhMuc { get; set; }
    public double? TieuHao { get; set; }
    public double? TTDM { get; set; }
    public double? SoLuong { get; set; }
    public double? DonGia { get; set; }
    public double? DonGiaVND { get; set; }
    public double? ThanhTien { get; set; }
    public double? ThanhTienVND { get; set; }
    public double? SoLuongMua { get; set; }
    public string? IDNBC { get; set; }
    public string? StyleNo { get; set; }
    public string? MaHang { get; set; }
    public string? OrderNoOMM { get; set; }
    public long? IDEasy { get; set; }
    public string? ChungTu { get; set; }
    public string? GhiChu { get; set; }
    public long? EID { get; set; }
    public DateTime? NgayTao { get; set; }
}

/// <summary>
/// Chi tiết trọn bộ bảng định mức BOM (Header + Details)
/// </summary>
public class BomFullDto
{
    public BomHeaderDto Header { get; set; } = new();
    public List<BomDetailItemDto> Details { get; set; } = [];
}

/// <summary>
/// Dòng vật tư lấy từ Trim List (API_BOM_GetDetailsFromTrimList)
/// </summary>
public class BomTrimListDetailDto
{
    public long IDTrimListDetails { get; set; }
    public int IDTrimList { get; set; }
    public long IDNPL { get; set; }
    public string? MaVatTu { get; set; }
    public string? TenVatTu { get; set; }
    public string? ThanhPhan { get; set; }
    public string? Art { get; set; }
    public string? Mau { get; set; }
    public string? Kho { get; set; }
    public string? Size { get; set; }
    public string? NhomNPL { get; set; }
    public string? TenNhomNPL { get; set; }
    public string? DonViTinh { get; set; }
    public double? KhoTruBien { get; set; }
    public double? DinhMuc { get; set; }
    public double? DonGia { get; set; }
    public double? DonGiaVND { get; set; }
    public long? NhaCungCapId { get; set; }
    public string? NhaCungCap { get; set; }
    public string? GhiChu { get; set; }
}

/// <summary>
/// Kết quả trả về của các thao tác Insert / Update / Delete / UpdateStatus BOM
/// </summary>
public class BomMutationResultDto
{
    public int ErrorCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public long? BangDinhMucId { get; set; }
    public string? MaPhieu { get; set; }
    public int? TrangThaiYeuCau { get; set; }
    public bool? Confrimed { get; set; }
    public int? Status { get; set; }
    public string? IdVanBan { get; set; }
    public string? NguoiTinhDinhMuc { get; set; }
    public string? NguoiCapNhat { get; set; }
    public string? NgayCapNhat { get; set; }
}

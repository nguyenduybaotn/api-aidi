using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Bộ lọc tìm kiếm danh sách BOM có phân trang (API_BOM_GetList)
/// </summary>
public class BomFilterRequest
{
    /// <summary>
    /// Chế độ xem: 'KHSX' | 'KCS' | 'ALL'
    /// </summary>
    public string Mode { get; set; } = "KHSX";

    public long EID { get; set; } = -1;
    public int? DepId { get; set; }
    public int TrangThaiYeuCau { get; set; } = -1;
    public int Status { get; set; } = -1;
    public int Confrimed { get; set; } = -1;
    public int CusId { get; set; } = -1;
    public int Thang { get; set; } = -1;
    public int Nam { get; set; } = -1;
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? Keyword { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

/// <summary>
/// Dòng chi tiết vật tư BOM (gắn JsonPropertyName khớp chính xác case-sensitive OPENJSON của SQL Server)
/// </summary>
public class BomDetailItemRequest
{
    [JsonPropertyName("idChiTiet")]
    public long? IDChiTiet { get; set; }

    [JsonPropertyName("ghiChu")]
    public string? GhiChu { get; set; }

    [JsonPropertyName("khoTruBien")]
    public double? KhoTruBien { get; set; }

    [JsonPropertyName("dinhMuc")]
    public double? DinhMuc { get; set; }

    [JsonPropertyName("viTriSuDung")]
    public string? ViTriSuDung { get; set; }

    [JsonPropertyName("idTrimList")]
    public int? IDTrimList { get; set; }

    [JsonPropertyName("idTrimListDetails")]
    public long? IDTrimListDetails { get; set; }

    [JsonPropertyName("idNPL")]
    public long? IDNPL { get; set; }

    [JsonPropertyName("viTriSuDungId")]
    public int? ViTriSuDungId { get; set; }

    [JsonPropertyName("maVatTu")]
    public string? MaVatTu { get; set; }

    [JsonPropertyName("tenVatTu")]
    public string? TenVatTu { get; set; }

    [JsonPropertyName("thanhPhan")]
    public string? ThanhPhan { get; set; }

    [JsonPropertyName("mau")]
    public string? Mau { get; set; }

    [JsonPropertyName("kho")]
    public string? Kho { get; set; }

    [JsonPropertyName("art")]
    public string? Art { get; set; }

    [JsonPropertyName("nhomNPL")]
    public string? NhomNPL { get; set; }

    [JsonPropertyName("donViTinh")]
    public string? DonViTinh { get; set; }

    [JsonPropertyName("nhaCungCapId")]
    public long? NhaCungCapId { get; set; }

    [JsonPropertyName("donGia")]
    public double? DonGia { get; set; }

    [JsonPropertyName("idNBC")]
    public string? IDNBC { get; set; }

    [JsonPropertyName("soLuong")]
    public double? SoLuong { get; set; }

    [JsonPropertyName("styleNo")]
    public string? StyleNo { get; set; }

    [JsonPropertyName("orderNoOMM")]
    public string? OrderNoOMM { get; set; }

    [JsonPropertyName("idEasy")]
    public long? IDEasy { get; set; }

    [JsonPropertyName("chungTu")]
    public string? ChungTu { get; set; }

    [JsonPropertyName("tieuHao")]
    public double? TieuHao { get; set; }

    [JsonPropertyName("ttdm")]
    public double? TTDM { get; set; }

    [JsonPropertyName("size")]
    public string? Size { get; set; }

    [JsonPropertyName("donGiaVND")]
    public double? DonGiaVND { get; set; }
}

/// <summary>
/// Tạo mới bảng định mức BOM (API_BOM_Insert)
/// </summary>
public class BomInsertRequest
{
    [Required(ErrorMessage = "Khách hàng (CusId) là bắt buộc.")]
    public int CusId { get; set; }

    [Required(ErrorMessage = "Mã hàng (StyleNo) là bắt buộc.")]
    public string StyleNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số hợp đồng (SoHopDong) là bắt buộc.")]
    public string SoHopDong { get; set; } = string.Empty;

    [Required(ErrorMessage = "Người lập (NguoiLap/EID) là bắt buộc.")]
    public long NguoiLap { get; set; }

    public int? BoPhanId { get; set; }
    public string? CodeDep { get; set; }
    public string? NguoiCapNhat { get; set; }
    public int? IDTrimList { get; set; }
    public int? CategoryID { get; set; }
    public int? HopDongId { get; set; }
    public double? SanLuong { get; set; }
    public string? GhiChu { get; set; }

    /// <summary>
    /// true = tự đổ chi tiết từ @IDTrimList nếu không truyền danh sách Details
    /// </summary>
    public bool LoadFromTrimList { get; set; } = false;

    public List<BomDetailItemRequest>? Details { get; set; }
}

/// <summary>
/// Cập nhật bảng định mức BOM (API_BOM_Update)
/// </summary>
public class BomUpdateRequest
{
    [Required(ErrorMessage = "Vui lòng cung cấp ActorEID.")]
    public long ActorEID { get; set; }

    public string? ActorName { get; set; }

    /// <summary>
    /// Vai trò thao tác: 'KHSX' | 'KCS' | 'ADMIN'
    /// </summary>
    public string ActorRole { get; set; } = "KHSX";

    public int? CusId { get; set; }
    public string? StyleNo { get; set; }
    public string? SoHopDong { get; set; }
    public int? IDTrimList { get; set; }
    public int? CategoryID { get; set; }
    public int? HopDongId { get; set; }
    public double? SanLuong { get; set; }
    public string? GhiChu { get; set; }

    public List<BomDetailItemRequest>? Details { get; set; }
}

/// <summary>
/// Cập nhật trạng thái bảng định mức BOM (API_BOM_UpdateStatus)
/// </summary>
public class BomUpdateStatusRequest
{
    /// <summary>
    /// Hành động: REQUEST_KCS | LOCK | UNLOCK | CANCEL | SUBMIT_EOFFICE | EOFFICE_CALLBACK
    /// </summary>
    [Required(ErrorMessage = "Vui lòng cung cấp Action.")]
    public string Action { get; set; } = string.Empty;

    public long? ActorEID { get; set; }
    public string? ActorName { get; set; }
    public string? IdVanBan { get; set; }

    /// <summary>
    /// Dùng cho EOFFICE_CALLBACK (1: Chờ duyệt, 2: Đã duyệt, 3: Không duyệt, 4: Tạm dừng)
    /// </summary>
    public int? NewStatus { get; set; }

    public string? GhiChu { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Yêu cầu áp dụng quy trình duyệt mẫu theo văn bản (API_QuyTrinhDuyet_ApDungMau)
/// </summary>
public class QuyTrinhDuyetApDungMauRequest
{
    [Required(ErrorMessage = "Vui lòng nhập Id người tạo.")]
    public string IdNguoiTao { get; set; } = string.Empty;
}

/// <summary>
/// Yêu cầu thêm cấp duyệt mới cho văn bản (API_VanBan_CapDuyet_Insert)
/// </summary>
public class VanBanCapDuyetInsertRequest
{
    public string? Id_VB_CD { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập Id cấp duyệt.")]
    public long IdCapDuyet { get; set; }

    public string? TenChucVuCapDuyet { get; set; }
    public bool CoThuTu { get; set; } = true;
    public bool IsDongVanBan { get; set; } = false;
    public int SoThuTu { get; set; } = 1;
    public string? IdChucVu { get; set; }
}

/// <summary>
/// Yêu cầu cập nhật cấp duyệt của văn bản (API_VanBan_CapDuyet_Update)
/// </summary>
public class VanBanCapDuyetUpdateRequest
{
    public string? TenChucVuCapDuyet { get; set; }
    public bool CoThuTu { get; set; } = true;
    public bool IsDongVanBan { get; set; } = false;
}

/// <summary>
/// Yêu cầu thêm người xét duyệt vào cấp duyệt (API_ChiTietXetDuyet_Insert)
/// </summary>
public class ChiTietXetDuyetInsertRequest
{
    public string? IdChiTietXetDuyet { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập Id cấp duyệt văn bản (Id_VB_CD).")]
    public string Id_VB_CD { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập Id nhân viên duyệt.")]
    public string IdNhanVien { get; set; } = string.Empty;

    public int ThuTuDuyet { get; set; } = 1;
    public bool LaNguoiThucHien { get; set; } = false;
    public string? GhiChu { get; set; }
}

/// <summary>
/// Yêu cầu cập nhật người xét duyệt (API_ChiTietXetDuyet_Update)
/// </summary>
public class ChiTietXetDuyetUpdateRequest
{
    [Required(ErrorMessage = "Vui lòng nhập Id nhân viên mới.")]
    public string IdNhanVienMoi { get; set; } = string.Empty;

    public int ThuTuDuyet { get; set; } = 1;
    public bool LaNguoiThucHien { get; set; } = false;
}


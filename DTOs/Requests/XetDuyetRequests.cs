using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Yêu cầu trình duyệt văn bản (API_VanBan_TrinhDuyet)
/// </summary>
public class TrinhDuyetRequest
{
    [Required(ErrorMessage = "Vui lòng nhập Id người trình duyệt.")]
    public string IdNguoiTrinh { get; set; } = string.Empty;
}

/// <summary>
/// Yêu cầu thực hiện phê duyệt văn bản (API_XetDuyet_ThucHienDuyet)
/// </summary>
public class ThucHienDuyetRequest
{
    [Required(ErrorMessage = "Vui lòng nhập Id nhân viên duyệt.")]
    public string IdNhanVien { get; set; } = string.Empty;

    public string? GhiChu { get; set; }
    public string? MaXetDuyet { get; set; }
}

/// <summary>
/// Yêu cầu từ chối duyệt văn bản (API_XetDuyet_TuChoiDuyet)
/// </summary>
public class TuChoiDuyetRequest
{
    [Required(ErrorMessage = "Vui lòng nhập Id nhân viên từ chối.")]
    public string IdNhanVien { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập lý do không duyệt.")]
    public string LyDoKhongDuyet { get; set; } = string.Empty;
}

/// <summary>
/// Yêu cầu dừng trình duyệt văn bản (API_XetDuyet_DungTrinhDuyet)
/// </summary>
public class DungTrinhDuyetRequest
{
    [Required(ErrorMessage = "Vui lòng nhập Id người tạo.")]
    public string IdNguoiTao { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập lý do dừng.")]
    public string LyDoDung { get; set; } = string.Empty;
}

/// <summary>
/// Yêu cầu cập nhật ghi chú cấp duyệt (API_CapNhatGhiChu_CapDuyet)
/// </summary>
public class CapNhatGhiChuRequest
{
    [Required(ErrorMessage = "Vui lòng nhập Id nhân viên.")]
    public string IdNhanVien { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập ghi chú mới.")]
    public string GhiChuMoi { get; set; } = string.Empty;
}


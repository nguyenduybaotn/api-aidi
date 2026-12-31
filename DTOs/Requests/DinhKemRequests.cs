using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Yêu cầu thêm mới file đính kèm (API_DinhKemFile_Insert)
/// </summary>
public class DinhKemFileInsertRequest
{
    [Required(ErrorMessage = "Vui lòng nhập tên file.")]
    public string TenFile { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập đường dẫn/URL file.")]
    public string UrlFile { get; set; } = string.Empty;

    public string? LoaiFile { get; set; }
    public string? IdVanBanDinhKem { get; set; }
}

/// <summary>
/// Yêu cầu thêm mới liên kết Văn phòng số VPS đính kèm (API_DinhKemVPS_Insert)
/// </summary>
public class DinhKemVpsInsertRequest
{
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề liên kết VPS.")]
    public string TieuDe { get; set; } = string.Empty;

    public string? NoiDung { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập Link liên kết VPS.")]
    public string Link { get; set; } = string.Empty;

    public long? IdChiTietVanBan_VPS { get; set; }
}


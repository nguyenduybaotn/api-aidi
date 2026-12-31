using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Yêu cầu cập nhật thông tin văn bản khi chưa duyệt (API_VanBan_Update)
/// </summary>
public class VanBanUpdateRequest
{
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề văn bản.")]
    public string TieuDe { get; set; } = string.Empty;

    public string? MoTa { get; set; }
    public int DoUuTien { get; set; } = 0;
    public DateTime? ThoiGianHetHan { get; set; }
    public byte[]? NoiDung { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập Id người cập nhật.")]
    public string IdNguoiCapNhat { get; set; } = string.Empty;
}


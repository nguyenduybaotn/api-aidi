using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Yêu cầu tạo mới văn bản trình ký từ dữ liệu ERP (API_VanBan_Insert_ERP)
/// </summary>
public class VanBanInsertErpRequest
{
    [Required(ErrorMessage = "Vui lòng nhập IdVanBan.")]
    public string IdVanBan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập IdLoaiVanBan.")]
    public string IdLoaiVanBan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập IdNguoiTao.")]
    public string IdNguoiTao { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề văn bản.")]
    public string TieuDe { get; set; } = string.Empty;

    public string? MoTa { get; set; }
    public int DoUuTien { get; set; } = 0;
    public DateTime? ThoiGianHetHan { get; set; }
}


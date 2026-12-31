using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Yêu cầu tạo mới văn bản trình ký kèm tệp tải lên (API_VanBan_Insert_UploadFile)
/// </summary>
public class VanBanInsertUploadFileRequest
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
    public string? DuongDanGoc { get; set; }
    public string? DuongDanXuLy { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập loại file (pdf, docx, xlsx...).")]
    public string LoaiFile { get; set; } = string.Empty;

    public byte[]? NoiDung { get; set; }
}


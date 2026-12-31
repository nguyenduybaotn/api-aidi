using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Yêu cầu chuyển đổi loại Costing Sheet (API_CostingSheet_CapNhat_DoiLoai)
/// </summary>
public class CostingSheetDoiLoaiRequest
{
    /// <summary>
    /// Số phiếu Costing Sheet (nếu không truyền CSID trên URL)
    /// </summary>
    public string? CSNo { get; set; }

    /// <summary>
    /// Loại mới muốn chuyển sang: 'OFFICIAL' hoặc 'FINAL'
    /// </summary>
    [Required(ErrorMessage = "Vui lòng chọn loại mới muốn chuyển sang (TargetType: OFFICIAL hoặc FINAL).")]
    public string TargetType { get; set; } = "OFFICIAL";

    /// <summary>
    /// Số phiếu mới nếu có (để trống hệ thống sẽ tự sinh số phiếu theo quy tắc)
    /// </summary>
    public string? CSNONew { get; set; }

    public long? UserEID { get; set; }
    public string? UserName { get; set; }
    public string? UserFullName { get; set; }
    public string? ComputerName { get; set; }
    public string? IPAddress { get; set; }
}

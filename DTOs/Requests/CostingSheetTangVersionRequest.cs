using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Yêu cầu tăng version / cấp lại Costing Sheet (API_CostingSheet_CapNhat_TangVersion)
/// </summary>
public class CostingSheetTangVersionRequest
{
    /// <summary>
    /// Số phiếu Costing Sheet (nếu không truyền CSID trên URL)
    /// </summary>
    public string? CSNo { get; set; }

    /// <summary>
    /// Lý do cập nhật / cấp lại phiên bản mới
    /// </summary>
    [Required(ErrorMessage = "Vui lòng nhập lý do cập nhật/cấp lại phiên bản (LiDoCapNhat).")]
    public string LiDoCapNhat { get; set; } = string.Empty;

    /// <summary>
    /// Số phiếu mới nếu có chỉ định (thường để trống để hệ thống tự sinh số mới với version tăng thêm)
    /// </summary>
    public string? CSNONew { get; set; }

    public long? UserEID { get; set; }
    public string? UserName { get; set; }
    public string? UserFullName { get; set; }
    public string? ComputerName { get; set; }
    public string? IPAddress { get; set; }
}

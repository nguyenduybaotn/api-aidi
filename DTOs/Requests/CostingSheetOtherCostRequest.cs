using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Yêu cầu thêm mới hoặc cập nhật chi phí khác của Costing Sheet
/// </summary>
public class CostingSheetOtherCostRequest
{
    public long? CSID { get; set; }
    public string? CSNo { get; set; }
    public long? CSGID { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên khoản chi phí (Description).")]
    public string Description { get; set; } = string.Empty;

    public int? STT { get; set; }
    public string? STT_Text { get; set; }

    public double? PlanPercent { get; set; }
    public double? PlanValue { get; set; }

    public double? ActualPercent { get; set; }
    public double? Value { get; set; }

    public string? CongThuc { get; set; }
    public int? ThuTuTinh { get; set; }
    public string? Remark { get; set; }
    public int? DEPID { get; set; }

    // Thông tin người thực hiện
    public long? UserEID { get; set; }
    public string? UserName { get; set; }
    public string? UserFullName { get; set; }
    public string? ComputerName { get; set; }
}


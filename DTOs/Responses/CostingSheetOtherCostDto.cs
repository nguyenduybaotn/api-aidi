namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Chi phí khác của Costing Sheet (Stored Procedure API_CostingSheet_GetOtherCosts)
/// </summary>
public class CostingSheetOtherCostDto
{
    public long CSOTID { get; set; }
    public long CSID { get; set; }
    public long? CSGID { get; set; }
    public string? Description { get; set; }
    public int? STT { get; set; }
    public string? STT_Text { get; set; }

    // Kế hoạch (Plan)
    public double? PlanPercent { get; set; }
    public double? PlanPercentDisplay { get; set; }
    public double? PlanValue { get; set; }

    // Thực tế (Actual)
    public double? ActualPercent { get; set; }
    public double? ActualPercentDisplay { get; set; }
    public double? Value { get; set; }

    public string? CongThuc { get; set; }
    public int? ThuTuTinh { get; set; }
    public string? Remark { get; set; }
}


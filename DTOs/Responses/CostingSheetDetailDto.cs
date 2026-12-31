namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Chi tiết vật tư của Costing Sheet (Stored Procedure API_CostingSheet_GetDetails)
/// </summary>
public class CostingSheetDetailDto
{
    public long CSDID { get; set; }
    public long CSID { get; set; }
    public long? SUBMTID { get; set; }
    public long? MTID { get; set; }
    public string? MGroup { get; set; }
    public string? MGroupName { get; set; }
    public string? LoaiVatTu { get; set; }
    public string? FabricTrim { get; set; }
    public string? HQCode { get; set; }
    public string? EnglishName { get; set; }
    public string? VietnamName { get; set; }
    public string? ShellComp { get; set; }
    public string? ArtCode { get; set; }
    public string? MColor { get; set; }
    public string? MWidth { get; set; }
    public string? LOTVAI { get; set; }
    public string? Units { get; set; }
    public string? NCC { get; set; }
    public string? Remarks { get; set; }

    // Kế hoạch (Plan)
    public double? PlanCons { get; set; }
    public double? PlanWas { get; set; }
    public double? PlanWasPercent { get; set; }
    public double? PlanUnitPrice { get; set; }
    public double? PlanTotalAmount { get; set; }

    // Thực tế (Actual)
    public double? Cons { get; set; }
    public double? WastagePercent { get; set; }
    public double? WastagePercentDisplay { get; set; }
    public double? UnitPrice { get; set; }
    public double? TTDM { get; set; }

    // Chi phí khác và thuế
    public double? OtherCost { get; set; }
    public double? NPLVN { get; set; }
    public double? NK { get; set; }
    public double? TK { get; set; }
    public double? TyGia { get; set; }
    public double? ThueNhapKhau { get; set; }
    public bool? IsGopDong { get; set; }
    public int? Sort { get; set; }
}


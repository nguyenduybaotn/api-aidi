namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Cấu hình quy trình xét duyệt của Costing Sheet (Stored Procedure API_CostingSheet_GetApprovalWorkflow)
/// </summary>
public class CostingSheetApprovalWorkflowDto
{
    public int ID { get; set; }
    public string? Type { get; set; }
    public string? SalesTeam { get; set; }
    public int? CapKy { get; set; }
    public int? ThuTuDuyet { get; set; }
    public string? TenCapDuyet { get; set; }
    public string? IdNhanVien { get; set; }
    public string? HoTenNhanVien { get; set; }
    public string? IdNhanVienThayThe { get; set; }
    public bool? IsActive { get; set; }
}

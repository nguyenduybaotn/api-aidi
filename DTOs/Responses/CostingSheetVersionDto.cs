namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Lịch sử phiên bản của Costing Sheet (Stored Procedure API_CostingSheet_GetVersions)
/// </summary>
public class CostingSheetVersionDto
{
    public long VersionRecordID { get; set; }
    public long CSID { get; set; }
    public string? CSNO { get; set; }
    public int? Version { get; set; }
    public string? IdVanBan { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
    public string? TenTinhTrangXetDuyet { get; set; }
}


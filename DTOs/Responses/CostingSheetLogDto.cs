namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Nhật ký thao tác của Costing Sheet (Stored Procedure API_CostingSheet_GetLogs)
/// </summary>
public class CostingSheetLogDto
{
    public long LogID { get; set; }
    public long? CSID { get; set; }
    public string? CSNo { get; set; }
    public long? CSDID { get; set; }
    public string? TableName { get; set; }
    public string? ActionType { get; set; }
    public string? ActionName { get; set; }
    public string? ItemCode { get; set; }
    public string? ItemName { get; set; }
    public string? FieldName { get; set; }
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? LogContent { get; set; }
    public long? UserEID { get; set; }
    public string? UserName { get; set; }
    public string? UserFullName { get; set; }
    public DateTime? LogTime { get; set; }
    public string? ComputerName { get; set; }
}


using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Yêu cầu ghi log tùy biến cho Costing Sheet
/// </summary>
public class CostingSheetLogCreateRequest
{
    public long? CSID { get; set; }
    public string? CSNo { get; set; }
    public long? CSDID { get; set; }
    public string TableName { get; set; } = "MRP_COSTINGSHEET";
    public string ActionType { get; set; } = "API_CUSTOM";

    [Required(ErrorMessage = "Vui lòng nhập tên thao tác (ActionName).")]
    public string ActionName { get; set; } = string.Empty;

    public string? ItemCode { get; set; }
    public string? ItemName { get; set; }
    public string? FieldName { get; set; }
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập nội dung log (LogContent).")]
    public string LogContent { get; set; } = string.Empty;

    public long? UserEID { get; set; }
    public string? UserName { get; set; }
    public string? UserFullName { get; set; }
    public string? ComputerName { get; set; }
    public string? IPAddress { get; set; }
}


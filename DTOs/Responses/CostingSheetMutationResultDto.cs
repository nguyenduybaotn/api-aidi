namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Kết quả trả về sau khi thực hiện thao tác Thêm / Sửa / Xóa / Đổi loại / Tăng version trong Costing Sheet
/// </summary>
public class CostingSheetMutationResultDto
{
    public int Success { get; set; }
    public int StatusCode { get; set; }
    public string? Message { get; set; }
    public long? CSID { get; set; }
    public long? CSDID { get; set; }
    public long? CSOTID { get; set; }
    public long? LogID { get; set; }
    public string? CSNo { get; set; }
    public string? CSNoOld { get; set; }
    public string? CSNoNew { get; set; }
    public string? TargetType { get; set; }
    public long? SnapshotCSID { get; set; }
    public int? NewVersion { get; set; }
}

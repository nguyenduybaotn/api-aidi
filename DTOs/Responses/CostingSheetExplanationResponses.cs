namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Danh mục loại giải trình Costing Sheet (API_CostingSheet_Explanation)
/// </summary>
public class CostingSheetExplanationDto
{
    public int Id { get; set; }
    public string LoaiGiaiTrinh { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? GhiChu { get; set; }
}

/// <summary>
/// Kết quả thêm/sửa/xóa/toggle loại giải trình
/// </summary>
public class CostingSheetExplanationMutationDto
{
    public int Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? Id { get; set; }
    public string? LoaiGiaiTrinh { get; set; }
    public bool? IsActive { get; set; }
    public string? GhiChu { get; set; }
}

/// <summary>
/// Metadata dòng giải trình đính kèm (không kèm binary NoiDung)
/// </summary>
public class CostingSheetExplanationAttachmentDto
{
    public long ID { get; set; }
    public long CSID { get; set; }
    public string? CSNo { get; set; }
    public string? IDVanBan { get; set; }
    public int? ExplanationID { get; set; }
    public string? LoaiGiaiTrinh { get; set; }
    public string? LoaiGiaiTrinhGhiChu { get; set; }
    public string? LyDoGiaiTrinh { get; set; }
    public string? TenFile { get; set; }
    public string? LoaiFile { get; set; }
    public double? DungLuong { get; set; }
    public bool HasFile { get; set; }
    public string? TenFileEOffice { get; set; }
    public DateTime? NgayTao { get; set; }
    public string? NguoiTao { get; set; }
    public DateTime? NgaySua { get; set; }
    public string? NguoiSua { get; set; }
    public long? EID { get; set; }
    public int? IdDinhKemFile { get; set; }
    public string? ServerPath { get; set; }
    public string? TrangThaiEOffice { get; set; }
}

/// <summary>
/// Dữ liệu nhị phân file giải trình (ACTION='GET_BINARY')
/// </summary>
public class CostingSheetExplanationBinaryDto
{
    public long ID { get; set; }
    public long CSID { get; set; }
    public int? ExplanationID { get; set; }
    public string? LoaiGiaiTrinh { get; set; }
    public string? TenFile { get; set; }
    public string? LoaiFile { get; set; }
    public double? DungLuong { get; set; }
    public byte[]? NoiDung { get; set; }
    public string? TenFileEOffice { get; set; }
    public int? IdDinhKemFile { get; set; }
    public string? ServerPath { get; set; }
}

/// <summary>
/// Kết quả thêm/sửa/xóa giải trình đính kèm
/// </summary>
public class CostingSheetAttachmentMutationDto
{
    public int Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public long? ID { get; set; }
    public long? CSID { get; set; }
    public string? CSNo { get; set; }
}

/// <summary>
/// Chi tiết thiếu giải trình khi kiểm tra trước trình ký (VALIDATE_APPROVAL)
/// </summary>
public class CostingSheetMissingExplanationDto
{
    public string LoaiGiaiTrinh { get; set; } = string.Empty;
    public string DetailMessage { get; set; } = string.Empty;
}

/// <summary>
/// Kết quả kiểm tra điều kiện giải trình trước khi trình ký (ACTION='VALIDATE_APPROVAL')
/// </summary>
public class CostingSheetValidateApprovalResultDto
{
    public int Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public long? CSID { get; set; }
    public string? CSNo { get; set; }
    public string? CostingType { get; set; }
    public string? LoaiDonHang { get; set; }
    public string? MissingTypes { get; set; }
    public List<CostingSheetMissingExplanationDto> MissingItems { get; set; } = [];
}

/// <summary>
/// Từng dòng kết quả đồng bộ đính kèm eOffice (SYNC_EOFFICE)
/// </summary>
public class CostingSheetSyncEOfficeItemDto
{
    public long AttachmentID { get; set; }
    public long CSID { get; set; }
    public string? LoaiGiaiTrinh { get; set; }
    public string? TenFileEOffice { get; set; }
    public int? IdDinhKemFile { get; set; }
    public string? ServerPath { get; set; }
    public string? SyncStatus { get; set; }
}

/// <summary>
/// Kết quả đồng bộ metadata đính kèm sang eOffice (ACTION='SYNC_EOFFICE')
/// </summary>
public class CostingSheetSyncEOfficeResultDto
{
    public int Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public long? CSID { get; set; }
    public string? IDVanBan { get; set; }
    public int SyncedCount { get; set; }
    public int SkippedCount { get; set; }
    public List<CostingSheetSyncEOfficeItemDto> Items { get; set; } = [];
}

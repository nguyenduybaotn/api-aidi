using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Tạo mới hoặc cập nhật danh mục loại giải trình Costing Sheet (API_CostingSheet_Explanation)
/// </summary>
public class CostingSheetExplanationRequest
{
    [MaxLength(250, ErrorMessage = "LoaiGiaiTrinh không được vượt quá 250 ký tự.")]
    public string? LoaiGiaiTrinh { get; set; }

    public bool? IsActive { get; set; }

    [MaxLength(500, ErrorMessage = "GhiChu không được vượt quá 500 ký tự.")]
    public string? GhiChu { get; set; }
}

/// <summary>
/// Bật/tắt trạng thái hoạt động loại giải trình (ACTION='TOGGLE_ACTIVE')
/// </summary>
public class CostingSheetExplanationToggleRequest
{
    public bool? IsActive { get; set; }
}

/// <summary>
/// Thêm mới hoặc cập nhật dòng giải trình và file đính kèm (API_CostingSheet_ExplanationAttachment)
/// </summary>
public class CostingSheetExplanationAttachmentRequest
{
    public long? CSID { get; set; }
    public string? CSNo { get; set; }
    public string? IDVanBan { get; set; }
    public int? ExplanationID { get; set; }
    public string? LoaiGiaiTrinh { get; set; }
    public string? LyDoGiaiTrinh { get; set; }

    public string? TenFile { get; set; }
    public string? LoaiFile { get; set; }
    public double? DungLuong { get; set; }

    /// <summary>
    /// Nội dung nhị phân của file (JSON truyền dạng Base64, tối đa 5MB)
    /// </summary>
    public byte[]? NoiDung { get; set; }

    /// <summary>
    /// Đặt true khi UPDATE muốn xóa file đính kèm cũ
    /// </summary>
    public bool? ClearFile { get; set; }

    public string? ServerPath { get; set; }
    public int? IdDinhKemFile { get; set; }

    // Thông tin người dùng ghi log
    public long? UserEID { get; set; }
    public string? UserName { get; set; }
    public string? UserFullName { get; set; }
    public string? ComputerName { get; set; }
    public string? IPAddress { get; set; }
}

/// <summary>
/// Yêu cầu đồng bộ metadata đính kèm sang NBC_Approval.dbo.DinhKemFile (ACTION='SYNC_EOFFICE')
/// </summary>
public class CostingSheetSyncEOfficeRequest
{
    public long? CSID { get; set; }
    public string? CSNo { get; set; }
    public string? IDVanBan { get; set; }
    public long? UserEID { get; set; }
    public string? UserName { get; set; }
    public string? UserFullName { get; set; }
    public string? ComputerName { get; set; }
    public string? IPAddress { get; set; }
}

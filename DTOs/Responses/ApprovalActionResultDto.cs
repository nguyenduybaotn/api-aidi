namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Kết quả phản hồi từ các Stored Procedure thực thi hành động trong hệ thống phê duyệt
/// </summary>
public class ApprovalActionResultDto
{
    public int Status { get; set; }
    public string? Message { get; set; }
    public string? IdVanBan { get; set; }
    public string? Id_VB_CD { get; set; }
    public string? IdChiTietXetDuyet { get; set; }
    public long? IdFileDinhKem { get; set; }
    public long? Id { get; set; }
    public string? IdNguoiDangDuyet { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
    public string? KetQua { get; set; }
}


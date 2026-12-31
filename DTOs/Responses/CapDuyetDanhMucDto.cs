namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Danh mục cấp duyệt hệ thống (API_CapDuyet_GetDanhMuc)
/// </summary>
public class CapDuyetDanhMucDto
{
    public long IdCapDuyet { get; set; }
    public string TenCapDuyet { get; set; } = string.Empty;
}


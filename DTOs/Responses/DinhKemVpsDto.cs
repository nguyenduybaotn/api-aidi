namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Liên kết Văn phòng số đính kèm của văn bản (API_DinhKemVPS_GetList)
/// </summary>
public class DinhKemVpsDto
{
    public long Id { get; set; }
    public string IdVanBan { get; set; } = string.Empty;
    public string? TieuDe { get; set; }
    public string? NoiDung { get; set; }
    public string? Link { get; set; }
    public long? IdChiTietVanBan_VPS { get; set; }
}


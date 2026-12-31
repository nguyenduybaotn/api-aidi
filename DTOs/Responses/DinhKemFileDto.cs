namespace API_AIDI.DTOs.Responses;

/// <summary>
/// File đính kèm của văn bản (API_DinhKemFile_GetList)
/// </summary>
public class DinhKemFileDto
{
    public int IdFileDinhKem { get; set; }
    public string IdVanBan { get; set; } = string.Empty;
    public string? TenFile { get; set; }
    public string? UrlFile { get; set; }
    public string? LoaiFile { get; set; }
    public string? IdVanBanDinhKem { get; set; }
}


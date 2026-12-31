namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Trọn bộ cấu trúc quy trình duyệt của văn bản (Master - Detail)
/// </summary>
public class QuyTrinhDuyetFullDto
{
    public string IdVanBan { get; set; } = string.Empty;
    public int? Version { get; set; }
    public List<VanBanCapDuyetMasterDto> CapDuyetList { get; set; } = [];
}


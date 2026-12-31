namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Cấp duyệt của văn bản (Master trong quy trình duyệt)
/// </summary>
public class VanBanCapDuyetMasterDto
{
    public string Id_VB_CD { get; set; } = string.Empty;
    public long IdCapDuyet { get; set; }
    public string IdVanBan { get; set; } = string.Empty;
    public string? TenChucVuCapDuyet { get; set; }
    public bool? CoThuTu { get; set; }
    public int? SoThuTu { get; set; }
    public bool? IsDongVanBan { get; set; }
    public string? IdChucVu { get; set; }
    public string? MoTa { get; set; }
    public List<ChiTietXetDuyetDetailDto> NguoiDuyetList { get; set; } = [];
}


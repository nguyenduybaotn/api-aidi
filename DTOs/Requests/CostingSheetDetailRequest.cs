using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Yêu cầu thêm mới hoặc cập nhật chi tiết vật tư của Costing Sheet
/// </summary>
public class CostingSheetDetailRequest
{
    public long? CSID { get; set; }
    public string? CSNo { get; set; }

    /// <summary>
    /// Nhóm vật tư: 'NL' (Vải), 'PL' (Phụ liệu), 'BB' (Bao bì)
    /// </summary>
    public string? MGroup { get; set; }

    public string? LoaiVatTu { get; set; }

    /// <summary>
    /// 'FABRIC' hoặc 'TRIM'
    /// </summary>
    public string? FabricTrim { get; set; }

    public string? HQCode { get; set; }
    public string? VietnamName { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên tiếng Anh của vật tư (EnglishName).")]
    public string EnglishName { get; set; } = string.Empty;

    public string? ShellComp { get; set; }
    public string? ArtCode { get; set; }
    public string? MColor { get; set; }
    public string? MWidth { get; set; }
    public string? LOTVAI { get; set; }
    public string? Units { get; set; }
    public string? NCC { get; set; }
    public string? Remarks { get; set; }

    // Kế hoạch (Plan)
    public double? PlanCons { get; set; }
    public double? PlanWas { get; set; }
    public double? PlanUnitPrice { get; set; }

    // Thực tế (Actual)
    public double? Cons { get; set; }
    public double? WastagePercent { get; set; }
    public double? UnitPrice { get; set; }
    public double? TTDM { get; set; }

    // Chi phí khác & thuế
    public double? OtherCost { get; set; }
    public double? NPLVN { get; set; }
    public double? NK { get; set; }
    public double? TK { get; set; }
    public double? TyGia { get; set; }
    public double? ThueNhapKhau { get; set; }
    public bool IsGopDong { get; set; } = false;
    public int? Sort { get; set; }

    // Thông tin người thực hiện
    public long? UserEID { get; set; }
    public string? UserName { get; set; }
    public string? UserFullName { get; set; }
    public string? ComputerName { get; set; }
}


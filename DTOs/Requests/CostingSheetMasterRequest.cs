using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Yêu cầu thêm mới hoặc cập nhật Costing Sheet Master
/// </summary>
public class CostingSheetMasterRequest
{
    /// <summary>
    /// Số phiếu Costing Sheet (nếu để trống khi INSERT hệ thống sẽ tự sinh)
    /// </summary>
    public string? CSNo { get; set; }

    /// <summary>
    /// Mã khách hàng (OMM_CUSTOMERLIST CUSID). Bắt buộc khi tạo mới.
    /// </summary>
    public int? Buyer { get; set; }

    public long? ODID { get; set; }
    public string? IDNBC { get; set; }

    /// <summary>
    /// Mã hàng (StyleNo). Bắt buộc khi tạo mới.
    /// </summary>
    public string? StyleNo { get; set; }

    public string? PONo { get; set; }
    public string? Commodity { get; set; }
    public string? ChungLoai { get; set; }
    public string? Season { get; set; }
    public string Unit { get; set; } = "PCS";
    public int? Quantity { get; set; }
    public int? ShipQuantity { get; set; }
    public DateTime? Delivery { get; set; }
    public DateTime? ShipDate { get; set; }
    public string? SalesTeam { get; set; }
    public int? DEPID { get; set; }
    public string OrderType { get; set; } = "FOB";
    public string Type { get; set; } = "1ST";
    public int CapKy { get; set; } = 4;
    public decimal? PriceUSDPlane { get; set; }
    public decimal? PriceUSDActual { get; set; }
    public double? TyGia { get; set; }
    public string? LiDoCapNhat { get; set; }
    public string? Remark { get; set; }
    public long? CSID_Goc { get; set; }
    public bool IsFinalCost { get; set; } = false;

    /// <summary>
    /// Tình trạng xét duyệt của Costing Sheet (0: Mới khởi tạo, 1: Đang trình duyệt, 2: Đã duyệt, 3: Không duyệt, 4: Tạm dừng)
    /// </summary>
    public int? TinhTrangXetDuyet { get; set; }

    /// <summary>
    /// Mã văn bản liên kết bên hệ thống xét duyệt (tối đa 50 ký tự)
    /// </summary>
    [MaxLength(50, ErrorMessage = "IDVanBan không được vượt quá 50 ký tự.")]
    public string? IDVanBan { get; set; }

    // Thông tin người thực hiện
    public long? UserEID { get; set; }
    public string? UserName { get; set; }
    public string? UserFullName { get; set; }
    public string? ComputerName { get; set; }
}


namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Chi tiết Header / Master của Costing Sheet (Stored Procedure API_CostingSheet_GetHeader)
/// </summary>
public class CostingSheetHeaderDto
{
    public long CSID { get; set; }
    public string? CSNo { get; set; }
    public int? CusID { get; set; }
    public string? CustomerName { get; set; }
    public long? ODID { get; set; }
    public string? IDNBC { get; set; }
    public string? StyleNo { get; set; }
    public string? PONo { get; set; }
    public string? Commodity { get; set; }
    public string? ChungLoai { get; set; }
    public int? ItemID { get; set; }
    public string? Season { get; set; }
    public string? Unit { get; set; }
    public int? Quantity { get; set; }
    public int? ShipQuantity { get; set; }
    public int? BAL { get; set; }
    public DateTime? Delivery { get; set; }
    public DateTime? ShipDate { get; set; }
    public DateTime? CreateDate { get; set; }
    public long? Creator { get; set; }
    public string? SalesTeam { get; set; }
    public int? DEPID { get; set; }
    public string? OrderType { get; set; }
    public string? Type { get; set; }
    public int? VanBanVersion { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
    public string? TenTinhTrangXetDuyet { get; set; }
    public bool? IsApproval { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public string? Approver { get; set; }
    public int? CapKy { get; set; }
    public decimal? PriceUSDPlane { get; set; }
    public decimal? PriceUSDActual { get; set; }
    public double? TyGia { get; set; }
    public string? LiDoCapNhat { get; set; }
    public string? Remark { get; set; }
    public long? CSID_Goc { get; set; }
    public bool? IsFinalCost { get; set; }
    public string? IDVanBan { get; set; }
}


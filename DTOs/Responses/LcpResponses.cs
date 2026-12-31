namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Dữ liệu danh sách Lệnh Cấp Phát (API_LCP_Master_Select Mode='LIST')
/// </summary>
public class LcpMasterListItemDto
{
    public long ISID { get; set; }
    public string? ISNO { get; set; }
    public int? WHID { get; set; }
    public int? FacID { get; set; }
    public int? CUSID { get; set; }
    public string? ContractOfSale { get; set; }
    public string? ISContent { get; set; }
    public DateTime? ProductMonth { get; set; }
    public string? IDVanBan { get; set; }
    public long? CreatedBy { get; set; }
    public DateTime? DateCreated { get; set; }
    public long? FCID { get; set; }
    public string? FactoryName { get; set; }
    public string? FContract { get; set; }
    public string? CustomerName { get; set; }
    public string? FullFacName { get; set; }
    public string? TypeLCP { get; set; }
    public int? SubContractID { get; set; }
    public int TinhTrangXetDuyet { get; set; }
    public long? ODID { get; set; }
    public long? ISPOID { get; set; }
    public string? PONo { get; set; }
    public string? POStyle { get; set; }
    public string? StyleNo { get; set; }
    public string? IDNBC { get; set; }
    public string? WHName { get; set; }
    public int? Version { get; set; }
    public int? TypeVersion { get; set; }
    public bool? IsLCPCaiTien { get; set; }
    public string? TinhTrangCapPhat { get; set; }
    public string? TenNguoiTao { get; set; }
    public int CountSL { get; set; }
}

/// <summary>
/// Chi tiết Lệnh Cấp Phát Master (API_LCP_Master_Select Mode='DETAIL')
/// </summary>
public class LcpMasterDetailDto
{
    public long ISID { get; set; }
    public string? ISNO { get; set; }
    public int? WHID { get; set; }
    public int? FacID { get; set; }
    public int? CUSID { get; set; }
    public string? ContractOfSale { get; set; }
    public string? ISContent { get; set; }
    public DateTime? ProductMonth { get; set; }
    public string? IDVanBan { get; set; }
    public long? CreatedBy { get; set; }
    public DateTime? DateCreated { get; set; }
    public long? FCID { get; set; }
    public string? FactoryName { get; set; }
    public string? FContract { get; set; }
    public string? CustomerName { get; set; }
    public string? FullFacName { get; set; }
    public string? TypeLCP { get; set; }
    public int? SubContractID { get; set; }
    public string? WHName { get; set; }
    public int? TypeVersion { get; set; }
    public int? LoaiSX { get; set; }
    public int? Version { get; set; }
    public int TTXD { get; set; }
    public bool? IsReissue { get; set; }
    public bool? IsUpdateDocument { get; set; }
    public bool? IsDiscount { get; set; }
    public int? ReissueCount { get; set; }
    public int? UpdateDocument { get; set; }
    public int? DiscountCount { get; set; }
    public bool? IsNeedApprove { get; set; }
    public string? TinhTrangCapPhat { get; set; }
    public string? TinhTrangCapPhat_Kho { get; set; }
    public bool? IsLCPCaiTien { get; set; }
    public string? TenNguoiTao { get; set; }
}

/// <summary>
/// Kỳ Năm/Tháng menu của LCP (API_LCP_Master_Select Mode='MENU')
/// </summary>
public class LcpMenuPeriodDto
{
    public int PYear { get; set; }
    public int PMonth { get; set; }
}

/// <summary>
/// Số chạy kế tiếp của LCP (API_LCP_Master_Select Mode='NEXT_NO')
/// </summary>
public class LcpNextNoDto
{
    public int NextSoChay { get; set; }
    public int MaxSoBoSung { get; set; }
}

/// <summary>
/// Trạng thái xét duyệt và cấp phát của LCP (API_LCP_Master_Select Mode='STATUS')
/// </summary>
public class LcpStatusDto
{
    public long ISID { get; set; }
    public string? ISNO { get; set; }
    public string? IDVanBan { get; set; }
    public int TTXD { get; set; }
    public int Version { get; set; }
    public int TypeVersion { get; set; }
    public bool IsLCPCaiTien { get; set; }
    public string? TinhTrangCapPhat { get; set; }
    public string? TinhTrangCapPhat_Kho { get; set; }
}

/// <summary>
/// Dòng Order PO của LCP (API_LCP_OrderPO_Select)
/// </summary>
public class LcpOrderPoDto
{
    public long ISPOID { get; set; }
    public long ISID { get; set; }
    public long? ODID { get; set; }
    public int? Quantity { get; set; }
    public string? Unit { get; set; }
    public long? OFUID { get; set; }
    public string? StyleNo { get; set; }
    public string? PONo { get; set; }
    public string? IDNBC { get; set; }
    public string? OrderStyleNo { get; set; }
}

/// <summary>
/// Dòng vật tư của LCP (API_LCP_Material_Select)
/// </summary>
public class LcpMaterialDto
{
    public long ISMID { get; set; }
    public long ISPOID { get; set; }
    public long ISID { get; set; }
    public long? ODID { get; set; }
    public long? OFUID { get; set; }
    public string? StyleNo { get; set; }
    public string? PONo { get; set; }
    public string? MCode { get; set; }
    public string? VietnamName { get; set; }
    public string? ShellComp { get; set; }
    public string? ArtCode { get; set; }
    public string? MColor { get; set; }
    public string? MWidth { get; set; }
    public string? Unit { get; set; }
    public int? Quantity { get; set; }
    public double? Cons { get; set; }
    public double? Was { get; set; }
    public double? TTDM { get; set; }
    public double TieuHao { get; set; }
    public double TongHM { get; set; }
    public string? Remark { get; set; }
    public string? RemarkExcel { get; set; }
    public string? MGroup { get; set; }
    public string? LOTVAI { get; set; }
    public int? Sorter { get; set; }
    public bool? IsThread { get; set; }
    public long? SUBMTID { get; set; }
    public int? Status { get; set; }
    public long? PID { get; set; }
    public string? SoChungTu { get; set; }
    public double? SoLuongPhanBo { get; set; }
    public double? SlPhanBo { get; set; }
    public string? SoToKhai { get; set; }
    public string? SoBOM { get; set; }
    public string? SoPDX { get; set; }
    public string? SoLTH { get; set; }
    public string? SoChungTuKhac { get; set; }
    public double? DaCap { get; set; }
    public string? GhiChuKho { get; set; }
    public bool? BoQua { get; set; }
    public string? MaNV { get; set; }
    public int? CusId { get; set; }
    public string? SoHopDongXuat { get; set; }
    public long? ISMID_Master { get; set; }
    public bool? IsRoot { get; set; }
}

/// <summary>
/// Kết quả thao tác Thêm / Sửa / Xóa trong phân hệ LCP
/// </summary>
public class LcpMutationResultDto
{
    public bool Success { get; set; } = true;
    public string Message { get; set; } = string.Empty;
    public long? ISID { get; set; }
    public string? ISNO { get; set; }
    public long? ISPOID { get; set; }
    public long? ISMID { get; set; }
    public long? GhepMaId { get; set; }
    public long? NewId { get; set; }
    public int? SoLuongCapPhatOFUID { get; set; }
    public int? SoLuongPO { get; set; }
}

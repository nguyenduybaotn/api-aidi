namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Dữ liệu danh sách Lệnh Thu Hồi (API_LTH_Master_Select Mode='LIST')
/// </summary>
public class LthMasterListItemDto
{
    public long RCALID { get; set; }
    public string? RECALLNO { get; set; }
    public int? FCID { get; set; }
    public int? CUSID { get; set; }
    public string? SContractNo { get; set; }
    public string? RContent { get; set; }
    public DateTime? ProductMonth { get; set; }
    public int? InputWHID { get; set; }
    public string? OutputWarehouse { get; set; }
    public int? DepID { get; set; }
    public string? IDVanBan { get; set; }
    public int TinhTrangXetDuyet { get; set; }
    public string? RType { get; set; }
    public bool? IsView { get; set; }
    public bool? IsStockReceipt { get; set; }
    public int? SubContractID { get; set; }
    public long? ISID { get; set; }
    public string? ISNO { get; set; }
    public DateTime? DateCreated { get; set; }
    public long? CreatedBy { get; set; }
    public string? WHName { get; set; }
    public string? TinhTrangNhapHang { get; set; }
    public string? RecallTypeCode { get; set; }
    public string? FullName { get; set; }
    public string? CustomerName { get; set; }
    public string? InpuWH { get; set; }
    public string? DonVi { get; set; }
    public string? ContractNo { get; set; }
    public string? FactoryName { get; set; }
    public string? PONo { get; set; }
    public string? MaHang { get; set; }
    public string? IDNBC { get; set; }
}

/// <summary>
/// Chi tiết Lệnh Thu Hồi Master (API_LTH_Master_Select Mode='DETAIL')
/// </summary>
public class LthMasterDetailDto
{
    public long RCALID { get; set; }
    public string? RECALLNO { get; set; }
    public int? FCID { get; set; }
    public int? CUSID { get; set; }
    public string? SContractNo { get; set; }
    public string? RContent { get; set; }
    public DateTime? ProductMonth { get; set; }
    public int? InputWHID { get; set; }
    public string? OutputWarehouse { get; set; }
    public int? DepID { get; set; }
    public string? IDVanBan { get; set; }
    public int TinhTrangXetDuyet { get; set; }
    public string? RType { get; set; }
    public bool? IsView { get; set; }
    public bool? IsStockReceipt { get; set; }
    public int? SubContractID { get; set; }
    public long? ISID { get; set; }
    public string? ISNO { get; set; }
    public DateTime? DateCreated { get; set; }
    public long? CreatedBy { get; set; }
    public string? WHName { get; set; }
    public string? TinhTrangNhapHang { get; set; }
    public string? RecallTypeCode { get; set; }
    public string? FullName { get; set; }
    public string? CustomerName { get; set; }
    public string? InputWH { get; set; }
    public string? DonVi { get; set; }
    public int? FactoryID { get; set; }
    public string? ContractNo { get; set; }
    public string? FactoryName { get; set; }
    public string? FullFacName { get; set; }
}

/// <summary>
/// Kỳ Năm/Tháng và Khách hàng menu của LTH (API_LTH_Master_Select Mode='MENU')
/// </summary>
public class LthMenuPeriodDto
{
    public int PYear { get; set; }
    public int PMonth { get; set; }
    public int? CUSID { get; set; }
    public string? CustomerName { get; set; }
}

/// <summary>
/// Trạng thái xét duyệt và nhập kho của LTH (API_LTH_Master_Select Mode='STATUS')
/// </summary>
public class LthStatusDto
{
    public long RCALID { get; set; }
    public string? RECALLNO { get; set; }
    public long? ISID { get; set; }
    public string? ISNO { get; set; }
    public string? IDVanBan { get; set; }
    public int TinhTrangXetDuyet { get; set; }
    public string? TinhTrangNhapHang { get; set; }
    public string? SContractNo { get; set; }
    public int? InputWHID { get; set; }
}

/// <summary>
/// Dòng Order PO của Lệnh Thu Hồi (API_LTH_OrderPO_Select)
/// </summary>
public class LthOrderPoDto
{
    public long RCALPOSID { get; set; }
    public long RCALID { get; set; }
    public int? Qty { get; set; }
    public long? ODID { get; set; }
    public string? Units { get; set; }
    public string? Remark { get; set; }
    public string? StyleNo { get; set; }
    public string? PONo { get; set; }
    public long? OFUID { get; set; }
    public string? IDNBC { get; set; }
}

/// <summary>
/// Dòng vật tư của Lệnh Thu Hồi (API_LTH_Material_Select)
/// </summary>
public class LthMaterialDto
{
    public long RCALPOSDID { get; set; }
    public long RCALPOSID { get; set; }
    public long? SUBMTID { get; set; }
    public double? Cons { get; set; }
    public double? Wastage { get; set; }
    public double? Qty { get; set; }
    public string? Remarks { get; set; }
    public long? MTID { get; set; }
    public double? TTDM { get; set; }
    public string? Remark { get; set; }
    public long? ISPOID { get; set; }
    public string? MGroup { get; set; }
    public string? HQCode { get; set; }
    public string? VietnamName { get; set; }
    public string? ShellComp { get; set; }
    public string? ArtCode { get; set; }
    public string? MColor { get; set; }
    public string? MWidth { get; set; }
    public string? Unit { get; set; }
    public string? LOTVAI { get; set; }
    public long? Sorter { get; set; }
    public long? ISMID { get; set; }
    public long? GhepMaId { get; set; }
    public string? SoToKhai { get; set; }
    public string? SoPDX { get; set; }
    public string? SoBOM { get; set; }
    public string? SoChungTuKhac { get; set; }
    public string? GhiChu { get; set; }
    public double DaCap { get; set; }
    public double ThuHoi { get; set; }
}

/// <summary>
/// Kết quả thao tác Thêm / Sửa / Xóa trong phân hệ LTH
/// </summary>
public class LthMutationResultDto
{
    public bool Success { get; set; } = true;
    public string Message { get; set; } = string.Empty;
    public long? RCALID { get; set; }
    public string? RECALLNO { get; set; }
    public long? RCALPOSID { get; set; }
    public long? RCALPOSDID { get; set; }
    public long? NewId { get; set; }
    public int? SoLuongThuHoi { get; set; }
}

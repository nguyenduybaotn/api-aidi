namespace API_AIDI.DTOs.Responses;

#region 1. List & Detail Composite Responses

/// <summary>
/// Một dòng dữ liệu trong danh sách Phiếu đề xuất mua hàng (API_PDX_GetList_Dynamic)
/// </summary>
public class PdxListItemDto
{
    public long MBID { get; set; }
    public string BookNO { get; set; } = string.Empty;
    public DateTime? DateCreated { get; set; }
    public long? CreatedBy { get; set; }
    public string? TenNguoiTao { get; set; }
    public int? DEPID { get; set; }
    public string? TenDonVi { get; set; }
    public long? SupID { get; set; }
    public string? TenNCC { get; set; }
    public int? CUSID { get; set; }
    public int? ContractID { get; set; }
    public string? ImportContractNo { get; set; }
    public string? ExportContractNo { get; set; }
    public string? ContractNo { get; set; }
    public string? ExportContractText { get; set; }
    public string? BMType { get; set; }
    public string? Currency { get; set; }
    public string? PaymentTerm { get; set; }
    public string? DeliveryTerms { get; set; }
    public string? Original { get; set; }
    public string? DocumentNo { get; set; }
    public string? ShipMode { get; set; }
    public DateTime? ShipDate { get; set; }
    public string? PrefixShipDate { get; set; }
    public string? PrefixDungSai { get; set; }
    public double? GiaTriDungSai { get; set; }
    public int? Status { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
    public int? TinhTrangHD { get; set; }
    public string? TinhTrangNhapHang { get; set; }
    public DateTime? NgayDuKienXuatHang { get; set; }
    public int? ThoiHanThanhToan { get; set; }
    public bool? XuatTungPhan { get; set; }
    public string? IDVanBan { get; set; }
    public int? Version { get; set; }
    public string? Reason { get; set; }
    public int? LamTronSoLuong { get; set; }
    public int? LamTronDonGia { get; set; }
    public int? LamTronThanhTien { get; set; }
    public string? GhiChu { get; set; }
    public string? DatabaseName { get; set; }
    public string? DepartmentCode { get; set; }
    public string? StatusText { get; set; }
    public int? TotalItems { get; set; }
    public double? TotalQty { get; set; }
    public decimal? TotalAmountUSD { get; set; }
    public decimal? TotalAmountVND { get; set; }
}

/// <summary>
/// Header thông tin đầy đủ của Phiếu đề xuất mua hàng (API_PDX_GetDetail_Dynamic RS1 và API_PDX_Master_Select_Dynamic)
/// </summary>
public class PdxHeaderDto
{
    public long MBID { get; set; }
    public string BookNO { get; set; } = string.Empty;
    public int? DEPID { get; set; }
    public long? SupID { get; set; }
    public string? ImportContractNo { get; set; }
    public string? ExportContractNo { get; set; }
    public string? ContractNo { get; set; }
    public string? ExportContractText { get; set; }
    public string? BillTo { get; set; }
    public string? BillToContact { get; set; }
    public string? SuplierAsign { get; set; }
    public DateTime? ShipDate { get; set; }
    public string? PrefixShipDate { get; set; }
    public string? Original { get; set; }
    public string? PaymentTerm { get; set; }
    public string? DocumentNo { get; set; }
    public string? PartialShipment { get; set; }
    public string? ShipMode { get; set; }
    public string? ShippingMark { get; set; }
    public string? IDVanBan { get; set; }
    public int? Status { get; set; }
    public string? OtherCondition { get; set; }
    public string? Currency { get; set; }
    public string? Reason { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
    public string? BMType { get; set; }
    public string? DatabaseName { get; set; }
    public string? TenDonVi { get; set; }
    public string? TenNCC { get; set; }
    public string? DiaChiNCC { get; set; }
    public string? FaxNCC { get; set; }
    public string? PhoneNCC { get; set; }
    public string? MaSoThueNCC { get; set; }
    public int? ContractID { get; set; }
    public string? NguoiDaiDienNCC { get; set; }
    public string? LienHeNCC { get; set; }
    public int? CUSID { get; set; }
    public long? CreatedBy { get; set; }
    public string? TenNguoiTao { get; set; }
    public DateTime? DateCreated { get; set; }
    public string? PrefixDungSai { get; set; }
    public double? GiaTriDungSai { get; set; }
    public int? DungSaiId { get; set; }
    public int? Version { get; set; }
    public int? TinhTrangHD { get; set; }
    public int? LamTronSoLuong { get; set; }
    public int? LamTronDonGia { get; set; }
    public int? LamTronThanhTien { get; set; }
    public bool? XuatTungPhan { get; set; }
    public int? PortId { get; set; }
    public string? NgayHinhThucThanhToan { get; set; }
    public string? SampleOfBulkFabric { get; set; }
    public string? BulkTestReport { get; set; }
    public string? ShadeCard { get; set; }
    public string? DeliveryTerms { get; set; }
    public DateTime? ThoiGianChuyenXNK { get; set; }
    public string? TinhTrangNhapHang { get; set; }
    public DateTime? NgayDuKienXuatHang { get; set; }
    public int? ThoiHanThanhToan { get; set; }
    public string? GhiChu { get; set; }
    public string? DepartmentCode { get; set; }
}

/// <summary>
/// Chi tiết vật tư trong Phiếu đề xuất mua hàng (API_PDX_GetDetail_Dynamic RS2 và API_PDX_Details_Select_Dynamic)
/// </summary>
public class PdxDetailItemDto
{
    public long MBDID { get; set; }
    public long MBID { get; set; }
    public long? ODID { get; set; }
    public string? PONo { get; set; }
    public string? MaHang { get; set; }
    public string? MaVatTu { get; set; }
    public string? TenTiengViet { get; set; }
    public string? TenTiengAnh { get; set; }
    public string? HSCode { get; set; }
    public string? ThanhPhan { get; set; }
    public string? ArtCode { get; set; }
    public string? LotVai { get; set; }
    public string? Mau { get; set; }
    public string? Kho { get; set; }
    public string? Units { get; set; }
    public double? Qty { get; set; }
    public double? BookingPrice { get; set; }
    public double? DonGiaVND { get; set; }
    public decimal? ThanhTienUSD { get; set; }
    public decimal? ThanhTienVND { get; set; }
    public double? BookCons { get; set; }
    public string? LoaiVatTu { get; set; }
    public string? MGroup { get; set; }
    public long? IDBangCanDoi { get; set; }
    public string? GhiChu { get; set; }
    public DateTime? NgayGiaoHang { get; set; }
    public string? KieuDet { get; set; }
    public string? PhanLuong { get; set; }
    public string? NguoiPhanLuong { get; set; }
    public DateTime? NgayPhanLuong { get; set; }
    public long? EIDPhanLuong { get; set; }
    public string? TrongLuong { get; set; }
}

/// <summary>
/// Phiên bản điều chỉnh Master (API_PDX_GetDetail_Dynamic RS3 và API_PDX_MasterVersion_Select_Dynamic)
/// </summary>
public class PdxVersionDto
{
    public long ID { get; set; }
    public long MBVID { get; set; }
    public long MBID { get; set; }
    public int? LoaiThayDoi { get; set; }
    public DateTime? NgayCapNhat { get; set; }
    public long? NguoiCapNhat { get; set; }
    public string? TenNguoiCapNhat { get; set; }
    public string? LyDoThayDoi { get; set; }
    public int? VersionCu { get; set; }
    public int? VersionMoi { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
    public string? ChuKySo { get; set; }
    public byte[]? NoiDung { get; set; }
}

/// <summary>
/// Chi tiết cột thay đổi trên Master theo MBVID (API_PDX_GetDetail_Dynamic RS4 và API_PDX_MasterVersionDetail_Select_Dynamic)
/// </summary>
public class PdxMasterVersionDetailDto
{
    public long ID { get; set; }
    public long MBVID { get; set; }
    public string? CotThayDoi { get; set; }
    public string? NoiDungCu { get; set; }
    public string? NoiDungMoi { get; set; }
    public string? KieuDuLieu { get; set; }
}

/// <summary>
/// Chi tiết thay đổi trên từng dòng vật tư theo MBVID / MBDID (API_PDX_GetDetail_Dynamic RS5 và API_PDX_DetailsVersion_Select_Dynamic)
/// </summary>
public class PdxDetailsVersionDto
{
    public long Id { get; set; }
    public long? MBDID { get; set; }
    public long MBVID { get; set; }
    public string? CotThayDoi { get; set; }
    public string? NoiDungCu { get; set; }
    public string? NoiDungMoi { get; set; }
    public string? KieuDuLieu { get; set; }
    public int? LoaiThayDoi { get; set; }
}

/// <summary>
/// Toàn bộ chi tiết của 1 Phiếu đề xuất mua hàng (5 Result Sets từ API_PDX_GetDetail_Dynamic)
/// </summary>
public class PdxFullDto
{
    public PdxHeaderDto Header { get; set; } = new();
    public List<PdxDetailItemDto> Details { get; set; } = [];
    public List<PdxVersionDto> Versions { get; set; } = [];
    public List<PdxMasterVersionDetailDto> MasterVersionDetails { get; set; } = [];
    public List<PdxDetailsVersionDto> DetailsVersions { get; set; } = [];
}

#endregion

#region 2. Mutation Result Response

/// <summary>
/// Kết quả trả về cho các thao tác Thêm / Sửa / Xóa của phân hệ PDX
/// </summary>
public class PdxMutationResultDto
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public long? MBID { get; set; }
    public string? BookNO { get; set; }
    public long? MBDID { get; set; }
    public long? MBVID { get; set; }
    public long? NewID { get; set; }
}

#endregion

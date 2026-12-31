using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

#region 1. Base & Common DTOs

/// <summary>
/// Các trường thông tin chung của Master Phiếu đề xuất mua hàng (MRP_BOOKINGMASTER)
/// </summary>
public abstract class PdxMasterCommonFields
{
    /// <summary>
    /// Mã phòng ban: 'V11', 'V18', 'V51', 'V52', 'V54', 'V24', 'V61'...
    /// </summary>
    public string DeptCode { get; set; } = "V11";

    /// <summary>
    /// Tên database đích (tùy chọn nếu muốn chỉ định trực tiếp)
    /// </summary>
    public string? DatabaseName { get; set; }

    public string? BookNO { get; set; }
    public string? ImportContractNo { get; set; }
    public string? ExportContractNo { get; set; }
    public string? ExportContractText { get; set; }
    public string? PaymentTerm { get; set; }
    public string? Tolerance { get; set; }
    public string? PrefixDungSai { get; set; }
    public double? GiaTriDungSai { get; set; }
    public int? DungSaiId { get; set; }
    public string? Original { get; set; }
    public string? BillTo { get; set; }
    public string? BillToContact { get; set; }
    public string? SuplierAsign { get; set; }
    public DateTime? ShipDate { get; set; }
    public string? PrefixShipDate { get; set; }
    public string? PartialShipment { get; set; }
    public string? ShipMode { get; set; }
    public string? ShippingMark { get; set; }
    public string? DocumentNo { get; set; }
    public string? OtherCondition { get; set; }
    public string? IDVanBan { get; set; }
    public string? Reason { get; set; }
    public string? BMType { get; set; }
    public string? TenDonVi { get; set; }
    public string? TenNCC { get; set; }
    public string? DiaChiNCC { get; set; }
    public string? PhoneNCC { get; set; }
    public string? FaxNCC { get; set; }
    public string? MaSoThueNCC { get; set; }
    public string? NguoiDaiDienNCC { get; set; }
    public string? LienHeNCC { get; set; }
    public string? GhiChu { get; set; }
    public DateTime? NgayDuKienXuatHang { get; set; }
    public bool? XuatTungPhan { get; set; }
    public int? PortId { get; set; }
    public string? NgayHinhThucThanhToan { get; set; }
    public string? SampleOfBulkFabric { get; set; }
    public string? BulkTestReport { get; set; }
    public string? ShadeCard { get; set; }
    public string? DeliveryTerms { get; set; }
    public DateTime? ThoiGianChuyenXNK { get; set; }
    public string? TinhTrangNhapHang { get; set; }
}

/// <summary>
/// Thông tin một dòng vật tư chi tiết PDX (dùng cho cả JSON array và thao tác đơn lẻ)
/// </summary>
public class PdxDetailItemRequest
{
    public long? MBDID { get; set; }
    public long? ODID { get; set; }
    public double? Qty { get; set; }
    public double? BookingPrice { get; set; }
    public string? Units { get; set; }
    public double? BookCons { get; set; }
    public string? TenTiengViet { get; set; }
    public string? TenTiengAnh { get; set; }
    public string? MaVatTu { get; set; }
    public string? HSCode { get; set; }
    public string? ThanhPhan { get; set; }
    public string? ArtCode { get; set; }
    public string? LotVai { get; set; }
    public string? Mau { get; set; }
    public string? Kho { get; set; }
    public string? GhiChu { get; set; }
    public string? PONo { get; set; }
    public string? MaHang { get; set; }
    public long? IDBangCanDoi { get; set; }
    public string? LoaiVatTu { get; set; }
    public string? MGroup { get; set; }
    public double? DonGiaVND { get; set; }
    public DateTime? NgayGiaoHang { get; set; }
    public string? KieuDet { get; set; }
    public string? PhanLuong { get; set; }
    public string? NguoiPhanLuong { get; set; }
    public DateTime? NgayPhanLuong { get; set; }
    public long? EIDPhanLuong { get; set; }
    public string? TrongLuong { get; set; }
}

#endregion

#region 2. Composite PDX Requests (GetList / Insert / Update)

/// <summary>
/// Bộ lọc tìm kiếm danh sách PDX có phân trang (API_PDX_GetList_Dynamic)
/// </summary>
public class PdxFilterRequest
{
    /// <summary>
    /// Mã phòng ban ('V11', 'V18', ..., hoặc 'ALL' để gộp dữ liệu)
    /// </summary>
    public string DeptCode { get; set; } = "V11";

    public string? DatabaseName { get; set; }
    public string? Keyword { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public long? SupID { get; set; }
    public int? CUSID { get; set; }
    public int? Status { get; set; }
    public long? CreatedBy { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? BMType { get; set; }
    public int? TinhTrangHD { get; set; }
}

/// <summary>
/// Tạo mới Phiếu đề xuất mua hàng tổng hợp Master + Details (API_PDX_Insert_Dynamic)
/// </summary>
public class PdxCreateRequest : PdxMasterCommonFields
{
    [Required(ErrorMessage = "Vui lòng chọn bộ phận/phòng ban (DEPID).")]
    public int DEPID { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn nhà cung cấp (SupID).")]
    public long SupID { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn khách hàng (CUSID).")]
    public int CUSID { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn hợp đồng (ContractID).")]
    public int ContractID { get; set; }

    public string? ContractNo { get; set; }
    public string? Currency { get; set; } = "USD";
    public int ThoiHanThanhToan { get; set; } = 30;

    [Required(ErrorMessage = "Vui lòng cung cấp mã nhân viên tạo (CreatedBy).")]
    public long CreatedBy { get; set; }

    public string? TenNguoiTao { get; set; }
    public DateTime? DateCreated { get; set; }
    public string SupCode { get; set; } = "000";
    public string CusCode { get; set; } = "000";
    public int? Status { get; set; } = 0;
    public int? TinhTrangXetDuyet { get; set; } = 0;
    public int? Version { get; set; } = 0;
    public int? TinhTrangHD { get; set; } = 0;
    public int? LamTronSoLuong { get; set; } = 2;
    public int? LamTronDonGia { get; set; } = 6;
    public int? LamTronThanhTien { get; set; } = 2;

    [Required(ErrorMessage = "Vui lòng cung cấp ít nhất một dòng chi tiết vật tư (Details).")]
    public List<PdxDetailItemRequest> Details { get; set; } = [];
}

/// <summary>
/// Cập nhật Phiếu đề xuất mua hàng tổng hợp kèm ghi Version lịch sử nếu cần (API_PDX_Update_Dynamic)
/// </summary>
public class PdxUpdateRequest : PdxMasterCommonFields
{
    [Required(ErrorMessage = "Vui lòng cung cấp mã nhân viên cập nhật (UpdatedBy).")]
    public long UpdatedBy { get; set; }

    public int? DEPID { get; set; }
    public long? SupID { get; set; }
    public int? CUSID { get; set; }
    public int? ContractID { get; set; }
    public string? Currency { get; set; }
    public int? ThoiHanThanhToan { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
    public int? Status { get; set; }
    public int? TinhTrangHD { get; set; }
    public int? LamTronSoLuong { get; set; }
    public int? LamTronDonGia { get; set; }
    public int? LamTronThanhTien { get; set; }

    public bool AllowUpdateNonZeroStatus { get; set; } = false;
    public bool CreateNewVersion { get; set; } = false;
    public int? LoaiThayDoi { get; set; }
    public string? LyDoThayDoi { get; set; }
    public string? ChuKySo { get; set; }
    public byte[]? NoiDung { get; set; }

    public List<PdxDetailItemRequest>? Details { get; set; }
    public List<PdxMasterVersionDetailItemRequest>? MasterVersionDetails { get; set; }
    public List<PdxDetailsVersionItemRequest>? DetailsVersions { get; set; }
}

#endregion

#region 3. Master CRUD Requests

/// <summary>
/// Bộ lọc tìm kiếm bảng Master (API_PDX_Master_Select_Dynamic)
/// </summary>
public class PdxMasterFilterRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }
    public long? MBID { get; set; }
    public string? BookNO { get; set; }
    public string? Keyword { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int? Status { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

/// <summary>
/// Tạo mới bản ghi Master đơn lẻ (API_PDX_Master_Insert_Dynamic)
/// </summary>
public class PdxMasterInsertRequest : PdxMasterCommonFields
{
    [Required(ErrorMessage = "Vui lòng chọn bộ phận/phòng ban (DEPID).")]
    public int DEPID { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn nhà cung cấp (SupID).")]
    public long SupID { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn khách hàng (CUSID).")]
    public int CUSID { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn hợp đồng (ContractID).")]
    public int ContractID { get; set; }

    [Required(ErrorMessage = "Vui lòng cung cấp mã nhân viên tạo (CreatedBy).")]
    public long CreatedBy { get; set; }

    public DateTime? DateCreated { get; set; }
    public string? Currency { get; set; } = "USD";
    public int ThoiHanThanhToan { get; set; } = 30;
    public int? Status { get; set; } = 0;
    public int? TinhTrangXetDuyet { get; set; } = 0;
    public int? Version { get; set; } = 0;
    public int? TinhTrangHD { get; set; } = 0;
    public int? LamTronSoLuong { get; set; } = 2;
    public int? LamTronDonGia { get; set; } = 6;
    public int? LamTronThanhTien { get; set; } = 2;
    public string SupCode { get; set; } = "000";
    public string CusCode { get; set; } = "000";
}

/// <summary>
/// Cập nhật bản ghi Master đơn lẻ (API_PDX_Master_Update_Dynamic)
/// </summary>
public class PdxMasterUpdateRequest : PdxMasterCommonFields
{
    public int? DEPID { get; set; }
    public long? SupID { get; set; }
    public int? CUSID { get; set; }
    public int? ContractID { get; set; }
    public string? Currency { get; set; }
    public int? ThoiHanThanhToan { get; set; }
    public int? Status { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
    public int? Version { get; set; }
    public int? TinhTrangHD { get; set; }
    public int? LamTronSoLuong { get; set; }
    public int? LamTronDonGia { get; set; }
    public int? LamTronThanhTien { get; set; }
    public bool AllowUpdateNonZeroStatus { get; set; } = false;
}

#endregion

#region 4. Details CRUD Requests

/// <summary>
/// Bộ lọc truy vấn chi tiết vật tư (API_PDX_Details_Select_Dynamic)
/// </summary>
public class PdxDetailsFilterRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }
    public long? MBID { get; set; }
    public long? MBDID { get; set; }
    public long? ODID { get; set; }
}

/// <summary>
/// Thêm mới dòng chi tiết vật tư (đơn lẻ hoặc qua danh sách Details) (API_PDX_Details_Insert_Dynamic)
/// </summary>
public class PdxDetailsInsertRequest : PdxDetailItemRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }

    [Required(ErrorMessage = "Vui lòng cung cấp MBID của phiếu đề xuất.")]
    public long MBID { get; set; }

    /// <summary>
    /// Nếu truyền danh sách này, hệ thống sẽ chèn hàng loạt qua @DetailsJson
    /// </summary>
    public List<PdxDetailItemRequest>? Details { get; set; }
}

/// <summary>
/// Cập nhật dòng chi tiết vật tư (đơn lẻ theo MBDID hoặc hàng loạt qua Details) (API_PDX_Details_Update_Dynamic)
/// </summary>
public class PdxDetailsUpdateRequest : PdxDetailItemRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }

    /// <summary>
    /// Nếu truyền danh sách này, hệ thống sẽ cập nhật hàng loạt theo MBDID qua @DetailsJson
    /// </summary>
    public List<PdxDetailItemRequest>? Details { get; set; }
}

/// <summary>
/// Xóa chi tiết vật tư theo MBDID hoặc toàn bộ theo MBID (API_PDX_Details_Delete_Dynamic)
/// </summary>
public class PdxDetailsDeleteRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }
    public long? MBDID { get; set; }
    public long? MBID { get; set; }
}

#endregion

#region 5. MasterVersion CRUD Requests

public class PdxMasterVersionFilterRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }
    public long? MBID { get; set; }
    public long? MBVID { get; set; }
}

public class PdxMasterVersionInsertRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }

    [Required]
    public long MBID { get; set; }

    [Required]
    public int LoaiThayDoi { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    [Required]
    public long NguoiCapNhat { get; set; }

    public string? LyDoThayDoi { get; set; }

    [Required]
    public int VersionCu { get; set; }

    [Required]
    public int VersionMoi { get; set; }

    public int TinhTrangXetDuyet { get; set; } = 0;
    public string? ChuKySo { get; set; }
    public byte[]? NoiDung { get; set; }
}

public class PdxMasterVersionUpdateRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }
    public int? LoaiThayDoi { get; set; }
    public DateTime? NgayCapNhat { get; set; }
    public long? NguoiCapNhat { get; set; }
    public string? LyDoThayDoi { get; set; }
    public int? VersionCu { get; set; }
    public int? VersionMoi { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
    public string? ChuKySo { get; set; }
    public byte[]? NoiDung { get; set; }
}

public class PdxMasterVersionDeleteRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }
    public long? MBVID { get; set; }
    public long? MBID { get; set; }
}

#endregion

#region 6. MasterVersionDetail CRUD Requests

public class PdxMasterVersionDetailItemRequest
{
    public string? CotThayDoi { get; set; }
    public string? NoiDungCu { get; set; }
    public string? NoiDungMoi { get; set; }
    public string? KieuDuLieu { get; set; }
}

public class PdxMasterVersionDetailFilterRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }
    public long? MBVID { get; set; }
    public long? ID { get; set; }
}

public class PdxMasterVersionDetailInsertRequest : PdxMasterVersionDetailItemRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }

    [Required]
    public long MBVID { get; set; }

    public List<PdxMasterVersionDetailItemRequest>? Items { get; set; }
}

public class PdxMasterVersionDetailUpdateRequest : PdxMasterVersionDetailItemRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }
    public long? MBVID { get; set; }
}

public class PdxMasterVersionDetailDeleteRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }
    public long? ID { get; set; }
    public long? MBVID { get; set; }
}

#endregion

#region 7. DetailsVersion CRUD Requests

public class PdxDetailsVersionItemRequest
{
    public long? MBDID { get; set; }
    public string? CotThayDoi { get; set; }
    public string? NoiDungCu { get; set; }
    public string? NoiDungMoi { get; set; }
    public string? KieuDuLieu { get; set; }
    public int? LoaiThayDoi { get; set; } = 0;
}

public class PdxDetailsVersionFilterRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }
    public long? MBVID { get; set; }
    public long? MBDID { get; set; }
    public long? Id { get; set; }
}

public class PdxDetailsVersionInsertRequest : PdxDetailsVersionItemRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }

    [Required]
    public long MBVID { get; set; }

    public List<PdxDetailsVersionItemRequest>? Items { get; set; }
}

public class PdxDetailsVersionUpdateRequest : PdxDetailsVersionItemRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }
    public long? MBVID { get; set; }
}

public class PdxDetailsVersionDeleteRequest
{
    public string DeptCode { get; set; } = "V11";
    public string? DatabaseName { get; set; }
    public long? Id { get; set; }
    public long? MBVID { get; set; }
    public long? MBDID { get; set; }
}

#endregion

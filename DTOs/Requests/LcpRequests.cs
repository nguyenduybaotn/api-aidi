using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

// =========================================================================
// 1. LCP MASTER REQUESTS
// =========================================================================

/// <summary>
/// Bộ lọc danh sách Lệnh Cấp Phát (API_LCP_Master_Select Mode='LIST')
/// </summary>
public class LcpFilterRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public long? ISID { get; set; }
    public string? ISNO { get; set; }
    public long? EID { get; set; }
    public int? PYear { get; set; }
    public int? PMonth { get; set; }
    public int? CUSID { get; set; }
    public int? GroupID { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

/// <summary>
/// Tạo mới Lệnh Cấp Phát Master (API_LCP_Master_Insert)
/// </summary>
public class LcpMasterCreateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public string? ISNO { get; set; }
    public string? PrefixISNO { get; set; }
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
    public string? TypeLCP { get; set; }
    public int? SubContractID { get; set; }
    public int TypeVersion { get; set; } = 0;
    public int LoaiSX { get; set; } = 0;
    public int Version { get; set; } = 0;
    public int TTXD { get; set; } = 0;
    public bool IsNeedApprove { get; set; } = true;
    public string? TenKho { get; set; }
    public bool IsLCPCaiTien { get; set; } = true;
}

/// <summary>
/// Cập nhật Lệnh Cấp Phát Master (API_LCP_Master_Update)
/// </summary>
public class LcpMasterUpdateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public string DbKho { get; set; } = "InventoryControl";

    /// <summary>
    /// Hành động cập nhật: 'INFO' | 'APPROVAL' | 'VERSION' | 'CAITIEN' | 'STATUS_CAPPHAT'
    /// </summary>
    public string Action { get; set; } = "INFO";

    public string? ISContent { get; set; }
    public DateTime? ProductMonth { get; set; }
    public long? FCID { get; set; }
    public int? SubContractID { get; set; }
    public string? TenKho { get; set; }
    public string? IDVanBan { get; set; }
    public int? TTXD { get; set; }
    public string? ISNO { get; set; }
    public int? Version { get; set; }
    public bool? IsReissue { get; set; }
    public bool? IsUpdateDocument { get; set; }
    public bool? IsDiscount { get; set; }
    public bool? IsLCPCaiTien { get; set; }
    public string? IDPhongBan { get; set; }
}

// =========================================================================
// 2. LCP ORDER PO REQUESTS
// =========================================================================

/// <summary>
/// Thêm mới dòng Order PO vào Lệnh Cấp Phát (API_LCP_OrderPO_Insert)
/// </summary>
public class LcpOrderPoCreateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";

    [Required]
    public long ISID { get; set; }

    public long? ODID { get; set; }
    public int Quantity { get; set; } = 0;
    public string? Unit { get; set; }
    public long? OFUID { get; set; }
    public string? StyleNo { get; set; }
    public string? PONo { get; set; }
}

/// <summary>
/// Cập nhật dòng Order PO trong Lệnh Cấp Phát (API_LCP_OrderPO_Update)
/// </summary>
public class LcpOrderPoUpdateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public int? Quantity { get; set; }
    public string? Unit { get; set; }
}

// =========================================================================
// 3. LCP SBD REQUESTS
// =========================================================================

/// <summary>
/// Thêm mới phân bổ Size Breakdown cho PO hoặc Material trong LCP (API_LCP_SBD_Insert)
/// </summary>
public class LcpSbdCreateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";

    /// <summary>
    /// Đối tượng đích: 'PO' | 'MATERIAL'
    /// </summary>
    public string Target { get; set; } = "PO";

    [Required]
    public long ISPOID { get; set; }

    [Required]
    public long ISID { get; set; }

    public long? ODID { get; set; }
    public long? OFUID { get; set; }
    public long? IdSBD { get; set; }
    public long? ISMID { get; set; }
    public long? IDExcelDetail { get; set; }
    public int SoLuongCapPhat { get; set; } = 0;
    public int SoLuongSize { get; set; } = 0;
    public long? CreateBy { get; set; }
}

/// <summary>
/// Cập nhật số lượng theo Size Breakdown trong LCP (API_LCP_SBD_Update)
/// </summary>
public class LcpSbdUpdateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public long? IdOrderPO_SBD { get; set; }
    public long? ISPOID { get; set; }
    public long? OFUID { get; set; }
    public long? IdSBD { get; set; }

    [Required]
    public int SoLuongSize { get; set; }

    public long? UpdateBy { get; set; }
}

// =========================================================================
// 4. LCP MATERIAL REQUESTS
// =========================================================================

/// <summary>
/// Thêm mới dòng vật tư vào Lệnh Cấp Phát (API_LCP_Material_Insert)
/// </summary>
public class LcpMaterialCreateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";

    [Required]
    public long ISPOID { get; set; }

    public long? ISID { get; set; }
    public string? MCode { get; set; }
    public string? VietnamName { get; set; }
    public string? ShellComp { get; set; }
    public string? ArtCode { get; set; }
    public string? MColor { get; set; }
    public string? MWidth { get; set; }
    public string? Unit { get; set; }
    public int Quantity { get; set; } = 0;
    public double Cons { get; set; } = 0;
    public double Was { get; set; } = 0;
    public double TTDM { get; set; } = 0;
    public string? Remark { get; set; }
    public string? RemarkExcel { get; set; }
    public string? MGroup { get; set; }
    public string? LOTVAI { get; set; }
    public int? Sorter { get; set; }
    public bool IsThread { get; set; } = false;
    public long? SUBMTID { get; set; }
    public int Status { get; set; } = 0;
    public long? PID { get; set; }
    public string? MaNV { get; set; }
    public int? CusId { get; set; }
    public string? SoHopDongXuat { get; set; }
    public long? ISMID_Master { get; set; }
    public bool IsRoot { get; set; } = true;
    public long? IDExcelDetail { get; set; }
}

/// <summary>
/// Cập nhật thông tin dòng vật tư trong Lệnh Cấp Phát (API_LCP_Material_Update)
/// </summary>
public class LcpMaterialUpdateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public int? Quantity { get; set; }
    public double? Cons { get; set; }
    public double? Was { get; set; }
    public double? TTDM { get; set; }
    public string? LOTVAI { get; set; }
    public string? Remark { get; set; }
    public string? RemarkExcel { get; set; }
    public bool? BoQua { get; set; }
    public int? Status { get; set; }
    public double? SlPhanBo { get; set; }
    public string? SoPDX { get; set; }
    public string? SoBOM { get; set; }
    public string? SoLTH { get; set; }
    public string? SoToKhai { get; set; }
    public string? SoChungTuKhac { get; set; }
}

// =========================================================================
// 5. LCP GHÉP VẬT TƯ REQUESTS
// =========================================================================

/// <summary>
/// Thêm mới dòng ghép vật tư cho LCP (API_LCP_GhepVatTu_Insert)
/// </summary>
public class LcpGhepVatTuCreateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public bool IsTonKH { get; set; } = false;
    public string TenCSDL { get; set; } = "Goc";

    [Required]
    public long ISMID { get; set; }

    public long? ISID { get; set; }
    public string? NguoiTao { get; set; }
    public string? NhomBanDau { get; set; }
    public string? MaBanDau { get; set; }
    public string? TenBanDau { get; set; }
    public string? ThanhPhanBanDau { get; set; }
    public string? ArtBanDau { get; set; }
    public string? SizeBanDau { get; set; }
    public string? MauBanDau { get; set; }
    public string? NhomMoi { get; set; }
    public string? MaMoi { get; set; }
    public string? TenMoi { get; set; }
    public string? ThanhPhanMoi { get; set; }
    public string? ArtBanMoi { get; set; }
    public string? SizeMoi { get; set; }
    public string? MauMoi { get; set; }
    public int? KhoId { get; set; }
    public string? MaNV { get; set; }
    public string? SoCT { get; set; }
    public string? SoCTBanDau { get; set; }
    public string? NVBanDau { get; set; }
    public long? PhieuSoanHangId { get; set; }
    public string? SoHopDong { get; set; }
    public long? CusId { get; set; }
    public double SoLuongPhanBoVatTu { get; set; } = 0;
    public string? LoaiDuLieu { get; set; }
    public int? STT { get; set; }
}

/// <summary>
/// Cập nhật dòng ghép vật tư cho LCP (API_LCP_GhepVatTu_Update)
/// </summary>
public class LcpGhepVatTuUpdateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public double? SoLuongPhanBoVatTu { get; set; }
    public int? STT { get; set; }
}

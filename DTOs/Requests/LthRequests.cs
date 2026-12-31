using System.ComponentModel.DataAnnotations;

namespace API_AIDI.DTOs.Requests;

// =========================================================================
// 1. LTH CREATE FROM LCP & MASTER REQUESTS
// =========================================================================

/// <summary>
/// Khởi tạo Lệnh Thu Hồi tự động từ Lệnh Cấp Phát đã duyệt (API_LTH_CreateFromLCP)
/// </summary>
public class LthCreateFromLcpRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public string DbKho { get; set; } = "InventoryControl";

    [Required]
    public long ISID { get; set; }

    [Required]
    public int DepID { get; set; }

    [Required]
    public long CreatedBy { get; set; }

    public string? OutputWarehouse { get; set; }
    public string RContent { get; set; } = "Thu hồi vật tư";
    public string? RecallTypeCode { get; set; }
}

/// <summary>
/// Bộ lọc danh sách Lệnh Thu Hồi (API_LTH_Master_Select Mode='LIST')
/// </summary>
public class LthFilterRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public long? RCALID { get; set; }
    public long? EID { get; set; }
    public int? PYear { get; set; }
    public int? PMonth { get; set; }
    public int? CUSID { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

/// <summary>
/// Tạo mới Lệnh Thu Hồi Master thủ công (API_LTH_Master_Insert)
/// </summary>
public class LthMasterCreateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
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
    public int TinhTrangXetDuyet { get; set; } = 0;
    public string? RType { get; set; }
    public bool IsView { get; set; } = false;
    public bool IsStockReceipt { get; set; } = false;
    public int? SubContractID { get; set; }

    [Required]
    public long ISID { get; set; }

    public string? ISNO { get; set; }
    public long? CreatedBy { get; set; }
    public string? TenKho { get; set; }
    public string? RecallTypeCode { get; set; }
}

/// <summary>
/// Cập nhật Lệnh Thu Hồi Master (API_LTH_Master_Update)
/// </summary>
public class LthMasterUpdateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public string DbKho { get; set; } = "InventoryControl";

    /// <summary>
    /// Hành động cập nhật: 'INFO' | 'APPROVAL' | 'STATUS_NHAPKHO'
    /// </summary>
    public string Action { get; set; } = "INFO";

    public string? RContent { get; set; }
    public string? OutputWarehouse { get; set; }
    public int? InputWHID { get; set; }
    public string? TenKho { get; set; }
    public string? RecallTypeCode { get; set; }
    public string? IDVanBan { get; set; }
    public int? TinhTrangXetDuyet { get; set; }
}

// =========================================================================
// 2. LTH ORDER PO REQUESTS
// =========================================================================

/// <summary>
/// Thêm mới dòng Order PO vào Lệnh Thu Hồi (API_LTH_OrderPO_Insert)
/// </summary>
public class LthOrderPoCreateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";

    [Required]
    public long RCALID { get; set; }

    public int Qty { get; set; } = 0;
    public long? ODID { get; set; }
    public string? Units { get; set; }
    public string? Remark { get; set; }
    public string? StyleNo { get; set; }
    public string? PONo { get; set; }
    public long? OFUID { get; set; }
}

/// <summary>
/// Cập nhật dòng Order PO trong Lệnh Thu Hồi (API_LTH_OrderPO_Update)
/// </summary>
public class LthOrderPoUpdateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public int? Qty { get; set; }
    public string? Units { get; set; }
    public string? Remark { get; set; }
    public bool UpdateMaterialQty { get; set; } = false;
}

// =========================================================================
// 3. LTH SBD REQUESTS
// =========================================================================

/// <summary>
/// Thêm mới Size Breakdown cho PO hoặc Material trong Lệnh Thu Hồi (API_LTH_SBD_Insert)
/// </summary>
public class LthSbdCreateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";

    /// <summary>
    /// Đối tượng đích: 'PO' | 'MATERIAL'
    /// </summary>
    public string Target { get; set; } = "PO";

    [Required]
    public long RCALPOSID { get; set; }

    [Required]
    public long RCALID { get; set; }

    public long? ISPOID { get; set; }
    public long? IdSBD { get; set; }
    public long? OFUID { get; set; }
    public int SoLuongSize { get; set; } = 0;
    public long? RCALPOSDID { get; set; }
    public long? ISMID { get; set; }
    public long? CreateBy { get; set; }
}

/// <summary>
/// Cập nhật số lượng thu hồi theo Size Breakdown (API_LTH_SBD_Update)
/// </summary>
public class LthSbdUpdateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public long? IdRCAL_OrderPO_SBD { get; set; }
    public long? RCALPOSID { get; set; }
    public long? OFUID { get; set; }
    public long? IdSBD { get; set; }

    [Required]
    public int SoLuongSize { get; set; }

    public long? UpdateBy { get; set; }
}

// =========================================================================
// 4. LTH MATERIAL REQUESTS
// =========================================================================

/// <summary>
/// Thêm mới dòng vật tư vào Lệnh Thu Hồi (API_LTH_Material_Insert)
/// </summary>
public class LthMaterialCreateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";

    [Required]
    public long RCALPOSID { get; set; }

    public long? RCALID { get; set; }
    public long? SUBMTID { get; set; }
    public double Cons { get; set; } = 0;
    public double Wastage { get; set; } = 0;
    public double Qty { get; set; } = 0;
    public string? Remarks { get; set; }
    public long? MTID { get; set; }
    public double TTDM { get; set; } = 0;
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
    public string? GhiChu { get; set; }
    public bool AutoInsertSBD { get; set; } = true;
}

/// <summary>
/// Cập nhật dòng vật tư trong Lệnh Thu Hồi (API_LTH_Material_Update)
/// </summary>
public class LthMaterialUpdateRequest
{
    public string DbName { get; set; } = "LeanERPSoft_V1";
    public double? Qty { get; set; }
    public double? Cons { get; set; }
    public double? Wastage { get; set; }
    public double? TTDM { get; set; }
    public string? Remark { get; set; }
    public string? GhiChu { get; set; }
}

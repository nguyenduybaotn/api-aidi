namespace API_AIDI.DTOs.Requests;

/// <summary>
/// Tham số tìm kiếm và lọc danh sách Costing Sheet (Stored Procedure API_CostingSheet_GetList)
/// </summary>
public class CostingSheetFilterRequest
{
    /// <summary>
    /// Số trang (mặc định = 1)
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Số bản ghi trên mỗi trang (mặc định = 50, tối đa 500)
    /// </summary>
    public int PageSize { get; set; } = 50;

    /// <summary>
    /// Năm tạo phiếu (VD: 2026)
    /// </summary>
    public int? PYear { get; set; }

    /// <summary>
    /// Tháng tạo phiếu (1 - 12)
    /// </summary>
    public int? PMonth { get; set; }

    /// <summary>
    /// ID khách hàng (Buyer CUSID)
    /// </summary>
    public int? CusID { get; set; }

    /// <summary>
    /// Mã hàng (StyleNo)
    /// </summary>
    public string? StyleNo { get; set; }

    /// <summary>
    /// Số PO (PONo)
    /// </summary>
    public string? PONo { get; set; }

    /// <summary>
    /// Mã nội bộ NBC (IDNBC)
    /// </summary>
    public string? IDNBC { get; set; }

    /// <summary>
    /// Số phiếu Costing Sheet (CSNo)
    /// </summary>
    public string? CSNo { get; set; }

    /// <summary>
    /// Tình trạng xét duyệt (0: Chưa duyệt, 1: Đang trình duyệt, 2: Đã duyệt, 3: Không duyệt, 4: Tạm dừng)
    /// </summary>
    public int? TinhTrangXetDuyet { get; set; }

    /// <summary>
    /// Tên nhóm kinh doanh (SalesTeam)
    /// </summary>
    public string? SalesTeam { get; set; }

    /// <summary>
    /// Loại đơn hàng (FOB, CMT, v.v.)
    /// </summary>
    public string? OrderType { get; set; }

    /// <summary>
    /// Loại Costing Sheet (1ST, FINAL, ...)
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// ID nhân viên tạo phiếu (CreatorEID)
    /// </summary>
    public long? CreatorEID { get; set; }

    /// <summary>
    /// Từ ngày tạo phiếu
    /// </summary>
    public DateTime? FromDate { get; set; }

    /// <summary>
    /// Đến ngày tạo phiếu
    /// </summary>
    public DateTime? ToDate { get; set; }

    /// <summary>
    /// Từ khóa tìm kiếm nhanh (tìm trong CSNo, StyleNo, PONo, IDNBC, Commodity, CustomerName)
    /// </summary>
    public string? SearchKeyword { get; set; }
}


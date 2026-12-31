using System.Net.Mime;
using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_AIDI.Controllers;

/// <summary>
/// Controller cung cấp các API nghiệp vụ trình ký và xét duyệt văn bản (Database NBC_Approval)
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces(MediaTypeNames.Application.Json)]
public class ApprovalController : ControllerBase
{
    private readonly IApprovalService _approvalService;

    public ApprovalController(IApprovalService approvalService)
    {
        _approvalService = approvalService;
    }

    // =========================================================================
    // NHÓM 1: QUẢN LÝ VĂN BẢN
    // =========================================================================

    /// <summary>
    /// Lấy danh sách văn bản có phân trang và bộ lọc [API_VanBan_GetList]
    /// </summary>
    [HttpGet("van-ban")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<VanBanListItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetVanBanList([FromQuery] VanBanFilterRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.GetVanBanListAsync(request, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lấy thông tin chi tiết một văn bản theo mã IdVanBan [API_VanBan_GetByID]
    /// </summary>
    [HttpGet("van-ban/{idVanBan}")]
    [ProducesResponseType(typeof(ApiResponse<VanBanDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<VanBanDetailDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetVanBanById(string idVanBan, CancellationToken cancellationToken)
    {
        var result = await _approvalService.GetVanBanByIdAsync(idVanBan, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Tự động sinh mã văn bản kế tiếp theo tiền tố prefix [API_VanBan_Get_IdVanBan]
    /// </summary>
    /// <param name="prefix">Tiền tố mã văn bản (Ví dụ: V11-ERP-CTGT, V18-ERP-CTGT).</param>
    /// <param name="cancellationToken">CancellationToken.</param>
    [HttpGet("van-ban/next-code")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetNextIdVanBan([FromQuery] string prefix, CancellationToken cancellationToken)
    {
        var result = await _approvalService.GetNextIdVanBanAsync(prefix, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Tạo mới văn bản từ dữ liệu ERP (-ERP-BOOKING, -ERP-LCP...) [API_VanBan_Insert_ERP]
    /// </summary>
    [HttpPost("van-ban/erp")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> InsertVanBanErp([FromBody] VanBanInsertErpRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.InsertVanBanErpAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Tạo mới văn bản đính kèm tệp văn bản (Word, Excel, PDF...) [API_VanBan_Insert_UploadFile]
    /// </summary>
    [HttpPost("van-ban/upload-file")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> InsertVanBanUploadFile([FromBody] VanBanInsertUploadFileRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.InsertVanBanUploadFileAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật thông tin văn bản khi ở trạng thái chưa duyệt hoặc dừng duyệt [API_VanBan_Update]
    /// </summary>
    [HttpPut("van-ban/{idVanBan}")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateVanBan(string idVanBan, [FromBody] VanBanUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.UpdateVanBanAsync(idVanBan, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa văn bản (chỉ cho phép xóa khi chưa duyệt) [API_VanBan_Delete]
    /// </summary>
    [HttpDelete("van-ban/{idVanBan}")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteVanBan(string idVanBan, [FromQuery] string idNguoiXoa, CancellationToken cancellationToken)
    {
        var result = await _approvalService.DeleteVanBanAsync(idVanBan, idNguoiXoa, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Trình duyệt văn bản (chuyển sang cấp duyệt đầu tiên) [API_VanBan_TrinhDuyet]
    /// </summary>
    [HttpPost("van-ban/{idVanBan}/trinh-duyet")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> TrinhDuyetVanBan(string idVanBan, [FromBody] TrinhDuyetRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.TrinhDuyetVanBanAsync(idVanBan, request.IdNguoiTrinh, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Lấy quy trình duyệt (Master - Detail) của văn bản [API_QuyTrinhDuyet_GetByVanBan]
    /// </summary>
    [HttpGet("van-ban/{idVanBan}/quy-trinh")]
    [ProducesResponseType(typeof(ApiResponse<QuyTrinhDuyetFullDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetQuyTrinhDuyetByVanBan(string idVanBan, [FromQuery] int? version, CancellationToken cancellationToken)
    {
        var result = await _approvalService.GetQuyTrinhDuyetByVanBanAsync(idVanBan, version, cancellationToken);
        return Ok(result);
    }

    // =========================================================================
    // NHÓM 2: CẤP DUYỆT & QUY TRÌNH DUYỆT
    // =========================================================================

    /// <summary>
    /// Lấy danh mục các cấp duyệt chung trong hệ thống [API_CapDuyet_GetDanhMuc]
    /// </summary>
    [HttpGet("cap-duyet/danh-muc")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CapDuyetDanhMucDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCapDuyetDanhMuc(CancellationToken cancellationToken)
    {
        var result = await _approvalService.GetCapDuyetDanhMucAsync(cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Áp dụng cấu hình quy trình duyệt mẫu vào văn bản [API_QuyTrinhDuyet_ApDungMau]
    /// </summary>
    [HttpPost("van-ban/{idVanBan}/ap-dung-mau")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ApDungQuyTrinhMau(string idVanBan, [FromBody] QuyTrinhDuyetApDungMauRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.ApDungQuyTrinhMauAsync(idVanBan, request.IdNguoiTao, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Thêm mới một cấp duyệt cho văn bản [API_VanBan_CapDuyet_Insert]
    /// </summary>
    [HttpPost("van-ban/{idVanBan}/cap-duyet")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> InsertVanBanCapDuyet(string idVanBan, [FromBody] VanBanCapDuyetInsertRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.InsertVanBanCapDuyetAsync(idVanBan, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật thông tin một cấp duyệt [API_VanBan_CapDuyet_Update]
    /// </summary>
    [HttpPut("cap-duyet/{id_VB_CD}")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateVanBanCapDuyet(string id_VB_CD, [FromBody] VanBanCapDuyetUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.UpdateVanBanCapDuyetAsync(id_VB_CD, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa một cấp duyệt và toàn bộ người duyệt bên trong [API_VanBan_CapDuyet_Delete]
    /// </summary>
    [HttpDelete("cap-duyet/{id_VB_CD}")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteVanBanCapDuyet(string id_VB_CD, CancellationToken cancellationToken)
    {
        var result = await _approvalService.DeleteVanBanCapDuyetAsync(id_VB_CD, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Thêm người xét duyệt vào một cấp duyệt [API_ChiTietXetDuyet_Insert]
    /// </summary>
    [HttpPost("chi-tiet-xet-duyet")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> InsertChiTietXetDuyet([FromBody] ChiTietXetDuyetInsertRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.InsertChiTietXetDuyetAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật nhân sự xét duyệt trong cấp [API_ChiTietXetDuyet_Update]
    /// </summary>
    [HttpPut("chi-tiet-xet-duyet/{idChiTietXetDuyet}")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateChiTietXetDuyet(string idChiTietXetDuyet, [FromBody] ChiTietXetDuyetUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.UpdateChiTietXetDuyetAsync(idChiTietXetDuyet, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // =========================================================================
    // NHÓM 3: XÉT DUYỆT
    // =========================================================================

    /// <summary>
    /// Lấy thông tin chờ duyệt hiện tại của văn bản [API_XetDuyet_GetThongTinChoDuyet]
    /// </summary>
    [HttpGet("van-ban/{idVanBan}/cho-duyet")]
    [ProducesResponseType(typeof(ApiResponse<ThongTinChoDuyetDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ThongTinChoDuyetDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetThongTinChoDuyet(string idVanBan, CancellationToken cancellationToken)
    {
        var result = await _approvalService.GetThongTinChoDuyetAsync(idVanBan, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Thực hiện phê duyệt văn bản [API_XetDuyet_ThucHienDuyet]
    /// </summary>
    [HttpPost("van-ban/{idVanBan}/duyet")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ThucHienDuyet(string idVanBan, [FromBody] ThucHienDuyetRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.ThucHienDuyetAsync(idVanBan, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Từ chối duyệt văn bản (kết thúc quy trình) [API_XetDuyet_TuChoiDuyet]
    /// </summary>
    [HttpPost("van-ban/{idVanBan}/tu-choi")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> TuChoiDuyet(string idVanBan, [FromBody] TuChoiDuyetRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.TuChoiDuyetAsync(idVanBan, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Dừng quy trình trình duyệt văn bản [API_XetDuyet_DungTrinhDuyet]
    /// </summary>
    [HttpPost("van-ban/{idVanBan}/dung-trinh")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DungTrinhDuyet(string idVanBan, [FromBody] DungTrinhDuyetRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.DungTrinhDuyetAsync(idVanBan, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật ghi chú của cấp duyệt [API_CapNhatGhiChu_CapDuyet]
    /// </summary>
    [HttpPost("van-ban/{idVanBan}/ghi-chu")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CapNhatGhiChu(string idVanBan, [FromBody] CapNhatGhiChuRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.CapNhatGhiChuCapDuyetAsync(idVanBan, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // =========================================================================
    // NHÓM 4: FILE ĐÍNH KÈM & VPS
    // =========================================================================

    /// <summary>
    /// Lấy danh sách file đính kèm của văn bản [API_DinhKemFile_GetList]
    /// </summary>
    [HttpGet("van-ban/{idVanBan}/dinh-kem-file")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<DinhKemFileDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDinhKemFileList(string idVanBan, CancellationToken cancellationToken)
    {
        var result = await _approvalService.GetDinhKemFileListAsync(idVanBan, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Thêm file đính kèm cho văn bản [API_DinhKemFile_Insert]
    /// </summary>
    [HttpPost("van-ban/{idVanBan}/dinh-kem-file")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> InsertDinhKemFile(string idVanBan, [FromBody] DinhKemFileInsertRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.InsertDinhKemFileAsync(idVanBan, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa một file đính kèm theo ID [API_DinhKemFile_Delete]
    /// </summary>
    [HttpDelete("van-ban/{idVanBan}/dinh-kem-file/{idFileDinhKem:int}")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteDinhKemFile(string idVanBan, int idFileDinhKem, CancellationToken cancellationToken)
    {
        var result = await _approvalService.DeleteDinhKemFileAsync(idFileDinhKem, idVanBan, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Lấy danh sách liên kết Văn phòng số (VPS) đính kèm [API_DinhKemVPS_GetList]
    /// </summary>
    [HttpGet("van-ban/{idVanBan}/dinh-kem-vps")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<DinhKemVpsDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDinhKemVpsList(string idVanBan, CancellationToken cancellationToken)
    {
        var result = await _approvalService.GetDinhKemVpsListAsync(idVanBan, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Thêm liên kết Văn phòng số (VPS) đính kèm [API_DinhKemVPS_Insert]
    /// </summary>
    [HttpPost("van-ban/{idVanBan}/dinh-kem-vps")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> InsertDinhKemVps(string idVanBan, [FromBody] DinhKemVpsInsertRequest request, CancellationToken cancellationToken)
    {
        var result = await _approvalService.InsertDinhKemVpsAsync(idVanBan, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa liên kết Văn phòng số (VPS) đính kèm [API_DinhKemVPS_Delete]
    /// </summary>
    [HttpDelete("van-ban/{idVanBan}/dinh-kem-vps/{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ApprovalActionResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteDinhKemVps(string idVanBan, long id, CancellationToken cancellationToken)
    {
        var result = await _approvalService.DeleteDinhKemVpsAsync(id, idVanBan, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}


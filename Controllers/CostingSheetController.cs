using System.Net.Mime;
using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_AIDI.Controllers;

/// <summary>
/// Controller cung cấp các API nghiệp vụ Costing Sheet tương ứng 12 Stored Procedures
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces(MediaTypeNames.Application.Json)]
public class CostingSheetController : ControllerBase
{
    private readonly ICostingSheetService _costingSheetService;

    public CostingSheetController(ICostingSheetService costingSheetService)
    {
        _costingSheetService = costingSheetService;
    }

    /// <summary>
    /// Lấy danh sách Costing Sheet có phân trang và bộ lọc nâng cao [API_CostingSheet_GetList]
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CostingSheetListItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetList([FromQuery] CostingSheetFilterRequest filter, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.GetListAsync(filter, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lấy thông tin Header / Master của Costing Sheet theo CSID [API_CostingSheet_GetHeader]
    /// </summary>
    [HttpGet("{csid:long}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetHeaderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetHeaderDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetHeaderById(long csid, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.GetHeaderAsync(csid, null, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Lấy thông tin Header / Master của Costing Sheet theo số phiếu CSNo [API_CostingSheet_GetHeader]
    /// </summary>
    [HttpGet("by-no/{csNo}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetHeaderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetHeaderDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetHeaderByNo(string csNo, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.GetHeaderAsync(null, csNo, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Lấy danh sách vật tư chi tiết của Costing Sheet (Fabric, Trims, Packing) [API_CostingSheet_GetDetails]
    /// </summary>
    [HttpGet("{csid:long}/details")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CostingSheetDetailDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDetails(long csid, [FromQuery] string? mGroup, [FromQuery] string? fabricTrim, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.GetDetailsAsync(csid, null, mGroup, fabricTrim, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lấy trọn bộ dữ liệu Costing Sheet gồm Header, Vật tư và Chi phí khác [API_CostingSheet_GetFull]
    /// </summary>
    [HttpGet("{csid:long}/full")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetFullDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetFullDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetFull(long csid, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.GetFullAsync(csid, null, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Lấy danh sách các khoản chi phí khác của Costing Sheet [API_CostingSheet_GetOtherCosts]
    /// </summary>
    [HttpGet("{csid:long}/other-costs")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CostingSheetOtherCostDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOtherCosts(long csid, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.GetOtherCostsAsync(csid, null, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lấy lịch sử phiên bản của Costing Sheet [API_CostingSheet_GetVersions]
    /// </summary>
    [HttpGet("{csid:long}/versions")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CostingSheetVersionDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetVersions(long csid, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.GetVersionsAsync(csid, null, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lấy nhật ký thao tác / audit logs của Costing Sheet [API_CostingSheet_GetLogs]
    /// </summary>
    [HttpGet("{csid:long}/logs")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CostingSheetLogDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLogs(long csid, [FromQuery] int topCount = 100, CancellationToken cancellationToken = default)
    {
        var result = await _costingSheetService.GetLogsAsync(csid, null, topCount, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lấy cấu hình quy trình xét duyệt của Costing Sheet [API_CostingSheet_GetApprovalWorkflow]
    /// </summary>
    [HttpGet("approval-workflow")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CostingSheetApprovalWorkflowDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetApprovalWorkflow([FromQuery] long? csid, [FromQuery] string? salesTeam, [FromQuery] int? capKy, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.GetApprovalWorkflowAsync(csid, salesTeam, capKy, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Tạo mới một Costing Sheet Master [API_CostingSheet_Master ACTION='INSERT']
    /// </summary>
    [HttpPost("master")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateMaster([FromBody] CostingSheetMasterRequest request, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.CreateMasterAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật thông tin Costing Sheet Master theo CSID [API_CostingSheet_Master ACTION='UPDATE']
    /// </summary>
    [HttpPut("master/{csid:long}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateMaster(long csid, [FromBody] CostingSheetMasterRequest request, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.UpdateMasterAsync(csid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa toàn bộ Costing Sheet Master và chi tiết liên quan [API_CostingSheet_Master ACTION='DELETE']
    /// </summary>
    [HttpDelete("master/{csid:long}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteMaster(
        long csid,
        [FromQuery] string? csNo,
        [FromQuery] long? userEid,
        [FromQuery] string? userName,
        [FromQuery] string? userFullName,
        [FromQuery] string? computerName,
        CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.DeleteMasterAsync(csid, csNo, userEid, userName, userFullName, computerName, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Thêm mới một dòng vật tư chi tiết [API_CostingSheet_Details ACTION='INSERT']
    /// </summary>
    [HttpPost("details")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateDetail([FromBody] CostingSheetDetailRequest request, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.CreateDetailAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật một dòng vật tư chi tiết [API_CostingSheet_Details ACTION='UPDATE']
    /// </summary>
    [HttpPut("details/{csdid:long}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateDetail(long csdid, [FromBody] CostingSheetDetailRequest request, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.UpdateDetailAsync(csdid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa một dòng hoặc danh sách dòng vật tư chi tiết [API_CostingSheet_Details ACTION='DELETE']
    /// </summary>
    [HttpDelete("details/{csdid:long}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteDetail(
        long csdid,
        [FromQuery] string? csdidList,
        [FromQuery] long? csid,
        [FromQuery] string? csNo,
        [FromQuery] long? userEid,
        [FromQuery] string? userName,
        [FromQuery] string? userFullName,
        [FromQuery] string? computerName,
        CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.DeleteDetailAsync(csdid, csdidList, csid, csNo, userEid, userName, userFullName, computerName, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Đồng bộ sao chép định mức và đơn giá thực tế từ kế hoạch [API_CostingSheet_Details ACTION='UPDATE_ACTUAL_FROM_PLAN']
    /// </summary>
    [HttpPost("{csid:long}/details/update-actual-from-plan")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateActualFromPlan(
        long csid,
        [FromQuery] long? userEid,
        [FromQuery] string? userName,
        [FromQuery] string? userFullName,
        [FromQuery] string? computerName,
        CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.UpdateActualFromPlanAsync(csid, userEid, userName, userFullName, computerName, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Thêm mới một khoản chi phí khác [API_CostingSheet_OtherCost ACTION='INSERT']
    /// </summary>
    [HttpPost("other-costs")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOtherCost([FromBody] CostingSheetOtherCostRequest request, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.CreateOtherCostAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật một khoản chi phí khác [API_CostingSheet_OtherCost ACTION='UPDATE']
    /// </summary>
    [HttpPut("other-costs/{csotid:long}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateOtherCost(long csotid, [FromBody] CostingSheetOtherCostRequest request, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.UpdateOtherCostAsync(csotid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa một khoản chi phí khác theo CSOTID [API_CostingSheet_OtherCost ACTION='DELETE']
    /// </summary>
    [HttpDelete("other-costs/{csotid:long}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteOtherCost(
        long csotid,
        [FromQuery] long? userEid,
        [FromQuery] string? userName,
        [FromQuery] string? userFullName,
        [FromQuery] string? computerName,
        CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.DeleteOtherCostAsync(csotid, userEid, userName, userFullName, computerName, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Ghi log tùy biến cho Costing Sheet từ phía ứng dụng [API_CostingSheet_Log ACTION='INSERT']
    /// </summary>
    [HttpPost("logs")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateLog([FromBody] CostingSheetLogCreateRequest request, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.InsertLogAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Chuyển đổi loại Costing Sheet (ví dụ: 1ST -> OFFICIAL / FINAL) [API_CostingSheet_CapNhat_DoiLoai]
    /// </summary>
    [HttpPost("{csid:long}/doi-loai")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DoiLoai(long csid, [FromBody] CostingSheetDoiLoaiRequest request, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.DoiLoaiAsync(csid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cấp lại / Tăng version Costing Sheet (ví dụ: -00 -> -01) [API_CostingSheet_CapNhat_TangVersion]
    /// </summary>
    [HttpPost("{csid:long}/tang-version")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> TangVersion(long csid, [FromBody] CostingSheetTangVersionRequest request, CancellationToken cancellationToken)
    {
        var result = await _costingSheetService.TangVersionAsync(csid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // =========================================================================
    // DANH MỤC LOẠI GIẢI TRÌNH [API_CostingSheet_Explanation]
    // =========================================================================

    /// <summary>
    /// Lấy danh sách loại giải trình Costing Sheet [API_CostingSheet_Explanation ACTION='SELECT']
    /// </summary>
    [HttpGet("explanations")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CostingSheetExplanationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetExplanations([FromQuery] int? id, [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        => Ok(await _costingSheetService.GetExplanationsAsync(id, includeInactive, cancellationToken));

    /// <summary>
    /// Lấy chi tiết 1 loại giải trình theo Id [API_CostingSheet_Explanation ACTION='GET_BY_ID']
    /// </summary>
    [HttpGet("explanations/{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetExplanationById(int id, CancellationToken cancellationToken = default)
    {
        var result = await _costingSheetService.GetExplanationByIdAsync(id, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Thêm mới loại giải trình [API_CostingSheet_Explanation ACTION='INSERT']
    /// </summary>
    [HttpPost("explanations")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationMutationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationMutationDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateExplanation([FromBody] CostingSheetExplanationRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _costingSheetService.CreateExplanationAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật loại giải trình [API_CostingSheet_Explanation ACTION='UPDATE']
    /// </summary>
    [HttpPut("explanations/{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationMutationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationMutationDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateExplanation(int id, [FromBody] CostingSheetExplanationRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _costingSheetService.UpdateExplanationAsync(id, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa loại giải trình [API_CostingSheet_Explanation ACTION='DELETE']
    /// </summary>
    [HttpDelete("explanations/{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationMutationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationMutationDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteExplanation(int id, CancellationToken cancellationToken = default)
    {
        var result = await _costingSheetService.DeleteExplanationAsync(id, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Bật / tắt trạng thái hoạt động loại giải trình [API_CostingSheet_Explanation ACTION='TOGGLE_ACTIVE']
    /// </summary>
    [HttpPatch("explanations/{id:int}/toggle-active")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationMutationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationMutationDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ToggleExplanationActive(int id, [FromBody] CostingSheetExplanationToggleRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _costingSheetService.ToggleExplanationActiveAsync(id, request.IsActive, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // =========================================================================
    // GIẢI TRÌNH & FILE ĐÍNH KÈM [API_CostingSheet_ExplanationAttachment]
    // =========================================================================

    /// <summary>
    /// Lấy danh sách giải trình đính kèm theo CSID / CSNo [API_CostingSheet_ExplanationAttachment ACTION='SELECT']
    /// </summary>
    [HttpGet("explanation-attachments")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CostingSheetExplanationAttachmentDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetExplanationAttachments([FromQuery] long? csid, [FromQuery] string? csNo, CancellationToken cancellationToken = default)
        => Ok(await _costingSheetService.GetExplanationAttachmentsAsync(csid, csNo, cancellationToken));

    /// <summary>
    /// Lấy danh sách giải trình đính kèm theo IDVanBan eOffice [API_CostingSheet_ExplanationAttachment ACTION='GET_BY_IDVANBAN']
    /// </summary>
    [HttpGet("explanation-attachments/by-van-ban/{idVanBan}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CostingSheetExplanationAttachmentDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetExplanationAttachmentsByIdVanBan(string idVanBan, CancellationToken cancellationToken = default)
        => Ok(await _costingSheetService.GetExplanationAttachmentsByIdVanBanAsync(idVanBan, cancellationToken));

    /// <summary>
    /// Lấy thông tin chi tiết 1 dòng giải trình đính kèm [API_CostingSheet_ExplanationAttachment ACTION='GET_BY_ID']
    /// </summary>
    [HttpGet("explanation-attachments/{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationAttachmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationAttachmentDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetExplanationAttachmentById(long id, CancellationToken cancellationToken = default)
    {
        var result = await _costingSheetService.GetExplanationAttachmentByIdAsync(id, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Tải dữ liệu nhị phân (Base64) của file giải trình đính kèm [API_CostingSheet_ExplanationAttachment ACTION='GET_BINARY']
    /// </summary>
    [HttpGet("explanation-attachments/{id:long}/binary")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationBinaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetExplanationBinaryDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetExplanationAttachmentBinary(long id, CancellationToken cancellationToken = default)
    {
        var result = await _costingSheetService.GetExplanationAttachmentBinaryAsync(id, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Thêm mới giải trình đính kèm (hỗ trợ upload NoiDung Base64 tối đa 5MB) [API_CostingSheet_ExplanationAttachment ACTION='INSERT']
    /// </summary>
    [HttpPost("explanation-attachments")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetAttachmentMutationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetAttachmentMutationDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateExplanationAttachment([FromBody] CostingSheetExplanationAttachmentRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _costingSheetService.CreateExplanationAttachmentAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật giải trình đính kèm [API_CostingSheet_ExplanationAttachment ACTION='UPDATE']
    /// </summary>
    [HttpPut("explanation-attachments/{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetAttachmentMutationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetAttachmentMutationDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateExplanationAttachment(long id, [FromBody] CostingSheetExplanationAttachmentRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _costingSheetService.UpdateExplanationAttachmentAsync(id, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa giải trình đính kèm [API_CostingSheet_ExplanationAttachment ACTION='DELETE']
    /// </summary>
    [HttpDelete("explanation-attachments/{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetAttachmentMutationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetAttachmentMutationDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteExplanationAttachment(
        long id,
        [FromQuery] long? userEid,
        [FromQuery] string? userName,
        [FromQuery] string? userFullName,
        [FromQuery] string? computerName,
        [FromQuery] string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        var result = await _costingSheetService.DeleteExplanationAttachmentAsync(id, userEid, userName, userFullName, computerName, ipAddress, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Kiểm tra điều kiện giải trình trước khi trình ký eOffice [API_CostingSheet_ExplanationAttachment ACTION='VALIDATE_APPROVAL']
    /// </summary>
    [HttpGet("explanation-attachments/validate-approval")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetValidateApprovalResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetValidateApprovalResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ValidateExplanationApproval([FromQuery] long? csid, [FromQuery] string? csNo, CancellationToken cancellationToken = default)
    {
        var result = await _costingSheetService.ValidateExplanationApprovalAsync(csid, csNo, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Đồng bộ metadata đính kèm sang hệ thống eOffice (NBC_Approval.dbo.DinhKemFile) [API_CostingSheet_ExplanationAttachment ACTION='SYNC_EOFFICE']
    /// </summary>
    [HttpPost("explanation-attachments/sync-eoffice")]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetSyncEOfficeResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CostingSheetSyncEOfficeResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SyncExplanationEOffice([FromBody] CostingSheetSyncEOfficeRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _costingSheetService.SyncExplanationEOfficeAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}


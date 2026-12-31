using System.Net.Mime;
using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_AIDI.Controllers;

/// <summary>
/// Controller cung cấp các API nghiệp vụ Bảng định mức (BOM - 8 Stored Procedures API_BOM_*)
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces(MediaTypeNames.Application.Json)]
public class BomController : ControllerBase
{
    private readonly IBomService _bomService;

    public BomController(IBomService bomService)
    {
        _bomService = bomService;
    }

    /// <summary>
    /// Lấy danh sách bảng định mức BOM có phân trang và bộ lọc [API_BOM_GetList]
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<BomListItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetList([FromQuery] BomFilterRequest filter, CancellationToken cancellationToken)
        => Ok(await _bomService.GetListAsync(filter, cancellationToken));

    /// <summary>
    /// Lấy chi tiết bảng định mức BOM (Header + Chi tiết vật tư) [API_BOM_GetById]
    /// </summary>
    [HttpGet("{bangDinhMucId:long}")]
    [ProducesResponseType(typeof(ApiResponse<BomFullDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BomFullDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetById(long bangDinhMucId, CancellationToken cancellationToken)
    {
        var result = await _bomService.GetByIdAsync(bangDinhMucId, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Lấy danh sách vật tư gợi ý từ Trim List [API_BOM_GetDetailsFromTrimList]
    /// </summary>
    [HttpGet("trim-list/{idTrimList:int}/details")]
    [ProducesResponseType(typeof(ApiResponse<List<BomTrimListDetailDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<List<BomTrimListDetailDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetDetailsFromTrimList(int idTrimList, CancellationToken cancellationToken)
    {
        var result = await _bomService.GetDetailsFromTrimListAsync(idTrimList, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Lấy lịch sử xét duyệt eOffice của bảng định mức BOM [API_BOM_GetApprovalHistory]
    /// </summary>
    [HttpGet("{bangDinhMucId:long}/approval-history")]
    [ProducesResponseType(typeof(ApiResponse<List<dynamic>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<List<dynamic>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetApprovalHistory(long bangDinhMucId, CancellationToken cancellationToken)
    {
        var result = await _bomService.GetApprovalHistoryAsync(bangDinhMucId, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Tạo mới bảng định mức BOM (tự sinh MaPhieu an toàn chống trùng) [API_BOM_Insert]
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<BomMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BomMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Insert([FromBody] BomInsertRequest request, CancellationToken cancellationToken)
    {
        var result = await _bomService.InsertAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật bảng định mức BOM và đồng bộ chi tiết vật tư [API_BOM_Update]
    /// </summary>
    [HttpPut("{bangDinhMucId:long}")]
    [ProducesResponseType(typeof(ApiResponse<BomMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BomMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(long bangDinhMucId, [FromBody] BomUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _bomService.UpdateAsync(bangDinhMucId, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa bảng định mức BOM (khi chưa trình ký, chưa khóa và chưa lập bảng cân đối) [API_BOM_Delete]
    /// </summary>
    [HttpDelete("{bangDinhMucId:long}")]
    [ProducesResponseType(typeof(ApiResponse<BomMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BomMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete(long bangDinhMucId, [FromQuery] long? actorEid = null, CancellationToken cancellationToken = default)
    {
        var result = await _bomService.DeleteAsync(bangDinhMucId, actorEid, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật trạng thái BOM (REQUEST_KCS | LOCK | UNLOCK | CANCEL | SUBMIT_EOFFICE | EOFFICE_CALLBACK) [API_BOM_UpdateStatus]
    /// </summary>
    [HttpPatch("{bangDinhMucId:long}/status")]
    [ProducesResponseType(typeof(ApiResponse<BomMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BomMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateStatus(long bangDinhMucId, [FromBody] BomUpdateStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _bomService.UpdateStatusAsync(bangDinhMucId, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Callback cập nhật kết quả duyệt từ eOffice (có thể tìm theo IdVanBan mà không cần BangDinhMucId) [API_BOM_UpdateStatus]
    /// </summary>
    [HttpPost("eoffice-callback")]
    [ProducesResponseType(typeof(ApiResponse<BomMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BomMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> EOfficeCallback([FromBody] BomUpdateStatusRequest request, CancellationToken cancellationToken)
    {
        request.Action = "EOFFICE_CALLBACK";
        var result = await _bomService.UpdateStatusAsync(null, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}

using System.Net.Mime;
using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_AIDI.Controllers;

/// <summary>
/// Controller cung cấp các API nghiệp vụ Lệnh Cấp Phát (LCP) tương ứng 20 Stored Procedures trên DB Zeus
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces(MediaTypeNames.Application.Json)]
public class LcpController : ControllerBase
{
    private readonly ILcpService _lcpService;

    public LcpController(ILcpService lcpService)
    {
        _lcpService = lcpService;
    }

    // =========================================================================
    // NHÓM 1: LCP MASTER
    // =========================================================================

    /// <summary>
    /// Lấy danh sách Lệnh Cấp Phát theo bộ lọc [API_LCP_Master_Select Mode='LIST']
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LcpMasterListItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetList([FromQuery] LcpFilterRequest filter, CancellationToken cancellationToken)
    {
        var result = await _lcpService.GetMasterListAsync(filter, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lấy danh sách kỳ Năm/Tháng cho menu LCP [API_LCP_Master_Select Mode='MENU']
    /// </summary>
    [HttpGet("menu")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LcpMenuPeriodDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMenu([FromQuery] string dbName = "LeanERPSoft_V1", [FromQuery] int? pYear = null, CancellationToken cancellationToken = default)
    {
        var result = await _lcpService.GetMenuPeriodsAsync(dbName, pYear, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lấy số chạy kế tiếp theo tiền tố mã phiếu LCP [API_LCP_Master_Select Mode='NEXT_NO']
    /// </summary>
    [HttpGet("next-no")]
    [ProducesResponseType(typeof(ApiResponse<LcpNextNoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpNextNoDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetNextNo([FromQuery] string prefixISNO, [FromQuery] string dbName = "LeanERPSoft_V1", CancellationToken cancellationToken = default)
    {
        var result = await _lcpService.GetNextNoAsync(dbName, prefixISNO, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Lấy trạng thái xét duyệt và cấp phát của LCP [API_LCP_Master_Select Mode='STATUS']
    /// </summary>
    [HttpGet("status")]
    [ProducesResponseType(typeof(ApiResponse<LcpStatusDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpStatusDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetStatus([FromQuery] long? isid, [FromQuery] string? isno, [FromQuery] string dbName = "LeanERPSoft_V1", CancellationToken cancellationToken = default)
    {
        var result = await _lcpService.GetStatusAsync(dbName, isid, isno, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Lấy chi tiết Lệnh Cấp Phát theo ISID [API_LCP_Master_Select Mode='DETAIL']
    /// </summary>
    [HttpGet("{isid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LcpMasterDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMasterDetailDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetDetail(long isid, [FromQuery] string dbName = "LeanERPSoft_V1", [FromQuery] int version = -1, CancellationToken cancellationToken = default)
    {
        var result = await _lcpService.GetDetailAsync(dbName, isid, version, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Tạo mới Lệnh Cấp Phát Master [API_LCP_Master_Insert]
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateMaster([FromBody] LcpMasterCreateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lcpService.CreateMasterAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật Lệnh Cấp Phát Master (INFO / APPROVAL / VERSION / CAITIEN / STATUS_CAPPHAT) [API_LCP_Master_Update]
    /// </summary>
    [HttpPut("{isid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateMaster(long isid, [FromBody] LcpMasterUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lcpService.UpdateMasterAsync(isid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa Lệnh Cấp Phát và toàn bộ dữ liệu liên quan [API_LCP_Master_Delete]
    /// </summary>
    [HttpDelete("{isid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteMaster(long isid, [FromQuery] string dbName = "LeanERPSoft_V1", [FromQuery] bool forceDelete = false, CancellationToken cancellationToken = default)
    {
        var result = await _lcpService.DeleteMasterAsync(dbName, isid, forceDelete, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // =========================================================================
    // NHÓM 2: LCP ORDER PO
    // =========================================================================

    /// <summary>
    /// Lấy danh sách Order PO của Lệnh Cấp Phát [API_LCP_OrderPO_Select]
    /// </summary>
    [HttpGet("order-po")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LcpOrderPoDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrderPos([FromQuery] long? isid, [FromQuery] long? ispoid, [FromQuery] string dbName = "LeanERPSoft_V1", CancellationToken cancellationToken = default)
    {
        var result = await _lcpService.GetOrderPosAsync(dbName, isid, ispoid, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Thêm mới dòng Order PO vào Lệnh Cấp Phát [API_LCP_OrderPO_Insert]
    /// </summary>
    [HttpPost("order-po")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrderPo([FromBody] LcpOrderPoCreateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lcpService.CreateOrderPoAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật dòng Order PO của Lệnh Cấp Phát [API_LCP_OrderPO_Update]
    /// </summary>
    [HttpPut("order-po/{ispoid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateOrderPo(long ispoid, [FromBody] LcpOrderPoUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lcpService.UpdateOrderPoAsync(ispoid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa dòng Order PO và dữ liệu SBD/Material liên quan [API_LCP_OrderPO_Delete]
    /// </summary>
    [HttpDelete("order-po/{ispoid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteOrderPo(long ispoid, [FromQuery] string dbName = "LeanERPSoft_V1", CancellationToken cancellationToken = default)
    {
        var result = await _lcpService.DeleteOrderPoAsync(dbName, ispoid, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // =========================================================================
    // NHÓM 3: LCP SIZE BREAKDOWN (SBD)
    // =========================================================================

    /// <summary>
    /// Lấy dữ liệu Size Breakdown LCP theo Mode ('AVAILABLE' | 'PO' | 'PO_GROUPED' | 'MATERIAL') [API_LCP_SBD_Select]
    /// </summary>
    [HttpGet("sbd")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Dictionary<string, object?>>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSbd(
        [FromQuery] string dbName = "LeanERPSoft_V1",
        [FromQuery] string mode = "PO",
        [FromQuery] long? isid = null,
        [FromQuery] long? ispoid = null,
        [FromQuery] long? ofuid = null,
        [FromQuery] long? ismid = null,
        [FromQuery] long? excludeIsid = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _lcpService.GetSbdAsync(dbName, mode, isid, ispoid, ofuid, ismid, excludeIsid, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Thêm mới Size Breakdown cho PO hoặc Material trong LCP [API_LCP_SBD_Insert]
    /// </summary>
    [HttpPost("sbd")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateSbd([FromBody] LcpSbdCreateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lcpService.CreateSbdAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật số lượng theo Size Breakdown trong LCP và tự động đồng bộ SL PO/Material [API_LCP_SBD_Update]
    /// </summary>
    [HttpPut("sbd")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateSbd([FromBody] LcpSbdUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lcpService.UpdateSbdAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa Size Breakdown của PO hoặc Material trong LCP [API_LCP_SBD_Delete]
    /// </summary>
    [HttpDelete("sbd")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteSbd(
        [FromQuery] string dbName = "LeanERPSoft_V1",
        [FromQuery] string target = "PO",
        [FromQuery] long? idOrderPO_SBD = null,
        [FromQuery] long? ismid_SBD = null,
        [FromQuery] long? isid = null,
        [FromQuery] long? ispoid = null,
        [FromQuery] long? ismid = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _lcpService.DeleteSbdAsync(dbName, target, idOrderPO_SBD, ismid_SBD, isid, ispoid, ismid, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // =========================================================================
    // NHÓM 4: LCP MATERIAL
    // =========================================================================

    /// <summary>
    /// Lấy danh sách vật tư của Lệnh Cấp Phát [API_LCP_Material_Select]
    /// </summary>
    [HttpGet("materials")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LcpMaterialDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMaterials([FromQuery] long? isid, [FromQuery] long? ispoid, [FromQuery] long? ismid, [FromQuery] string dbName = "LeanERPSoft_V1", CancellationToken cancellationToken = default)
    {
        var result = await _lcpService.GetMaterialsAsync(dbName, isid, ispoid, ismid, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Thêm mới dòng vật tư vào Lệnh Cấp Phát [API_LCP_Material_Insert]
    /// </summary>
    [HttpPost("materials")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateMaterial([FromBody] LcpMaterialCreateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lcpService.CreateMaterialAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật dòng vật tư của Lệnh Cấp Phát [API_LCP_Material_Update]
    /// </summary>
    [HttpPut("materials/{ismid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateMaterial(long ismid, [FromBody] LcpMaterialUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lcpService.UpdateMaterialAsync(ismid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa dòng vật tư khỏi Lệnh Cấp Phát [API_LCP_Material_Delete]
    /// </summary>
    [HttpDelete("materials/{ismid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteMaterial(long ismid, [FromQuery] string dbName = "LeanERPSoft_V1", CancellationToken cancellationToken = default)
    {
        var result = await _lcpService.DeleteMaterialAsync(dbName, ismid, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // =========================================================================
    // NHÓM 5: LCP GHÉP VẬT TƯ
    // =========================================================================

    /// <summary>
    /// Lấy danh sách ghép vật tư và số lượng soạn/xuất kho của dòng vật tư LCP [API_LCP_GhepVatTu_Select]
    /// </summary>
    [HttpGet("ghep-vat-tu")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Dictionary<string, object?>>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Dictionary<string, object?>>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetGhepVatTu(
        [FromQuery] long ismid,
        [FromQuery] string dbName = "LeanERPSoft_V1",
        [FromQuery] string dbKho = "InventoryControl",
        [FromQuery] string? idvb = null,
        [FromQuery] bool isTonKH = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _lcpService.GetGhepVatTuAsync(dbName, dbKho, ismid, idvb, isTonKH, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Thêm mới dòng ghép vật tư cho LCP [API_LCP_GhepVatTu_Insert]
    /// </summary>
    [HttpPost("ghep-vat-tu")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateGhepVatTu([FromBody] LcpGhepVatTuCreateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lcpService.CreateGhepVatTuAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật dòng ghép vật tư cho LCP [API_LCP_GhepVatTu_Update]
    /// </summary>
    [HttpPut("ghep-vat-tu/{ghepMaId:long}")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateGhepVatTu(long ghepMaId, [FromBody] LcpGhepVatTuUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lcpService.UpdateGhepVatTuAsync(ghepMaId, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa ghép vật tư theo GhepMaId hoặc ISMID [API_LCP_GhepVatTu_Delete]
    /// </summary>
    [HttpDelete("ghep-vat-tu")]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LcpMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteGhepVatTu(
        [FromQuery] string dbName = "LeanERPSoft_V1",
        [FromQuery] string dbKho = "InventoryControl",
        [FromQuery] long? ghepMaId = null,
        [FromQuery] long? ismid = null,
        [FromQuery] string? idvb = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _lcpService.DeleteGhepVatTuAsync(dbName, dbKho, ghepMaId, ismid, idvb, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}

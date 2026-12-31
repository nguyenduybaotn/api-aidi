using System.Net.Mime;
using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_AIDI.Controllers;

/// <summary>
/// Controller cung cấp các API nghiệp vụ Lệnh Thu Hồi (LTH) tương ứng 17 Stored Procedures trên DB Zeus
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces(MediaTypeNames.Application.Json)]
public class LthController : ControllerBase
{
    private readonly ILthService _lthService;

    public LthController(ILthService lthService)
    {
        _lthService = lthService;
    }

    // =========================================================================
    // NHÓM 1: KHỞI TẠO TỪ LCP & LTH MASTER
    // =========================================================================

    /// <summary>
    /// Tự động khởi tạo Lệnh Thu Hồi từ Lệnh Cấp Phát đã duyệt (TTXD = 2) [API_LTH_CreateFromLCP]
    /// </summary>
    [HttpPost("from-lcp")]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateFromLcp([FromBody] LthCreateFromLcpRequest request, CancellationToken cancellationToken)
    {
        var result = await _lthService.CreateFromLcpAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Lấy danh sách Lệnh Thu Hồi theo bộ lọc [API_LTH_Master_Select Mode='LIST']
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LthMasterListItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetList([FromQuery] LthFilterRequest filter, CancellationToken cancellationToken)
    {
        var result = await _lthService.GetMasterListAsync(filter, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lấy danh sách kỳ Năm/Tháng và Khách hàng cho menu LTH [API_LTH_Master_Select Mode='MENU']
    /// </summary>
    [HttpGet("menu")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LthMenuPeriodDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMenu([FromQuery] string dbName = "LeanERPSoft_V1", [FromQuery] long? eid = null, CancellationToken cancellationToken = default)
    {
        var result = await _lthService.GetMenuPeriodsAsync(dbName, eid, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lấy số chạy kế tiếp của Lệnh Thu Hồi theo số phiếu LCP (ISNO) [API_LTH_Master_Select Mode='NEXT_NO']
    /// </summary>
    [HttpGet("next-no")]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetNextNo([FromQuery] string isno, [FromQuery] string dbName = "LeanERPSoft_V1", CancellationToken cancellationToken = default)
    {
        var result = await _lthService.GetNextNoAsync(dbName, isno, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Lấy trạng thái xét duyệt và nhập kho của Lệnh Thu Hồi [API_LTH_Master_Select Mode='STATUS']
    /// </summary>
    [HttpGet("{rcalid:long}/status")]
    [ProducesResponseType(typeof(ApiResponse<LthStatusDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthStatusDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetStatus(long rcalid, [FromQuery] string dbName = "LeanERPSoft_V1", CancellationToken cancellationToken = default)
    {
        var result = await _lthService.GetStatusAsync(dbName, rcalid, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Lấy chi tiết Lệnh Thu Hồi theo RCALID [API_LTH_Master_Select Mode='DETAIL']
    /// </summary>
    [HttpGet("{rcalid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LthMasterDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMasterDetailDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetDetail(long rcalid, [FromQuery] string dbName = "LeanERPSoft_V1", CancellationToken cancellationToken = default)
    {
        var result = await _lthService.GetDetailAsync(dbName, rcalid, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Tạo mới Lệnh Thu Hồi Master thủ công [API_LTH_Master_Insert]
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateMaster([FromBody] LthMasterCreateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lthService.CreateMasterAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật Lệnh Thu Hồi Master (INFO / APPROVAL / STATUS_NHAPKHO) [API_LTH_Master_Update]
    /// </summary>
    [HttpPut("{rcalid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateMaster(long rcalid, [FromBody] LthMasterUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lthService.UpdateMasterAsync(rcalid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa Lệnh Thu Hồi và toàn bộ dữ liệu liên quan [API_LTH_Master_Delete]
    /// </summary>
    [HttpDelete("{rcalid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteMaster(long rcalid, [FromQuery] string dbName = "LeanERPSoft_V1", [FromQuery] bool forceDelete = false, CancellationToken cancellationToken = default)
    {
        var result = await _lthService.DeleteMasterAsync(dbName, rcalid, forceDelete, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // =========================================================================
    // NHÓM 2: LTH ORDER PO
    // =========================================================================

    /// <summary>
    /// Lấy danh sách Order PO của Lệnh Thu Hồi [API_LTH_OrderPO_Select]
    /// </summary>
    [HttpGet("order-po")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LthOrderPoDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrderPos([FromQuery] long? rcalid, [FromQuery] long? rcalposid, [FromQuery] string dbName = "LeanERPSoft_V1", CancellationToken cancellationToken = default)
    {
        var result = await _lthService.GetOrderPosAsync(dbName, rcalid, rcalposid, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Thêm mới dòng Order PO vào Lệnh Thu Hồi [API_LTH_OrderPO_Insert]
    /// </summary>
    [HttpPost("order-po")]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrderPo([FromBody] LthOrderPoCreateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lthService.CreateOrderPoAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật dòng Order PO của Lệnh Thu Hồi [API_LTH_OrderPO_Update]
    /// </summary>
    [HttpPut("order-po/{rcalposid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateOrderPo(long rcalposid, [FromBody] LthOrderPoUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lthService.UpdateOrderPoAsync(rcalposid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa dòng Order PO và dữ liệu SBD/Material liên quan trong LTH [API_LTH_OrderPO_Delete]
    /// </summary>
    [HttpDelete("order-po/{rcalposid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteOrderPo(long rcalposid, [FromQuery] string dbName = "LeanERPSoft_V1", CancellationToken cancellationToken = default)
    {
        var result = await _lthService.DeleteOrderPoAsync(dbName, rcalposid, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // =========================================================================
    // NHÓM 3: LTH SIZE BREAKDOWN (SBD)
    // =========================================================================

    /// <summary>
    /// Lấy dữ liệu Size Breakdown LTH theo Mode ('PO' | 'PO_GROUPED' | 'MATERIAL') [API_LTH_SBD_Select]
    /// </summary>
    [HttpGet("sbd")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Dictionary<string, object?>>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSbd(
        [FromQuery] string dbName = "LeanERPSoft_V1",
        [FromQuery] string mode = "PO",
        [FromQuery] long? rcalid = null,
        [FromQuery] long? rcalposid = null,
        [FromQuery] long? rcalposdid = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _lthService.GetSbdAsync(dbName, mode, rcalid, rcalposid, rcalposdid, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Thêm mới Size Breakdown cho PO hoặc Material trong LTH [API_LTH_SBD_Insert]
    /// </summary>
    [HttpPost("sbd")]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateSbd([FromBody] LthSbdCreateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lthService.CreateSbdAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật số lượng thu hồi theo Size Breakdown và tự động đồng bộ SL PO/Material [API_LTH_SBD_Update]
    /// </summary>
    [HttpPut("sbd")]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateSbd([FromBody] LthSbdUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lthService.UpdateSbdAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa Size Breakdown của PO hoặc Material trong LTH [API_LTH_SBD_Delete]
    /// </summary>
    [HttpDelete("sbd")]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteSbd(
        [FromQuery] string dbName = "LeanERPSoft_V1",
        [FromQuery] string target = "PO",
        [FromQuery] long? idRCAL_OrderPO_SBD = null,
        [FromQuery] long? rcal_ISMID_OFUID = null,
        [FromQuery] long? rcalposdid = null,
        [FromQuery] long? rcalposid = null,
        [FromQuery] long? rcalid = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _lthService.DeleteSbdAsync(dbName, target, idRCAL_OrderPO_SBD, rcal_ISMID_OFUID, rcalposdid, rcalposid, rcalid, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // =========================================================================
    // NHÓM 4: LTH MATERIAL
    // =========================================================================

    /// <summary>
    /// Lấy danh sách vật tư của Lệnh Thu Hồi (kèm DaCap, ThuHoi) [API_LTH_Material_Select]
    /// </summary>
    [HttpGet("materials")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LthMaterialDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMaterials(
        [FromQuery] long? rcalposid,
        [FromQuery] long? rcalid,
        [FromQuery] string dbName = "LeanERPSoft_V1",
        [FromQuery] string dbKho = "InventoryControl",
        CancellationToken cancellationToken = default)
    {
        var result = await _lthService.GetMaterialsAsync(dbName, dbKho, rcalposid, rcalid, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Thêm mới dòng vật tư vào Lệnh Thu Hồi [API_LTH_Material_Insert]
    /// </summary>
    [HttpPost("materials")]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateMaterial([FromBody] LthMaterialCreateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lthService.CreateMaterialAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật dòng vật tư của Lệnh Thu Hồi [API_LTH_Material_Update]
    /// </summary>
    [HttpPut("materials/{rcalposdid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateMaterial(long rcalposdid, [FromBody] LthMaterialUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _lthService.UpdateMaterialAsync(rcalposdid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa dòng vật tư khỏi Lệnh Thu Hồi [API_LTH_Material_Delete]
    /// </summary>
    [HttpDelete("materials/{rcalposdid:long}")]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LthMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteMaterial(long rcalposdid, [FromQuery] string dbName = "LeanERPSoft_V1", CancellationToken cancellationToken = default)
    {
        var result = await _lthService.DeleteMaterialAsync(dbName, rcalposdid, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}

using System.Net.Mime;
using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_AIDI.Controllers;

/// <summary>
/// Controller cung cấp đầy đủ các API nghiệp vụ Phiếu đề xuất mua hàng (PDX Dynamic - 25 Stored Procedures)
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces(MediaTypeNames.Application.Json)]
public class PdxController : ControllerBase
{
    private readonly IPdxService _pdxService;

    public PdxController(IPdxService pdxService)
    {
        _pdxService = pdxService;
    }

    #region 1. Tổng hợp Phiếu Đề Xuất (5 proc gốc)

    /// <summary>
    /// Lấy danh sách Phiếu đề xuất mua hàng có phân trang và bộ lọc động [API_PDX_GetList_Dynamic]
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PdxListItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetList([FromQuery] PdxFilterRequest filter, CancellationToken cancellationToken)
        => Ok(await _pdxService.GetListAsync(filter, cancellationToken));

    /// <summary>
    /// Lấy trọn bộ chi tiết Phiếu đề xuất mua hàng theo MBID (5 phần: Header, Details, Versions, MasterVersionDetails, DetailsVersions) [API_PDX_GetDetail_Dynamic]
    /// </summary>
    [HttpGet("{mbid:long}")]
    [ProducesResponseType(typeof(ApiResponse<PdxFullDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxFullDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetDetailById(
        long mbid,
        [FromQuery] string deptCode = "V11",
        [FromQuery] string? databaseName = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _pdxService.GetDetailAsync(mbid, null, deptCode, databaseName, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Lấy trọn bộ chi tiết Phiếu đề xuất mua hàng theo số phiếu BookNO [API_PDX_GetDetail_Dynamic]
    /// </summary>
    [HttpGet("by-no/{bookNo}")]
    [ProducesResponseType(typeof(ApiResponse<PdxFullDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxFullDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetDetailByNo(
        string bookNo,
        [FromQuery] string deptCode = "V11",
        [FromQuery] string? databaseName = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _pdxService.GetDetailAsync(null, bookNo, deptCode, databaseName, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Tạo mới Phiếu đề xuất mua hàng tổng hợp Master + Details [API_PDX_Insert_Dynamic]
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] PdxCreateRequest request, CancellationToken cancellationToken)
    {
        var result = await _pdxService.CreateAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật Phiếu đề xuất mua hàng tổng hợp (hỗ trợ lưu Version lịch sử khi bật CreateNewVersion) [API_PDX_Update_Dynamic]
    /// </summary>
    [HttpPut("{mbid:long}")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(long mbid, [FromBody] PdxUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _pdxService.UpdateAsync(mbid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa toàn bộ Phiếu đề xuất mua hàng và các bảng chi tiết/version liên quan [API_PDX_Delete_Dynamic]
    /// </summary>
    [HttpDelete("{mbid:long}")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete(
        long mbid,
        [FromQuery] string deptCode = "V11",
        [FromQuery] string? databaseName = null,
        [FromQuery] long? deletedBy = null,
        [FromQuery] bool allowDeleteNonZeroStatus = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _pdxService.DeleteAsync(mbid, deptCode, databaseName, deletedBy, allowDeleteNonZeroStatus, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    #endregion

    #region 2. CRUD Master (MRP_BOOKINGMASTER)

    /// <summary>
    /// Truy vấn danh sách hoặc 1 bản ghi Master PĐX [API_PDX_Master_Select_Dynamic]
    /// </summary>
    [HttpGet("master")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PdxHeaderDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SelectMasters([FromQuery] PdxMasterFilterRequest filter, CancellationToken cancellationToken)
        => Ok(await _pdxService.SelectMastersAsync(filter, cancellationToken));

    /// <summary>
    /// Thêm mới 1 bản ghi Master PĐX đơn lẻ [API_PDX_Master_Insert_Dynamic]
    /// </summary>
    [HttpPost("master")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> InsertMaster([FromBody] PdxMasterInsertRequest request, CancellationToken cancellationToken)
    {
        var result = await _pdxService.InsertMasterAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật 1 bản ghi Master PĐX đơn lẻ [API_PDX_Master_Update_Dynamic]
    /// </summary>
    [HttpPut("master/{mbid:long}")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateMaster(long mbid, [FromBody] PdxMasterUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _pdxService.UpdateMasterAsync(mbid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa bản ghi Master PĐX (kèm dữ liệu con liên quan) [API_PDX_Master_Delete_Dynamic]
    /// </summary>
    [HttpDelete("master/{mbid:long}")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteMaster(
        long mbid,
        [FromQuery] string deptCode = "V11",
        [FromQuery] string? databaseName = null,
        [FromQuery] bool allowDeleteNonZeroStatus = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _pdxService.DeleteMasterAsync(mbid, deptCode, databaseName, allowDeleteNonZeroStatus, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    #endregion

    #region 3. CRUD Details (MRP_BOOKINGDETAILS)

    /// <summary>
    /// Truy vấn danh sách chi tiết vật tư PĐX [API_PDX_Details_Select_Dynamic]
    /// </summary>
    [HttpGet("details")]
    [ProducesResponseType(typeof(ApiResponse<List<PdxDetailItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SelectDetails([FromQuery] PdxDetailsFilterRequest filter, CancellationToken cancellationToken)
        => Ok(await _pdxService.SelectDetailsAsync(filter, cancellationToken));

    /// <summary>
    /// Thêm mới chi tiết vật tư PĐX (đơn lẻ hoặc hàng loạt qua mảng Details) [API_PDX_Details_Insert_Dynamic]
    /// </summary>
    [HttpPost("details")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> InsertDetails([FromBody] PdxDetailsInsertRequest request, CancellationToken cancellationToken)
    {
        var result = await _pdxService.InsertDetailsAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật chi tiết vật tư PĐX (đơn lẻ theo MBDID hoặc hàng loạt qua mảng Details) [API_PDX_Details_Update_Dynamic]
    /// </summary>
    [HttpPut("details")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateDetails([FromBody] PdxDetailsUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _pdxService.UpdateDetailsAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa chi tiết vật tư PĐX theo MBDID hoặc toàn bộ theo MBID [API_PDX_Details_Delete_Dynamic]
    /// </summary>
    [HttpDelete("details")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteDetails([FromQuery] PdxDetailsDeleteRequest filter, CancellationToken cancellationToken)
    {
        var result = await _pdxService.DeleteDetailsAsync(filter, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    #endregion

    #region 4. CRUD MasterVersion (MRP_BOOKINGMASTER_VERSION)

    /// <summary>
    /// Truy vấn lịch sử phiên bản Master PĐX [API_PDX_MasterVersion_Select_Dynamic]
    /// </summary>
    [HttpGet("master-versions")]
    [ProducesResponseType(typeof(ApiResponse<List<PdxVersionDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SelectMasterVersions([FromQuery] PdxMasterVersionFilterRequest filter, CancellationToken cancellationToken)
        => Ok(await _pdxService.SelectMasterVersionsAsync(filter, cancellationToken));

    /// <summary>
    /// Tạo mới bản ghi phiên bản Master PĐX [API_PDX_MasterVersion_Insert_Dynamic]
    /// </summary>
    [HttpPost("master-versions")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> InsertMasterVersion([FromBody] PdxMasterVersionInsertRequest request, CancellationToken cancellationToken)
    {
        var result = await _pdxService.InsertMasterVersionAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật bản ghi phiên bản Master PĐX theo MBVID [API_PDX_MasterVersion_Update_Dynamic]
    /// </summary>
    [HttpPut("master-versions/{mbvid:long}")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateMasterVersion(long mbvid, [FromBody] PdxMasterVersionUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _pdxService.UpdateMasterVersionAsync(mbvid, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa phiên bản Master PĐX theo MBVID hoặc MBID [API_PDX_MasterVersion_Delete_Dynamic]
    /// </summary>
    [HttpDelete("master-versions")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteMasterVersion([FromQuery] PdxMasterVersionDeleteRequest filter, CancellationToken cancellationToken)
    {
        var result = await _pdxService.DeleteMasterVersionAsync(filter, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    #endregion

    #region 5. CRUD MasterVersionDetail (MRP_BOOKINGMASTER_VERSION_DETAIL)

    /// <summary>
    /// Truy vấn chi tiết các cột thay đổi Master theo MBVID / ID [API_PDX_MasterVersionDetail_Select_Dynamic]
    /// </summary>
    [HttpGet("master-version-details")]
    [ProducesResponseType(typeof(ApiResponse<List<PdxMasterVersionDetailDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SelectMasterVersionDetails([FromQuery] PdxMasterVersionDetailFilterRequest filter, CancellationToken cancellationToken)
        => Ok(await _pdxService.SelectMasterVersionDetailsAsync(filter, cancellationToken));

    /// <summary>
    /// Thêm mới chi tiết thay đổi Master Version (đơn lẻ hoặc qua mảng Items) [API_PDX_MasterVersionDetail_Insert_Dynamic]
    /// </summary>
    [HttpPost("master-version-details")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> InsertMasterVersionDetail([FromBody] PdxMasterVersionDetailInsertRequest request, CancellationToken cancellationToken)
    {
        var result = await _pdxService.InsertMasterVersionDetailAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật chi tiết thay đổi Master Version theo ID [API_PDX_MasterVersionDetail_Update_Dynamic]
    /// </summary>
    [HttpPut("master-version-details/{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateMasterVersionDetail(long id, [FromBody] PdxMasterVersionDetailUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _pdxService.UpdateMasterVersionDetailAsync(id, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa chi tiết thay đổi Master Version theo ID hoặc MBVID [API_PDX_MasterVersionDetail_Delete_Dynamic]
    /// </summary>
    [HttpDelete("master-version-details")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteMasterVersionDetail([FromQuery] PdxMasterVersionDetailDeleteRequest filter, CancellationToken cancellationToken)
    {
        var result = await _pdxService.DeleteMasterVersionDetailAsync(filter, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    #endregion

    #region 6. CRUD DetailsVersion (MRP_BOOKINGDETAILS_VERSION)

    /// <summary>
    /// Truy vấn chi tiết các cột thay đổi vật tư theo MBVID / MBDID / Id [API_PDX_DetailsVersion_Select_Dynamic]
    /// </summary>
    [HttpGet("details-versions")]
    [ProducesResponseType(typeof(ApiResponse<List<PdxDetailsVersionDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SelectDetailsVersions([FromQuery] PdxDetailsVersionFilterRequest filter, CancellationToken cancellationToken)
        => Ok(await _pdxService.SelectDetailsVersionsAsync(filter, cancellationToken));

    /// <summary>
    /// Thêm mới chi tiết thay đổi Details Version (đơn lẻ hoặc qua mảng Items) [API_PDX_DetailsVersion_Insert_Dynamic]
    /// </summary>
    [HttpPost("details-versions")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> InsertDetailsVersion([FromBody] PdxDetailsVersionInsertRequest request, CancellationToken cancellationToken)
    {
        var result = await _pdxService.InsertDetailsVersionAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cập nhật chi tiết thay đổi Details Version theo Id [API_PDX_DetailsVersion_Update_Dynamic]
    /// </summary>
    [HttpPut("details-versions/{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateDetailsVersion(long id, [FromBody] PdxDetailsVersionUpdateRequest request, CancellationToken cancellationToken)
    {
        var result = await _pdxService.UpdateDetailsVersionAsync(id, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Xóa chi tiết thay đổi Details Version theo Id, MBVID hoặc MBDID [API_PDX_DetailsVersion_Delete_Dynamic]
    /// </summary>
    [HttpDelete("details-versions")]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PdxMutationResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteDetailsVersion([FromQuery] PdxDetailsVersionDeleteRequest filter, CancellationToken cancellationToken)
    {
        var result = await _pdxService.DeleteDetailsVersionAsync(filter, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    #endregion
}

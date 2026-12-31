using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;

namespace API_AIDI.Services.Interfaces;

/// <summary>
/// Service nghiệp vụ xử lý logic cho Costing Sheet
/// </summary>
public interface ICostingSheetService
{
    // Truy vấn dữ liệu
    Task<ApiResponse<PagedResult<CostingSheetListItemDto>>> GetListAsync(CostingSheetFilterRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetHeaderDto>> GetHeaderAsync(long? csid, string? csNo, CancellationToken cancellationToken = default);
    Task<ApiResponse<IEnumerable<CostingSheetDetailDto>>> GetDetailsAsync(long? csid, string? csNo, string? mGroup, string? fabricTrim, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetFullDto>> GetFullAsync(long? csid, string? csNo, CancellationToken cancellationToken = default);
    Task<ApiResponse<IEnumerable<CostingSheetOtherCostDto>>> GetOtherCostsAsync(long? csid, string? csNo, CancellationToken cancellationToken = default);
    Task<ApiResponse<IEnumerable<CostingSheetVersionDto>>> GetVersionsAsync(long? csid, string? csNo, CancellationToken cancellationToken = default);
    Task<ApiResponse<IEnumerable<CostingSheetLogDto>>> GetLogsAsync(long? csid, string? csNo, int topCount = 100, CancellationToken cancellationToken = default);
    Task<ApiResponse<IEnumerable<CostingSheetApprovalWorkflowDto>>> GetApprovalWorkflowAsync(long? csid, string? salesTeam, int? capKy, CancellationToken cancellationToken = default);

    // Thao tác Master
    Task<ApiResponse<CostingSheetMutationResultDto>> CreateMasterAsync(CostingSheetMasterRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetMutationResultDto>> UpdateMasterAsync(long csid, CostingSheetMasterRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetMutationResultDto>> DeleteMasterAsync(long? csid, string? csNo, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default);

    // Thao tác Details
    Task<ApiResponse<CostingSheetMutationResultDto>> CreateDetailAsync(CostingSheetDetailRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetMutationResultDto>> UpdateDetailAsync(long csdid, CostingSheetDetailRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetMutationResultDto>> DeleteDetailAsync(long? csdid, string? csdidList, long? csid, string? csNo, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetMutationResultDto>> UpdateActualFromPlanAsync(long csid, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default);

    // Thao tác Other Costs
    Task<ApiResponse<CostingSheetMutationResultDto>> CreateOtherCostAsync(CostingSheetOtherCostRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetMutationResultDto>> UpdateOtherCostAsync(long csotid, CostingSheetOtherCostRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetMutationResultDto>> DeleteOtherCostAsync(long csotid, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default);

    // Ghi Log tùy biến
    Task<ApiResponse<CostingSheetMutationResultDto>> InsertLogAsync(CostingSheetLogCreateRequest request, CancellationToken cancellationToken = default);

    // Chuyển đổi loại Costing Sheet & Tăng version
    Task<ApiResponse<CostingSheetMutationResultDto>> DoiLoaiAsync(long? csid, CostingSheetDoiLoaiRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetMutationResultDto>> TangVersionAsync(long? csid, CostingSheetTangVersionRequest request, CancellationToken cancellationToken = default);

    // Danh mục loại giải trình (API_CostingSheet_Explanation)
    Task<ApiResponse<IEnumerable<CostingSheetExplanationDto>>> GetExplanationsAsync(int? id, bool includeInactive, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetExplanationDto>> GetExplanationByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetExplanationMutationDto>> CreateExplanationAsync(CostingSheetExplanationRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetExplanationMutationDto>> UpdateExplanationAsync(int id, CostingSheetExplanationRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetExplanationMutationDto>> DeleteExplanationAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetExplanationMutationDto>> ToggleExplanationActiveAsync(int id, bool? isActive, CancellationToken cancellationToken = default);

    // Giải trình & file đính kèm (API_CostingSheet_ExplanationAttachment)
    Task<ApiResponse<IEnumerable<CostingSheetExplanationAttachmentDto>>> GetExplanationAttachmentsAsync(long? csid, string? csNo, CancellationToken cancellationToken = default);
    Task<ApiResponse<IEnumerable<CostingSheetExplanationAttachmentDto>>> GetExplanationAttachmentsByIdVanBanAsync(string idVanBan, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetExplanationAttachmentDto>> GetExplanationAttachmentByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetExplanationBinaryDto>> GetExplanationAttachmentBinaryAsync(long id, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetAttachmentMutationDto>> CreateExplanationAttachmentAsync(CostingSheetExplanationAttachmentRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetAttachmentMutationDto>> UpdateExplanationAttachmentAsync(long id, CostingSheetExplanationAttachmentRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetAttachmentMutationDto>> DeleteExplanationAttachmentAsync(long id, long? userEid, string? userName, string? userFullName, string? computerName, string? ipAddress, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetValidateApprovalResultDto>> ValidateExplanationApprovalAsync(long? csid, string? csNo, CancellationToken cancellationToken = default);
    Task<ApiResponse<CostingSheetSyncEOfficeResultDto>> SyncExplanationEOfficeAsync(CostingSheetSyncEOfficeRequest request, CancellationToken cancellationToken = default);
}


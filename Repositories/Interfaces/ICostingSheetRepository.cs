using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;

namespace API_AIDI.Repositories.Interfaces;

/// <summary>
/// Repository giao tiếp với các Stored Procedures nghiệp vụ Costing Sheet
/// </summary>
public interface ICostingSheetRepository
{
    // 1. Stored Procedure: API_CostingSheet_GetList
    Task<PagedResult<CostingSheetListItemDto>> GetListAsync(CostingSheetFilterRequest request, CancellationToken cancellationToken = default);

    // 2. Stored Procedure: API_CostingSheet_GetHeader
    Task<CostingSheetHeaderDto?> GetHeaderAsync(long? csid, string? csNo, CancellationToken cancellationToken = default);

    // 3. Stored Procedure: API_CostingSheet_GetDetails
    Task<IEnumerable<CostingSheetDetailDto>> GetDetailsAsync(long? csid, string? csNo, string? mGroup, string? fabricTrim, CancellationToken cancellationToken = default);

    // 4. Stored Procedure: API_CostingSheet_GetFull
    Task<CostingSheetFullDto?> GetFullAsync(long? csid, string? csNo, CancellationToken cancellationToken = default);

    // 5. Stored Procedure: API_CostingSheet_GetOtherCosts
    Task<IEnumerable<CostingSheetOtherCostDto>> GetOtherCostsAsync(long? csid, string? csNo, CancellationToken cancellationToken = default);

    // 6. Stored Procedure: API_CostingSheet_GetVersions
    Task<IEnumerable<CostingSheetVersionDto>> GetVersionsAsync(long? csid, string? csNo, CancellationToken cancellationToken = default);

    // 7. Stored Procedure: API_CostingSheet_GetLogs
    Task<IEnumerable<CostingSheetLogDto>> GetLogsAsync(long? csid, string? csNo, int topCount = 100, CancellationToken cancellationToken = default);

    // 8. Stored Procedure: API_CostingSheet_GetApprovalWorkflow
    Task<IEnumerable<CostingSheetApprovalWorkflowDto>> GetApprovalWorkflowAsync(long? csid, string? salesTeam, int? capKy, CancellationToken cancellationToken = default);

    // 9. Stored Procedure: API_CostingSheet_Master (INSERT, UPDATE)
    Task<CostingSheetMutationResultDto> MutateMasterAsync(string action, long? csid, CostingSheetMasterRequest request, CancellationToken cancellationToken = default);

    // 9b. Stored Procedure: API_CostingSheet_Master (DELETE)
    Task<CostingSheetMutationResultDto> DeleteMasterAsync(long? csid, string? csNo, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default);

    // 10. Stored Procedure: API_CostingSheet_Details (INSERT, UPDATE)
    Task<CostingSheetMutationResultDto> MutateDetailAsync(string action, long? csdid, CostingSheetDetailRequest request, CancellationToken cancellationToken = default);

    // 10b. Stored Procedure: API_CostingSheet_Details (DELETE, BATCH DELETE)
    Task<CostingSheetMutationResultDto> DeleteDetailAsync(long? csdid, string? csdidList, long? csid, string? csNo, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default);

    // 10c. Stored Procedure: API_CostingSheet_Details (UPDATE_ACTUAL_FROM_PLAN)
    Task<CostingSheetMutationResultDto> UpdateActualFromPlanAsync(long csid, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default);

    // 11. Stored Procedure: API_CostingSheet_OtherCost (INSERT, UPDATE)
    Task<CostingSheetMutationResultDto> MutateOtherCostAsync(string action, long? csotid, CostingSheetOtherCostRequest request, CancellationToken cancellationToken = default);

    // 11b. Stored Procedure: API_CostingSheet_OtherCost (DELETE)
    Task<CostingSheetMutationResultDto> DeleteOtherCostAsync(long csotid, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default);

    // 12. Stored Procedure: API_CostingSheet_Log (INSERT)
    Task<CostingSheetMutationResultDto> InsertLogAsync(CostingSheetLogCreateRequest request, CancellationToken cancellationToken = default);

    // 13. Stored Procedure: API_CostingSheet_CapNhat_DoiLoai
    Task<CostingSheetMutationResultDto> DoiLoaiAsync(long? csid, CostingSheetDoiLoaiRequest request, CancellationToken cancellationToken = default);

    // 14. Stored Procedure: API_CostingSheet_CapNhat_TangVersion
    Task<CostingSheetMutationResultDto> TangVersionAsync(long? csid, CostingSheetTangVersionRequest request, CancellationToken cancellationToken = default);

    // 15. Stored Procedure: API_CostingSheet_Explanation (Danh mục loại giải trình)
    Task<IEnumerable<CostingSheetExplanationDto>> GetExplanationsAsync(int? id, bool includeInactive, CancellationToken cancellationToken = default);
    Task<CostingSheetExplanationDto?> GetExplanationByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CostingSheetExplanationMutationDto> MutateExplanationAsync(string action, int? id, CostingSheetExplanationRequest request, CancellationToken cancellationToken = default);
    Task<CostingSheetExplanationMutationDto> DeleteExplanationAsync(int id, CancellationToken cancellationToken = default);
    Task<CostingSheetExplanationMutationDto> ToggleExplanationActiveAsync(int id, bool? isActive, CancellationToken cancellationToken = default);

    // 16. Stored Procedure: API_CostingSheet_ExplanationAttachment (Giải trình & file đính kèm)
    Task<IEnumerable<CostingSheetExplanationAttachmentDto>> GetExplanationAttachmentsAsync(long? csid, string? csNo, CancellationToken cancellationToken = default);
    Task<IEnumerable<CostingSheetExplanationAttachmentDto>> GetExplanationAttachmentsByIdVanBanAsync(string idVanBan, CancellationToken cancellationToken = default);
    Task<CostingSheetExplanationAttachmentDto?> GetExplanationAttachmentByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<CostingSheetExplanationBinaryDto?> GetExplanationAttachmentBinaryAsync(long id, CancellationToken cancellationToken = default);
    Task<CostingSheetAttachmentMutationDto> MutateExplanationAttachmentAsync(string action, long? id, CostingSheetExplanationAttachmentRequest request, CancellationToken cancellationToken = default);
    Task<CostingSheetAttachmentMutationDto> DeleteExplanationAttachmentAsync(long id, long? userEid, string? userName, string? userFullName, string? computerName, string? ipAddress, CancellationToken cancellationToken = default);
    Task<CostingSheetValidateApprovalResultDto> ValidateExplanationApprovalAsync(long? csid, string? csNo, CancellationToken cancellationToken = default);
    Task<CostingSheetSyncEOfficeResultDto> SyncExplanationEOfficeAsync(CostingSheetSyncEOfficeRequest request, CancellationToken cancellationToken = default);
}


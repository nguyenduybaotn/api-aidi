using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;

namespace API_AIDI.Services.Interfaces;

/// <summary>
/// Giao diện Service xử lý nghiệp vụ Phiếu đề xuất mua hàng (PDX)
/// </summary>
public interface IPdxService
{
    // 1. Nhóm Tổng hợp
    Task<ApiResponse<PagedResult<PdxListItemDto>>> GetListAsync(PdxFilterRequest filter, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxFullDto>> GetDetailAsync(long? mbid, string? bookNo, string deptCode = "V11", string? databaseName = null, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> CreateAsync(PdxCreateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> UpdateAsync(long mbid, PdxUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> DeleteAsync(long mbid, string deptCode = "V11", string? databaseName = null, long? deletedBy = null, bool allowDeleteNonZeroStatus = false, CancellationToken cancellationToken = default);

    // 2. Nhóm Master
    Task<ApiResponse<PagedResult<PdxHeaderDto>>> SelectMastersAsync(PdxMasterFilterRequest filter, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> InsertMasterAsync(PdxMasterInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> UpdateMasterAsync(long mbid, PdxMasterUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> DeleteMasterAsync(long mbid, string deptCode = "V11", string? databaseName = null, bool allowDeleteNonZeroStatus = false, CancellationToken cancellationToken = default);

    // 3. Nhóm Details
    Task<ApiResponse<List<PdxDetailItemDto>>> SelectDetailsAsync(PdxDetailsFilterRequest filter, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> InsertDetailsAsync(PdxDetailsInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> UpdateDetailsAsync(PdxDetailsUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> DeleteDetailsAsync(PdxDetailsDeleteRequest filter, CancellationToken cancellationToken = default);

    // 4. Nhóm MasterVersion
    Task<ApiResponse<List<PdxVersionDto>>> SelectMasterVersionsAsync(PdxMasterVersionFilterRequest filter, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> InsertMasterVersionAsync(PdxMasterVersionInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> UpdateMasterVersionAsync(long mbvid, PdxMasterVersionUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> DeleteMasterVersionAsync(PdxMasterVersionDeleteRequest filter, CancellationToken cancellationToken = default);

    // 5. Nhóm MasterVersionDetail
    Task<ApiResponse<List<PdxMasterVersionDetailDto>>> SelectMasterVersionDetailsAsync(PdxMasterVersionDetailFilterRequest filter, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> InsertMasterVersionDetailAsync(PdxMasterVersionDetailInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> UpdateMasterVersionDetailAsync(long id, PdxMasterVersionDetailUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> DeleteMasterVersionDetailAsync(PdxMasterVersionDetailDeleteRequest filter, CancellationToken cancellationToken = default);

    // 6. Nhóm DetailsVersion
    Task<ApiResponse<List<PdxDetailsVersionDto>>> SelectDetailsVersionsAsync(PdxDetailsVersionFilterRequest filter, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> InsertDetailsVersionAsync(PdxDetailsVersionInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> UpdateDetailsVersionAsync(long id, PdxDetailsVersionUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PdxMutationResultDto>> DeleteDetailsVersionAsync(PdxDetailsVersionDeleteRequest filter, CancellationToken cancellationToken = default);
}

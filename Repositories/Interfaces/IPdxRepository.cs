using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;

namespace API_AIDI.Repositories.Interfaces;

/// <summary>
/// Giao diện Repository tương tác trực tiếp với hệ thống Stored Procedure API_PDX_* trong Zeus
/// </summary>
public interface IPdxRepository
{
    // 1. Nhóm Tổng hợp
    Task<PagedResult<PdxListItemDto>> GetListAsync(PdxFilterRequest filter, CancellationToken cancellationToken = default);
    Task<PdxFullDto?> GetDetailAsync(long? mbid, string? bookNo, string deptCode = "V11", string? databaseName = null, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> InsertAsync(PdxCreateRequest request, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> UpdateAsync(long mbid, PdxUpdateRequest request, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> DeleteAsync(long mbid, string deptCode = "V11", string? databaseName = null, long? deletedBy = null, bool allowDeleteNonZeroStatus = false, CancellationToken cancellationToken = default);

    // 2. Nhóm Master
    Task<PagedResult<PdxHeaderDto>> SelectMastersAsync(PdxMasterFilterRequest filter, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> InsertMasterAsync(PdxMasterInsertRequest request, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> UpdateMasterAsync(long mbid, PdxMasterUpdateRequest request, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> DeleteMasterAsync(long mbid, string deptCode = "V11", string? databaseName = null, bool allowDeleteNonZeroStatus = false, CancellationToken cancellationToken = default);

    // 3. Nhóm Details
    Task<List<PdxDetailItemDto>> SelectDetailsAsync(PdxDetailsFilterRequest filter, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> InsertDetailsAsync(PdxDetailsInsertRequest request, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> UpdateDetailsAsync(PdxDetailsUpdateRequest request, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> DeleteDetailsAsync(PdxDetailsDeleteRequest filter, CancellationToken cancellationToken = default);

    // 4. Nhóm MasterVersion
    Task<List<PdxVersionDto>> SelectMasterVersionsAsync(PdxMasterVersionFilterRequest filter, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> InsertMasterVersionAsync(PdxMasterVersionInsertRequest request, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> UpdateMasterVersionAsync(long mbvid, PdxMasterVersionUpdateRequest request, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> DeleteMasterVersionAsync(PdxMasterVersionDeleteRequest filter, CancellationToken cancellationToken = default);

    // 5. Nhóm MasterVersionDetail
    Task<List<PdxMasterVersionDetailDto>> SelectMasterVersionDetailsAsync(PdxMasterVersionDetailFilterRequest filter, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> InsertMasterVersionDetailAsync(PdxMasterVersionDetailInsertRequest request, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> UpdateMasterVersionDetailAsync(long id, PdxMasterVersionDetailUpdateRequest request, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> DeleteMasterVersionDetailAsync(PdxMasterVersionDetailDeleteRequest filter, CancellationToken cancellationToken = default);

    // 6. Nhóm DetailsVersion
    Task<List<PdxDetailsVersionDto>> SelectDetailsVersionsAsync(PdxDetailsVersionFilterRequest filter, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> InsertDetailsVersionAsync(PdxDetailsVersionInsertRequest request, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> UpdateDetailsVersionAsync(long id, PdxDetailsVersionUpdateRequest request, CancellationToken cancellationToken = default);
    Task<PdxMutationResultDto> DeleteDetailsVersionAsync(PdxDetailsVersionDeleteRequest filter, CancellationToken cancellationToken = default);
}

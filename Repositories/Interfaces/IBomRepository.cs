using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;

namespace API_AIDI.Repositories.Interfaces;

/// <summary>
/// Giao diện Repository tương tác với 8 Stored Procedure API_BOM_* trên Zeus
/// </summary>
public interface IBomRepository
{
    Task<PagedResult<BomListItemDto>> GetListAsync(BomFilterRequest filter, CancellationToken cancellationToken = default);
    Task<BomFullDto?> GetByIdAsync(long bangDinhMucId, CancellationToken cancellationToken = default);
    Task<List<BomTrimListDetailDto>> GetDetailsFromTrimListAsync(int idTrimList, CancellationToken cancellationToken = default);
    Task<List<dynamic>> GetApprovalHistoryAsync(long bangDinhMucId, CancellationToken cancellationToken = default);
    Task<BomMutationResultDto> InsertAsync(BomInsertRequest request, CancellationToken cancellationToken = default);
    Task<BomMutationResultDto> UpdateAsync(long bangDinhMucId, BomUpdateRequest request, CancellationToken cancellationToken = default);
    Task<BomMutationResultDto> DeleteAsync(long bangDinhMucId, long? actorEid, CancellationToken cancellationToken = default);
    Task<BomMutationResultDto> UpdateStatusAsync(long? bangDinhMucId, BomUpdateStatusRequest request, CancellationToken cancellationToken = default);
}

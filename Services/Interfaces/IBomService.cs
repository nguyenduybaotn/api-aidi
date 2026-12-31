using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;

namespace API_AIDI.Services.Interfaces;

/// <summary>
/// Giao diện Service xử lý nghiệp vụ Bảng định mức (BOM)
/// </summary>
public interface IBomService
{
    Task<ApiResponse<PagedResult<BomListItemDto>>> GetListAsync(BomFilterRequest filter, CancellationToken cancellationToken = default);
    Task<ApiResponse<BomFullDto>> GetByIdAsync(long bangDinhMucId, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<BomTrimListDetailDto>>> GetDetailsFromTrimListAsync(int idTrimList, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<dynamic>>> GetApprovalHistoryAsync(long bangDinhMucId, CancellationToken cancellationToken = default);
    Task<ApiResponse<BomMutationResultDto>> InsertAsync(BomInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<BomMutationResultDto>> UpdateAsync(long bangDinhMucId, BomUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<BomMutationResultDto>> DeleteAsync(long bangDinhMucId, long? actorEid, CancellationToken cancellationToken = default);
    Task<ApiResponse<BomMutationResultDto>> UpdateStatusAsync(long? bangDinhMucId, BomUpdateStatusRequest request, CancellationToken cancellationToken = default);
}

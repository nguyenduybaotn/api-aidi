using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;

namespace API_AIDI.Services.Interfaces;

/// <summary>
/// Interface Service xử lý nghiệp vụ Lệnh Cấp Phát (LCP)
/// </summary>
public interface ILcpService
{
    // Master
    Task<ApiResponse<IEnumerable<LcpMasterListItemDto>>> GetMasterListAsync(LcpFilterRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<IEnumerable<LcpMenuPeriodDto>>> GetMenuPeriodsAsync(string dbName, int? pYear, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpNextNoDto>> GetNextNoAsync(string dbName, string prefixISNO, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpStatusDto>> GetStatusAsync(string dbName, long? isid, string? isno, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMasterDetailDto>> GetDetailAsync(string dbName, long isid, int version = -1, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> CreateMasterAsync(LcpMasterCreateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> UpdateMasterAsync(long isid, LcpMasterUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> DeleteMasterAsync(string dbName, long isid, bool forceDelete = false, CancellationToken cancellationToken = default);

    // OrderPO
    Task<ApiResponse<IEnumerable<LcpOrderPoDto>>> GetOrderPosAsync(string dbName, long? isid, long? ispoid, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> CreateOrderPoAsync(LcpOrderPoCreateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> UpdateOrderPoAsync(long ispoid, LcpOrderPoUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> DeleteOrderPoAsync(string dbName, long ispoid, CancellationToken cancellationToken = default);

    // SBD
    Task<ApiResponse<IReadOnlyList<Dictionary<string, object?>>>> GetSbdAsync(string dbName, string mode, long? isid, long? ispoid, long? ofuid, long? ismid, long? excludeIsid, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> CreateSbdAsync(LcpSbdCreateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> UpdateSbdAsync(LcpSbdUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> DeleteSbdAsync(string dbName, string target, long? idOrderPoSbd, long? ismidSbd, long? isid, long? ispoid, long? ismid, CancellationToken cancellationToken = default);

    // Material
    Task<ApiResponse<IEnumerable<LcpMaterialDto>>> GetMaterialsAsync(string dbName, long? isid, long? ispoid, long? ismid, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> CreateMaterialAsync(LcpMaterialCreateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> UpdateMaterialAsync(long ismid, LcpMaterialUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> DeleteMaterialAsync(string dbName, long ismid, CancellationToken cancellationToken = default);

    // GhepVatTu
    Task<ApiResponse<IReadOnlyList<Dictionary<string, object?>>>> GetGhepVatTuAsync(string dbName, string dbKho, long ismid, string? idvb, bool isTonKH, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> CreateGhepVatTuAsync(LcpGhepVatTuCreateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> UpdateGhepVatTuAsync(long ghepMaId, LcpGhepVatTuUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LcpMutationResultDto>> DeleteGhepVatTuAsync(string dbName, string dbKho, long? ghepMaId, long? ismid, string? idvb, CancellationToken cancellationToken = default);
}

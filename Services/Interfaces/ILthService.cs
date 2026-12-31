using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;

namespace API_AIDI.Services.Interfaces;

/// <summary>
/// Interface Service xử lý nghiệp vụ Lệnh Thu Hồi (LTH)
/// </summary>
public interface ILthService
{
    // CreateFromLCP & Master
    Task<ApiResponse<LthMutationResultDto>> CreateFromLcpAsync(LthCreateFromLcpRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<IEnumerable<LthMasterListItemDto>>> GetMasterListAsync(LthFilterRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<IEnumerable<LthMenuPeriodDto>>> GetMenuPeriodsAsync(string dbName, long? eid, CancellationToken cancellationToken = default);
    Task<ApiResponse<int>> GetNextNoAsync(string dbName, string isno, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthStatusDto>> GetStatusAsync(string dbName, long rcalid, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthMasterDetailDto>> GetDetailAsync(string dbName, long rcalid, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthMutationResultDto>> CreateMasterAsync(LthMasterCreateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthMutationResultDto>> UpdateMasterAsync(long rcalid, LthMasterUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthMutationResultDto>> DeleteMasterAsync(string dbName, long rcalid, bool forceDelete = false, CancellationToken cancellationToken = default);

    // OrderPO
    Task<ApiResponse<IEnumerable<LthOrderPoDto>>> GetOrderPosAsync(string dbName, long? rcalid, long? rcalposid, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthMutationResultDto>> CreateOrderPoAsync(LthOrderPoCreateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthMutationResultDto>> UpdateOrderPoAsync(long rcalposid, LthOrderPoUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthMutationResultDto>> DeleteOrderPoAsync(string dbName, long rcalposid, CancellationToken cancellationToken = default);

    // SBD
    Task<ApiResponse<IReadOnlyList<Dictionary<string, object?>>>> GetSbdAsync(string dbName, string mode, long? rcalid, long? rcalposid, long? rcalposdid, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthMutationResultDto>> CreateSbdAsync(LthSbdCreateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthMutationResultDto>> UpdateSbdAsync(LthSbdUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthMutationResultDto>> DeleteSbdAsync(string dbName, string target, long? idRcalOrderPoSbd, long? rcalIsmidOfuid, long? rcalposdid, long? rcalposid, long? rcalid, CancellationToken cancellationToken = default);

    // Material
    Task<ApiResponse<IEnumerable<LthMaterialDto>>> GetMaterialsAsync(string dbName, string dbKho, long? rcalposid, long? rcalid, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthMutationResultDto>> CreateMaterialAsync(LthMaterialCreateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthMutationResultDto>> UpdateMaterialAsync(long rcalposdid, LthMaterialUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<LthMutationResultDto>> DeleteMaterialAsync(string dbName, long rcalposdid, CancellationToken cancellationToken = default);
}

using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;

namespace API_AIDI.Repositories.Interfaces;

/// <summary>
/// Interface Repository tương tác với 17 Stored Procedures phân hệ Lệnh Thu Hồi (API_LTH_*)
/// </summary>
public interface ILthRepository
{
    // CreateFromLCP & Master
    Task<LthMutationResultDto> CreateFromLcpAsync(LthCreateFromLcpRequest request, CancellationToken cancellationToken = default);
    Task<IEnumerable<LthMasterListItemDto>> GetMasterListAsync(LthFilterRequest request, CancellationToken cancellationToken = default);
    Task<IEnumerable<LthMenuPeriodDto>> GetMenuPeriodsAsync(string dbName, long? eid, CancellationToken cancellationToken = default);
    Task<int> GetNextNoAsync(string dbName, string isno, CancellationToken cancellationToken = default);
    Task<LthStatusDto?> GetStatusAsync(string dbName, long rcalid, CancellationToken cancellationToken = default);
    Task<LthMasterDetailDto?> GetDetailAsync(string dbName, long rcalid, CancellationToken cancellationToken = default);
    Task<LthMutationResultDto> InsertMasterAsync(LthMasterCreateRequest request, CancellationToken cancellationToken = default);
    Task<LthMutationResultDto> UpdateMasterAsync(long rcalid, LthMasterUpdateRequest request, CancellationToken cancellationToken = default);
    Task<LthMutationResultDto> DeleteMasterAsync(string dbName, long rcalid, bool forceDelete = false, CancellationToken cancellationToken = default);

    // OrderPO
    Task<IEnumerable<LthOrderPoDto>> GetOrderPosAsync(string dbName, long? rcalid, long? rcalposid, CancellationToken cancellationToken = default);
    Task<LthMutationResultDto> InsertOrderPoAsync(LthOrderPoCreateRequest request, CancellationToken cancellationToken = default);
    Task<LthMutationResultDto> UpdateOrderPoAsync(long rcalposid, LthOrderPoUpdateRequest request, CancellationToken cancellationToken = default);
    Task<LthMutationResultDto> DeleteOrderPoAsync(string dbName, long rcalposid, CancellationToken cancellationToken = default);

    // SBD
    Task<IReadOnlyList<Dictionary<string, object?>>> GetSbdAsync(string dbName, string mode, long? rcalid, long? rcalposid, long? rcalposdid, CancellationToken cancellationToken = default);
    Task<LthMutationResultDto> InsertSbdAsync(LthSbdCreateRequest request, CancellationToken cancellationToken = default);
    Task<LthMutationResultDto> UpdateSbdAsync(LthSbdUpdateRequest request, CancellationToken cancellationToken = default);
    Task<LthMutationResultDto> DeleteSbdAsync(string dbName, string target, long? idRcalOrderPoSbd, long? rcalIsmidOfuid, long? rcalposdid, long? rcalposid, long? rcalid, CancellationToken cancellationToken = default);

    // Material
    Task<IEnumerable<LthMaterialDto>> GetMaterialsAsync(string dbName, string dbKho, long? rcalposid, long? rcalid, CancellationToken cancellationToken = default);
    Task<LthMutationResultDto> InsertMaterialAsync(LthMaterialCreateRequest request, CancellationToken cancellationToken = default);
    Task<LthMutationResultDto> UpdateMaterialAsync(long rcalposdid, LthMaterialUpdateRequest request, CancellationToken cancellationToken = default);
    Task<LthMutationResultDto> DeleteMaterialAsync(string dbName, long rcalposdid, CancellationToken cancellationToken = default);
}

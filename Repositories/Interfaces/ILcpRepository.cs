using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;

namespace API_AIDI.Repositories.Interfaces;

/// <summary>
/// Interface Repository tương tác với 20 Stored Procedures phân hệ Lệnh Cấp Phát (API_LCP_*)
/// </summary>
public interface ILcpRepository
{
    // Master
    Task<IEnumerable<LcpMasterListItemDto>> GetMasterListAsync(LcpFilterRequest request, CancellationToken cancellationToken = default);
    Task<IEnumerable<LcpMenuPeriodDto>> GetMenuPeriodsAsync(string dbName, int? pYear, CancellationToken cancellationToken = default);
    Task<LcpNextNoDto?> GetNextNoAsync(string dbName, string prefixISNO, CancellationToken cancellationToken = default);
    Task<LcpStatusDto?> GetStatusAsync(string dbName, long? isid, string? isno, CancellationToken cancellationToken = default);
    Task<LcpMasterDetailDto?> GetDetailAsync(string dbName, long isid, int version = -1, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> InsertMasterAsync(LcpMasterCreateRequest request, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> UpdateMasterAsync(long isid, LcpMasterUpdateRequest request, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> DeleteMasterAsync(string dbName, long isid, bool forceDelete = false, CancellationToken cancellationToken = default);

    // OrderPO
    Task<IEnumerable<LcpOrderPoDto>> GetOrderPosAsync(string dbName, long? isid, long? ispoid, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> InsertOrderPoAsync(LcpOrderPoCreateRequest request, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> UpdateOrderPoAsync(long ispoid, LcpOrderPoUpdateRequest request, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> DeleteOrderPoAsync(string dbName, long ispoid, CancellationToken cancellationToken = default);

    // SBD
    Task<IReadOnlyList<Dictionary<string, object?>>> GetSbdAsync(string dbName, string mode, long? isid, long? ispoid, long? ofuid, long? ismid, long? excludeIsid, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> InsertSbdAsync(LcpSbdCreateRequest request, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> UpdateSbdAsync(LcpSbdUpdateRequest request, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> DeleteSbdAsync(string dbName, string target, long? idOrderPoSbd, long? ismidSbd, long? isid, long? ispoid, long? ismid, CancellationToken cancellationToken = default);

    // Material
    Task<IEnumerable<LcpMaterialDto>> GetMaterialsAsync(string dbName, long? isid, long? ispoid, long? ismid, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> InsertMaterialAsync(LcpMaterialCreateRequest request, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> UpdateMaterialAsync(long ismid, LcpMaterialUpdateRequest request, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> DeleteMaterialAsync(string dbName, long ismid, CancellationToken cancellationToken = default);

    // GhepVatTu
    Task<IReadOnlyList<Dictionary<string, object?>>> GetGhepVatTuAsync(string dbName, string dbKho, long ismid, string? idvb, bool isTonKH, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> InsertGhepVatTuAsync(LcpGhepVatTuCreateRequest request, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> UpdateGhepVatTuAsync(long ghepMaId, LcpGhepVatTuUpdateRequest request, CancellationToken cancellationToken = default);
    Task<LcpMutationResultDto> DeleteGhepVatTuAsync(string dbName, string dbKho, long? ghepMaId, long? ismid, string? idvb, CancellationToken cancellationToken = default);
}

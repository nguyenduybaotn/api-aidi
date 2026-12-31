using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Repositories.Interfaces;
using API_AIDI.Services.Interfaces;

namespace API_AIDI.Services.Implementations;

/// <summary>
/// Triển khai Service xử lý nghiệp vụ Lệnh Cấp Phát (LCP)
/// </summary>
public class LcpService : ILcpService
{
    private readonly ILcpRepository _repository;

    public LcpService(ILcpRepository repository)
    {
        _repository = repository;
    }

    // =========================================================================
    // 1. MASTER
    // =========================================================================

    public async Task<ApiResponse<IEnumerable<LcpMasterListItemDto>>> GetMasterListAsync(LcpFilterRequest request, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetMasterListAsync(request, cancellationToken);
        return ApiResponse<IEnumerable<LcpMasterListItemDto>>.Ok(items, "Lấy danh sách Lệnh Cấp Phát thành công.");
    }

    public async Task<ApiResponse<IEnumerable<LcpMenuPeriodDto>>> GetMenuPeriodsAsync(string dbName, int? pYear, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetMenuPeriodsAsync(dbName, pYear, cancellationToken);
        return ApiResponse<IEnumerable<LcpMenuPeriodDto>>.Ok(items, "Lấy danh sách kỳ thời gian Lệnh Cấp Phát thành công.");
    }

    public async Task<ApiResponse<LcpNextNoDto>> GetNextNoAsync(string dbName, string prefixISNO, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prefixISNO))
        {
            return ApiResponse<LcpNextNoDto>.Fail("PrefixISNO không được để trống.");
        }

        var result = await _repository.GetNextNoAsync(dbName, prefixISNO, cancellationToken);
        if (result == null)
        {
            return ApiResponse<LcpNextNoDto>.Fail("Không thể lấy số phiếu kế tiếp.");
        }

        return ApiResponse<LcpNextNoDto>.Ok(result, "Lấy số phiếu kế tiếp thành công.");
    }

    public async Task<ApiResponse<LcpStatusDto>> GetStatusAsync(string dbName, long? isid, string? isno, CancellationToken cancellationToken = default)
    {
        if ((!isid.HasValue || isid.Value <= 0) && string.IsNullOrWhiteSpace(isno))
        {
            return ApiResponse<LcpStatusDto>.Fail("Vui lòng cung cấp ISID hoặc ISNO.");
        }

        var status = await _repository.GetStatusAsync(dbName, isid, isno, cancellationToken);
        if (status == null)
        {
            return ApiResponse<LcpStatusDto>.Fail("Không tìm thấy trạng thái Lệnh Cấp Phát tương ứng.");
        }

        return ApiResponse<LcpStatusDto>.Ok(status, "Lấy trạng thái Lệnh Cấp Phát thành công.");
    }

    public async Task<ApiResponse<LcpMasterDetailDto>> GetDetailAsync(string dbName, long isid, int version = -1, CancellationToken cancellationToken = default)
    {
        if (isid <= 0)
        {
            return ApiResponse<LcpMasterDetailDto>.Fail("ISID không hợp lệ.");
        }

        var detail = await _repository.GetDetailAsync(dbName, isid, version, cancellationToken);
        if (detail == null)
        {
            return ApiResponse<LcpMasterDetailDto>.Fail($"Không tìm thấy Lệnh Cấp Phát với ISID = {isid}.");
        }

        return ApiResponse<LcpMasterDetailDto>.Ok(detail, "Lấy chi tiết Lệnh Cấp Phát thành công.");
    }

    public async Task<ApiResponse<LcpMutationResultDto>> CreateMasterAsync(LcpMasterCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.ISNO) && string.IsNullOrWhiteSpace(request.PrefixISNO))
        {
            return ApiResponse<LcpMutationResultDto>.Fail("Vui lòng cung cấp ISNO hoặc PrefixISNO để sinh số phiếu tự động.");
        }

        var result = await _repository.InsertMasterAsync(request, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LcpMutationResultDto>> UpdateMasterAsync(long isid, LcpMasterUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (isid <= 0)
        {
            return ApiResponse<LcpMutationResultDto>.Fail("ISID không hợp lệ.");
        }

        var result = await _repository.UpdateMasterAsync(isid, request, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LcpMutationResultDto>> DeleteMasterAsync(string dbName, long isid, bool forceDelete = false, CancellationToken cancellationToken = default)
    {
        if (isid <= 0)
        {
            return ApiResponse<LcpMutationResultDto>.Fail("ISID không hợp lệ.");
        }

        var result = await _repository.DeleteMasterAsync(dbName, isid, forceDelete, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    // =========================================================================
    // 2. ORDER PO
    // =========================================================================

    public async Task<ApiResponse<IEnumerable<LcpOrderPoDto>>> GetOrderPosAsync(string dbName, long? isid, long? ispoid, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetOrderPosAsync(dbName, isid, ispoid, cancellationToken);
        return ApiResponse<IEnumerable<LcpOrderPoDto>>.Ok(items, "Lấy danh sách Order PO của LCP thành công.");
    }

    public async Task<ApiResponse<LcpMutationResultDto>> CreateOrderPoAsync(LcpOrderPoCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ISID <= 0)
        {
            return ApiResponse<LcpMutationResultDto>.Fail("ISID không hợp lệ.");
        }

        var result = await _repository.InsertOrderPoAsync(request, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LcpMutationResultDto>> UpdateOrderPoAsync(long ispoid, LcpOrderPoUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (ispoid <= 0)
        {
            return ApiResponse<LcpMutationResultDto>.Fail("ISPOID không hợp lệ.");
        }

        var result = await _repository.UpdateOrderPoAsync(ispoid, request, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LcpMutationResultDto>> DeleteOrderPoAsync(string dbName, long ispoid, CancellationToken cancellationToken = default)
    {
        if (ispoid <= 0)
        {
            return ApiResponse<LcpMutationResultDto>.Fail("ISPOID không hợp lệ.");
        }

        var result = await _repository.DeleteOrderPoAsync(dbName, ispoid, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    // =========================================================================
    // 3. SBD
    // =========================================================================

    public async Task<ApiResponse<IReadOnlyList<Dictionary<string, object?>>>> GetSbdAsync(string dbName, string mode, long? isid, long? ispoid, long? ofuid, long? ismid, long? excludeIsid, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetSbdAsync(dbName, mode, isid, ispoid, ofuid, ismid, excludeIsid, cancellationToken);
        return ApiResponse<IReadOnlyList<Dictionary<string, object?>>>.Ok(items, "Lấy dữ liệu Size Breakdown LCP thành công.");
    }

    public async Task<ApiResponse<LcpMutationResultDto>> CreateSbdAsync(LcpSbdCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ISID <= 0 || request.ISPOID <= 0)
        {
            return ApiResponse<LcpMutationResultDto>.Fail("ISID và ISPOID phải lớn hơn 0.");
        }

        var result = await _repository.InsertSbdAsync(request, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LcpMutationResultDto>> UpdateSbdAsync(LcpSbdUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (!request.IdOrderPO_SBD.HasValue && (!request.ISPOID.HasValue || !request.OFUID.HasValue || !request.IdSBD.HasValue))
        {
            return ApiResponse<LcpMutationResultDto>.Fail("Vui lòng cung cấp IdOrderPO_SBD hoặc bộ ba (ISPOID, OFUID, IdSBD).");
        }

        var result = await _repository.UpdateSbdAsync(request, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LcpMutationResultDto>> DeleteSbdAsync(string dbName, string target, long? idOrderPoSbd, long? ismidSbd, long? isid, long? ispoid, long? ismid, CancellationToken cancellationToken = default)
    {
        if (!idOrderPoSbd.HasValue && !ismidSbd.HasValue && !isid.HasValue && !ispoid.HasValue && !ismid.HasValue)
        {
            return ApiResponse<LcpMutationResultDto>.Fail("Vui lòng cung cấp ít nhất một ID để xóa Size Breakdown.");
        }

        var result = await _repository.DeleteSbdAsync(dbName, target, idOrderPoSbd, ismidSbd, isid, ispoid, ismid, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    // =========================================================================
    // 4. MATERIAL
    // =========================================================================

    public async Task<ApiResponse<IEnumerable<LcpMaterialDto>>> GetMaterialsAsync(string dbName, long? isid, long? ispoid, long? ismid, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetMaterialsAsync(dbName, isid, ispoid, ismid, cancellationToken);
        return ApiResponse<IEnumerable<LcpMaterialDto>>.Ok(items, "Lấy danh sách vật tư Lệnh Cấp Phát thành công.");
    }

    public async Task<ApiResponse<LcpMutationResultDto>> CreateMaterialAsync(LcpMaterialCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ISPOID <= 0)
        {
            return ApiResponse<LcpMutationResultDto>.Fail("ISPOID không hợp lệ.");
        }

        var result = await _repository.InsertMaterialAsync(request, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LcpMutationResultDto>> UpdateMaterialAsync(long ismid, LcpMaterialUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (ismid <= 0)
        {
            return ApiResponse<LcpMutationResultDto>.Fail("ISMID không hợp lệ.");
        }

        var result = await _repository.UpdateMaterialAsync(ismid, request, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LcpMutationResultDto>> DeleteMaterialAsync(string dbName, long ismid, CancellationToken cancellationToken = default)
    {
        if (ismid <= 0)
        {
            return ApiResponse<LcpMutationResultDto>.Fail("ISMID không hợp lệ.");
        }

        var result = await _repository.DeleteMaterialAsync(dbName, ismid, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    // =========================================================================
    // 5. GHÉP VẬT TƯ
    // =========================================================================

    public async Task<ApiResponse<IReadOnlyList<Dictionary<string, object?>>>> GetGhepVatTuAsync(string dbName, string dbKho, long ismid, string? idvb, bool isTonKH, CancellationToken cancellationToken = default)
    {
        if (ismid <= 0)
        {
            return ApiResponse<IReadOnlyList<Dictionary<string, object?>>>.Fail("ISMID không hợp lệ.");
        }

        var items = await _repository.GetGhepVatTuAsync(dbName, dbKho, ismid, idvb, isTonKH, cancellationToken);
        return ApiResponse<IReadOnlyList<Dictionary<string, object?>>>.Ok(items, "Lấy danh sách ghép vật tư thành công.");
    }

    public async Task<ApiResponse<LcpMutationResultDto>> CreateGhepVatTuAsync(LcpGhepVatTuCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ISMID <= 0)
        {
            return ApiResponse<LcpMutationResultDto>.Fail("ISMID không hợp lệ.");
        }

        var result = await _repository.InsertGhepVatTuAsync(request, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LcpMutationResultDto>> UpdateGhepVatTuAsync(long ghepMaId, LcpGhepVatTuUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (ghepMaId <= 0)
        {
            return ApiResponse<LcpMutationResultDto>.Fail("GhepMaId không hợp lệ.");
        }

        var result = await _repository.UpdateGhepVatTuAsync(ghepMaId, request, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LcpMutationResultDto>> DeleteGhepVatTuAsync(string dbName, string dbKho, long? ghepMaId, long? ismid, string? idvb, CancellationToken cancellationToken = default)
    {
        if (!ghepMaId.HasValue && !ismid.HasValue)
        {
            return ApiResponse<LcpMutationResultDto>.Fail("Vui lòng cung cấp GhepMaId hoặc ISMID để xóa ghép vật tư.");
        }

        var result = await _repository.DeleteGhepVatTuAsync(dbName, dbKho, ghepMaId, ismid, idvb, cancellationToken);
        return ApiResponse<LcpMutationResultDto>.Ok(result, result.Message);
    }
}

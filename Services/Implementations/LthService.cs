using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Repositories.Interfaces;
using API_AIDI.Services.Interfaces;

namespace API_AIDI.Services.Implementations;

/// <summary>
/// Triển khai Service xử lý nghiệp vụ Lệnh Thu Hồi (LTH)
/// </summary>
public class LthService : ILthService
{
    private readonly ILthRepository _repository;

    public LthService(ILthRepository repository)
    {
        _repository = repository;
    }

    // =========================================================================
    // 1. CREATE FROM LCP & MASTER
    // =========================================================================

    public async Task<ApiResponse<LthMutationResultDto>> CreateFromLcpAsync(LthCreateFromLcpRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ISID <= 0)
        {
            return ApiResponse<LthMutationResultDto>.Fail("ISID không hợp lệ.");
        }

        var result = await _repository.CreateFromLcpAsync(request, cancellationToken);
        return ApiResponse<LthMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<IEnumerable<LthMasterListItemDto>>> GetMasterListAsync(LthFilterRequest request, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetMasterListAsync(request, cancellationToken);
        return ApiResponse<IEnumerable<LthMasterListItemDto>>.Ok(items, "Lấy danh sách Lệnh Thu Hồi thành công.");
    }

    public async Task<ApiResponse<IEnumerable<LthMenuPeriodDto>>> GetMenuPeriodsAsync(string dbName, long? eid, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetMenuPeriodsAsync(dbName, eid, cancellationToken);
        return ApiResponse<IEnumerable<LthMenuPeriodDto>>.Ok(items, "Lấy danh sách kỳ thời gian Lệnh Thu Hồi thành công.");
    }

    public async Task<ApiResponse<int>> GetNextNoAsync(string dbName, string isno, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(isno))
        {
            return ApiResponse<int>.Fail("ISNO không được để trống.");
        }

        var nextNo = await _repository.GetNextNoAsync(dbName, isno, cancellationToken);
        return ApiResponse<int>.Ok(nextNo, "Lấy số chạy kế tiếp của Lệnh Thu Hồi thành công.");
    }

    public async Task<ApiResponse<LthStatusDto>> GetStatusAsync(string dbName, long rcalid, CancellationToken cancellationToken = default)
    {
        if (rcalid <= 0)
        {
            return ApiResponse<LthStatusDto>.Fail("RCALID không hợp lệ.");
        }

        var status = await _repository.GetStatusAsync(dbName, rcalid, cancellationToken);
        if (status == null)
        {
            return ApiResponse<LthStatusDto>.Fail($"Không tìm thấy trạng thái Lệnh Thu Hồi với RCALID = {rcalid}.");
        }

        return ApiResponse<LthStatusDto>.Ok(status, "Lấy trạng thái Lệnh Thu Hồi thành công.");
    }

    public async Task<ApiResponse<LthMasterDetailDto>> GetDetailAsync(string dbName, long rcalid, CancellationToken cancellationToken = default)
    {
        if (rcalid <= 0)
        {
            return ApiResponse<LthMasterDetailDto>.Fail("RCALID không hợp lệ.");
        }

        var detail = await _repository.GetDetailAsync(dbName, rcalid, cancellationToken);
        if (detail == null)
        {
            return ApiResponse<LthMasterDetailDto>.Fail($"Không tìm thấy Lệnh Thu Hồi với RCALID = {rcalid}.");
        }

        return ApiResponse<LthMasterDetailDto>.Ok(detail, "Lấy chi tiết Lệnh Thu Hồi thành công.");
    }

    public async Task<ApiResponse<LthMutationResultDto>> CreateMasterAsync(LthMasterCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ISID <= 0)
        {
            return ApiResponse<LthMutationResultDto>.Fail("ISID không hợp lệ.");
        }

        var result = await _repository.InsertMasterAsync(request, cancellationToken);
        return ApiResponse<LthMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LthMutationResultDto>> UpdateMasterAsync(long rcalid, LthMasterUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (rcalid <= 0)
        {
            return ApiResponse<LthMutationResultDto>.Fail("RCALID không hợp lệ.");
        }

        var result = await _repository.UpdateMasterAsync(rcalid, request, cancellationToken);
        return ApiResponse<LthMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LthMutationResultDto>> DeleteMasterAsync(string dbName, long rcalid, bool forceDelete = false, CancellationToken cancellationToken = default)
    {
        if (rcalid <= 0)
        {
            return ApiResponse<LthMutationResultDto>.Fail("RCALID không hợp lệ.");
        }

        var result = await _repository.DeleteMasterAsync(dbName, rcalid, forceDelete, cancellationToken);
        return ApiResponse<LthMutationResultDto>.Ok(result, result.Message);
    }

    // =========================================================================
    // 2. ORDER PO
    // =========================================================================

    public async Task<ApiResponse<IEnumerable<LthOrderPoDto>>> GetOrderPosAsync(string dbName, long? rcalid, long? rcalposid, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetOrderPosAsync(dbName, rcalid, rcalposid, cancellationToken);
        return ApiResponse<IEnumerable<LthOrderPoDto>>.Ok(items, "Lấy danh sách Order PO của Lệnh Thu Hồi thành công.");
    }

    public async Task<ApiResponse<LthMutationResultDto>> CreateOrderPoAsync(LthOrderPoCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.RCALID <= 0)
        {
            return ApiResponse<LthMutationResultDto>.Fail("RCALID không hợp lệ.");
        }

        var result = await _repository.InsertOrderPoAsync(request, cancellationToken);
        return ApiResponse<LthMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LthMutationResultDto>> UpdateOrderPoAsync(long rcalposid, LthOrderPoUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (rcalposid <= 0)
        {
            return ApiResponse<LthMutationResultDto>.Fail("RCALPOSID không hợp lệ.");
        }

        var result = await _repository.UpdateOrderPoAsync(rcalposid, request, cancellationToken);
        return ApiResponse<LthMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LthMutationResultDto>> DeleteOrderPoAsync(string dbName, long rcalposid, CancellationToken cancellationToken = default)
    {
        if (rcalposid <= 0)
        {
            return ApiResponse<LthMutationResultDto>.Fail("RCALPOSID không hợp lệ.");
        }

        var result = await _repository.DeleteOrderPoAsync(dbName, rcalposid, cancellationToken);
        return ApiResponse<LthMutationResultDto>.Ok(result, result.Message);
    }

    // =========================================================================
    // 3. SBD
    // =========================================================================

    public async Task<ApiResponse<IReadOnlyList<Dictionary<string, object?>>>> GetSbdAsync(string dbName, string mode, long? rcalid, long? rcalposid, long? rcalposdid, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetSbdAsync(dbName, mode, rcalid, rcalposid, rcalposdid, cancellationToken);
        return ApiResponse<IReadOnlyList<Dictionary<string, object?>>>.Ok(items, "Lấy dữ liệu Size Breakdown Lệnh Thu Hồi thành công.");
    }

    public async Task<ApiResponse<LthMutationResultDto>> CreateSbdAsync(LthSbdCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.RCALID <= 0 || request.RCALPOSID <= 0)
        {
            return ApiResponse<LthMutationResultDto>.Fail("RCALID và RCALPOSID phải lớn hơn 0.");
        }

        var result = await _repository.InsertSbdAsync(request, cancellationToken);
        return ApiResponse<LthMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LthMutationResultDto>> UpdateSbdAsync(LthSbdUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (!request.IdRCAL_OrderPO_SBD.HasValue && (!request.RCALPOSID.HasValue || !request.OFUID.HasValue || !request.IdSBD.HasValue))
        {
            return ApiResponse<LthMutationResultDto>.Fail("Vui lòng cung cấp IdRCAL_OrderPO_SBD hoặc bộ ba (RCALPOSID, OFUID, IdSBD).");
        }

        var result = await _repository.UpdateSbdAsync(request, cancellationToken);
        return ApiResponse<LthMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LthMutationResultDto>> DeleteSbdAsync(string dbName, string target, long? idRcalOrderPoSbd, long? rcalIsmidOfuid, long? rcalposdid, long? rcalposid, long? rcalid, CancellationToken cancellationToken = default)
    {
        if (!idRcalOrderPoSbd.HasValue && !rcalIsmidOfuid.HasValue && !rcalposdid.HasValue && !rcalposid.HasValue && !rcalid.HasValue)
        {
            return ApiResponse<LthMutationResultDto>.Fail("Vui lòng cung cấp ít nhất một ID để xóa Size Breakdown.");
        }

        var result = await _repository.DeleteSbdAsync(dbName, target, idRcalOrderPoSbd, rcalIsmidOfuid, rcalposdid, rcalposid, rcalid, cancellationToken);
        return ApiResponse<LthMutationResultDto>.Ok(result, result.Message);
    }

    // =========================================================================
    // 4. MATERIAL
    // =========================================================================

    public async Task<ApiResponse<IEnumerable<LthMaterialDto>>> GetMaterialsAsync(string dbName, string dbKho, long? rcalposid, long? rcalid, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetMaterialsAsync(dbName, dbKho, rcalposid, rcalid, cancellationToken);
        return ApiResponse<IEnumerable<LthMaterialDto>>.Ok(items, "Lấy danh sách vật tư Lệnh Thu Hồi thành công.");
    }

    public async Task<ApiResponse<LthMutationResultDto>> CreateMaterialAsync(LthMaterialCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.RCALPOSID <= 0)
        {
            return ApiResponse<LthMutationResultDto>.Fail("RCALPOSID không hợp lệ.");
        }

        var result = await _repository.InsertMaterialAsync(request, cancellationToken);
        return ApiResponse<LthMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LthMutationResultDto>> UpdateMaterialAsync(long rcalposdid, LthMaterialUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (rcalposdid <= 0)
        {
            return ApiResponse<LthMutationResultDto>.Fail("RCALPOSDID không hợp lệ.");
        }

        var result = await _repository.UpdateMaterialAsync(rcalposdid, request, cancellationToken);
        return ApiResponse<LthMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<LthMutationResultDto>> DeleteMaterialAsync(string dbName, long rcalposdid, CancellationToken cancellationToken = default)
    {
        if (rcalposdid <= 0)
        {
            return ApiResponse<LthMutationResultDto>.Fail("RCALPOSDID không hợp lệ.");
        }

        var result = await _repository.DeleteMaterialAsync(dbName, rcalposdid, cancellationToken);
        return ApiResponse<LthMutationResultDto>.Ok(result, result.Message);
    }
}

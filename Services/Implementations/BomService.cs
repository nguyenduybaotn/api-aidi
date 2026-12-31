using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Repositories.Interfaces;
using API_AIDI.Services.Interfaces;

namespace API_AIDI.Services.Implementations;

/// <summary>
/// Triển khai Service xử lý nghiệp vụ Bảng định mức (BOM)
/// </summary>
public class BomService : IBomService
{
    private readonly IBomRepository _repository;

    public BomService(IBomRepository repository)
    {
        _repository = repository;
    }

    public async Task<ApiResponse<PagedResult<BomListItemDto>>> GetListAsync(BomFilterRequest filter, CancellationToken cancellationToken = default)
    {
        var data = await _repository.GetListAsync(filter, cancellationToken);
        return ApiResponse<PagedResult<BomListItemDto>>.Ok(data, "Lấy danh sách bảng định mức (BOM) thành công.");
    }

    public async Task<ApiResponse<BomFullDto>> GetByIdAsync(long bangDinhMucId, CancellationToken cancellationToken = default)
    {
        if (bangDinhMucId <= 0)
            return ApiResponse<BomFullDto>.Fail("BangDinhMucId không hợp lệ.");

        var data = await _repository.GetByIdAsync(bangDinhMucId, cancellationToken);
        return data == null
            ? ApiResponse<BomFullDto>.Fail("Không tìm thấy bảng định mức.")
            : ApiResponse<BomFullDto>.Ok(data, "Lấy chi tiết bảng định mức (BOM) thành công.");
    }

    public async Task<ApiResponse<List<BomTrimListDetailDto>>> GetDetailsFromTrimListAsync(int idTrimList, CancellationToken cancellationToken = default)
    {
        if (idTrimList <= 0)
            return ApiResponse<List<BomTrimListDetailDto>>.Fail("IDTrimList không hợp lệ.");

        var data = await _repository.GetDetailsFromTrimListAsync(idTrimList, cancellationToken);
        return ApiResponse<List<BomTrimListDetailDto>>.Ok(data, "Lấy danh sách vật tư từ Trim List thành công.");
    }

    public async Task<ApiResponse<List<dynamic>>> GetApprovalHistoryAsync(long bangDinhMucId, CancellationToken cancellationToken = default)
    {
        if (bangDinhMucId <= 0)
            return ApiResponse<List<dynamic>>.Fail("BangDinhMucId không hợp lệ.");

        var data = await _repository.GetApprovalHistoryAsync(bangDinhMucId, cancellationToken);
        return ApiResponse<List<dynamic>>.Ok(data, "Lấy lịch sử xét duyệt eOffice thành công.");
    }

    public async Task<ApiResponse<BomMutationResultDto>> InsertAsync(BomInsertRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.InsertAsync(request, cancellationToken);
        return result.ErrorCode == 0
            ? ApiResponse<BomMutationResultDto>.Ok(result, result.Message)
            : ApiResponse<BomMutationResultDto>.Fail(result.Message, [$"ErrorCode: {result.ErrorCode}"]);
    }

    public async Task<ApiResponse<BomMutationResultDto>> UpdateAsync(long bangDinhMucId, BomUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (bangDinhMucId <= 0)
            return ApiResponse<BomMutationResultDto>.Fail("BangDinhMucId không hợp lệ.");

        var result = await _repository.UpdateAsync(bangDinhMucId, request, cancellationToken);
        return result.ErrorCode == 0
            ? ApiResponse<BomMutationResultDto>.Ok(result, result.Message)
            : ApiResponse<BomMutationResultDto>.Fail(result.Message, [$"ErrorCode: {result.ErrorCode}"]);
    }

    public async Task<ApiResponse<BomMutationResultDto>> DeleteAsync(long bangDinhMucId, long? actorEid, CancellationToken cancellationToken = default)
    {
        if (bangDinhMucId <= 0)
            return ApiResponse<BomMutationResultDto>.Fail("BangDinhMucId không hợp lệ.");

        var result = await _repository.DeleteAsync(bangDinhMucId, actorEid, cancellationToken);
        return result.ErrorCode == 0
            ? ApiResponse<BomMutationResultDto>.Ok(result, result.Message)
            : ApiResponse<BomMutationResultDto>.Fail(result.Message, [$"ErrorCode: {result.ErrorCode}"]);
    }

    public async Task<ApiResponse<BomMutationResultDto>> UpdateStatusAsync(long? bangDinhMucId, BomUpdateStatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.UpdateStatusAsync(bangDinhMucId, request, cancellationToken);
        return result.ErrorCode == 0
            ? ApiResponse<BomMutationResultDto>.Ok(result, result.Message)
            : ApiResponse<BomMutationResultDto>.Fail(result.Message, [$"ErrorCode: {result.ErrorCode}"]);
    }
}

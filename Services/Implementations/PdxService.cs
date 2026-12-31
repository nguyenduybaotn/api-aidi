using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Repositories.Interfaces;
using API_AIDI.Services.Interfaces;

namespace API_AIDI.Services.Implementations;

/// <summary>
/// Triển khai Service xử lý nghiệp vụ Phiếu đề xuất mua hàng (PDX)
/// </summary>
public class PdxService : IPdxService
{
    private readonly IPdxRepository _repository;

    public PdxService(IPdxRepository repository)
    {
        _repository = repository;
    }

    #region 1. Nhóm Tổng hợp

    public async Task<ApiResponse<PagedResult<PdxListItemDto>>> GetListAsync(PdxFilterRequest filter, CancellationToken cancellationToken = default)
    {
        var result = await _repository.GetListAsync(filter, cancellationToken);
        return ApiResponse<PagedResult<PdxListItemDto>>.Ok(result, "Lấy danh sách Phiếu đề xuất mua hàng thành công.");
    }

    public async Task<ApiResponse<PdxFullDto>> GetDetailAsync(long? mbid, string? bookNo, string deptCode = "V11", string? databaseName = null, CancellationToken cancellationToken = default)
    {
        if ((!mbid.HasValue || mbid.Value <= 0) && string.IsNullOrWhiteSpace(bookNo))
            return ApiResponse<PdxFullDto>.Fail("Vui lòng cung cấp MBID hoặc BookNO hợp lệ.");

        var result = await _repository.GetDetailAsync(mbid, bookNo, deptCode, databaseName, cancellationToken);
        if (result == null)
            return ApiResponse<PdxFullDto>.Fail($"Không tìm thấy Phiếu đề xuất mua hàng trong phòng ban {deptCode}.");

        return ApiResponse<PdxFullDto>.Ok(result, "Lấy thông tin chi tiết Phiếu đề xuất mua hàng thành công.");
    }

    public async Task<ApiResponse<PdxMutationResultDto>> CreateAsync(PdxCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Details == null || request.Details.Count == 0)
            return ApiResponse<PdxMutationResultDto>.Fail("Vui lòng nhập ít nhất một dòng chi tiết vật tư (Details).");

        var result = await _repository.InsertAsync(request, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<PdxMutationResultDto>> UpdateAsync(long mbid, PdxUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (mbid <= 0) return ApiResponse<PdxMutationResultDto>.Fail("MBID không hợp lệ.");
        var result = await _repository.UpdateAsync(mbid, request, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<PdxMutationResultDto>> DeleteAsync(long mbid, string deptCode = "V11", string? databaseName = null, long? deletedBy = null, bool allowDeleteNonZeroStatus = false, CancellationToken cancellationToken = default)
    {
        if (mbid <= 0) return ApiResponse<PdxMutationResultDto>.Fail("MBID không hợp lệ.");
        var result = await _repository.DeleteAsync(mbid, deptCode, databaseName, deletedBy, allowDeleteNonZeroStatus, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    #endregion

    #region 2. Nhóm Master

    public async Task<ApiResponse<PagedResult<PdxHeaderDto>>> SelectMastersAsync(PdxMasterFilterRequest filter, CancellationToken cancellationToken = default)
    {
        var result = await _repository.SelectMastersAsync(filter, cancellationToken);
        return ApiResponse<PagedResult<PdxHeaderDto>>.Ok(result, "Lấy danh sách Master PĐX thành công.");
    }

    public async Task<ApiResponse<PdxMutationResultDto>> InsertMasterAsync(PdxMasterInsertRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.InsertMasterAsync(request, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<PdxMutationResultDto>> UpdateMasterAsync(long mbid, PdxMasterUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (mbid <= 0) return ApiResponse<PdxMutationResultDto>.Fail("MBID không hợp lệ.");
        var result = await _repository.UpdateMasterAsync(mbid, request, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<PdxMutationResultDto>> DeleteMasterAsync(long mbid, string deptCode = "V11", string? databaseName = null, bool allowDeleteNonZeroStatus = false, CancellationToken cancellationToken = default)
    {
        if (mbid <= 0) return ApiResponse<PdxMutationResultDto>.Fail("MBID không hợp lệ.");
        var result = await _repository.DeleteMasterAsync(mbid, deptCode, databaseName, allowDeleteNonZeroStatus, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    #endregion

    #region 3. Nhóm Details

    public async Task<ApiResponse<List<PdxDetailItemDto>>> SelectDetailsAsync(PdxDetailsFilterRequest filter, CancellationToken cancellationToken = default)
    {
        var result = await _repository.SelectDetailsAsync(filter, cancellationToken);
        return ApiResponse<List<PdxDetailItemDto>>.Ok(result, "Lấy danh sách chi tiết vật tư PĐX thành công.");
    }

    public async Task<ApiResponse<PdxMutationResultDto>> InsertDetailsAsync(PdxDetailsInsertRequest request, CancellationToken cancellationToken = default)
    {
        if (request.MBID <= 0) return ApiResponse<PdxMutationResultDto>.Fail("MBID không hợp lệ.");
        var result = await _repository.InsertDetailsAsync(request, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<PdxMutationResultDto>> UpdateDetailsAsync(PdxDetailsUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if ((!request.MBDID.HasValue || request.MBDID.Value <= 0) && (request.Details == null || request.Details.Count == 0))
            return ApiResponse<PdxMutationResultDto>.Fail("Vui lòng cung cấp MBDID hoặc danh sách Details để cập nhật.");

        var result = await _repository.UpdateDetailsAsync(request, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<PdxMutationResultDto>> DeleteDetailsAsync(PdxDetailsDeleteRequest filter, CancellationToken cancellationToken = default)
    {
        if (!filter.MBDID.HasValue && !filter.MBID.HasValue)
            return ApiResponse<PdxMutationResultDto>.Fail("Vui lòng cung cấp MBDID hoặc MBID để xóa chi tiết.");

        var result = await _repository.DeleteDetailsAsync(filter, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    #endregion

    #region 4. Nhóm MasterVersion

    public async Task<ApiResponse<List<PdxVersionDto>>> SelectMasterVersionsAsync(PdxMasterVersionFilterRequest filter, CancellationToken cancellationToken = default)
    {
        var result = await _repository.SelectMasterVersionsAsync(filter, cancellationToken);
        return ApiResponse<List<PdxVersionDto>>.Ok(result, "Lấy danh sách Master Version PĐX thành công.");
    }

    public async Task<ApiResponse<PdxMutationResultDto>> InsertMasterVersionAsync(PdxMasterVersionInsertRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.InsertMasterVersionAsync(request, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<PdxMutationResultDto>> UpdateMasterVersionAsync(long mbvid, PdxMasterVersionUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (mbvid <= 0) return ApiResponse<PdxMutationResultDto>.Fail("MBVID không hợp lệ.");
        var result = await _repository.UpdateMasterVersionAsync(mbvid, request, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<PdxMutationResultDto>> DeleteMasterVersionAsync(PdxMasterVersionDeleteRequest filter, CancellationToken cancellationToken = default)
    {
        if (!filter.MBVID.HasValue && !filter.MBID.HasValue)
            return ApiResponse<PdxMutationResultDto>.Fail("Vui lòng cung cấp MBVID hoặc MBID để xóa version.");

        var result = await _repository.DeleteMasterVersionAsync(filter, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    #endregion

    #region 5. Nhóm MasterVersionDetail

    public async Task<ApiResponse<List<PdxMasterVersionDetailDto>>> SelectMasterVersionDetailsAsync(PdxMasterVersionDetailFilterRequest filter, CancellationToken cancellationToken = default)
    {
        var result = await _repository.SelectMasterVersionDetailsAsync(filter, cancellationToken);
        return ApiResponse<List<PdxMasterVersionDetailDto>>.Ok(result, "Lấy danh sách Master Version Detail thành công.");
    }

    public async Task<ApiResponse<PdxMutationResultDto>> InsertMasterVersionDetailAsync(PdxMasterVersionDetailInsertRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.InsertMasterVersionDetailAsync(request, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<PdxMutationResultDto>> UpdateMasterVersionDetailAsync(long id, PdxMasterVersionDetailUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (id <= 0) return ApiResponse<PdxMutationResultDto>.Fail("ID không hợp lệ.");
        var result = await _repository.UpdateMasterVersionDetailAsync(id, request, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<PdxMutationResultDto>> DeleteMasterVersionDetailAsync(PdxMasterVersionDetailDeleteRequest filter, CancellationToken cancellationToken = default)
    {
        if (!filter.ID.HasValue && !filter.MBVID.HasValue)
            return ApiResponse<PdxMutationResultDto>.Fail("Vui lòng cung cấp ID hoặc MBVID để xóa.");

        var result = await _repository.DeleteMasterVersionDetailAsync(filter, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    #endregion

    #region 6. Nhóm DetailsVersion

    public async Task<ApiResponse<List<PdxDetailsVersionDto>>> SelectDetailsVersionsAsync(PdxDetailsVersionFilterRequest filter, CancellationToken cancellationToken = default)
    {
        var result = await _repository.SelectDetailsVersionsAsync(filter, cancellationToken);
        return ApiResponse<List<PdxDetailsVersionDto>>.Ok(result, "Lấy danh sách Details Version thành công.");
    }

    public async Task<ApiResponse<PdxMutationResultDto>> InsertDetailsVersionAsync(PdxDetailsVersionInsertRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.InsertDetailsVersionAsync(request, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<PdxMutationResultDto>> UpdateDetailsVersionAsync(long id, PdxDetailsVersionUpdateRequest request, CancellationToken cancellationToken = default)
    {
        if (id <= 0) return ApiResponse<PdxMutationResultDto>.Fail("Id không hợp lệ.");
        var result = await _repository.UpdateDetailsVersionAsync(id, request, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    public async Task<ApiResponse<PdxMutationResultDto>> DeleteDetailsVersionAsync(PdxDetailsVersionDeleteRequest filter, CancellationToken cancellationToken = default)
    {
        if (!filter.Id.HasValue && !filter.MBVID.HasValue && !filter.MBDID.HasValue)
            return ApiResponse<PdxMutationResultDto>.Fail("Vui lòng cung cấp Id, MBVID hoặc MBDID để xóa.");

        var result = await _repository.DeleteDetailsVersionAsync(filter, cancellationToken);
        return ApiResponse<PdxMutationResultDto>.Ok(result, result.Message);
    }

    #endregion
}

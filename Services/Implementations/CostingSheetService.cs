using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Repositories.Interfaces;
using API_AIDI.Services.Interfaces;

namespace API_AIDI.Services.Implementations;

/// <summary>
/// Triển khai nghiệp vụ Costing Sheet
/// </summary>
public class CostingSheetService : ICostingSheetService
{
    private readonly ICostingSheetRepository _repository;
    private readonly ILogger<CostingSheetService> _logger;

    public CostingSheetService(ICostingSheetRepository repository, ILogger<CostingSheetService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<ApiResponse<PagedResult<CostingSheetListItemDto>>> GetListAsync(CostingSheetFilterRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.GetListAsync(request, cancellationToken);
        return ApiResponse<PagedResult<CostingSheetListItemDto>>.Ok(result, "Lấy danh sách Costing Sheet thành công.");
    }

    public async Task<ApiResponse<CostingSheetHeaderDto>> GetHeaderAsync(long? csid, string? csNo, CancellationToken cancellationToken = default)
    {
        if ((!csid.HasValue || csid.Value <= 0) && string.IsNullOrWhiteSpace(csNo))
        {
            return ApiResponse<CostingSheetHeaderDto>.Fail("Vui lòng cung cấp CSID hoặc CSNo hợp lệ.");
        }

        var header = await _repository.GetHeaderAsync(csid, csNo, cancellationToken);
        if (header == null)
        {
            return ApiResponse<CostingSheetHeaderDto>.Fail("Không tìm thấy thông tin Costing Sheet tương ứng.");
        }

        return ApiResponse<CostingSheetHeaderDto>.Ok(header, "Lấy thông tin Header Costing Sheet thành công.");
    }

    public async Task<ApiResponse<IEnumerable<CostingSheetDetailDto>>> GetDetailsAsync(long? csid, string? csNo, string? mGroup, string? fabricTrim, CancellationToken cancellationToken = default)
    {
        if ((!csid.HasValue || csid.Value <= 0) && string.IsNullOrWhiteSpace(csNo))
        {
            return ApiResponse<IEnumerable<CostingSheetDetailDto>>.Fail("Vui lòng cung cấp CSID hoặc CSNo hợp lệ.");
        }

        var details = await _repository.GetDetailsAsync(csid, csNo, mGroup, fabricTrim, cancellationToken);
        return ApiResponse<IEnumerable<CostingSheetDetailDto>>.Ok(details, "Lấy danh sách vật tư chi tiết thành công.");
    }

    public async Task<ApiResponse<CostingSheetFullDto>> GetFullAsync(long? csid, string? csNo, CancellationToken cancellationToken = default)
    {
        if ((!csid.HasValue || csid.Value <= 0) && string.IsNullOrWhiteSpace(csNo))
        {
            return ApiResponse<CostingSheetFullDto>.Fail("Vui lòng cung cấp CSID hoặc CSNo hợp lệ.");
        }

        var full = await _repository.GetFullAsync(csid, csNo, cancellationToken);
        if (full == null)
        {
            return ApiResponse<CostingSheetFullDto>.Fail("Không tìm thấy Costing Sheet tương ứng.");
        }

        return ApiResponse<CostingSheetFullDto>.Ok(full, "Lấy trọn bộ dữ liệu Costing Sheet thành công.");
    }

    public async Task<ApiResponse<IEnumerable<CostingSheetOtherCostDto>>> GetOtherCostsAsync(long? csid, string? csNo, CancellationToken cancellationToken = default)
    {
        if ((!csid.HasValue || csid.Value <= 0) && string.IsNullOrWhiteSpace(csNo))
        {
            return ApiResponse<IEnumerable<CostingSheetOtherCostDto>>.Fail("Vui lòng cung cấp CSID hoặc CSNo hợp lệ.");
        }

        var costs = await _repository.GetOtherCostsAsync(csid, csNo, cancellationToken);
        return ApiResponse<IEnumerable<CostingSheetOtherCostDto>>.Ok(costs, "Lấy danh sách chi phí khác thành công.");
    }

    public async Task<ApiResponse<IEnumerable<CostingSheetVersionDto>>> GetVersionsAsync(long? csid, string? csNo, CancellationToken cancellationToken = default)
    {
        if ((!csid.HasValue || csid.Value <= 0) && string.IsNullOrWhiteSpace(csNo))
        {
            return ApiResponse<IEnumerable<CostingSheetVersionDto>>.Fail("Vui lòng cung cấp CSID hoặc CSNo hợp lệ.");
        }

        var versions = await _repository.GetVersionsAsync(csid, csNo, cancellationToken);
        return ApiResponse<IEnumerable<CostingSheetVersionDto>>.Ok(versions, "Lấy danh sách phiên bản Costing Sheet thành công.");
    }

    public async Task<ApiResponse<IEnumerable<CostingSheetLogDto>>> GetLogsAsync(long? csid, string? csNo, int topCount = 100, CancellationToken cancellationToken = default)
    {
        if ((!csid.HasValue || csid.Value <= 0) && string.IsNullOrWhiteSpace(csNo))
        {
            return ApiResponse<IEnumerable<CostingSheetLogDto>>.Fail("Vui lòng cung cấp CSID hoặc CSNo hợp lệ.");
        }

        var logs = await _repository.GetLogsAsync(csid, csNo, topCount, cancellationToken);
        return ApiResponse<IEnumerable<CostingSheetLogDto>>.Ok(logs, "Lấy nhật ký thao tác thành công.");
    }

    public async Task<ApiResponse<IEnumerable<CostingSheetApprovalWorkflowDto>>> GetApprovalWorkflowAsync(long? csid, string? salesTeam, int? capKy, CancellationToken cancellationToken = default)
    {
        var workflows = await _repository.GetApprovalWorkflowAsync(csid, salesTeam, capKy, cancellationToken);
        return ApiResponse<IEnumerable<CostingSheetApprovalWorkflowDto>>.Ok(workflows, "Lấy quy trình phê duyệt thành công.");
    }

    public async Task<ApiResponse<CostingSheetMutationResultDto>> CreateMasterAsync(CostingSheetMasterRequest request, CancellationToken cancellationToken = default)
    {
        if (!request.Buyer.HasValue || request.Buyer.Value <= 0)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail("Vui lòng chọn khách hàng hợp lệ (Buyer).");
        }
        if (string.IsNullOrWhiteSpace(request.StyleNo))
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail("Vui lòng nhập mã hàng (StyleNo).");
        }

        var result = await _repository.MutateMasterAsync("INSERT", null, request, cancellationToken);
        if (result.Success != 1)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail(result.Message ?? "Tạo mới Costing Sheet thất bại.");
        }
        return ApiResponse<CostingSheetMutationResultDto>.Ok(result, result.Message ?? "Tạo mới Costing Sheet thành công.");
    }

    public async Task<ApiResponse<CostingSheetMutationResultDto>> UpdateMasterAsync(long csid, CostingSheetMasterRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.MutateMasterAsync("UPDATE", csid, request, cancellationToken);
        if (result.Success != 1)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail(result.Message ?? "Cập nhật Costing Sheet thất bại.");
        }
        return ApiResponse<CostingSheetMutationResultDto>.Ok(result, result.Message ?? "Cập nhật Costing Sheet thành công.");
    }

    public async Task<ApiResponse<CostingSheetMutationResultDto>> DeleteMasterAsync(long? csid, string? csNo, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default)
    {
        var result = await _repository.DeleteMasterAsync(csid, csNo, userEid, userName, userFullName, computerName, cancellationToken);
        if (result.Success != 1)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail(result.Message ?? "Xóa Costing Sheet thất bại.");
        }
        return ApiResponse<CostingSheetMutationResultDto>.Ok(result, result.Message ?? "Xóa Costing Sheet thành công.");
    }

    public async Task<ApiResponse<CostingSheetMutationResultDto>> CreateDetailAsync(CostingSheetDetailRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.MutateDetailAsync("INSERT", null, request, cancellationToken);
        if (result.Success != 1)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail(result.Message ?? "Thêm chi tiết vật tư thất bại.");
        }
        return ApiResponse<CostingSheetMutationResultDto>.Ok(result, result.Message ?? "Thêm chi tiết vật tư thành công.");
    }

    public async Task<ApiResponse<CostingSheetMutationResultDto>> UpdateDetailAsync(long csdid, CostingSheetDetailRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.MutateDetailAsync("UPDATE", csdid, request, cancellationToken);
        if (result.Success != 1)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail(result.Message ?? "Cập nhật chi tiết vật tư thất bại.");
        }
        return ApiResponse<CostingSheetMutationResultDto>.Ok(result, result.Message ?? "Cập nhật chi tiết vật tư thành công.");
    }

    public async Task<ApiResponse<CostingSheetMutationResultDto>> DeleteDetailAsync(long? csdid, string? csdidList, long? csid, string? csNo, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default)
    {
        var result = await _repository.DeleteDetailAsync(csdid, csdidList, csid, csNo, userEid, userName, userFullName, computerName, cancellationToken);
        if (result.Success != 1)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail(result.Message ?? "Xóa chi tiết vật tư thất bại.");
        }
        return ApiResponse<CostingSheetMutationResultDto>.Ok(result, result.Message ?? "Xóa chi tiết vật tư thành công.");
    }

    public async Task<ApiResponse<CostingSheetMutationResultDto>> UpdateActualFromPlanAsync(long csid, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default)
    {
        var result = await _repository.UpdateActualFromPlanAsync(csid, userEid, userName, userFullName, computerName, cancellationToken);
        if (result.Success != 1)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail(result.Message ?? "Cập nhật thực tế từ kế hoạch thất bại.");
        }
        return ApiResponse<CostingSheetMutationResultDto>.Ok(result, result.Message ?? "Đã cập nhật định mức và đơn giá thực tế từ kế hoạch.");
    }

    public async Task<ApiResponse<CostingSheetMutationResultDto>> CreateOtherCostAsync(CostingSheetOtherCostRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.MutateOtherCostAsync("INSERT", null, request, cancellationToken);
        if (result.Success != 1)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail(result.Message ?? "Thêm chi phí khác thất bại.");
        }
        return ApiResponse<CostingSheetMutationResultDto>.Ok(result, result.Message ?? "Thêm chi phí khác thành công.");
    }

    public async Task<ApiResponse<CostingSheetMutationResultDto>> UpdateOtherCostAsync(long csotid, CostingSheetOtherCostRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.MutateOtherCostAsync("UPDATE", csotid, request, cancellationToken);
        if (result.Success != 1)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail(result.Message ?? "Cập nhật chi phí khác thất bại.");
        }
        return ApiResponse<CostingSheetMutationResultDto>.Ok(result, result.Message ?? "Cập nhật chi phí khác thành công.");
    }

    public async Task<ApiResponse<CostingSheetMutationResultDto>> DeleteOtherCostAsync(long csotid, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default)
    {
        var result = await _repository.DeleteOtherCostAsync(csotid, userEid, userName, userFullName, computerName, cancellationToken);
        if (result.Success != 1)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail(result.Message ?? "Xóa chi phí khác thất bại.");
        }
        return ApiResponse<CostingSheetMutationResultDto>.Ok(result, result.Message ?? "Xóa chi phí khác thành công.");
    }

    public async Task<ApiResponse<CostingSheetMutationResultDto>> InsertLogAsync(CostingSheetLogCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.InsertLogAsync(request, cancellationToken);
        if (result.Success != 1)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail(result.Message ?? "Ghi log thất bại.");
        }
        return ApiResponse<CostingSheetMutationResultDto>.Ok(result, result.Message ?? "Ghi log thành công.");
    }

    public async Task<ApiResponse<CostingSheetMutationResultDto>> DoiLoaiAsync(long? csid, CostingSheetDoiLoaiRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.DoiLoaiAsync(csid, request, cancellationToken);
        if (result.Success != 1)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail(result.Message ?? "Chuyển đổi loại Costing Sheet thất bại.");
        }
        return ApiResponse<CostingSheetMutationResultDto>.Ok(result, result.Message ?? "Chuyển đổi loại Costing Sheet thành công.");
    }

    public async Task<ApiResponse<CostingSheetMutationResultDto>> TangVersionAsync(long? csid, CostingSheetTangVersionRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.TangVersionAsync(csid, request, cancellationToken);
        if (result.Success != 1)
        {
            return ApiResponse<CostingSheetMutationResultDto>.Fail(result.Message ?? "Cấp lại / tăng version Costing Sheet thất bại.");
        }
        return ApiResponse<CostingSheetMutationResultDto>.Ok(result, result.Message ?? "Cấp lại / tăng version Costing Sheet thành công.");
    }

    // ==================== DANH MỤC LOẠI GIẢI TRÌNH ====================
    public async Task<ApiResponse<IEnumerable<CostingSheetExplanationDto>>> GetExplanationsAsync(int? id, bool includeInactive, CancellationToken cancellationToken = default)
    {
        var data = await _repository.GetExplanationsAsync(id, includeInactive, cancellationToken);
        return ApiResponse<IEnumerable<CostingSheetExplanationDto>>.Ok(data, "Lấy danh sách loại giải trình thành công.");
    }

    public async Task<ApiResponse<CostingSheetExplanationDto>> GetExplanationByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var data = await _repository.GetExplanationByIdAsync(id, cancellationToken);
        return data == null
            ? ApiResponse<CostingSheetExplanationDto>.Fail("Không tìm thấy loại giải trình.")
            : ApiResponse<CostingSheetExplanationDto>.Ok(data, "Lấy chi tiết loại giải trình thành công.");
    }

    public async Task<ApiResponse<CostingSheetExplanationMutationDto>> CreateExplanationAsync(CostingSheetExplanationRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.MutateExplanationAsync("INSERT", null, request, cancellationToken);
        return result.Success == 1
            ? ApiResponse<CostingSheetExplanationMutationDto>.Ok(result, result.Message)
            : ApiResponse<CostingSheetExplanationMutationDto>.Fail(result.Message);
    }

    public async Task<ApiResponse<CostingSheetExplanationMutationDto>> UpdateExplanationAsync(int id, CostingSheetExplanationRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.MutateExplanationAsync("UPDATE", id, request, cancellationToken);
        return result.Success == 1
            ? ApiResponse<CostingSheetExplanationMutationDto>.Ok(result, result.Message)
            : ApiResponse<CostingSheetExplanationMutationDto>.Fail(result.Message);
    }

    public async Task<ApiResponse<CostingSheetExplanationMutationDto>> DeleteExplanationAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _repository.DeleteExplanationAsync(id, cancellationToken);
        return result.Success == 1
            ? ApiResponse<CostingSheetExplanationMutationDto>.Ok(result, result.Message)
            : ApiResponse<CostingSheetExplanationMutationDto>.Fail(result.Message);
    }

    public async Task<ApiResponse<CostingSheetExplanationMutationDto>> ToggleExplanationActiveAsync(int id, bool? isActive, CancellationToken cancellationToken = default)
    {
        var result = await _repository.ToggleExplanationActiveAsync(id, isActive, cancellationToken);
        return result.Success == 1
            ? ApiResponse<CostingSheetExplanationMutationDto>.Ok(result, result.Message)
            : ApiResponse<CostingSheetExplanationMutationDto>.Fail(result.Message);
    }

    // ==================== GIẢI TRÌNH & FILE ĐÍNH KÈM ====================
    public async Task<ApiResponse<IEnumerable<CostingSheetExplanationAttachmentDto>>> GetExplanationAttachmentsAsync(long? csid, string? csNo, CancellationToken cancellationToken = default)
    {
        var data = await _repository.GetExplanationAttachmentsAsync(csid, csNo, cancellationToken);
        return ApiResponse<IEnumerable<CostingSheetExplanationAttachmentDto>>.Ok(data, "Lấy danh sách giải trình đính kèm thành công.");
    }

    public async Task<ApiResponse<IEnumerable<CostingSheetExplanationAttachmentDto>>> GetExplanationAttachmentsByIdVanBanAsync(string idVanBan, CancellationToken cancellationToken = default)
    {
        var data = await _repository.GetExplanationAttachmentsByIdVanBanAsync(idVanBan, cancellationToken);
        return ApiResponse<IEnumerable<CostingSheetExplanationAttachmentDto>>.Ok(data, "Lấy danh sách giải trình đính kèm theo văn bản thành công.");
    }

    public async Task<ApiResponse<CostingSheetExplanationAttachmentDto>> GetExplanationAttachmentByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var data = await _repository.GetExplanationAttachmentByIdAsync(id, cancellationToken);
        return data == null
            ? ApiResponse<CostingSheetExplanationAttachmentDto>.Fail("Không tìm thấy dòng giải trình đính kèm.")
            : ApiResponse<CostingSheetExplanationAttachmentDto>.Ok(data, "Lấy thông tin giải trình đính kèm thành công.");
    }

    public async Task<ApiResponse<CostingSheetExplanationBinaryDto>> GetExplanationAttachmentBinaryAsync(long id, CancellationToken cancellationToken = default)
    {
        var data = await _repository.GetExplanationAttachmentBinaryAsync(id, cancellationToken);
        return data == null
            ? ApiResponse<CostingSheetExplanationBinaryDto>.Fail("Không tìm thấy file đính kèm.")
            : ApiResponse<CostingSheetExplanationBinaryDto>.Ok(data, "Tải nội dung file giải trình thành công.");
    }

    public async Task<ApiResponse<CostingSheetAttachmentMutationDto>> CreateExplanationAttachmentAsync(CostingSheetExplanationAttachmentRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.MutateExplanationAttachmentAsync("INSERT", null, request, cancellationToken);
        return result.Success == 1
            ? ApiResponse<CostingSheetAttachmentMutationDto>.Ok(result, result.Message)
            : ApiResponse<CostingSheetAttachmentMutationDto>.Fail(result.Message);
    }

    public async Task<ApiResponse<CostingSheetAttachmentMutationDto>> UpdateExplanationAttachmentAsync(long id, CostingSheetExplanationAttachmentRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.MutateExplanationAttachmentAsync("UPDATE", id, request, cancellationToken);
        return result.Success == 1
            ? ApiResponse<CostingSheetAttachmentMutationDto>.Ok(result, result.Message)
            : ApiResponse<CostingSheetAttachmentMutationDto>.Fail(result.Message);
    }

    public async Task<ApiResponse<CostingSheetAttachmentMutationDto>> DeleteExplanationAttachmentAsync(long id, long? userEid, string? userName, string? userFullName, string? computerName, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var result = await _repository.DeleteExplanationAttachmentAsync(id, userEid, userName, userFullName, computerName, ipAddress, cancellationToken);
        return result.Success == 1
            ? ApiResponse<CostingSheetAttachmentMutationDto>.Ok(result, result.Message)
            : ApiResponse<CostingSheetAttachmentMutationDto>.Fail(result.Message);
    }

    public async Task<ApiResponse<CostingSheetValidateApprovalResultDto>> ValidateExplanationApprovalAsync(long? csid, string? csNo, CancellationToken cancellationToken = default)
    {
        var result = await _repository.ValidateExplanationApprovalAsync(csid, csNo, cancellationToken);
        return result.Success == 1
            ? ApiResponse<CostingSheetValidateApprovalResultDto>.Ok(result, result.Message)
            : ApiResponse<CostingSheetValidateApprovalResultDto>.Fail(result.Message, result.MissingItems.Select(x => x.DetailMessage).ToList());
    }

    public async Task<ApiResponse<CostingSheetSyncEOfficeResultDto>> SyncExplanationEOfficeAsync(CostingSheetSyncEOfficeRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.SyncExplanationEOfficeAsync(request, cancellationToken);
        return result.Success == 1
            ? ApiResponse<CostingSheetSyncEOfficeResultDto>.Ok(result, result.Message)
            : ApiResponse<CostingSheetSyncEOfficeResultDto>.Fail(result.Message);
    }
}


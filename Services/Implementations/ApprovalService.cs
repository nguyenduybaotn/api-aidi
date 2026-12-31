using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Repositories.Interfaces;
using API_AIDI.Services.Interfaces;

namespace API_AIDI.Services.Implementations;

/// <summary>
/// Triển khai nghiệp vụ cho hệ thống phê duyệt (NBC_Approval)
/// </summary>
public class ApprovalService : IApprovalService
{
    private readonly IApprovalRepository _repository;
    private readonly ILogger<ApprovalService> _logger;

    public ApprovalService(IApprovalRepository repository, ILogger<ApprovalService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    // =========================================================================
    // NHÓM 1: QUẢN LÝ VĂN BẢN
    // =========================================================================

    public async Task<ApiResponse<PagedResult<VanBanListItemDto>>> GetVanBanListAsync(VanBanFilterRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.GetVanBanListAsync(request, cancellationToken);
        return ApiResponse<PagedResult<VanBanListItemDto>>.Ok(result, "Lấy danh sách văn bản thành công.");
    }

    public async Task<ApiResponse<VanBanDetailDto>> GetVanBanByIdAsync(string idVanBan, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(idVanBan))
        {
            return ApiResponse<VanBanDetailDto>.Fail("IdVanBan không được để trống.");
        }

        var vb = await _repository.GetVanBanByIdAsync(idVanBan, cancellationToken);
        if (vb == null)
        {
            return ApiResponse<VanBanDetailDto>.Fail($"Không tìm thấy văn bản có mã '{idVanBan}'.");
        }

        return ApiResponse<VanBanDetailDto>.Ok(vb, "Lấy thông tin chi tiết văn bản thành công.");
    }

    public async Task<ApiResponse<string>> GetNextIdVanBanAsync(string prefix, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prefix))
        {
            return ApiResponse<string>.Fail("Tiền tố (prefix) không được để trống.");
        }

        var nextCode = await _repository.GetNextIdVanBanAsync(prefix, cancellationToken);
        if (string.IsNullOrWhiteSpace(nextCode))
        {
            return ApiResponse<string>.Fail($"Không thể sinh mã văn bản cho tiền tố '{prefix}'.");
        }

        return ApiResponse<string>.Ok(nextCode, "Sinh mã văn bản kế tiếp thành công.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> InsertVanBanErpAsync(VanBanInsertErpRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.InsertVanBanErpAsync(request, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Khởi tạo văn bản ERP thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Khởi tạo văn bản ERP thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> InsertVanBanUploadFileAsync(VanBanInsertUploadFileRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.InsertVanBanUploadFileAsync(request, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Tạo mới văn bản thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Tạo mới văn bản thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> UpdateVanBanAsync(string idVanBan, VanBanUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.UpdateVanBanAsync(idVanBan, request, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Cập nhật văn bản thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Cập nhật văn bản thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> DeleteVanBanAsync(string idVanBan, string idNguoiXoa, CancellationToken cancellationToken = default)
    {
        var result = await _repository.DeleteVanBanAsync(idVanBan, idNguoiXoa, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Xóa văn bản thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Xóa văn bản thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> TrinhDuyetVanBanAsync(string idVanBan, string idNguoiTrinh, CancellationToken cancellationToken = default)
    {
        var result = await _repository.TrinhDuyetVanBanAsync(idVanBan, idNguoiTrinh, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Trình duyệt văn bản thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Trình duyệt văn bản thất bại.");
    }

    public async Task<ApiResponse<QuyTrinhDuyetFullDto>> GetQuyTrinhDuyetByVanBanAsync(string idVanBan, int? version, CancellationToken cancellationToken = default)
    {
        var result = await _repository.GetQuyTrinhDuyetByVanBanAsync(idVanBan, version, cancellationToken);
        return ApiResponse<QuyTrinhDuyetFullDto>.Ok(result, "Lấy quy trình duyệt của văn bản thành công.");
    }

    // =========================================================================
    // NHÓM 2: CẤP DUYỆT & QUY TRÌNH DUYỆT
    // =========================================================================

    public async Task<ApiResponse<IEnumerable<CapDuyetDanhMucDto>>> GetCapDuyetDanhMucAsync(CancellationToken cancellationToken = default)
    {
        var list = await _repository.GetCapDuyetDanhMucAsync(cancellationToken);
        return ApiResponse<IEnumerable<CapDuyetDanhMucDto>>.Ok(list, "Lấy danh mục cấp duyệt thành công.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> ApDungQuyTrinhMauAsync(string idVanBan, string idNguoiTao, CancellationToken cancellationToken = default)
    {
        var result = await _repository.ApDungQuyTrinhMauAsync(idVanBan, idNguoiTao, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Áp dụng quy trình mẫu thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Áp dụng quy trình mẫu thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> InsertVanBanCapDuyetAsync(string idVanBan, VanBanCapDuyetInsertRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.InsertVanBanCapDuyetAsync(idVanBan, request, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Thêm cấp duyệt thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Thêm cấp duyệt thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> UpdateVanBanCapDuyetAsync(string id_VB_CD, VanBanCapDuyetUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.UpdateVanBanCapDuyetAsync(id_VB_CD, request, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Cập nhật cấp duyệt thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Cập nhật cấp duyệt thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> DeleteVanBanCapDuyetAsync(string id_VB_CD, CancellationToken cancellationToken = default)
    {
        var result = await _repository.DeleteVanBanCapDuyetAsync(id_VB_CD, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Xóa cấp duyệt thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Xóa cấp duyệt thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> InsertChiTietXetDuyetAsync(ChiTietXetDuyetInsertRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.InsertChiTietXetDuyetAsync(request, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Thêm người duyệt thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Thêm người duyệt thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> UpdateChiTietXetDuyetAsync(string idChiTietXetDuyet, ChiTietXetDuyetUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.UpdateChiTietXetDuyetAsync(idChiTietXetDuyet, request, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Cập nhật người duyệt thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Cập nhật người duyệt thất bại.");
    }

    // =========================================================================
    // NHÓM 3: XÉT DUYỆT
    // =========================================================================

    public async Task<ApiResponse<ThongTinChoDuyetDto>> GetThongTinChoDuyetAsync(string idVanBan, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(idVanBan))
        {
            return ApiResponse<ThongTinChoDuyetDto>.Fail("IdVanBan không được để trống.");
        }

        var result = await _repository.GetThongTinChoDuyetAsync(idVanBan, cancellationToken);
        if (result == null)
        {
            return ApiResponse<ThongTinChoDuyetDto>.Fail($"Không tìm thấy thông tin chờ duyệt của văn bản '{idVanBan}'.");
        }

        return ApiResponse<ThongTinChoDuyetDto>.Ok(result, "Lấy thông tin chờ duyệt thành công.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> ThucHienDuyetAsync(string idVanBan, ThucHienDuyetRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.ThucHienDuyetAsync(idVanBan, request, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Phê duyệt văn bản thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Phê duyệt văn bản thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> TuChoiDuyetAsync(string idVanBan, TuChoiDuyetRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.TuChoiDuyetAsync(idVanBan, request, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Từ chối duyệt văn bản thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Từ chối duyệt văn bản thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> DungTrinhDuyetAsync(string idVanBan, DungTrinhDuyetRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.DungTrinhDuyetAsync(idVanBan, request, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Dừng trình duyệt văn bản thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Dừng trình duyệt văn bản thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> CapNhatGhiChuCapDuyetAsync(string idVanBan, CapNhatGhiChuRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.CapNhatGhiChuCapDuyetAsync(idVanBan, request, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Cập nhật ghi chú thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Cập nhật ghi chú thất bại.");
    }

    // =========================================================================
    // NHÓM 4: FILE ĐÍNH KÈM & VPS
    // =========================================================================

    public async Task<ApiResponse<IEnumerable<DinhKemFileDto>>> GetDinhKemFileListAsync(string idVanBan, CancellationToken cancellationToken = default)
    {
        var list = await _repository.GetDinhKemFileListAsync(idVanBan, cancellationToken);
        return ApiResponse<IEnumerable<DinhKemFileDto>>.Ok(list, "Lấy danh sách file đính kèm thành công.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> InsertDinhKemFileAsync(string idVanBan, DinhKemFileInsertRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.InsertDinhKemFileAsync(idVanBan, request, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Thêm file đính kèm thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Thêm file đính kèm thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> DeleteDinhKemFileAsync(int idFileDinhKem, string idVanBan, CancellationToken cancellationToken = default)
    {
        var result = await _repository.DeleteDinhKemFileAsync(idFileDinhKem, idVanBan, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Xóa file đính kèm thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Xóa file đính kèm thất bại.");
    }

    public async Task<ApiResponse<IEnumerable<DinhKemVpsDto>>> GetDinhKemVpsListAsync(string idVanBan, CancellationToken cancellationToken = default)
    {
        var list = await _repository.GetDinhKemVpsListAsync(idVanBan, cancellationToken);
        return ApiResponse<IEnumerable<DinhKemVpsDto>>.Ok(list, "Lấy danh sách liên kết VPS thành công.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> InsertDinhKemVpsAsync(string idVanBan, DinhKemVpsInsertRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _repository.InsertDinhKemVpsAsync(idVanBan, request, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Thêm liên kết VPS thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Thêm liên kết VPS thất bại.");
    }

    public async Task<ApiResponse<ApprovalActionResultDto>> DeleteDinhKemVpsAsync(long id, string idVanBan, CancellationToken cancellationToken = default)
    {
        var result = await _repository.DeleteDinhKemVpsAsync(id, idVanBan, cancellationToken);
        return result.Status == 1 
            ? ApiResponse<ApprovalActionResultDto>.Ok(result, result.Message ?? "Xóa liên kết VPS thành công.")
            : ApiResponse<ApprovalActionResultDto>.Fail(result.Message ?? "Xóa liên kết VPS thất bại.");
    }
}


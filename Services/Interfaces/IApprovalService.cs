using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;

namespace API_AIDI.Services.Interfaces;

/// <summary>
/// Service nghiệp vụ quản lý văn bản và quy trình xét duyệt (NBC_Approval)
/// </summary>
public interface IApprovalService
{
    // Nhóm 1: Quản lý Văn bản
    Task<ApiResponse<PagedResult<VanBanListItemDto>>> GetVanBanListAsync(VanBanFilterRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<VanBanDetailDto>> GetVanBanByIdAsync(string idVanBan, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> GetNextIdVanBanAsync(string prefix, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> InsertVanBanErpAsync(VanBanInsertErpRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> InsertVanBanUploadFileAsync(VanBanInsertUploadFileRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> UpdateVanBanAsync(string idVanBan, VanBanUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> DeleteVanBanAsync(string idVanBan, string idNguoiXoa, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> TrinhDuyetVanBanAsync(string idVanBan, string idNguoiTrinh, CancellationToken cancellationToken = default);
    Task<ApiResponse<QuyTrinhDuyetFullDto>> GetQuyTrinhDuyetByVanBanAsync(string idVanBan, int? version, CancellationToken cancellationToken = default);

    // Nhóm 2: Cấp duyệt & Quy trình
    Task<ApiResponse<IEnumerable<CapDuyetDanhMucDto>>> GetCapDuyetDanhMucAsync(CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> ApDungQuyTrinhMauAsync(string idVanBan, string idNguoiTao, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> InsertVanBanCapDuyetAsync(string idVanBan, VanBanCapDuyetInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> UpdateVanBanCapDuyetAsync(string id_VB_CD, VanBanCapDuyetUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> DeleteVanBanCapDuyetAsync(string id_VB_CD, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> InsertChiTietXetDuyetAsync(ChiTietXetDuyetInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> UpdateChiTietXetDuyetAsync(string idChiTietXetDuyet, ChiTietXetDuyetUpdateRequest request, CancellationToken cancellationToken = default);

    // Nhóm 3: Xét duyệt
    Task<ApiResponse<ThongTinChoDuyetDto>> GetThongTinChoDuyetAsync(string idVanBan, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> ThucHienDuyetAsync(string idVanBan, ThucHienDuyetRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> TuChoiDuyetAsync(string idVanBan, TuChoiDuyetRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> DungTrinhDuyetAsync(string idVanBan, DungTrinhDuyetRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> CapNhatGhiChuCapDuyetAsync(string idVanBan, CapNhatGhiChuRequest request, CancellationToken cancellationToken = default);

    // Nhóm 4: File đính kèm & VPS
    Task<ApiResponse<IEnumerable<DinhKemFileDto>>> GetDinhKemFileListAsync(string idVanBan, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> InsertDinhKemFileAsync(string idVanBan, DinhKemFileInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> DeleteDinhKemFileAsync(int idFileDinhKem, string idVanBan, CancellationToken cancellationToken = default);
    Task<ApiResponse<IEnumerable<DinhKemVpsDto>>> GetDinhKemVpsListAsync(string idVanBan, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> InsertDinhKemVpsAsync(string idVanBan, DinhKemVpsInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<ApprovalActionResultDto>> DeleteDinhKemVpsAsync(long id, string idVanBan, CancellationToken cancellationToken = default);
}


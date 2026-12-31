using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;

namespace API_AIDI.Repositories.Interfaces;

/// <summary>
/// Repository giao tiếp với các Stored Procedures trong database NBC_Approval
/// </summary>
public interface IApprovalRepository
{
    // Nhóm 1: Quản lý Văn bản
    Task<PagedResult<VanBanListItemDto>> GetVanBanListAsync(VanBanFilterRequest request, CancellationToken cancellationToken = default);
    Task<VanBanDetailDto?> GetVanBanByIdAsync(string idVanBan, CancellationToken cancellationToken = default);
    Task<string?> GetNextIdVanBanAsync(string prefix, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> InsertVanBanErpAsync(VanBanInsertErpRequest request, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> InsertVanBanUploadFileAsync(VanBanInsertUploadFileRequest request, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> UpdateVanBanAsync(string idVanBan, VanBanUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> DeleteVanBanAsync(string idVanBan, string idNguoiXoa, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> TrinhDuyetVanBanAsync(string idVanBan, string idNguoiTrinh, CancellationToken cancellationToken = default);
    Task<QuyTrinhDuyetFullDto> GetQuyTrinhDuyetByVanBanAsync(string idVanBan, int? version, CancellationToken cancellationToken = default);

    // Nhóm 2: Cấp duyệt & Quy trình
    Task<IEnumerable<CapDuyetDanhMucDto>> GetCapDuyetDanhMucAsync(CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> ApDungQuyTrinhMauAsync(string idVanBan, string idNguoiTao, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> InsertVanBanCapDuyetAsync(string idVanBan, VanBanCapDuyetInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> UpdateVanBanCapDuyetAsync(string id_VB_CD, VanBanCapDuyetUpdateRequest request, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> DeleteVanBanCapDuyetAsync(string id_VB_CD, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> InsertChiTietXetDuyetAsync(ChiTietXetDuyetInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> UpdateChiTietXetDuyetAsync(string idChiTietXetDuyet, ChiTietXetDuyetUpdateRequest request, CancellationToken cancellationToken = default);

    // Nhóm 3: Xét duyệt
    Task<ThongTinChoDuyetDto?> GetThongTinChoDuyetAsync(string idVanBan, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> ThucHienDuyetAsync(string idVanBan, ThucHienDuyetRequest request, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> TuChoiDuyetAsync(string idVanBan, TuChoiDuyetRequest request, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> DungTrinhDuyetAsync(string idVanBan, DungTrinhDuyetRequest request, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> CapNhatGhiChuCapDuyetAsync(string idVanBan, CapNhatGhiChuRequest request, CancellationToken cancellationToken = default);

    // Nhóm 4: File đính kèm & VPS
    Task<IEnumerable<DinhKemFileDto>> GetDinhKemFileListAsync(string idVanBan, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> InsertDinhKemFileAsync(string idVanBan, DinhKemFileInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> DeleteDinhKemFileAsync(int idFileDinhKem, string idVanBan, CancellationToken cancellationToken = default);
    Task<IEnumerable<DinhKemVpsDto>> GetDinhKemVpsListAsync(string idVanBan, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> InsertDinhKemVpsAsync(string idVanBan, DinhKemVpsInsertRequest request, CancellationToken cancellationToken = default);
    Task<ApprovalActionResultDto> DeleteDinhKemVpsAsync(long id, string idVanBan, CancellationToken cancellationToken = default);
}


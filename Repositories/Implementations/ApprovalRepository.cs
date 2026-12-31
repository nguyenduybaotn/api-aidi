using System.Data;
using API_AIDI.Data;
using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Repositories.Interfaces;
using Dapper;

namespace API_AIDI.Repositories.Implementations;

/// <summary>
/// Triển khai Repository tương tác với 26 Stored Procedures trên database NBC_Approval
/// </summary>
public class ApprovalRepository : IApprovalRepository
{
    private const string ConnectionName = "ApprovalConnection";
    private readonly IDbConnectionFactory _connectionFactory;

    public ApprovalRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    private IDbConnection CreateDbConnection() => _connectionFactory.CreateConnection(ConnectionName);

    // =========================================================================
    // NHÓM 1: QUẢN LÝ VĂN BẢN
    // =========================================================================

    public async Task<PagedResult<VanBanListItemDto>> GetVanBanListAsync(VanBanFilterRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@IdNguoiTao", request.IdNguoiTao);
        parameters.Add("@TinhTrangXetDuyet", request.TinhTrangXetDuyet);
        parameters.Add("@IdLoaiVanBan", request.IdLoaiVanBan);
        parameters.Add("@TuNgay", request.TuNgay);
        parameters.Add("@DenNgay", request.DenNgay);
        parameters.Add("@Keyword", request.Keyword);
        parameters.Add("@PageIndex", request.PageIndex);
        parameters.Add("@PageSize", request.PageSize);

        var command = new CommandDefinition(
            commandText: "dbo.API_VanBan_GetList",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        var rows = (await connection.QueryAsync<dynamic>(command)).ToList();

        if (rows.Count == 0)
        {
            return new PagedResult<VanBanListItemDto>
            {
                Items = [],
                TotalCount = 0,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            };
        }

        int totalCount = Convert.ToInt32(rows[0].TotalRows);
        var items = new List<VanBanListItemDto>(rows.Count);

        foreach (var r in rows)
        {
            var dict = (IDictionary<string, object>)r;
            items.Add(new VanBanListItemDto
            {
                IdVanBan = dict["IdVanBan"]?.ToString() ?? string.Empty,
                IdLoaiVanBan = dict["IdLoaiVanBan"]?.ToString(),
                TenLoaiVanBan = dict["TenLoaiVanBan"]?.ToString(),
                IdNguoiTao = dict["IdNguoiTao"]?.ToString(),
                TenNguoiTao = dict["TenNguoiTao"]?.ToString(),
                TieuDe = dict["TieuDe"]?.ToString(),
                NgayTao = dict["NgayTao"] != null ? Convert.ToDateTime(dict["NgayTao"]) : null,
                LoaiFile = dict["LoaiFile"]?.ToString(),
                TinhTrangXetDuyet = dict["TinhTrangXetDuyet"] != null ? Convert.ToInt32(dict["TinhTrangXetDuyet"]) : null,
                TenTinhTrangXetDuyet = dict["TenTinhTrangXetDuyet"]?.ToString(),
                DoUuTien = dict["DoUuTien"] != null ? Convert.ToInt32(dict["DoUuTien"]) : null,
                CapDangDuyet = dict["CapDangDuyet"] != null ? Convert.ToInt64(dict["CapDangDuyet"]) : null,
                IdNguoiDangDuyet = dict["IdNguoiDangDuyet"]?.ToString(),
                TenNguoiDangDuyet = dict["TenNguoiDangDuyet"]?.ToString(),
                Version = dict["Version"] != null ? Convert.ToInt32(dict["Version"]) : null,
                NgayCapNhat = dict["NgayCapNhat"] != null ? Convert.ToDateTime(dict["NgayCapNhat"]) : null,
                MoTa = dict["MoTa"]?.ToString()
            });
        }

        return new PagedResult<VanBanListItemDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        };
    }

    public async Task<VanBanDetailDto?> GetVanBanByIdAsync(string idVanBan, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var command = new CommandDefinition(
            commandText: "dbo.API_VanBan_GetByID",
            parameters: new { IdVanBan = idVanBan },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<VanBanDetailDto>(command);
    }

    public async Task<string?> GetNextIdVanBanAsync(string prefix, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Prefix", prefix);
        parameters.Add("@NextCode", dbType: DbType.String, size: 150, direction: ParameterDirection.Output);

        var command = new CommandDefinition(
            commandText: "dbo.API_VanBan_Get_IdVanBan",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        var result = await connection.QueryFirstOrDefaultAsync<string>(command);
        if (string.IsNullOrWhiteSpace(result))
        {
            result = parameters.Get<string>("@NextCode");
        }
        return result;
    }

    public async Task<ApprovalActionResultDto> InsertVanBanErpAsync(VanBanInsertErpRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@IdVanBan", request.IdVanBan);
        parameters.Add("@IdLoaiVanBan", request.IdLoaiVanBan);
        parameters.Add("@IdNguoiTao", request.IdNguoiTao);
        parameters.Add("@TieuDe", request.TieuDe);
        parameters.Add("@MoTa", request.MoTa);
        parameters.Add("@DoUuTien", request.DoUuTien);
        parameters.Add("@ThoiGianHetHan", request.ThoiGianHetHan);

        var command = new CommandDefinition(
            commandText: "dbo.API_VanBan_Insert_ERP",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> InsertVanBanUploadFileAsync(VanBanInsertUploadFileRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@IdVanBan", request.IdVanBan);
        parameters.Add("@IdLoaiVanBan", request.IdLoaiVanBan);
        parameters.Add("@IdNguoiTao", request.IdNguoiTao);
        parameters.Add("@TieuDe", request.TieuDe);
        parameters.Add("@MoTa", request.MoTa);
        parameters.Add("@DoUuTien", request.DoUuTien);
        parameters.Add("@ThoiGianHetHan", request.ThoiGianHetHan);
        parameters.Add("@DuongDanGoc", request.DuongDanGoc);
        parameters.Add("@DuongDanXuLy", request.DuongDanXuLy);
        parameters.Add("@LoaiFile", request.LoaiFile);
        parameters.Add("@NoiDung", request.NoiDung, DbType.Binary);

        var command = new CommandDefinition(
            commandText: "dbo.API_VanBan_Insert_UploadFile",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> UpdateVanBanAsync(string idVanBan, VanBanUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@IdVanBan", idVanBan);
        parameters.Add("@TieuDe", request.TieuDe);
        parameters.Add("@MoTa", request.MoTa);
        parameters.Add("@DoUuTien", request.DoUuTien);
        parameters.Add("@ThoiGianHetHan", request.ThoiGianHetHan);
        parameters.Add("@NoiDung", request.NoiDung, DbType.Binary);
        parameters.Add("@IdNguoiCapNhat", request.IdNguoiCapNhat);

        var command = new CommandDefinition(
            commandText: "dbo.API_VanBan_Update",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> DeleteVanBanAsync(string idVanBan, string idNguoiXoa, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var command = new CommandDefinition(
            commandText: "dbo.API_VanBan_Delete",
            parameters: new { IdVanBan = idVanBan, IdNguoiXoa = idNguoiXoa },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> TrinhDuyetVanBanAsync(string idVanBan, string idNguoiTrinh, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var command = new CommandDefinition(
            commandText: "dbo.API_VanBan_TrinhDuyet",
            parameters: new { IdVanBan = idVanBan, IdNguoiTrinh = idNguoiTrinh },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<QuyTrinhDuyetFullDto> GetQuyTrinhDuyetByVanBanAsync(string idVanBan, int? version, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var command = new CommandDefinition(
            commandText: "dbo.API_QuyTrinhDuyet_GetByVanBan",
            parameters: new { IdVanBan = idVanBan, Version = version },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        using var multi = await connection.QueryMultipleAsync(command);
        var capDuyetList = (await multi.ReadAsync<VanBanCapDuyetMasterDto>()).ToList();
        var nguoiDuyetList = (await multi.ReadAsync<ChiTietXetDuyetDetailDto>()).ToList();

        foreach (var cd in capDuyetList)
        {
            cd.NguoiDuyetList = nguoiDuyetList.Where(n => n.Id_VB_CD == cd.Id_VB_CD).ToList();
        }

        return new QuyTrinhDuyetFullDto
        {
            IdVanBan = idVanBan,
            Version = version,
            CapDuyetList = capDuyetList
        };
    }

    // =========================================================================
    // NHÓM 2: CẤP DUYỆT & QUY TRÌNH DUYỆT
    // =========================================================================

    public async Task<IEnumerable<CapDuyetDanhMucDto>> GetCapDuyetDanhMucAsync(CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var command = new CommandDefinition(
            commandText: "dbo.API_CapDuyet_GetDanhMuc",
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryAsync<CapDuyetDanhMucDto>(command);
    }

    public async Task<ApprovalActionResultDto> ApDungQuyTrinhMauAsync(string idVanBan, string idNguoiTao, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var command = new CommandDefinition(
            commandText: "dbo.API_QuyTrinhDuyet_ApDungMau",
            parameters: new { IdVanBan = idVanBan, IdNguoiTao = idNguoiTao },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> InsertVanBanCapDuyetAsync(string idVanBan, VanBanCapDuyetInsertRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Id_VB_CD", request.Id_VB_CD ?? Guid.NewGuid().ToString("N"));
        parameters.Add("@IdVanBan", idVanBan);
        parameters.Add("@IdCapDuyet", request.IdCapDuyet);
        parameters.Add("@TenChucVuCapDuyet", request.TenChucVuCapDuyet);
        parameters.Add("@CoThuTu", request.CoThuTu);
        parameters.Add("@isDongVanBan", request.IsDongVanBan);
        parameters.Add("@SoThuTu", request.SoThuTu);
        parameters.Add("@IdChucVu", request.IdChucVu);

        var command = new CommandDefinition(
            commandText: "dbo.API_VanBan_CapDuyet_Insert",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> UpdateVanBanCapDuyetAsync(string id_VB_CD, VanBanCapDuyetUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Id_VB_CD", id_VB_CD);
        parameters.Add("@TenChucVuCapDuyet", request.TenChucVuCapDuyet);
        parameters.Add("@CoThuTu", request.CoThuTu);
        parameters.Add("@isDongVanBan", request.IsDongVanBan);

        var command = new CommandDefinition(
            commandText: "dbo.API_VanBan_CapDuyet_Update",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> DeleteVanBanCapDuyetAsync(string id_VB_CD, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var command = new CommandDefinition(
            commandText: "dbo.API_VanBan_CapDuyet_Delete",
            parameters: new { Id_VB_CD = id_VB_CD },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> InsertChiTietXetDuyetAsync(ChiTietXetDuyetInsertRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@IdChiTietXetDuyet", request.IdChiTietXetDuyet ?? Guid.NewGuid().ToString("N"));
        parameters.Add("@Id_VB_CD", request.Id_VB_CD);
        parameters.Add("@IdNhanVien", request.IdNhanVien);
        parameters.Add("@ThuTuDuyet", request.ThuTuDuyet);
        parameters.Add("@LaNguoiThucHien", request.LaNguoiThucHien);
        parameters.Add("@GhiChu", request.GhiChu);

        var command = new CommandDefinition(
            commandText: "dbo.API_ChiTietXetDuyet_Insert",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> UpdateChiTietXetDuyetAsync(string idChiTietXetDuyet, ChiTietXetDuyetUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@IdChiTietXetDuyet", idChiTietXetDuyet);
        parameters.Add("@IdNhanVienMoi", request.IdNhanVienMoi);
        parameters.Add("@ThuTuDuyet", request.ThuTuDuyet);
        parameters.Add("@LaNguoiThucHien", request.LaNguoiThucHien);

        var command = new CommandDefinition(
            commandText: "dbo.API_ChiTietXetDuyet_Update",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    // =========================================================================
    // NHÓM 3: XÉT DUYỆT
    // =========================================================================

    public async Task<ThongTinChoDuyetDto?> GetThongTinChoDuyetAsync(string idVanBan, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var command = new CommandDefinition(
            commandText: "dbo.API_XetDuyet_GetThongTinChoDuyet",
            parameters: new { IdVanBan = idVanBan },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        using var multi = await connection.QueryMultipleAsync(command);
        var header = await multi.ReadFirstOrDefaultAsync<ThongTinChoDuyetDto>();
        if (header != null)
        {
            header.NguoiDuyetCapHienTai = (await multi.ReadAsync<NguoiDuyetCapHienTaiDto>()).ToList();
        }

        return header;
    }

    public async Task<ApprovalActionResultDto> ThucHienDuyetAsync(string idVanBan, ThucHienDuyetRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@IdVanBan", idVanBan);
        parameters.Add("@IdNhanVien", request.IdNhanVien);
        parameters.Add("@GhiChu", request.GhiChu);
        parameters.Add("@MaXetDuyet", request.MaXetDuyet);

        var command = new CommandDefinition(
            commandText: "dbo.API_XetDuyet_ThucHienDuyet",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> TuChoiDuyetAsync(string idVanBan, TuChoiDuyetRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@IdVanBan", idVanBan);
        parameters.Add("@IdNhanVien", request.IdNhanVien);
        parameters.Add("@LyDoKhongDuyet", request.LyDoKhongDuyet);

        var command = new CommandDefinition(
            commandText: "dbo.API_XetDuyet_TuChoiDuyet",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> DungTrinhDuyetAsync(string idVanBan, DungTrinhDuyetRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@IdVanBan", idVanBan);
        parameters.Add("@IdNguoiTao", request.IdNguoiTao);
        parameters.Add("@LyDoDung", request.LyDoDung);

        var command = new CommandDefinition(
            commandText: "dbo.API_XetDuyet_DungTrinhDuyet",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> CapNhatGhiChuCapDuyetAsync(string idVanBan, CapNhatGhiChuRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@IdVanBan", idVanBan);
        parameters.Add("@IdNhanVien", request.IdNhanVien);
        parameters.Add("@GhiChuMoi", request.GhiChuMoi);

        var command = new CommandDefinition(
            commandText: "dbo.API_CapNhatGhiChu_CapDuyet",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        var row = await connection.QueryFirstOrDefaultAsync<dynamic>(command);
        var ketQua = (string?)row?.KetQua;
        bool ok = ketQua != null && ketQua.Contains("thành công", StringComparison.OrdinalIgnoreCase);

        return new ApprovalActionResultDto
        {
            Status = ok ? 1 : 0,
            Message = ketQua,
            KetQua = ketQua
        };
    }

    // =========================================================================
    // NHÓM 4: FILE ĐÍNH KÈM & VPS
    // =========================================================================

    public async Task<IEnumerable<DinhKemFileDto>> GetDinhKemFileListAsync(string idVanBan, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var command = new CommandDefinition(
            commandText: "dbo.API_DinhKemFile_GetList",
            parameters: new { IdVanBan = idVanBan },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryAsync<DinhKemFileDto>(command);
    }

    public async Task<ApprovalActionResultDto> InsertDinhKemFileAsync(string idVanBan, DinhKemFileInsertRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@IdVanBan", idVanBan);
        parameters.Add("@TenFile", request.TenFile);
        parameters.Add("@urlFile", request.UrlFile);
        parameters.Add("@LoaiFile", request.LoaiFile);
        parameters.Add("@IdVanBanDinhKem", request.IdVanBanDinhKem);

        var command = new CommandDefinition(
            commandText: "dbo.API_DinhKemFile_Insert",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> DeleteDinhKemFileAsync(int idFileDinhKem, string idVanBan, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var command = new CommandDefinition(
            commandText: "dbo.API_DinhKemFile_Delete",
            parameters: new { IdFileDinhKem = idFileDinhKem, IdVanBan = idVanBan },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<IEnumerable<DinhKemVpsDto>> GetDinhKemVpsListAsync(string idVanBan, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var command = new CommandDefinition(
            commandText: "dbo.API_DinhKemVPS_GetList",
            parameters: new { IdVanBan = idVanBan },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryAsync<DinhKemVpsDto>(command);
    }

    public async Task<ApprovalActionResultDto> InsertDinhKemVpsAsync(string idVanBan, DinhKemVpsInsertRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@IdVanBan", idVanBan);
        parameters.Add("@TieuDe", request.TieuDe);
        parameters.Add("@NoiDung", request.NoiDung);
        parameters.Add("@Link", request.Link);
        parameters.Add("@IdChiTietVanBan_VPS", request.IdChiTietVanBan_VPS);

        var command = new CommandDefinition(
            commandText: "dbo.API_DinhKemVPS_Insert",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }

    public async Task<ApprovalActionResultDto> DeleteDinhKemVpsAsync(long id, string idVanBan, CancellationToken cancellationToken = default)
    {
        using var connection = CreateDbConnection();
        var command = new CommandDefinition(
            commandText: "dbo.API_DinhKemVPS_Delete",
            parameters: new { id = id, IdVanBan = idVanBan },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<ApprovalActionResultDto>(command)
               ?? new ApprovalActionResultDto { Status = 0, Message = "Không có phản hồi từ máy chủ." };
    }
}


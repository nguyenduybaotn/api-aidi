using System.Data;
using System.Text.Json;
using API_AIDI.Data;
using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Repositories.Interfaces;
using Dapper;

namespace API_AIDI.Repositories.Implementations;

/// <summary>
/// Triển khai Repository cho phân hệ Bảng định mức (BOM) qua Dapper
/// </summary>
public class BomRepository : IBomRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public BomRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<PagedResult<BomListItemDto>> GetListAsync(BomFilterRequest filter, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@Mode", filter.Mode);
        p.Add("@EID", filter.EID);
        p.Add("@DepId", filter.DepId);
        p.Add("@TrangThaiYeuCau", filter.TrangThaiYeuCau);
        p.Add("@Status", filter.Status);
        p.Add("@Confrimed", filter.Confrimed);
        p.Add("@CusId", filter.CusId);
        p.Add("@Thang", filter.Thang);
        p.Add("@Nam", filter.Nam);
        p.Add("@FromDate", filter.FromDate, dbType: DbType.Date);
        p.Add("@ToDate", filter.ToDate, dbType: DbType.Date);
        p.Add("@Keyword", filter.Keyword);
        p.Add("@PageIndex", filter.PageIndex);
        p.Add("@PageSize", filter.PageSize);

        using var multi = await connection.QueryMultipleAsync(new CommandDefinition(
            "dbo.API_BOM_GetList", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        var items = (await multi.ReadAsync<BomListItemDto>()).ToList();
        var meta = await multi.ReadFirstOrDefaultAsync<dynamic>();

        int totalRows = meta != null ? Convert.ToInt32(meta.TotalRows) : 0;
        int pageIndex = meta != null ? Convert.ToInt32(meta.PageIndex) : filter.PageIndex;
        int pageSize = meta != null ? Convert.ToInt32(meta.PageSize) : filter.PageSize;

        return new PagedResult<BomListItemDto>
        {
            Items = items,
            TotalCount = totalRows,
            PageIndex = pageIndex,
            PageSize = pageSize
        };
    }

    public async Task<BomFullDto?> GetByIdAsync(long bangDinhMucId, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@BangDinhMucId", bangDinhMucId);

        using var multi = await connection.QueryMultipleAsync(new CommandDefinition(
            "dbo.API_BOM_GetById", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        var header = await multi.ReadFirstOrDefaultAsync<BomHeaderDto>();
        if (header == null) return null;

        var details = (await multi.ReadAsync<BomDetailItemDto>()).ToList();
        return new BomFullDto { Header = header, Details = details };
    }

    public async Task<List<BomTrimListDetailDto>> GetDetailsFromTrimListAsync(int idTrimList, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@IDTrimList", idTrimList);

        return (await connection.QueryAsync<BomTrimListDetailDto>(new CommandDefinition(
            "dbo.API_BOM_GetDetailsFromTrimList", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ))).ToList();
    }

    public async Task<List<dynamic>> GetApprovalHistoryAsync(long bangDinhMucId, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@BangDinhMucId", bangDinhMucId);

        return (await connection.QueryAsync<dynamic>(new CommandDefinition(
            "dbo.API_BOM_GetApprovalHistory", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ))).ToList();
    }

    public async Task<BomMutationResultDto> InsertAsync(BomInsertRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@CusId", request.CusId);
        p.Add("@StyleNo", request.StyleNo);
        p.Add("@SoHopDong", request.SoHopDong);
        p.Add("@NguoiLap", request.NguoiLap);
        p.Add("@BoPhanId", request.BoPhanId);
        p.Add("@CodeDep", request.CodeDep);
        p.Add("@NguoiCapNhat", request.NguoiCapNhat);
        p.Add("@IDTrimList", request.IDTrimList);
        p.Add("@CategoryID", request.CategoryID);
        p.Add("@HopDongId", request.HopDongId);
        p.Add("@SanLuong", request.SanLuong);
        p.Add("@GhiChu", request.GhiChu);
        p.Add("@LoadFromTrimList", request.LoadFromTrimList);
        p.Add("@DetailsJson", request.Details is { Count: > 0 } ? JsonSerializer.Serialize(request.Details) : null);

        return await connection.QueryFirstOrDefaultAsync<BomMutationResultDto>(new CommandDefinition(
            "dbo.API_BOM_Insert", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        )) ?? new BomMutationResultDto { ErrorCode = -1, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }

    public async Task<BomMutationResultDto> UpdateAsync(long bangDinhMucId, BomUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@BangDinhMucId", bangDinhMucId);
        p.Add("@ActorEID", request.ActorEID);
        p.Add("@ActorName", request.ActorName);
        p.Add("@ActorRole", request.ActorRole);
        p.Add("@CusId", request.CusId);
        p.Add("@StyleNo", request.StyleNo);
        p.Add("@SoHopDong", request.SoHopDong);
        p.Add("@IDTrimList", request.IDTrimList);
        p.Add("@CategoryID", request.CategoryID);
        p.Add("@HopDongId", request.HopDongId);
        p.Add("@SanLuong", request.SanLuong);
        p.Add("@GhiChu", request.GhiChu);
        p.Add("@DetailsJson", request.Details != null ? JsonSerializer.Serialize(request.Details) : null);

        return await connection.QueryFirstOrDefaultAsync<BomMutationResultDto>(new CommandDefinition(
            "dbo.API_BOM_Update", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        )) ?? new BomMutationResultDto { ErrorCode = -1, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }

    public async Task<BomMutationResultDto> DeleteAsync(long bangDinhMucId, long? actorEid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@BangDinhMucId", bangDinhMucId);
        p.Add("@ActorEID", actorEid);

        return await connection.QueryFirstOrDefaultAsync<BomMutationResultDto>(new CommandDefinition(
            "dbo.API_BOM_Delete", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        )) ?? new BomMutationResultDto { ErrorCode = -1, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }

    public async Task<BomMutationResultDto> UpdateStatusAsync(long? bangDinhMucId, BomUpdateStatusRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@BangDinhMucId", bangDinhMucId);
        p.Add("@Action", request.Action);
        p.Add("@ActorEID", request.ActorEID);
        p.Add("@ActorName", request.ActorName);
        p.Add("@IdVanBan", request.IdVanBan);
        p.Add("@NewStatus", request.NewStatus);
        p.Add("@GhiChu", request.GhiChu);

        return await connection.QueryFirstOrDefaultAsync<BomMutationResultDto>(new CommandDefinition(
            "dbo.API_BOM_UpdateStatus", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        )) ?? new BomMutationResultDto { ErrorCode = -1, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }
}

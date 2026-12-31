using System.Data;
using API_AIDI.Data;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Repositories.Interfaces;
using Dapper;

namespace API_AIDI.Repositories.Implementations;

/// <summary>
/// Triển khai Repository tương tác với 20 Stored Procedures phân hệ Lệnh Cấp Phát (API_LCP_*) trên DB Zeus
/// </summary>
public class LcpRepository : ILcpRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public LcpRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // =========================================================================
    // 1. MASTER (API_LCP_Master_Select / Insert / Update / Delete)
    // =========================================================================

    public async Task<IEnumerable<LcpMasterListItemDto>> GetMasterListAsync(LcpFilterRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@Mode", "LIST");
        parameters.Add("@ISID", request.ISID);
        parameters.Add("@ISNO", request.ISNO);
        parameters.Add("@EID", request.EID);
        parameters.Add("@PYear", request.PYear);
        parameters.Add("@PMonth", request.PMonth);
        parameters.Add("@CUSID", request.CUSID);
        parameters.Add("@GroupID", request.GroupID);
        parameters.Add("@FromDate", request.FromDate);
        parameters.Add("@ToDate", request.ToDate);

        var command = new CommandDefinition("dbo.API_LCP_Master_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryAsync<LcpMasterListItemDto>(command);
    }

    public async Task<IEnumerable<LcpMenuPeriodDto>> GetMenuPeriodsAsync(string dbName, int? pYear, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@Mode", "MENU");
        parameters.Add("@PYear", pYear);

        var command = new CommandDefinition("dbo.API_LCP_Master_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryAsync<LcpMenuPeriodDto>(command);
    }

    public async Task<LcpNextNoDto?> GetNextNoAsync(string dbName, string prefixISNO, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@Mode", "NEXT_NO");
        parameters.Add("@PrefixISNO", prefixISNO);

        var command = new CommandDefinition("dbo.API_LCP_Master_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<LcpNextNoDto>(command);
    }

    public async Task<LcpStatusDto?> GetStatusAsync(string dbName, long? isid, string? isno, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@Mode", "STATUS");
        parameters.Add("@ISID", isid);
        parameters.Add("@ISNO", isno);

        var command = new CommandDefinition("dbo.API_LCP_Master_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<LcpStatusDto>(command);
    }

    public async Task<LcpMasterDetailDto?> GetDetailAsync(string dbName, long isid, int version = -1, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@Mode", "DETAIL");
        parameters.Add("@ISID", isid);
        parameters.Add("@Version", version);

        var command = new CommandDefinition("dbo.API_LCP_Master_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<LcpMasterDetailDto>(command);
    }

    public async Task<LcpMutationResultDto> InsertMasterAsync(LcpMasterCreateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@ISNO", request.ISNO);
        parameters.Add("@PrefixISNO", request.PrefixISNO);
        parameters.Add("@WHID", request.WHID);
        parameters.Add("@FacID", request.FacID);
        parameters.Add("@CUSID", request.CUSID);
        parameters.Add("@ContractOfSale", request.ContractOfSale);
        parameters.Add("@ISContent", request.ISContent);
        parameters.Add("@ProductMonth", request.ProductMonth);
        parameters.Add("@IDVanBan", request.IDVanBan);
        parameters.Add("@CreatedBy", request.CreatedBy);
        parameters.Add("@DateCreated", request.DateCreated);
        parameters.Add("@FCID", request.FCID);
        parameters.Add("@TypeLCP", request.TypeLCP);
        parameters.Add("@SubContractID", request.SubContractID);
        parameters.Add("@TypeVersion", request.TypeVersion);
        parameters.Add("@LoaiSX", request.LoaiSX);
        parameters.Add("@Version", request.Version);
        parameters.Add("@TTXD", request.TTXD);
        parameters.Add("@IsNeedApprove", request.IsNeedApprove);
        parameters.Add("@TenKho", request.TenKho);
        parameters.Add("@isLCPCaiTien", request.IsLCPCaiTien);
        parameters.Add("@NewISID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);
        parameters.Add("@OutISNO", null, dbType: DbType.String, size: 25, direction: ParameterDirection.Output);

        var command = new CommandDefinition("dbo.API_LCP_Master_Insert", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        var newIsid = parameters.Get<long?>("@NewISID");
        var outIsno = parameters.Get<string?>("@OutISNO");

        return new LcpMutationResultDto
        {
            Success = true,
            Message = $"Tạo mới Lệnh Cấp Phát thành công. Số phiếu: {outIsno}",
            ISID = newIsid,
            ISNO = outIsno
        };
    }

    public async Task<LcpMutationResultDto> UpdateMasterAsync(long isid, LcpMasterUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@DbKho", request.DbKho);
        parameters.Add("@Action", request.Action);
        parameters.Add("@ISID", isid);
        parameters.Add("@ISContent", request.ISContent);
        parameters.Add("@ProductMonth", request.ProductMonth);
        parameters.Add("@FCID", request.FCID);
        parameters.Add("@SubContractID", request.SubContractID);
        parameters.Add("@TenKho", request.TenKho);
        parameters.Add("@IDVanBan", request.IDVanBan);
        parameters.Add("@TTXD", request.TTXD);
        parameters.Add("@ISNO", request.ISNO);
        parameters.Add("@Version", request.Version);
        parameters.Add("@isReissue", request.IsReissue);
        parameters.Add("@isUpdateDocument", request.IsUpdateDocument);
        parameters.Add("@isDiscount", request.IsDiscount);
        parameters.Add("@isLCPCaiTien", request.IsLCPCaiTien);
        parameters.Add("@IDPhongBan", request.IDPhongBan);

        var command = new CommandDefinition("dbo.API_LCP_Master_Update", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LcpMutationResultDto
        {
            Success = true,
            Message = $"Cập nhật Lệnh Cấp Phát ({request.Action}) thành công.",
            ISID = isid
        };
    }

    public async Task<LcpMutationResultDto> DeleteMasterAsync(string dbName, long isid, bool forceDelete = false, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@ISID", isid);
        parameters.Add("@ForceDelete", forceDelete);

        var command = new CommandDefinition("dbo.API_LCP_Master_Delete", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LcpMutationResultDto
        {
            Success = true,
            Message = "Xóa Lệnh Cấp Phát thành công.",
            ISID = isid
        };
    }

    // =========================================================================
    // 2. ORDER PO (API_LCP_OrderPO_Select / Insert / Update / Delete)
    // =========================================================================

    public async Task<IEnumerable<LcpOrderPoDto>> GetOrderPosAsync(string dbName, long? isid, long? ispoid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@ISID", isid);
        parameters.Add("@ISPOID", ispoid);

        var command = new CommandDefinition("dbo.API_LCP_OrderPO_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryAsync<LcpOrderPoDto>(command);
    }

    public async Task<LcpMutationResultDto> InsertOrderPoAsync(LcpOrderPoCreateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@ISID", request.ISID);
        parameters.Add("@ODID", request.ODID);
        parameters.Add("@Quantity", request.Quantity);
        parameters.Add("@Unit", request.Unit);
        parameters.Add("@OFUID", request.OFUID);
        parameters.Add("@StyleNo", request.StyleNo);
        parameters.Add("@PONo", request.PONo);
        parameters.Add("@NewISPOID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);

        var command = new CommandDefinition("dbo.API_LCP_OrderPO_Insert", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        var newIspoid = parameters.Get<long?>("@NewISPOID");
        return new LcpMutationResultDto
        {
            Success = true,
            Message = "Thêm Order PO vào Lệnh Cấp Phát thành công.",
            ISID = request.ISID,
            ISPOID = newIspoid
        };
    }

    public async Task<LcpMutationResultDto> UpdateOrderPoAsync(long ispoid, LcpOrderPoUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@ISPOID", ispoid);
        parameters.Add("@Quantity", request.Quantity);
        parameters.Add("@Unit", request.Unit);

        var command = new CommandDefinition("dbo.API_LCP_OrderPO_Update", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LcpMutationResultDto
        {
            Success = true,
            Message = "Cập nhật Order PO trong Lệnh Cấp Phát thành công.",
            ISPOID = ispoid
        };
    }

    public async Task<LcpMutationResultDto> DeleteOrderPoAsync(string dbName, long ispoid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@ISPOID", ispoid);

        var command = new CommandDefinition("dbo.API_LCP_OrderPO_Delete", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LcpMutationResultDto
        {
            Success = true,
            Message = "Xóa Order PO khỏi Lệnh Cấp Phát thành công.",
            ISPOID = ispoid
        };
    }

    // =========================================================================
    // 3. SBD (API_LCP_SBD_Select / Insert / Update / Delete)
    // =========================================================================

    public async Task<IReadOnlyList<Dictionary<string, object?>>> GetSbdAsync(string dbName, string mode, long? isid, long? ispoid, long? ofuid, long? ismid, long? excludeIsid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@Mode", mode);
        parameters.Add("@ISID", isid);
        parameters.Add("@ISPOID", ispoid);
        parameters.Add("@OFUID", ofuid);
        parameters.Add("@ISMID", ismid);
        parameters.Add("@ExcludeISID", excludeIsid);

        var command = new CommandDefinition("dbo.API_LCP_SBD_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        var rows = await connection.QueryAsync<dynamic>(command);
        return DapperResultMapper.ToDictionaryList(rows);
    }

    public async Task<LcpMutationResultDto> InsertSbdAsync(LcpSbdCreateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@Target", request.Target);
        parameters.Add("@ISPOID", request.ISPOID);
        parameters.Add("@ISID", request.ISID);
        parameters.Add("@ODID", request.ODID);
        parameters.Add("@OFUID", request.OFUID);
        parameters.Add("@idSBD", request.IdSBD);
        parameters.Add("@ISMID", request.ISMID);
        parameters.Add("@IDExcelDetail", request.IDExcelDetail);
        parameters.Add("@SoLuongCapPhat", request.SoLuongCapPhat);
        parameters.Add("@SoLuongSize", request.SoLuongSize);
        parameters.Add("@CreateBy", request.CreateBy);
        parameters.Add("@NewId", null, dbType: DbType.Int64, direction: ParameterDirection.Output);

        var command = new CommandDefinition("dbo.API_LCP_SBD_Insert", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        var newId = parameters.Get<long?>("@NewId");
        return new LcpMutationResultDto
        {
            Success = true,
            Message = $"Thêm Size Breakdown ({request.Target}) thành công.",
            ISID = request.ISID,
            ISPOID = request.ISPOID,
            ISMID = request.ISMID,
            NewId = newId
        };
    }

    public async Task<LcpMutationResultDto> UpdateSbdAsync(LcpSbdUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@idOrderPO_SBD", request.IdOrderPO_SBD);
        parameters.Add("@ISPOID", request.ISPOID);
        parameters.Add("@OFUID", request.OFUID);
        parameters.Add("@idSBD", request.IdSBD);
        parameters.Add("@SoLuongSize", request.SoLuongSize);
        parameters.Add("@UpdateBy", request.UpdateBy);

        var command = new CommandDefinition("dbo.API_LCP_SBD_Update", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        var row = await connection.QueryFirstOrDefaultAsync<dynamic>(command);

        int? slOfuid = row?.SoLuongCapPhatOFUID != null ? Convert.ToInt32(row.SoLuongCapPhatOFUID) : null;
        int? slPo = row?.SoLuongPO != null ? Convert.ToInt32(row.SoLuongPO) : null;

        return new LcpMutationResultDto
        {
            Success = true,
            Message = "Cập nhật số lượng Size Breakdown LCP thành công.",
            ISPOID = request.ISPOID,
            SoLuongCapPhatOFUID = slOfuid,
            SoLuongPO = slPo
        };
    }

    public async Task<LcpMutationResultDto> DeleteSbdAsync(string dbName, string target, long? idOrderPoSbd, long? ismidSbd, long? isid, long? ispoid, long? ismid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@Target", target);
        parameters.Add("@idOrderPO_SBD", idOrderPoSbd);
        parameters.Add("@ISMID_SBD", ismidSbd);
        parameters.Add("@ISID", isid);
        parameters.Add("@ISPOID", ispoid);
        parameters.Add("@ISMID", ismid);

        var command = new CommandDefinition("dbo.API_LCP_SBD_Delete", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LcpMutationResultDto
        {
            Success = true,
            Message = $"Xóa Size Breakdown ({target}) thành công.",
            ISID = isid,
            ISPOID = ispoid,
            ISMID = ismid
        };
    }

    // =========================================================================
    // 4. MATERIAL (API_LCP_Material_Select / Insert / Update / Delete)
    // =========================================================================

    public async Task<IEnumerable<LcpMaterialDto>> GetMaterialsAsync(string dbName, long? isid, long? ispoid, long? ismid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@ISID", isid);
        parameters.Add("@ISPOID", ispoid);
        parameters.Add("@ISMID", ismid);

        var command = new CommandDefinition("dbo.API_LCP_Material_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryAsync<LcpMaterialDto>(command);
    }

    public async Task<LcpMutationResultDto> InsertMaterialAsync(LcpMaterialCreateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@ISPOID", request.ISPOID);
        parameters.Add("@ISID", request.ISID);
        parameters.Add("@MCode", request.MCode);
        parameters.Add("@VietnamName", request.VietnamName);
        parameters.Add("@ShellComp", request.ShellComp);
        parameters.Add("@ArtCode", request.ArtCode);
        parameters.Add("@MColor", request.MColor);
        parameters.Add("@MWidth", request.MWidth);
        parameters.Add("@Unit", request.Unit);
        parameters.Add("@Quantity", request.Quantity);
        parameters.Add("@Cons", request.Cons);
        parameters.Add("@Was", request.Was);
        parameters.Add("@TTDM", request.TTDM);
        parameters.Add("@Remark", request.Remark);
        parameters.Add("@RemarkExcel", request.RemarkExcel);
        parameters.Add("@MGroup", request.MGroup);
        parameters.Add("@LOTVAI", request.LOTVAI);
        parameters.Add("@Sorter", request.Sorter);
        parameters.Add("@IsThread", request.IsThread);
        parameters.Add("@SUBMTID", request.SUBMTID);
        parameters.Add("@Status", request.Status);
        parameters.Add("@PID", request.PID);
        parameters.Add("@MaNV", request.MaNV);
        parameters.Add("@CusId", request.CusId);
        parameters.Add("@SoHopDongXuat", request.SoHopDongXuat);
        parameters.Add("@ISMID_Master", request.ISMID_Master);
        parameters.Add("@isRoot", request.IsRoot);
        parameters.Add("@IDExcelDetail", request.IDExcelDetail);
        parameters.Add("@NewISMID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);

        var command = new CommandDefinition("dbo.API_LCP_Material_Insert", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        var newIsmid = parameters.Get<long?>("@NewISMID");
        return new LcpMutationResultDto
        {
            Success = true,
            Message = "Thêm vật tư vào Lệnh Cấp Phát thành công.",
            ISPOID = request.ISPOID,
            ISMID = newIsmid
        };
    }

    public async Task<LcpMutationResultDto> UpdateMaterialAsync(long ismid, LcpMaterialUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@ISMID", ismid);
        parameters.Add("@Quantity", request.Quantity);
        parameters.Add("@Cons", request.Cons);
        parameters.Add("@Was", request.Was);
        parameters.Add("@TTDM", request.TTDM);
        parameters.Add("@LOTVAI", request.LOTVAI);
        parameters.Add("@Remark", request.Remark);
        parameters.Add("@RemarkExcel", request.RemarkExcel);
        parameters.Add("@BoQua", request.BoQua);
        parameters.Add("@Status", request.Status);
        parameters.Add("@SlPhanBo", request.SlPhanBo);
        parameters.Add("@SoPDX", request.SoPDX);
        parameters.Add("@SoBOM", request.SoBOM);
        parameters.Add("@SoLTH", request.SoLTH);
        parameters.Add("@SoToKhai", request.SoToKhai);
        parameters.Add("@SoChungTuKhac", request.SoChungTuKhac);

        var command = new CommandDefinition("dbo.API_LCP_Material_Update", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LcpMutationResultDto
        {
            Success = true,
            Message = "Cập nhật vật tư Lệnh Cấp Phát thành công.",
            ISMID = ismid
        };
    }

    public async Task<LcpMutationResultDto> DeleteMaterialAsync(string dbName, long ismid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@ISMID", ismid);

        var command = new CommandDefinition("dbo.API_LCP_Material_Delete", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LcpMutationResultDto
        {
            Success = true,
            Message = "Xóa vật tư khỏi Lệnh Cấp Phát thành công.",
            ISMID = ismid
        };
    }

    // =========================================================================
    // 5. GHÉP VẬT TƯ (API_LCP_GhepVatTu_Select / Insert / Update / Delete)
    // =========================================================================

    public async Task<IReadOnlyList<Dictionary<string, object?>>> GetGhepVatTuAsync(string dbName, string dbKho, long ismid, string? idvb, bool isTonKH, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@DbKho", dbKho);
        parameters.Add("@ISMID", ismid);
        parameters.Add("@IDVB", idvb);
        parameters.Add("@IsTonKH", isTonKH);

        var command = new CommandDefinition("dbo.API_LCP_GhepVatTu_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        var rows = await connection.QueryAsync<dynamic>(command);
        return DapperResultMapper.ToDictionaryList(rows);
    }

    public async Task<LcpMutationResultDto> InsertGhepVatTuAsync(LcpGhepVatTuCreateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@IsTonKH", request.IsTonKH);
        parameters.Add("@TenCSDL", request.TenCSDL);
        parameters.Add("@ISMID", request.ISMID);
        parameters.Add("@ISID", request.ISID);
        parameters.Add("@NguoiTao", request.NguoiTao);
        parameters.Add("@NhomBanDau", request.NhomBanDau);
        parameters.Add("@MaBanDau", request.MaBanDau);
        parameters.Add("@TenBanDau", request.TenBanDau);
        parameters.Add("@ThanhPhanBanDau", request.ThanhPhanBanDau);
        parameters.Add("@ArtBanDau", request.ArtBanDau);
        parameters.Add("@SizeBanDau", request.SizeBanDau);
        parameters.Add("@MauBanDau", request.MauBanDau);
        parameters.Add("@NhomMoi", request.NhomMoi);
        parameters.Add("@MaMoi", request.MaMoi);
        parameters.Add("@TenMoi", request.TenMoi);
        parameters.Add("@ThanhPhanMoi", request.ThanhPhanMoi);
        parameters.Add("@ArtBanMoi", request.ArtBanMoi);
        parameters.Add("@SizeMoi", request.SizeMoi);
        parameters.Add("@MauMoi", request.MauMoi);
        parameters.Add("@KhoId", request.KhoId);
        parameters.Add("@MaNV", request.MaNV);
        parameters.Add("@SoCT", request.SoCT);
        parameters.Add("@SoCTBanDau", request.SoCTBanDau);
        parameters.Add("@NVBanDau", request.NVBanDau);
        parameters.Add("@PhieuSoanHangId", request.PhieuSoanHangId);
        parameters.Add("@SoHopDong", request.SoHopDong);
        parameters.Add("@CusId", request.CusId);
        parameters.Add("@SoLuongPhanBoVatTu", request.SoLuongPhanBoVatTu);
        parameters.Add("@LoaiDuLieu", request.LoaiDuLieu);
        parameters.Add("@STT", request.STT);
        parameters.Add("@NewGhepMaId", null, dbType: DbType.Int64, direction: ParameterDirection.Output);

        var command = new CommandDefinition("dbo.API_LCP_GhepVatTu_Insert", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        var newGhepMaId = parameters.Get<long?>("@NewGhepMaId");
        return new LcpMutationResultDto
        {
            Success = true,
            Message = "Thêm ghép vật tư thành công.",
            ISMID = request.ISMID,
            GhepMaId = newGhepMaId
        };
    }

    public async Task<LcpMutationResultDto> UpdateGhepVatTuAsync(long ghepMaId, LcpGhepVatTuUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@GhepMaId", ghepMaId);
        parameters.Add("@SoLuongPhanBoVatTu", request.SoLuongPhanBoVatTu);
        parameters.Add("@STT", request.STT);

        var command = new CommandDefinition("dbo.API_LCP_GhepVatTu_Update", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LcpMutationResultDto
        {
            Success = true,
            Message = "Cập nhật ghép vật tư thành công.",
            GhepMaId = ghepMaId
        };
    }

    public async Task<LcpMutationResultDto> DeleteGhepVatTuAsync(string dbName, string dbKho, long? ghepMaId, long? ismid, string? idvb, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@DbKho", dbKho);
        parameters.Add("@GhepMaId", ghepMaId);
        parameters.Add("@ISMID", ismid);
        parameters.Add("@IDVB", idvb);

        var command = new CommandDefinition("dbo.API_LCP_GhepVatTu_Delete", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LcpMutationResultDto
        {
            Success = true,
            Message = "Xóa ghép vật tư thành công.",
            GhepMaId = ghepMaId,
            ISMID = ismid
        };
    }
}

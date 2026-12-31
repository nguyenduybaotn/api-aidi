using System.Data;
using API_AIDI.Data;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Repositories.Interfaces;
using Dapper;

namespace API_AIDI.Repositories.Implementations;

/// <summary>
/// Triển khai Repository tương tác với 17 Stored Procedures phân hệ Lệnh Thu Hồi (API_LTH_*) trên DB Zeus
/// </summary>
public class LthRepository : ILthRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public LthRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // =========================================================================
    // 1. CREATE FROM LCP & MASTER
    // =========================================================================

    public async Task<LthMutationResultDto> CreateFromLcpAsync(LthCreateFromLcpRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@DbKho", request.DbKho);
        parameters.Add("@ISID", request.ISID);
        parameters.Add("@DepID", request.DepID);
        parameters.Add("@CreatedBy", request.CreatedBy);
        parameters.Add("@OutputWarehouse", request.OutputWarehouse);
        parameters.Add("@RContent", request.RContent);
        parameters.Add("@RecallTypeCode", request.RecallTypeCode);
        parameters.Add("@NewRCALID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);
        parameters.Add("@OutRECALLNO", null, dbType: DbType.String, size: 50, direction: ParameterDirection.Output);

        var command = new CommandDefinition("dbo.API_LTH_CreateFromLCP", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        var newRcalid = parameters.Get<long?>("@NewRCALID");
        var outRecallNo = parameters.Get<string?>("@OutRECALLNO");

        return new LthMutationResultDto
        {
            Success = true,
            Message = $"Khởi tạo Lệnh Thu Hồi từ LCP thành công. Số phiếu: {outRecallNo}",
            RCALID = newRcalid,
            RECALLNO = outRecallNo
        };
    }

    public async Task<IEnumerable<LthMasterListItemDto>> GetMasterListAsync(LthFilterRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@Mode", "LIST");
        parameters.Add("@RCALID", request.RCALID);
        parameters.Add("@EID", request.EID);
        parameters.Add("@PYear", request.PYear);
        parameters.Add("@PMonth", request.PMonth);
        parameters.Add("@CUSID", request.CUSID);
        parameters.Add("@FromDate", request.FromDate);
        parameters.Add("@ToDate", request.ToDate);

        var command = new CommandDefinition("dbo.API_LTH_Master_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryAsync<LthMasterListItemDto>(command);
    }

    public async Task<IEnumerable<LthMenuPeriodDto>> GetMenuPeriodsAsync(string dbName, long? eid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@Mode", "MENU");
        parameters.Add("@EID", eid);

        var command = new CommandDefinition("dbo.API_LTH_Master_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryAsync<LthMenuPeriodDto>(command);
    }

    public async Task<int> GetNextNoAsync(string dbName, string isno, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@Mode", "NEXT_NO");
        parameters.Add("@ISNO", isno);

        var command = new CommandDefinition("dbo.API_LTH_Master_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<int>(command);
    }

    public async Task<LthStatusDto?> GetStatusAsync(string dbName, long rcalid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@Mode", "STATUS");
        parameters.Add("@RCALID", rcalid);

        var command = new CommandDefinition("dbo.API_LTH_Master_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<LthStatusDto>(command);
    }

    public async Task<LthMasterDetailDto?> GetDetailAsync(string dbName, long rcalid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@Mode", "DETAIL");
        parameters.Add("@RCALID", rcalid);

        var command = new CommandDefinition("dbo.API_LTH_Master_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<LthMasterDetailDto>(command);
    }

    public async Task<LthMutationResultDto> InsertMasterAsync(LthMasterCreateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@RECALLNO", request.RECALLNO);
        parameters.Add("@FCID", request.FCID);
        parameters.Add("@CUSID", request.CUSID);
        parameters.Add("@SContractNo", request.SContractNo);
        parameters.Add("@RContent", request.RContent);
        parameters.Add("@ProductMonth", request.ProductMonth);
        parameters.Add("@InputWHID", request.InputWHID);
        parameters.Add("@OutputWarehouse", request.OutputWarehouse);
        parameters.Add("@DepID", request.DepID);
        parameters.Add("@IDVanBan", request.IDVanBan);
        parameters.Add("@TinhTrangXetDuyet", request.TinhTrangXetDuyet);
        parameters.Add("@RType", request.RType);
        parameters.Add("@isView", request.IsView);
        parameters.Add("@isStockReceipt", request.IsStockReceipt);
        parameters.Add("@SubContractID", request.SubContractID);
        parameters.Add("@ISID", request.ISID);
        parameters.Add("@ISNO", request.ISNO);
        parameters.Add("@CreatedBy", request.CreatedBy);
        parameters.Add("@TenKho", request.TenKho);
        parameters.Add("@RecallTypeCode", request.RecallTypeCode);
        parameters.Add("@NewRCALID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);
        parameters.Add("@OutRECALLNO", null, dbType: DbType.String, size: 50, direction: ParameterDirection.Output);

        var command = new CommandDefinition("dbo.API_LTH_Master_Insert", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        var newRcalid = parameters.Get<long?>("@NewRCALID");
        var outRecallNo = parameters.Get<string?>("@OutRECALLNO");

        return new LthMutationResultDto
        {
            Success = true,
            Message = $"Tạo mới Lệnh Thu Hồi thành công. Số phiếu: {outRecallNo}",
            RCALID = newRcalid,
            RECALLNO = outRecallNo
        };
    }

    public async Task<LthMutationResultDto> UpdateMasterAsync(long rcalid, LthMasterUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@DbKho", request.DbKho);
        parameters.Add("@Action", request.Action);
        parameters.Add("@RCALID", rcalid);
        parameters.Add("@RContent", request.RContent);
        parameters.Add("@OutputWarehouse", request.OutputWarehouse);
        parameters.Add("@InputWHID", request.InputWHID);
        parameters.Add("@TenKho", request.TenKho);
        parameters.Add("@RecallTypeCode", request.RecallTypeCode);
        parameters.Add("@IDVanBan", request.IDVanBan);
        parameters.Add("@TinhTrangXetDuyet", request.TinhTrangXetDuyet);

        var command = new CommandDefinition("dbo.API_LTH_Master_Update", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LthMutationResultDto
        {
            Success = true,
            Message = $"Cập nhật Lệnh Thu Hồi ({request.Action}) thành công.",
            RCALID = rcalid
        };
    }

    public async Task<LthMutationResultDto> DeleteMasterAsync(string dbName, long rcalid, bool forceDelete = false, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@RCALID", rcalid);
        parameters.Add("@ForceDelete", forceDelete);

        var command = new CommandDefinition("dbo.API_LTH_Master_Delete", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LthMutationResultDto
        {
            Success = true,
            Message = "Xóa Lệnh Thu Hồi thành công.",
            RCALID = rcalid
        };
    }

    // =========================================================================
    // 2. ORDER PO (API_LTH_OrderPO_Select / Insert / Update / Delete)
    // =========================================================================

    public async Task<IEnumerable<LthOrderPoDto>> GetOrderPosAsync(string dbName, long? rcalid, long? rcalposid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@RCALID", rcalid);
        parameters.Add("@RCALPOSID", rcalposid);

        var command = new CommandDefinition("dbo.API_LTH_OrderPO_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryAsync<LthOrderPoDto>(command);
    }

    public async Task<LthMutationResultDto> InsertOrderPoAsync(LthOrderPoCreateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@RCALID", request.RCALID);
        parameters.Add("@Qty", request.Qty);
        parameters.Add("@ODID", request.ODID);
        parameters.Add("@Units", request.Units);
        parameters.Add("@Remark", request.Remark);
        parameters.Add("@StyleNo", request.StyleNo);
        parameters.Add("@PONo", request.PONo);
        parameters.Add("@OFUID", request.OFUID);
        parameters.Add("@NewRCALPOSID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);

        var command = new CommandDefinition("dbo.API_LTH_OrderPO_Insert", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        var newRcalposid = parameters.Get<long?>("@NewRCALPOSID");
        return new LthMutationResultDto
        {
            Success = true,
            Message = "Thêm Order PO vào Lệnh Thu Hồi thành công.",
            RCALID = request.RCALID,
            RCALPOSID = newRcalposid
        };
    }

    public async Task<LthMutationResultDto> UpdateOrderPoAsync(long rcalposid, LthOrderPoUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@RCALPOSID", rcalposid);
        parameters.Add("@Qty", request.Qty);
        parameters.Add("@Units", request.Units);
        parameters.Add("@Remark", request.Remark);
        parameters.Add("@UpdateMaterialQty", request.UpdateMaterialQty);

        var command = new CommandDefinition("dbo.API_LTH_OrderPO_Update", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LthMutationResultDto
        {
            Success = true,
            Message = "Cập nhật Order PO trong Lệnh Thu Hồi thành công.",
            RCALPOSID = rcalposid
        };
    }

    public async Task<LthMutationResultDto> DeleteOrderPoAsync(string dbName, long rcalposid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@RCALPOSID", rcalposid);

        var command = new CommandDefinition("dbo.API_LTH_OrderPO_Delete", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LthMutationResultDto
        {
            Success = true,
            Message = "Xóa Order PO khỏi Lệnh Thu Hồi thành công.",
            RCALPOSID = rcalposid
        };
    }

    // =========================================================================
    // 3. SBD (API_LTH_SBD_Select / Insert / Update / Delete)
    // =========================================================================

    public async Task<IReadOnlyList<Dictionary<string, object?>>> GetSbdAsync(string dbName, string mode, long? rcalid, long? rcalposid, long? rcalposdid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@Mode", mode);
        parameters.Add("@RCALID", rcalid);
        parameters.Add("@RCALPOSID", rcalposid);
        parameters.Add("@RCALPOSDID", rcalposdid);

        var command = new CommandDefinition("dbo.API_LTH_SBD_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        var rows = await connection.QueryAsync<dynamic>(command);
        return DapperResultMapper.ToDictionaryList(rows);
    }

    public async Task<LthMutationResultDto> InsertSbdAsync(LthSbdCreateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@Target", request.Target);
        parameters.Add("@RCALPOSID", request.RCALPOSID);
        parameters.Add("@RCALID", request.RCALID);
        parameters.Add("@ISPOID", request.ISPOID);
        parameters.Add("@idSBD", request.IdSBD);
        parameters.Add("@OFUID", request.OFUID);
        parameters.Add("@SoLuongSize", request.SoLuongSize);
        parameters.Add("@RCALPOSDID", request.RCALPOSDID);
        parameters.Add("@ISMID", request.ISMID);
        parameters.Add("@CreateBy", request.CreateBy);
        parameters.Add("@NewId", null, dbType: DbType.Int64, direction: ParameterDirection.Output);

        var command = new CommandDefinition("dbo.API_LTH_SBD_Insert", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        var newId = parameters.Get<long?>("@NewId");
        return new LthMutationResultDto
        {
            Success = true,
            Message = $"Thêm Size Breakdown LTH ({request.Target}) thành công.",
            RCALID = request.RCALID,
            RCALPOSID = request.RCALPOSID,
            RCALPOSDID = request.RCALPOSDID,
            NewId = newId
        };
    }

    public async Task<LthMutationResultDto> UpdateSbdAsync(LthSbdUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@idRCAL_OrderPO_SBD", request.IdRCAL_OrderPO_SBD);
        parameters.Add("@RCALPOSID", request.RCALPOSID);
        parameters.Add("@OFUID", request.OFUID);
        parameters.Add("@idSBD", request.IdSBD);
        parameters.Add("@SoLuongSize", request.SoLuongSize);
        parameters.Add("@UpdateBy", request.UpdateBy);

        var command = new CommandDefinition("dbo.API_LTH_SBD_Update", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        var row = await connection.QueryFirstOrDefaultAsync<dynamic>(command);

        int? tongThuHoi = row?.SoLuongThuHoi != null ? Convert.ToInt32(row.SoLuongThuHoi) : null;

        return new LthMutationResultDto
        {
            Success = true,
            Message = "Cập nhật số lượng thu hồi theo Size Breakdown thành công.",
            RCALPOSID = request.RCALPOSID,
            SoLuongThuHoi = tongThuHoi
        };
    }

    public async Task<LthMutationResultDto> DeleteSbdAsync(string dbName, string target, long? idRcalOrderPoSbd, long? rcalIsmidOfuid, long? rcalposdid, long? rcalposid, long? rcalid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@Target", target);
        parameters.Add("@idRCAL_OrderPO_SBD", idRcalOrderPoSbd);
        parameters.Add("@RCAL_ISMID_OFUID", rcalIsmidOfuid);
        parameters.Add("@RCALPOSDID", rcalposdid);
        parameters.Add("@RCALPOSID", rcalposid);
        parameters.Add("@RCALID", rcalid);

        var command = new CommandDefinition("dbo.API_LTH_SBD_Delete", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LthMutationResultDto
        {
            Success = true,
            Message = $"Xóa Size Breakdown LTH ({target}) thành công.",
            RCALID = rcalid,
            RCALPOSID = rcalposid,
            RCALPOSDID = rcalposdid
        };
    }

    // =========================================================================
    // 4. MATERIAL (API_LTH_Material_Select / Insert / Update / Delete)
    // =========================================================================

    public async Task<IEnumerable<LthMaterialDto>> GetMaterialsAsync(string dbName, string dbKho, long? rcalposid, long? rcalid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@DbKho", dbKho);
        parameters.Add("@RCALPOSID", rcalposid);
        parameters.Add("@RCALID", rcalid);

        var command = new CommandDefinition("dbo.API_LTH_Material_Select", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        return await connection.QueryAsync<LthMaterialDto>(command);
    }

    public async Task<LthMutationResultDto> InsertMaterialAsync(LthMaterialCreateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@RCALPOSID", request.RCALPOSID);
        parameters.Add("@RCALID", request.RCALID);
        parameters.Add("@SUBMTID", request.SUBMTID);
        parameters.Add("@Cons", request.Cons);
        parameters.Add("@Wastage", request.Wastage);
        parameters.Add("@Qty", request.Qty);
        parameters.Add("@Remarks", request.Remarks);
        parameters.Add("@MTID", request.MTID);
        parameters.Add("@TTDM", request.TTDM);
        parameters.Add("@Remark", request.Remark);
        parameters.Add("@ISPOID", request.ISPOID);
        parameters.Add("@MGroup", request.MGroup);
        parameters.Add("@HQCode", request.HQCode);
        parameters.Add("@VietnamName", request.VietnamName);
        parameters.Add("@ShellComp", request.ShellComp);
        parameters.Add("@ArtCode", request.ArtCode);
        parameters.Add("@MColor", request.MColor);
        parameters.Add("@MWidth", request.MWidth);
        parameters.Add("@Unit", request.Unit);
        parameters.Add("@LOTVAI", request.LOTVAI);
        parameters.Add("@Sorter", request.Sorter);
        parameters.Add("@ISMID", request.ISMID);
        parameters.Add("@GhepMaId", request.GhepMaId);
        parameters.Add("@GhiChu", request.GhiChu);
        parameters.Add("@AutoInsertSBD", request.AutoInsertSBD);
        parameters.Add("@NewRCALPOSDID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);

        var command = new CommandDefinition("dbo.API_LTH_Material_Insert", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        var newRcalposdid = parameters.Get<long?>("@NewRCALPOSDID");
        return new LthMutationResultDto
        {
            Success = true,
            Message = "Thêm vật tư vào Lệnh Thu Hồi thành công.",
            RCALPOSID = request.RCALPOSID,
            RCALPOSDID = newRcalposdid
        };
    }

    public async Task<LthMutationResultDto> UpdateMaterialAsync(long rcalposdid, LthMaterialUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", request.DbName);
        parameters.Add("@RCALPOSDID", rcalposdid);
        parameters.Add("@Qty", request.Qty);
        parameters.Add("@Cons", request.Cons);
        parameters.Add("@Wastage", request.Wastage);
        parameters.Add("@TTDM", request.TTDM);
        parameters.Add("@Remark", request.Remark);
        parameters.Add("@GhiChu", request.GhiChu);

        var command = new CommandDefinition("dbo.API_LTH_Material_Update", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LthMutationResultDto
        {
            Success = true,
            Message = "Cập nhật vật tư Lệnh Thu Hồi thành công.",
            RCALPOSDID = rcalposdid
        };
    }

    public async Task<LthMutationResultDto> DeleteMaterialAsync(string dbName, long rcalposdid, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@DbName", dbName);
        parameters.Add("@RCALPOSDID", rcalposdid);

        var command = new CommandDefinition("dbo.API_LTH_Material_Delete", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);

        return new LthMutationResultDto
        {
            Success = true,
            Message = "Xóa vật tư khỏi Lệnh Thu Hồi thành công.",
            RCALPOSDID = rcalposdid
        };
    }
}

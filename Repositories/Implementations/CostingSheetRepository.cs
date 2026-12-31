using System.Data;
using API_AIDI.Data;
using API_AIDI.DTOs.Common;
using API_AIDI.DTOs.Requests;
using API_AIDI.DTOs.Responses;
using API_AIDI.Repositories.Interfaces;
using Dapper;

namespace API_AIDI.Repositories.Implementations;

/// <summary>
/// Triển khai Repository giao tiếp với 12 Stored Procedures nghiệp vụ Costing Sheet qua Dapper
/// </summary>
public class CostingSheetRepository : ICostingSheetRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CostingSheetRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // 1. API_CostingSheet_GetList
    public async Task<PagedResult<CostingSheetListItemDto>> GetListAsync(CostingSheetFilterRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@PageNumber", request.PageNumber);
        parameters.Add("@PageSize", request.PageSize);
        parameters.Add("@PYear", request.PYear);
        parameters.Add("@PMonth", request.PMonth);
        parameters.Add("@CusID", request.CusID);
        parameters.Add("@StyleNo", request.StyleNo);
        parameters.Add("@PONo", request.PONo);
        parameters.Add("@IDNBC", request.IDNBC);
        parameters.Add("@CSNo", request.CSNo);
        parameters.Add("@TinhTrangXetDuyet", request.TinhTrangXetDuyet);
        parameters.Add("@SalesTeam", request.SalesTeam);
        parameters.Add("@OrderType", request.OrderType);
        parameters.Add("@Type", request.Type);
        parameters.Add("@CreatorEID", request.CreatorEID);
        parameters.Add("@FromDate", request.FromDate);
        parameters.Add("@ToDate", request.ToDate);
        parameters.Add("@SearchKeyword", request.SearchKeyword);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_GetList",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        var rows = (await connection.QueryAsync<dynamic>(command)).ToList();

        if (rows.Count == 0)
        {
            return new PagedResult<CostingSheetListItemDto>
            {
                Items = [],
                TotalCount = 0,
                PageIndex = request.PageNumber,
                PageSize = request.PageSize
            };
        }

        int totalRecords = Convert.ToInt32(rows[0].TotalRecords);
        var items = new List<CostingSheetListItemDto>(rows.Count);

        foreach (var r in rows)
        {
            var dict = (IDictionary<string, object>)r;
            items.Add(new CostingSheetListItemDto
            {
                CSID = Convert.ToInt64(dict["CSID"]),
                CSNo = dict["CSNo"]?.ToString(),
                CusID = dict["CusID"] != null ? Convert.ToInt32(dict["CusID"]) : null,
                CustomerName = dict["CustomerName"]?.ToString(),
                ODID = dict["ODID"] != null ? Convert.ToInt64(dict["ODID"]) : null,
                IDNBC = dict["IDNBC"]?.ToString(),
                StyleNo = dict["StyleNo"]?.ToString(),
                PONo = dict["PONo"]?.ToString(),
                Commodity = dict["Commodity"]?.ToString(),
                ChungLoai = dict["ChungLoai"]?.ToString(),
                ItemID = dict["ItemID"] != null ? Convert.ToInt32(dict["ItemID"]) : null,
                Season = dict["Season"]?.ToString(),
                Unit = dict["Unit"]?.ToString(),
                Quantity = dict["Quantity"] != null ? Convert.ToInt32(dict["Quantity"]) : null,
                ShipQuantity = dict["ShipQuantity"] != null ? Convert.ToInt32(dict["ShipQuantity"]) : null,
                BAL = dict["BAL"] != null ? Convert.ToInt32(dict["BAL"]) : null,
                Delivery = dict["Delivery"] != null ? Convert.ToDateTime(dict["Delivery"]) : null,
                ShipDate = dict["ShipDate"] != null ? Convert.ToDateTime(dict["ShipDate"]) : null,
                CreateDate = dict["CreateDate"] != null ? Convert.ToDateTime(dict["CreateDate"]) : null,
                Creator = dict["Creator"] != null ? Convert.ToInt64(dict["Creator"]) : null,
                SalesTeam = dict["SalesTeam"]?.ToString(),
                DEPID = dict["DEPID"] != null ? Convert.ToInt32(dict["DEPID"]) : null,
                OrderType = dict["OrderType"]?.ToString(),
                Type = dict["Type"]?.ToString(),
                VanBanVersion = dict["VanBanVersion"] != null ? Convert.ToInt32(dict["VanBanVersion"]) : null,
                TinhTrangXetDuyet = dict["TinhTrangXetDuyet"] != null ? Convert.ToInt32(dict["TinhTrangXetDuyet"]) : null,
                TenTinhTrangXetDuyet = dict["TenTinhTrangXetDuyet"]?.ToString(),
                IsApproval = dict["isApproval"] != null ? Convert.ToBoolean(dict["isApproval"]) : null,
                ApprovalDate = dict["ApprovalDate"] != null ? Convert.ToDateTime(dict["ApprovalDate"]) : null,
                Approver = dict["Approver"]?.ToString(),
                CapKy = dict["CapKy"] != null ? Convert.ToInt32(dict["CapKy"]) : null,
                PriceUSDPlane = dict["PriceUSDPlane"] != null ? Convert.ToDecimal(dict["PriceUSDPlane"]) : null,
                PriceUSDActual = dict["PriceUSDActual"] != null ? Convert.ToDecimal(dict["PriceUSDActual"]) : null,
                TyGia = dict["TyGia"] != null ? Convert.ToDouble(dict["TyGia"]) : null,
                LiDoCapNhat = dict["LiDoCapNhat"]?.ToString(),
                Remark = dict["Remark"]?.ToString()
            });
        }

        return new PagedResult<CostingSheetListItemDto>
        {
            Items = items,
            TotalCount = totalRecords,
            PageIndex = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    // 2. API_CostingSheet_GetHeader
    public async Task<CostingSheetHeaderDto?> GetHeaderAsync(long? csid, string? csNo, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@CSID", csid);
        parameters.Add("@CSNo", csNo);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_GetHeader",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<CostingSheetHeaderDto>(command);
    }

    // 3. API_CostingSheet_GetDetails
    public async Task<IEnumerable<CostingSheetDetailDto>> GetDetailsAsync(long? csid, string? csNo, string? mGroup, string? fabricTrim, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@CSID", csid);
        parameters.Add("@CSNo", csNo);
        parameters.Add("@MGroup", mGroup);
        parameters.Add("@FabricTrim", fabricTrim);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_GetDetails",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryAsync<CostingSheetDetailDto>(command);
    }

    // 4. API_CostingSheet_GetFull
    public async Task<CostingSheetFullDto?> GetFullAsync(long? csid, string? csNo, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@CSID", csid);
        parameters.Add("@CSNo", csNo);
        parameters.Add("@ReturnJson", false);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_GetFull",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        using var multi = await connection.QueryMultipleAsync(command);
        var header = await multi.ReadFirstOrDefaultAsync<CostingSheetHeaderDto>();
        if (header == null) return null;

        var materials = await multi.ReadAsync<CostingSheetDetailDto>();
        var otherCosts = await multi.ReadAsync<CostingSheetOtherCostDto>();
        var explanationAttachments = await multi.ReadAsync<CostingSheetExplanationAttachmentDto>();

        return new CostingSheetFullDto
        {
            Header = header,
            Materials = materials,
            OtherCosts = otherCosts,
            ExplanationAttachments = explanationAttachments
        };
    }

    // 5. API_CostingSheet_GetOtherCosts
    public async Task<IEnumerable<CostingSheetOtherCostDto>> GetOtherCostsAsync(long? csid, string? csNo, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@CSID", csid);
        parameters.Add("@CSNo", csNo);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_GetOtherCosts",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryAsync<CostingSheetOtherCostDto>(command);
    }

    // 6. API_CostingSheet_GetVersions
    public async Task<IEnumerable<CostingSheetVersionDto>> GetVersionsAsync(long? csid, string? csNo, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@CSID", csid);
        parameters.Add("@CSNo", csNo);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_GetVersions",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryAsync<CostingSheetVersionDto>(command);
    }

    // 7. API_CostingSheet_GetLogs
    public async Task<IEnumerable<CostingSheetLogDto>> GetLogsAsync(long? csid, string? csNo, int topCount = 100, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@CSID", csid);
        parameters.Add("@CSNo", csNo);
        parameters.Add("@TopCount", topCount);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_GetLogs",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryAsync<CostingSheetLogDto>(command);
    }

    // 8. API_CostingSheet_GetApprovalWorkflow
    public async Task<IEnumerable<CostingSheetApprovalWorkflowDto>> GetApprovalWorkflowAsync(long? csid, string? salesTeam, int? capKy, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@CSID", csid);
        parameters.Add("@SalesTeam", salesTeam);
        parameters.Add("@CapKy", capKy);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_GetApprovalWorkflow",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryAsync<CostingSheetApprovalWorkflowDto>(command);
    }

    // 9. API_CostingSheet_Master (INSERT / UPDATE)
    public async Task<CostingSheetMutationResultDto> MutateMasterAsync(string action, long? csid, CostingSheetMasterRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", action);
        parameters.Add("@CSID", csid, dbType: DbType.Int64, direction: ParameterDirection.InputOutput);
        parameters.Add("@CSNo", request.CSNo, dbType: DbType.String, size: 50, direction: ParameterDirection.InputOutput);
        parameters.Add("@Buyer", request.Buyer);
        parameters.Add("@ODID", request.ODID);
        parameters.Add("@IDNBC", request.IDNBC);
        parameters.Add("@StyleNo", request.StyleNo);
        parameters.Add("@PONo", request.PONo);
        parameters.Add("@Commodity", request.Commodity);
        parameters.Add("@ChungLoai", request.ChungLoai);
        parameters.Add("@Season", request.Season);
        parameters.Add("@Unit", request.Unit);
        parameters.Add("@Quantity", request.Quantity);
        parameters.Add("@ShipQuantity", request.ShipQuantity);
        parameters.Add("@Delivery", request.Delivery);
        parameters.Add("@ShipDate", request.ShipDate);
        parameters.Add("@SalesTeam", request.SalesTeam);
        parameters.Add("@DEPID", request.DEPID);
        parameters.Add("@OrderType", request.OrderType);
        parameters.Add("@Type", request.Type);
        parameters.Add("@CapKy", request.CapKy);
        parameters.Add("@PriceUSDPlane", request.PriceUSDPlane);
        parameters.Add("@PriceUSDActual", request.PriceUSDActual);
        parameters.Add("@TyGia", request.TyGia);
        parameters.Add("@LiDoCapNhat", request.LiDoCapNhat);
        parameters.Add("@Remark", request.Remark);
        parameters.Add("@CSID_Goc", request.CSID_Goc);
        parameters.Add("@isFinalCost", request.IsFinalCost);
        parameters.Add("@UserEID", request.UserEID);
        parameters.Add("@UserName", request.UserName);
        parameters.Add("@UserFullName", request.UserFullName);
        parameters.Add("@ComputerName", request.ComputerName);
        parameters.Add("@TinhTrangXetDuyet", request.TinhTrangXetDuyet);
        parameters.Add("@IDVanBan", request.IDVanBan);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_Master",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        var result = await connection.QueryFirstOrDefaultAsync<CostingSheetMutationResultDto>(command)
               ?? new CostingSheetMutationResultDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };

        if (result.CSID == null || result.CSID == 0)
        {
            result.CSID = parameters.Get<long?>("@CSID");
        }
        if (string.IsNullOrEmpty(result.CSNo))
        {
            result.CSNo = parameters.Get<string?>("@CSNo");
        }

        return result;
    }

    // 9b. API_CostingSheet_Master (DELETE)
    public async Task<CostingSheetMutationResultDto> DeleteMasterAsync(long? csid, string? csNo, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "DELETE");
        parameters.Add("@CSID", csid);
        parameters.Add("@CSNo", csNo);
        parameters.Add("@UserEID", userEid);
        parameters.Add("@UserName", userName);
        parameters.Add("@UserFullName", userFullName);
        parameters.Add("@ComputerName", computerName);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_Master",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<CostingSheetMutationResultDto>(command)
               ?? new CostingSheetMutationResultDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }

    // 10. API_CostingSheet_Details (INSERT / UPDATE)
    public async Task<CostingSheetMutationResultDto> MutateDetailAsync(string action, long? csdid, CostingSheetDetailRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", action);
        parameters.Add("@CSDID", csdid);
        parameters.Add("@CSID", request.CSID);
        parameters.Add("@CSNo", request.CSNo);
        parameters.Add("@MGroup", request.MGroup);
        parameters.Add("@LoaiVatTu", request.LoaiVatTu);
        parameters.Add("@FabricTrim", request.FabricTrim);
        parameters.Add("@HQCode", request.HQCode);
        parameters.Add("@VietnamName", request.VietnamName);
        parameters.Add("@EnglishName", request.EnglishName);
        parameters.Add("@ShellComp", request.ShellComp);
        parameters.Add("@ArtCode", request.ArtCode);
        parameters.Add("@MColor", request.MColor);
        parameters.Add("@MWidth", request.MWidth);
        parameters.Add("@LOTVAI", request.LOTVAI);
        parameters.Add("@Units", request.Units);
        parameters.Add("@NCC", request.NCC);
        parameters.Add("@Remarks", request.Remarks);
        parameters.Add("@PlanCons", request.PlanCons);
        parameters.Add("@PlanWas", request.PlanWas);
        parameters.Add("@PlanUnitPrice", request.PlanUnitPrice);
        parameters.Add("@Cons", request.Cons);
        parameters.Add("@WastagePercent", request.WastagePercent);
        parameters.Add("@UnitPrice", request.UnitPrice);
        parameters.Add("@TTDM", request.TTDM);
        parameters.Add("@OtherCost", request.OtherCost);
        parameters.Add("@NPLVN", request.NPLVN);
        parameters.Add("@NK", request.NK);
        parameters.Add("@TK", request.TK);
        parameters.Add("@TyGia", request.TyGia);
        parameters.Add("@ThueNhapKhau", request.ThueNhapKhau);
        parameters.Add("@isGopDong", request.IsGopDong);
        parameters.Add("@Sort", request.Sort);
        parameters.Add("@UserEID", request.UserEID);
        parameters.Add("@UserName", request.UserName);
        parameters.Add("@UserFullName", request.UserFullName);
        parameters.Add("@ComputerName", request.ComputerName);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_Details",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<CostingSheetMutationResultDto>(command)
               ?? new CostingSheetMutationResultDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }

    // 10b. API_CostingSheet_Details (DELETE / BATCH DELETE)
    public async Task<CostingSheetMutationResultDto> DeleteDetailAsync(long? csdid, string? csdidList, long? csid, string? csNo, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "DELETE");
        parameters.Add("@CSDID", csdid);
        parameters.Add("@CSDID_List", csdidList);
        parameters.Add("@CSID", csid);
        parameters.Add("@CSNo", csNo);
        parameters.Add("@UserEID", userEid);
        parameters.Add("@UserName", userName);
        parameters.Add("@UserFullName", userFullName);
        parameters.Add("@ComputerName", computerName);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_Details",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<CostingSheetMutationResultDto>(command)
               ?? new CostingSheetMutationResultDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }

    // 10c. API_CostingSheet_Details (UPDATE_ACTUAL_FROM_PLAN)
    public async Task<CostingSheetMutationResultDto> UpdateActualFromPlanAsync(long csid, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "UPDATE_ACTUAL_FROM_PLAN");
        parameters.Add("@CSID", csid);
        parameters.Add("@UserEID", userEid);
        parameters.Add("@UserName", userName);
        parameters.Add("@UserFullName", userFullName);
        parameters.Add("@ComputerName", computerName);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_Details",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<CostingSheetMutationResultDto>(command)
               ?? new CostingSheetMutationResultDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }

    // 11. API_CostingSheet_OtherCost (INSERT / UPDATE)
    public async Task<CostingSheetMutationResultDto> MutateOtherCostAsync(string action, long? csotid, CostingSheetOtherCostRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", action);
        parameters.Add("@CSOTID", csotid);
        parameters.Add("@CSID", request.CSID);
        parameters.Add("@CSNo", request.CSNo);
        parameters.Add("@CSGID", request.CSGID);
        parameters.Add("@Description", request.Description);
        parameters.Add("@STT", request.STT);
        parameters.Add("@STT_Text", request.STT_Text);
        parameters.Add("@PlanPercent", request.PlanPercent);
        parameters.Add("@PlanValue", request.PlanValue);
        parameters.Add("@ActualPercent", request.ActualPercent);
        parameters.Add("@Value", request.Value);
        parameters.Add("@CongThuc", request.CongThuc);
        parameters.Add("@ThuTuTinh", request.ThuTuTinh);
        parameters.Add("@Remark", request.Remark);
        parameters.Add("@DEPID", request.DEPID);
        parameters.Add("@UserEID", request.UserEID);
        parameters.Add("@UserName", request.UserName);
        parameters.Add("@UserFullName", request.UserFullName);
        parameters.Add("@ComputerName", request.ComputerName);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_OtherCost",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<CostingSheetMutationResultDto>(command)
               ?? new CostingSheetMutationResultDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }

    // 11b. API_CostingSheet_OtherCost (DELETE)
    public async Task<CostingSheetMutationResultDto> DeleteOtherCostAsync(long csotid, long? userEid, string? userName, string? userFullName, string? computerName, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "DELETE");
        parameters.Add("@CSOTID", csotid);
        parameters.Add("@UserEID", userEid);
        parameters.Add("@UserName", userName);
        parameters.Add("@UserFullName", userFullName);
        parameters.Add("@ComputerName", computerName);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_OtherCost",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<CostingSheetMutationResultDto>(command)
               ?? new CostingSheetMutationResultDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }

    // 12. API_CostingSheet_Log (INSERT)
    public async Task<CostingSheetMutationResultDto> InsertLogAsync(CostingSheetLogCreateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "INSERT");
        parameters.Add("@CSID", request.CSID);
        parameters.Add("@CSNo", request.CSNo);
        parameters.Add("@CSDID", request.CSDID);
        parameters.Add("@TableName", request.TableName);
        parameters.Add("@ActionType", request.ActionType);
        parameters.Add("@ActionName", request.ActionName);
        parameters.Add("@ItemCode", request.ItemCode);
        parameters.Add("@ItemName", request.ItemName);
        parameters.Add("@FieldName", request.FieldName);
        parameters.Add("@OldValue", request.OldValue);
        parameters.Add("@NewValue", request.NewValue);
        parameters.Add("@LogContent", request.LogContent);
        parameters.Add("@UserEID", request.UserEID);
        parameters.Add("@UserName", request.UserName);
        parameters.Add("@UserFullName", request.UserFullName);
        parameters.Add("@ComputerName", request.ComputerName);
        parameters.Add("@IPAddress", request.IPAddress);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_Log",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<CostingSheetMutationResultDto>(command)
               ?? new CostingSheetMutationResultDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }

    // 13. API_CostingSheet_CapNhat_DoiLoai
    public async Task<CostingSheetMutationResultDto> DoiLoaiAsync(long? csid, CostingSheetDoiLoaiRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@CSID", csid, dbType: DbType.Int64, direction: ParameterDirection.InputOutput);
        parameters.Add("@CSNo", request.CSNo);
        parameters.Add("@TargetType", request.TargetType);
        parameters.Add("@CSNONew", request.CSNONew, dbType: DbType.String, size: 50, direction: ParameterDirection.InputOutput);
        parameters.Add("@SnapshotCSID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);
        parameters.Add("@UserEID", request.UserEID);
        parameters.Add("@UserName", request.UserName);
        parameters.Add("@UserFullName", request.UserFullName);
        parameters.Add("@ComputerName", request.ComputerName);
        parameters.Add("@IPAddress", request.IPAddress);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_CapNhat_DoiLoai",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        var result = await connection.QueryFirstOrDefaultAsync<CostingSheetMutationResultDto>(command)
               ?? new CostingSheetMutationResultDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };

        if (result.CSID == null || result.CSID == 0)
        {
            result.CSID = parameters.Get<long?>("@CSID");
        }
        if (string.IsNullOrEmpty(result.CSNoNew))
        {
            result.CSNoNew = parameters.Get<string?>("@CSNONew");
        }
        if (result.SnapshotCSID == null)
        {
            result.SnapshotCSID = parameters.Get<long?>("@SnapshotCSID");
        }

        return result;
    }

    // 14. API_CostingSheet_CapNhat_TangVersion
    public async Task<CostingSheetMutationResultDto> TangVersionAsync(long? csid, CostingSheetTangVersionRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@CSID", csid, dbType: DbType.Int64, direction: ParameterDirection.InputOutput);
        parameters.Add("@CSNo", request.CSNo);
        parameters.Add("@LiDoCapNhat", request.LiDoCapNhat);
        parameters.Add("@CSNONew", request.CSNONew, dbType: DbType.String, size: 50, direction: ParameterDirection.InputOutput);
        parameters.Add("@NewVersion", null, dbType: DbType.Int32, direction: ParameterDirection.Output);
        parameters.Add("@SnapshotCSID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);
        parameters.Add("@UserEID", request.UserEID);
        parameters.Add("@UserName", request.UserName);
        parameters.Add("@UserFullName", request.UserFullName);
        parameters.Add("@ComputerName", request.ComputerName);
        parameters.Add("@IPAddress", request.IPAddress);

        var command = new CommandDefinition(
            commandText: "dbo.API_CostingSheet_CapNhat_TangVersion",
            parameters: parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        var result = await connection.QueryFirstOrDefaultAsync<CostingSheetMutationResultDto>(command)
               ?? new CostingSheetMutationResultDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };

        if (result.CSID == null || result.CSID == 0)
        {
            result.CSID = parameters.Get<long?>("@CSID");
        }
        if (string.IsNullOrEmpty(result.CSNoNew))
        {
            result.CSNoNew = parameters.Get<string?>("@CSNONew");
        }
        if (result.NewVersion == null)
        {
            result.NewVersion = parameters.Get<int?>("@NewVersion");
        }
        if (result.SnapshotCSID == null)
        {
            result.SnapshotCSID = parameters.Get<long?>("@SnapshotCSID");
        }

        return result;
    }

    // 15. API_CostingSheet_Explanation (Danh mục loại giải trình)
    public async Task<IEnumerable<CostingSheetExplanationDto>> GetExplanationsAsync(int? id, bool includeInactive, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "SELECT");
        parameters.Add("@Id", id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
        parameters.Add("@IncludeInactive", includeInactive);

        return await connection.QueryAsync<CostingSheetExplanationDto>(new CommandDefinition(
            "dbo.API_CostingSheet_Explanation", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));
    }

    public async Task<CostingSheetExplanationDto?> GetExplanationByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "GET_BY_ID");
        parameters.Add("@Id", id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);

        var row = await connection.QueryFirstOrDefaultAsync<dynamic>(new CommandDefinition(
            "dbo.API_CostingSheet_Explanation", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));
        if (row == null) return null;

        var dict = (IDictionary<string, object>)row;
        if (dict.ContainsKey("Success") && Convert.ToInt32(dict["Success"]) == 0) return null;

        return new CostingSheetExplanationDto
        {
            Id = Convert.ToInt32(dict["Id"]),
            LoaiGiaiTrinh = dict["LoaiGiaiTrinh"]?.ToString() ?? string.Empty,
            IsActive = dict.TryGetValue("isActive", out var act) && act != null && Convert.ToBoolean(act),
            GhiChu = dict.TryGetValue("GhiChu", out var gc) ? gc?.ToString() : null
        };
    }

    public async Task<CostingSheetExplanationMutationDto> MutateExplanationAsync(string action, int? id, CostingSheetExplanationRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", action);
        parameters.Add("@Id", id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
        parameters.Add("@LoaiGiaiTrinh", request.LoaiGiaiTrinh);
        parameters.Add("@isActive", request.IsActive);
        parameters.Add("@GhiChu", request.GhiChu);

        var result = await connection.QueryFirstOrDefaultAsync<CostingSheetExplanationMutationDto>(new CommandDefinition(
            "dbo.API_CostingSheet_Explanation", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        )) ?? new CostingSheetExplanationMutationDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };

        if (result.Id == null || result.Id == 0)
            result.Id = parameters.Get<int?>("@Id");

        return result;
    }

    public async Task<CostingSheetExplanationMutationDto> DeleteExplanationAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "DELETE");
        parameters.Add("@Id", id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);

        return await connection.QueryFirstOrDefaultAsync<CostingSheetExplanationMutationDto>(new CommandDefinition(
            "dbo.API_CostingSheet_Explanation", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        )) ?? new CostingSheetExplanationMutationDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }

    public async Task<CostingSheetExplanationMutationDto> ToggleExplanationActiveAsync(int id, bool? isActive, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "TOGGLE_ACTIVE");
        parameters.Add("@Id", id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
        parameters.Add("@isActive", isActive);

        return await connection.QueryFirstOrDefaultAsync<CostingSheetExplanationMutationDto>(new CommandDefinition(
            "dbo.API_CostingSheet_Explanation", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        )) ?? new CostingSheetExplanationMutationDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }

    // 16. API_CostingSheet_ExplanationAttachment (Giải trình & file đính kèm)
    public async Task<IEnumerable<CostingSheetExplanationAttachmentDto>> GetExplanationAttachmentsAsync(long? csid, string? csNo, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "SELECT");
        parameters.Add("@ID", null, dbType: DbType.Int64, direction: ParameterDirection.InputOutput);
        parameters.Add("@CSID", csid);
        parameters.Add("@CSNo", csNo);

        return await connection.QueryAsync<CostingSheetExplanationAttachmentDto>(new CommandDefinition(
            "dbo.API_CostingSheet_ExplanationAttachment", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));
    }

    public async Task<IEnumerable<CostingSheetExplanationAttachmentDto>> GetExplanationAttachmentsByIdVanBanAsync(string idVanBan, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "GET_BY_IDVANBAN");
        parameters.Add("@ID", null, dbType: DbType.Int64, direction: ParameterDirection.InputOutput);
        parameters.Add("@IDVanBan", idVanBan);

        return await connection.QueryAsync<CostingSheetExplanationAttachmentDto>(new CommandDefinition(
            "dbo.API_CostingSheet_ExplanationAttachment", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));
    }

    public async Task<CostingSheetExplanationAttachmentDto?> GetExplanationAttachmentByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "GET_BY_ID");
        parameters.Add("@ID", id, dbType: DbType.Int64, direction: ParameterDirection.InputOutput);

        var row = await connection.QueryFirstOrDefaultAsync<dynamic>(new CommandDefinition(
            "dbo.API_CostingSheet_ExplanationAttachment", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));
        if (row == null) return null;
        var dict = (IDictionary<string, object>)row;
        if (dict.ContainsKey("Success") && Convert.ToInt32(dict["Success"]) == 0) return null;

        return await connection.QueryFirstOrDefaultAsync<CostingSheetExplanationAttachmentDto>(new CommandDefinition(
            "dbo.API_CostingSheet_ExplanationAttachment", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));
    }

    public async Task<CostingSheetExplanationBinaryDto?> GetExplanationAttachmentBinaryAsync(long id, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "GET_BINARY");
        parameters.Add("@ID", id, dbType: DbType.Int64, direction: ParameterDirection.InputOutput);

        var row = await connection.QueryFirstOrDefaultAsync<dynamic>(new CommandDefinition(
            "dbo.API_CostingSheet_ExplanationAttachment", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));
        if (row == null) return null;
        var dict = (IDictionary<string, object>)row;
        if (dict.ContainsKey("Success") && Convert.ToInt32(dict["Success"]) == 0) return null;

        return await connection.QueryFirstOrDefaultAsync<CostingSheetExplanationBinaryDto>(new CommandDefinition(
            "dbo.API_CostingSheet_ExplanationAttachment", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));
    }

    public async Task<CostingSheetAttachmentMutationDto> MutateExplanationAttachmentAsync(string action, long? id, CostingSheetExplanationAttachmentRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", action);
        parameters.Add("@ID", id, dbType: DbType.Int64, direction: ParameterDirection.InputOutput);
        parameters.Add("@CSID", request.CSID);
        parameters.Add("@CSNo", request.CSNo);
        parameters.Add("@IDVanBan", request.IDVanBan);
        parameters.Add("@ExplanationID", request.ExplanationID);
        parameters.Add("@LoaiGiaiTrinh", request.LoaiGiaiTrinh);
        parameters.Add("@LyDoGiaiTrinh", request.LyDoGiaiTrinh);
        parameters.Add("@TenFile", request.TenFile);
        parameters.Add("@LoaiFile", request.LoaiFile);
        parameters.Add("@DungLuong", request.DungLuong);
        parameters.Add("@NoiDung", request.NoiDung, dbType: DbType.Binary);
        parameters.Add("@ClearFile", request.ClearFile);
        parameters.Add("@ServerPath", request.ServerPath);
        parameters.Add("@IdDinhKemFile", request.IdDinhKemFile);
        parameters.Add("@UserEID", request.UserEID);
        parameters.Add("@UserName", request.UserName);
        parameters.Add("@UserFullName", request.UserFullName);
        parameters.Add("@ComputerName", request.ComputerName);
        parameters.Add("@IPAddress", request.IPAddress);

        var result = await connection.QueryFirstOrDefaultAsync<CostingSheetAttachmentMutationDto>(new CommandDefinition(
            "dbo.API_CostingSheet_ExplanationAttachment", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        )) ?? new CostingSheetAttachmentMutationDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };

        if (result.ID == null || result.ID == 0)
            result.ID = parameters.Get<long?>("@ID");

        return result;
    }

    public async Task<CostingSheetAttachmentMutationDto> DeleteExplanationAttachmentAsync(long id, long? userEid, string? userName, string? userFullName, string? computerName, string? ipAddress, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "DELETE");
        parameters.Add("@ID", id, dbType: DbType.Int64, direction: ParameterDirection.InputOutput);
        parameters.Add("@UserEID", userEid);
        parameters.Add("@UserName", userName);
        parameters.Add("@UserFullName", userFullName);
        parameters.Add("@ComputerName", computerName);
        parameters.Add("@IPAddress", ipAddress);

        return await connection.QueryFirstOrDefaultAsync<CostingSheetAttachmentMutationDto>(new CommandDefinition(
            "dbo.API_CostingSheet_ExplanationAttachment", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        )) ?? new CostingSheetAttachmentMutationDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };
    }

    public async Task<CostingSheetValidateApprovalResultDto> ValidateExplanationApprovalAsync(long? csid, string? csNo, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "VALIDATE_APPROVAL");
        parameters.Add("@ID", null, dbType: DbType.Int64, direction: ParameterDirection.InputOutput);
        parameters.Add("@CSID", csid);
        parameters.Add("@CSNo", csNo);

        using var multi = await connection.QueryMultipleAsync(new CommandDefinition(
            "dbo.API_CostingSheet_ExplanationAttachment", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        var result = await multi.ReadFirstOrDefaultAsync<CostingSheetValidateApprovalResultDto>()
                     ?? new CostingSheetValidateApprovalResultDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };

        if (!multi.IsConsumed)
        {
            result.MissingItems = (await multi.ReadAsync<CostingSheetMissingExplanationDto>()).ToList();
        }
        return result;
    }

    public async Task<CostingSheetSyncEOfficeResultDto> SyncExplanationEOfficeAsync(CostingSheetSyncEOfficeRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Action", "SYNC_EOFFICE");
        parameters.Add("@ID", null, dbType: DbType.Int64, direction: ParameterDirection.InputOutput);
        parameters.Add("@CSID", request.CSID);
        parameters.Add("@CSNo", request.CSNo);
        parameters.Add("@IDVanBan", request.IDVanBan);
        parameters.Add("@UserEID", request.UserEID);
        parameters.Add("@UserName", request.UserName);
        parameters.Add("@UserFullName", request.UserFullName);
        parameters.Add("@ComputerName", request.ComputerName);
        parameters.Add("@IPAddress", request.IPAddress);

        using var multi = await connection.QueryMultipleAsync(new CommandDefinition(
            "dbo.API_CostingSheet_ExplanationAttachment", parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        var result = await multi.ReadFirstOrDefaultAsync<CostingSheetSyncEOfficeResultDto>()
                     ?? new CostingSheetSyncEOfficeResultDto { Success = 0, StatusCode = 500, Message = "Không nhận được phản hồi từ cơ sở dữ liệu." };

        if (!multi.IsConsumed)
        {
            result.Items = (await multi.ReadAsync<CostingSheetSyncEOfficeItemDto>()).ToList();
        }
        return result;
    }
}

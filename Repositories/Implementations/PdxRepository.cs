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
/// Triển khai Repository đồng bộ cho toàn bộ 25 Stored Procedure API_PDX_* qua Dapper
/// </summary>
public class PdxRepository : IPdxRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = null };
    private readonly IDbConnectionFactory _connectionFactory;

    public PdxRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    #region Private Helpers

    private static string SerializeJson<T>(T data) => JsonSerializer.Serialize(data, JsonOptions);

    private static void AddMasterCommonParameters(DynamicParameters p, PdxMasterCommonFields req, bool includeToleranceAlias)
    {
        p.Add("@DeptCode", req.DeptCode);
        p.Add("@DatabaseName", req.DatabaseName);
        p.Add("@BookNO", req.BookNO);
        p.Add("@ImportContractNo", req.ImportContractNo);
        p.Add("@ExportContractNo", req.ExportContractNo);
        p.Add("@ExportContractText", req.ExportContractText);
        p.Add("@PaymentTerm", req.PaymentTerm);
        if (includeToleranceAlias)
        {
            p.Add("@Tolerance", req.Tolerance);
            p.Add("@PrefixDungSai", req.PrefixDungSai);
        }
        else
        {
            p.Add("@PrefixDungSai", req.PrefixDungSai ?? req.Tolerance);
        }
        p.Add("@GiaTriDungSai", req.GiaTriDungSai);
        p.Add("@DungSaiId", req.DungSaiId);
        p.Add("@Original", req.Original);
        p.Add("@BillTo", req.BillTo);
        p.Add("@BillToContact", req.BillToContact);
        p.Add("@SuplierAsign", req.SuplierAsign);
        p.Add("@ShipDate", req.ShipDate, dbType: DbType.Date);
        p.Add("@PrefixShipDate", req.PrefixShipDate);
        p.Add("@PartialShipment", req.PartialShipment);
        p.Add("@ShipMode", req.ShipMode);
        p.Add("@ShippingMark", req.ShippingMark);
        p.Add("@DocumentNo", req.DocumentNo);
        p.Add("@OtherCondition", req.OtherCondition);
        p.Add("@IDVanBan", req.IDVanBan);
        p.Add("@Reason", req.Reason);
        p.Add("@BMType", req.BMType);
        p.Add("@TenDonVi", req.TenDonVi);
        p.Add("@TenNCC", req.TenNCC);
        p.Add("@DiaChiNCC", req.DiaChiNCC);
        p.Add("@PhoneNCC", req.PhoneNCC);
        p.Add("@FaxNCC", req.FaxNCC);
        p.Add("@MaSoThueNCC", req.MaSoThueNCC);
        p.Add("@NguoiDaiDienNCC", req.NguoiDaiDienNCC);
        p.Add("@LienHeNCC", req.LienHeNCC);
        p.Add("@GhiChu", req.GhiChu);
        p.Add("@NgayDuKienXuatHang", req.NgayDuKienXuatHang);
        p.Add("@XuatTungPhan", req.XuatTungPhan);
        p.Add("@PortId", req.PortId);
        p.Add("@NgayHinhThucThanhToan", req.NgayHinhThucThanhToan);
        p.Add("@SampleOfBulkFabric", req.SampleOfBulkFabric);
        p.Add("@BulkTestReport", req.BulkTestReport);
        p.Add("@ShadeCard", req.ShadeCard);
        p.Add("@DeliveryTerms", req.DeliveryTerms);
        p.Add("@ThoiGianChuyenXNK", req.ThoiGianChuyenXNK);
        p.Add("@TinhTrangNhapHang", req.TinhTrangNhapHang);
    }

    private static void AddDetailParameters(DynamicParameters p, PdxDetailItemRequest d, bool includeMbdid)
    {
        if (includeMbdid) p.Add("@MBDID", d.MBDID);
        p.Add("@ODID", d.ODID);
        p.Add("@Qty", d.Qty);
        p.Add("@BookingPrice", d.BookingPrice);
        p.Add("@Units", d.Units);
        p.Add("@BookCons", d.BookCons);
        p.Add("@TenTiengViet", d.TenTiengViet);
        p.Add("@TenTiengAnh", d.TenTiengAnh);
        p.Add("@MaVatTu", d.MaVatTu);
        p.Add("@HSCode", d.HSCode);
        p.Add("@ThanhPhan", d.ThanhPhan);
        p.Add("@ArtCode", d.ArtCode);
        p.Add("@LotVai", d.LotVai);
        p.Add("@Mau", d.Mau);
        p.Add("@Kho", d.Kho);
        p.Add("@GhiChu", d.GhiChu);
        p.Add("@PONo", d.PONo);
        p.Add("@MaHang", d.MaHang);
        p.Add("@IDBangCanDoi", d.IDBangCanDoi);
        p.Add("@LoaiVatTu", d.LoaiVatTu);
        p.Add("@MGroup", d.MGroup);
        p.Add("@DonGiaVND", d.DonGiaVND);
        p.Add("@NgayGiaoHang", d.NgayGiaoHang, dbType: DbType.Date);
        p.Add("@KieuDet", d.KieuDet);
        p.Add("@PhanLuong", d.PhanLuong);
        p.Add("@NguoiPhanLuong", d.NguoiPhanLuong);
        p.Add("@NgayPhanLuong", d.NgayPhanLuong);
        p.Add("@EIDPhanLuong", d.EIDPhanLuong);
        p.Add("@TrongLuong", d.TrongLuong);
    }

    private static T? GetVal<T>(IDictionary<string, object> dict, string key, Func<object, T> converter)
    {
        if (!dict.TryGetValue(key, out var val) || val == null || val == DBNull.Value) return default;
        return converter(val);
    }

    private static string? GetStr(IDictionary<string, object> dict, string key)
        => dict.TryGetValue(key, out var val) && val != null && val != DBNull.Value ? val.ToString() : null;

    private static PdxListItemDto MapListItem(IDictionary<string, object> d) => new()
    {
        MBID = GetVal(d, "MBID", Convert.ToInt64),
        BookNO = GetStr(d, "BookNO") ?? string.Empty,
        DateCreated = GetVal(d, "DateCreated", Convert.ToDateTime),
        CreatedBy = GetVal(d, "CreatedBy", v => (long?)Convert.ToInt64(v)),
        TenNguoiTao = GetStr(d, "TenNguoiTao"),
        DEPID = GetVal(d, "DEPID", v => (int?)Convert.ToInt32(v)),
        TenDonVi = GetStr(d, "TenDonVi"),
        SupID = GetVal(d, "SupID", v => (long?)Convert.ToInt64(v)),
        TenNCC = GetStr(d, "TenNCC"),
        CUSID = GetVal(d, "CUSID", v => (int?)Convert.ToInt32(v)),
        ContractID = GetVal(d, "ContractID", v => (int?)Convert.ToInt32(v)),
        ImportContractNo = GetStr(d, "ImportContractNo"),
        ExportContractNo = GetStr(d, "ExportContractNo"),
        ContractNo = GetStr(d, "ContractNo"),
        ExportContractText = GetStr(d, "ExportContractText"),
        BMType = GetStr(d, "BMType"),
        Currency = GetStr(d, "Currency"),
        PaymentTerm = GetStr(d, "PaymentTerm"),
        DeliveryTerms = GetStr(d, "DeliveryTerms"),
        Original = GetStr(d, "Original"),
        DocumentNo = GetStr(d, "DocumentNo"),
        ShipMode = GetStr(d, "ShipMode"),
        ShipDate = GetVal(d, "ShipDate", v => (DateTime?)Convert.ToDateTime(v)),
        PrefixShipDate = GetStr(d, "PrefixShipDate"),
        PrefixDungSai = GetStr(d, "PrefixDungSai"),
        GiaTriDungSai = GetVal(d, "GiaTriDungSai", v => (double?)Convert.ToDouble(v)),
        Status = GetVal(d, "Status", v => (int?)Convert.ToInt32(v)),
        TinhTrangXetDuyet = GetVal(d, "TinhTrangXetDuyet", v => (int?)Convert.ToInt32(v)),
        TinhTrangHD = GetVal(d, "TinhTrangHD", v => (int?)Convert.ToInt32(v)),
        TinhTrangNhapHang = GetStr(d, "TinhTrangNhapHang"),
        NgayDuKienXuatHang = GetVal(d, "NgayDuKienXuatHang", v => (DateTime?)Convert.ToDateTime(v)),
        ThoiHanThanhToan = GetVal(d, "ThoiHanThanhToan", v => (int?)Convert.ToInt32(v)),
        XuatTungPhan = GetVal(d, "XuatTungPhan", v => (bool?)Convert.ToBoolean(v)),
        IDVanBan = GetStr(d, "IDVanBan"),
        Version = GetVal(d, "Version", v => (int?)Convert.ToInt32(v)),
        Reason = GetStr(d, "Reason"),
        LamTronSoLuong = GetVal(d, "LamTronSoLuong", v => (int?)Convert.ToInt32(v)),
        LamTronDonGia = GetVal(d, "LamTronDonGia", v => (int?)Convert.ToInt32(v)),
        LamTronThanhTien = GetVal(d, "LamTronThanhTien", v => (int?)Convert.ToInt32(v)),
        GhiChu = GetStr(d, "GhiChu"),
        DatabaseName = GetStr(d, "DatabaseName"),
        DepartmentCode = GetStr(d, "DepartmentCode"),
        StatusText = GetStr(d, "StatusText"),
        TotalItems = GetVal(d, "TotalItems", v => (int?)Convert.ToInt32(v)),
        TotalQty = GetVal(d, "TotalQty", v => (double?)Convert.ToDouble(v)),
        TotalAmountUSD = GetVal(d, "TotalAmountUSD", v => (decimal?)Convert.ToDecimal(v)),
        TotalAmountVND = GetVal(d, "TotalAmountVND", v => (decimal?)Convert.ToDecimal(v))
    };

    private sealed class PdxMasterSelectRow : PdxHeaderDto
    {
        public int TotalRecords { get; set; }
    }

    #endregion

    #region 1. Nhóm Tổng hợp (5 proc gốc)

    public async Task<PagedResult<PdxListItemDto>> GetListAsync(PdxFilterRequest filter, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", filter.DeptCode);
        p.Add("@DatabaseName", filter.DatabaseName);
        p.Add("@Keyword", filter.Keyword);
        p.Add("@FromDate", filter.FromDate, dbType: DbType.Date);
        p.Add("@ToDate", filter.ToDate, dbType: DbType.Date);
        p.Add("@SupID", filter.SupID);
        p.Add("@CUSID", filter.CUSID);
        p.Add("@Status", filter.Status);
        p.Add("@CreatedBy", filter.CreatedBy);
        p.Add("@PageIndex", filter.PageIndex);
        p.Add("@PageSize", filter.PageSize);
        p.Add("@BMType", filter.BMType);
        p.Add("@TinhTrangHD", filter.TinhTrangHD);

        var rows = (await connection.QueryAsync<dynamic>(new CommandDefinition(
            "dbo.API_PDX_GetList_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ))).ToList();

        if (rows.Count == 0)
        {
            return new PagedResult<PdxListItemDto> { Items = [], TotalCount = 0, PageIndex = filter.PageIndex, PageSize = filter.PageSize };
        }

        var firstDict = (IDictionary<string, object>)rows[0];
        int totalRecords = GetVal(firstDict, "TotalRecords", Convert.ToInt32);
        var items = rows.Select(r => MapListItem((IDictionary<string, object>)r)).ToList();

        return new PagedResult<PdxListItemDto>
        {
            Items = items,
            TotalCount = totalRecords,
            PageIndex = filter.PageIndex,
            PageSize = filter.PageSize
        };
    }

    public async Task<PdxFullDto?> GetDetailAsync(long? mbid, string? bookNo, string deptCode = "V11", string? databaseName = null, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", deptCode);
        p.Add("@DatabaseName", databaseName);
        p.Add("@MBID", mbid);
        p.Add("@BookNO", bookNo);

        using var multi = await connection.QueryMultipleAsync(new CommandDefinition(
            "dbo.API_PDX_GetDetail_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        var header = await multi.ReadFirstOrDefaultAsync<PdxHeaderDto>();
        if (header == null) return null;

        var details = (await multi.ReadAsync<PdxDetailItemDto>()).ToList();
        var versions = (await multi.ReadAsync<PdxVersionDto>()).ToList();
        var masterVersionDetails = (await multi.ReadAsync<PdxMasterVersionDetailDto>()).ToList();
        var detailsVersions = (await multi.ReadAsync<PdxDetailsVersionDto>()).ToList();

        return new PdxFullDto
        {
            Header = header,
            Details = details,
            Versions = versions,
            MasterVersionDetails = masterVersionDetails,
            DetailsVersions = detailsVersions
        };
    }

    public async Task<PdxMutationResultDto> InsertAsync(PdxCreateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        AddMasterCommonParameters(p, request, includeToleranceAlias: true);
        p.Add("@DEPID", request.DEPID);
        p.Add("@SupID", request.SupID);
        p.Add("@CUSID", request.CUSID);
        p.Add("@ContractID", request.ContractID);
        p.Add("@ContractNo", request.ContractNo);
        p.Add("@Currency", request.Currency);
        p.Add("@ThoiHanThanhToan", request.ThoiHanThanhToan);
        p.Add("@CreatedBy", request.CreatedBy);
        p.Add("@TenNguoiTao", request.TenNguoiTao);
        p.Add("@DateCreated", request.DateCreated);
        p.Add("@SupCode", request.SupCode);
        p.Add("@CusCode", request.CusCode);
        p.Add("@Status", request.Status);
        p.Add("@TinhTrangXetDuyet", request.TinhTrangXetDuyet);
        p.Add("@Version", request.Version);
        p.Add("@TinhTrangHD", request.TinhTrangHD);
        p.Add("@LamTronSoLuong", request.LamTronSoLuong);
        p.Add("@LamTronDonGia", request.LamTronDonGia);
        p.Add("@LamTronThanhTien", request.LamTronThanhTien);
        p.Add("@DetailsJson", SerializeJson(request.Details));
        p.Add("@NewMBID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);
        p.Add("@GeneratedBookNO", null, dbType: DbType.String, size: 50, direction: ParameterDirection.Output);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_Insert_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        var newMbid = p.Get<long?>("@NewMBID");
        var generatedBookNo = p.Get<string?>("@GeneratedBookNO");

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = $"Tạo mới Phiếu đề xuất mua hàng thành công. Số phiếu: {generatedBookNo}",
            MBID = newMbid,
            BookNO = generatedBookNo
        };
    }

    public async Task<PdxMutationResultDto> UpdateAsync(long mbid, PdxUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        AddMasterCommonParameters(p, request, includeToleranceAlias: true);
        p.Add("@MBID", mbid);
        p.Add("@UpdatedBy", request.UpdatedBy);
        p.Add("@DEPID", request.DEPID);
        p.Add("@SupID", request.SupID);
        p.Add("@CUSID", request.CUSID);
        p.Add("@ContractID", request.ContractID);
        p.Add("@Currency", request.Currency);
        p.Add("@ThoiHanThanhToan", request.ThoiHanThanhToan);
        p.Add("@TinhTrangXetDuyet", request.TinhTrangXetDuyet);
        p.Add("@Status", request.Status);
        p.Add("@TinhTrangHD", request.TinhTrangHD);
        p.Add("@LamTronSoLuong", request.LamTronSoLuong);
        p.Add("@LamTronDonGia", request.LamTronDonGia);
        p.Add("@LamTronThanhTien", request.LamTronThanhTien);
        p.Add("@AllowUpdateNonZeroStatus", request.AllowUpdateNonZeroStatus);
        p.Add("@CreateNewVersion", request.CreateNewVersion);
        p.Add("@LoaiThayDoi", request.LoaiThayDoi);
        p.Add("@LyDoThayDoi", request.LyDoThayDoi);
        p.Add("@ChuKySo", request.ChuKySo);
        p.Add("@NoiDung", request.NoiDung, dbType: DbType.Binary);
        p.Add("@DetailsJson", request.Details is { Count: > 0 } ? SerializeJson(request.Details) : null);
        p.Add("@MasterVersionDetailsJson", request.MasterVersionDetails is { Count: > 0 } ? SerializeJson(request.MasterVersionDetails) : null);
        p.Add("@DetailsVersionJson", request.DetailsVersions is { Count: > 0 } ? SerializeJson(request.DetailsVersions) : null);
        p.Add("@NewMBVID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_Update_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        var newMbvid = p.Get<long?>("@NewMBVID");
        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Cập nhật Phiếu đề xuất mua hàng thành công.",
            MBID = mbid,
            MBVID = newMbvid
        };
    }

    public async Task<PdxMutationResultDto> DeleteAsync(long mbid, string deptCode = "V11", string? databaseName = null, long? deletedBy = null, bool allowDeleteNonZeroStatus = false, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", deptCode);
        p.Add("@DatabaseName", databaseName);
        p.Add("@MBID", mbid);
        p.Add("@DeletedBy", deletedBy);
        p.Add("@AllowDeleteNonZeroStatus", allowDeleteNonZeroStatus);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_Delete_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Xóa Phiếu đề xuất mua hàng thành công.",
            MBID = mbid
        };
    }

    #endregion

    #region 2. Nhóm Master (4 proc)

    public async Task<PagedResult<PdxHeaderDto>> SelectMastersAsync(PdxMasterFilterRequest filter, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", filter.DeptCode);
        p.Add("@DatabaseName", filter.DatabaseName);
        p.Add("@MBID", filter.MBID);
        p.Add("@BookNO", filter.BookNO);
        p.Add("@Keyword", filter.Keyword);
        p.Add("@FromDate", filter.FromDate, dbType: DbType.Date);
        p.Add("@ToDate", filter.ToDate, dbType: DbType.Date);
        p.Add("@Status", filter.Status);
        p.Add("@PageIndex", filter.PageIndex);
        p.Add("@PageSize", filter.PageSize);

        var rows = (await connection.QueryAsync<PdxMasterSelectRow>(new CommandDefinition(
            "dbo.API_PDX_Master_Select_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ))).ToList();

        return new PagedResult<PdxHeaderDto>
        {
            Items = rows.Cast<PdxHeaderDto>().ToList(),
            TotalCount = rows.Count > 0 ? rows[0].TotalRecords : 0,
            PageIndex = filter.PageIndex,
            PageSize = filter.PageSize
        };
    }

    public async Task<PdxMutationResultDto> InsertMasterAsync(PdxMasterInsertRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        AddMasterCommonParameters(p, request, includeToleranceAlias: false);
        p.Add("@DEPID", request.DEPID);
        p.Add("@SupID", request.SupID);
        p.Add("@CUSID", request.CUSID);
        p.Add("@ContractID", request.ContractID);
        p.Add("@CreatedBy", request.CreatedBy);
        p.Add("@DateCreated", request.DateCreated);
        p.Add("@Currency", request.Currency);
        p.Add("@ThoiHanThanhToan", request.ThoiHanThanhToan);
        p.Add("@Status", request.Status);
        p.Add("@TinhTrangXetDuyet", request.TinhTrangXetDuyet);
        p.Add("@Version", request.Version);
        p.Add("@TinhTrangHD", request.TinhTrangHD);
        p.Add("@LamTronSoLuong", request.LamTronSoLuong);
        p.Add("@LamTronDonGia", request.LamTronDonGia);
        p.Add("@LamTronThanhTien", request.LamTronThanhTien);
        p.Add("@SupCode", request.SupCode);
        p.Add("@CusCode", request.CusCode);
        p.Add("@NewMBID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);
        p.Add("@GeneratedBookNO", null, dbType: DbType.String, size: 50, direction: ParameterDirection.Output);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_Master_Insert_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        var newMbid = p.Get<long?>("@NewMBID");
        var generatedBookNo = p.Get<string?>("@GeneratedBookNO");

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = $"Thêm mới Master PĐX thành công. Số phiếu: {generatedBookNo}",
            MBID = newMbid,
            BookNO = generatedBookNo
        };
    }

    public async Task<PdxMutationResultDto> UpdateMasterAsync(long mbid, PdxMasterUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        AddMasterCommonParameters(p, request, includeToleranceAlias: false);
        p.Add("@MBID", mbid);
        p.Add("@DEPID", request.DEPID);
        p.Add("@SupID", request.SupID);
        p.Add("@CUSID", request.CUSID);
        p.Add("@ContractID", request.ContractID);
        p.Add("@Currency", request.Currency);
        p.Add("@ThoiHanThanhToan", request.ThoiHanThanhToan);
        p.Add("@Status", request.Status);
        p.Add("@TinhTrangXetDuyet", request.TinhTrangXetDuyet);
        p.Add("@Version", request.Version);
        p.Add("@TinhTrangHD", request.TinhTrangHD);
        p.Add("@LamTronSoLuong", request.LamTronSoLuong);
        p.Add("@LamTronDonGia", request.LamTronDonGia);
        p.Add("@LamTronThanhTien", request.LamTronThanhTien);
        p.Add("@AllowUpdateNonZeroStatus", request.AllowUpdateNonZeroStatus);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_Master_Update_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Cập nhật Master PĐX thành công.",
            MBID = mbid
        };
    }

    public async Task<PdxMutationResultDto> DeleteMasterAsync(long mbid, string deptCode = "V11", string? databaseName = null, bool allowDeleteNonZeroStatus = false, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", deptCode);
        p.Add("@DatabaseName", databaseName);
        p.Add("@MBID", mbid);
        p.Add("@AllowDeleteNonZeroStatus", allowDeleteNonZeroStatus);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_Master_Delete_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Xóa Master PĐX thành công.",
            MBID = mbid
        };
    }

    #endregion

    #region 3. Nhóm Details (4 proc)

    public async Task<List<PdxDetailItemDto>> SelectDetailsAsync(PdxDetailsFilterRequest filter, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", filter.DeptCode);
        p.Add("@DatabaseName", filter.DatabaseName);
        p.Add("@MBID", filter.MBID);
        p.Add("@MBDID", filter.MBDID);
        p.Add("@ODID", filter.ODID);

        return (await connection.QueryAsync<PdxDetailItemDto>(new CommandDefinition(
            "dbo.API_PDX_Details_Select_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ))).ToList();
    }

    public async Task<PdxMutationResultDto> InsertDetailsAsync(PdxDetailsInsertRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", request.DeptCode);
        p.Add("@DatabaseName", request.DatabaseName);
        p.Add("@MBID", request.MBID);
        AddDetailParameters(p, request, includeMbdid: false);
        p.Add("@DetailsJson", request.Details is { Count: > 0 } ? SerializeJson(request.Details) : null);
        p.Add("@NewMBDID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_Details_Insert_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Thêm chi tiết vật tư PĐX thành công.",
            MBID = request.MBID,
            MBDID = p.Get<long?>("@NewMBDID")
        };
    }

    public async Task<PdxMutationResultDto> UpdateDetailsAsync(PdxDetailsUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", request.DeptCode);
        p.Add("@DatabaseName", request.DatabaseName);
        AddDetailParameters(p, request, includeMbdid: true);
        p.Add("@DetailsJson", request.Details is { Count: > 0 } ? SerializeJson(request.Details) : null);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_Details_Update_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Cập nhật chi tiết vật tư PĐX thành công.",
            MBDID = request.MBDID
        };
    }

    public async Task<PdxMutationResultDto> DeleteDetailsAsync(PdxDetailsDeleteRequest filter, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", filter.DeptCode);
        p.Add("@DatabaseName", filter.DatabaseName);
        p.Add("@MBDID", filter.MBDID);
        p.Add("@MBID", filter.MBID);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_Details_Delete_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Xóa chi tiết vật tư PĐX thành công.",
            MBID = filter.MBID,
            MBDID = filter.MBDID
        };
    }

    #endregion

    #region 4. Nhóm MasterVersion (4 proc)

    public async Task<List<PdxVersionDto>> SelectMasterVersionsAsync(PdxMasterVersionFilterRequest filter, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", filter.DeptCode);
        p.Add("@DatabaseName", filter.DatabaseName);
        p.Add("@MBID", filter.MBID);
        p.Add("@MBVID", filter.MBVID);

        return (await connection.QueryAsync<PdxVersionDto>(new CommandDefinition(
            "dbo.API_PDX_MasterVersion_Select_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ))).ToList();
    }

    public async Task<PdxMutationResultDto> InsertMasterVersionAsync(PdxMasterVersionInsertRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", request.DeptCode);
        p.Add("@DatabaseName", request.DatabaseName);
        p.Add("@MBID", request.MBID);
        p.Add("@LoaiThayDoi", request.LoaiThayDoi);
        p.Add("@NgayCapNhat", request.NgayCapNhat);
        p.Add("@NguoiCapNhat", request.NguoiCapNhat);
        p.Add("@LyDoThayDoi", request.LyDoThayDoi);
        p.Add("@VersionCu", request.VersionCu);
        p.Add("@VersionMoi", request.VersionMoi);
        p.Add("@TinhTrangXetDuyet", request.TinhTrangXetDuyet);
        p.Add("@ChuKySo", request.ChuKySo);
        p.Add("@NoiDung", request.NoiDung, dbType: DbType.Binary);
        p.Add("@NewMBVID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_MasterVersion_Insert_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Thêm mới phiên bản Master PĐX thành công.",
            MBID = request.MBID,
            MBVID = p.Get<long?>("@NewMBVID")
        };
    }

    public async Task<PdxMutationResultDto> UpdateMasterVersionAsync(long mbvid, PdxMasterVersionUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", request.DeptCode);
        p.Add("@DatabaseName", request.DatabaseName);
        p.Add("@MBVID", mbvid);
        p.Add("@LoaiThayDoi", request.LoaiThayDoi);
        p.Add("@NgayCapNhat", request.NgayCapNhat);
        p.Add("@NguoiCapNhat", request.NguoiCapNhat);
        p.Add("@LyDoThayDoi", request.LyDoThayDoi);
        p.Add("@VersionCu", request.VersionCu);
        p.Add("@VersionMoi", request.VersionMoi);
        p.Add("@TinhTrangXetDuyet", request.TinhTrangXetDuyet);
        p.Add("@ChuKySo", request.ChuKySo);
        p.Add("@NoiDung", request.NoiDung, dbType: DbType.Binary);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_MasterVersion_Update_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Cập nhật phiên bản Master PĐX thành công.",
            MBVID = mbvid
        };
    }

    public async Task<PdxMutationResultDto> DeleteMasterVersionAsync(PdxMasterVersionDeleteRequest filter, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", filter.DeptCode);
        p.Add("@DatabaseName", filter.DatabaseName);
        p.Add("@MBVID", filter.MBVID);
        p.Add("@MBID", filter.MBID);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_MasterVersion_Delete_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Xóa phiên bản Master PĐX thành công.",
            MBVID = filter.MBVID,
            MBID = filter.MBID
        };
    }

    #endregion

    #region 5. Nhóm MasterVersionDetail (4 proc)

    public async Task<List<PdxMasterVersionDetailDto>> SelectMasterVersionDetailsAsync(PdxMasterVersionDetailFilterRequest filter, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", filter.DeptCode);
        p.Add("@DatabaseName", filter.DatabaseName);
        p.Add("@MBVID", filter.MBVID);
        p.Add("@ID", filter.ID);

        return (await connection.QueryAsync<PdxMasterVersionDetailDto>(new CommandDefinition(
            "dbo.API_PDX_MasterVersionDetail_Select_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ))).ToList();
    }

    public async Task<PdxMutationResultDto> InsertMasterVersionDetailAsync(PdxMasterVersionDetailInsertRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", request.DeptCode);
        p.Add("@DatabaseName", request.DatabaseName);
        p.Add("@MBVID", request.MBVID);
        p.Add("@CotThayDoi", request.CotThayDoi);
        p.Add("@NoiDungCu", request.NoiDungCu);
        p.Add("@NoiDungMoi", request.NoiDungMoi);
        p.Add("@KieuDuLieu", request.KieuDuLieu);
        p.Add("@ItemsJson", request.Items is { Count: > 0 } ? SerializeJson(request.Items) : null);
        p.Add("@NewID", null, dbType: DbType.Int64, direction: ParameterDirection.Output);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_MasterVersionDetail_Insert_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Thêm mới chi tiết thay đổi Master Version thành công.",
            MBVID = request.MBVID,
            NewID = p.Get<long?>("@NewID")
        };
    }

    public async Task<PdxMutationResultDto> UpdateMasterVersionDetailAsync(long id, PdxMasterVersionDetailUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", request.DeptCode);
        p.Add("@DatabaseName", request.DatabaseName);
        p.Add("@ID", id);
        p.Add("@MBVID", request.MBVID);
        p.Add("@CotThayDoi", request.CotThayDoi);
        p.Add("@NoiDungCu", request.NoiDungCu);
        p.Add("@NoiDungMoi", request.NoiDungMoi);
        p.Add("@KieuDuLieu", request.KieuDuLieu);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_MasterVersionDetail_Update_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Cập nhật chi tiết thay đổi Master Version thành công.",
            NewID = id
        };
    }

    public async Task<PdxMutationResultDto> DeleteMasterVersionDetailAsync(PdxMasterVersionDetailDeleteRequest filter, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", filter.DeptCode);
        p.Add("@DatabaseName", filter.DatabaseName);
        p.Add("@ID", filter.ID);
        p.Add("@MBVID", filter.MBVID);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_MasterVersionDetail_Delete_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Xóa chi tiết thay đổi Master Version thành công.",
            MBVID = filter.MBVID,
            NewID = filter.ID
        };
    }

    #endregion

    #region 6. Nhóm DetailsVersion (4 proc)

    public async Task<List<PdxDetailsVersionDto>> SelectDetailsVersionsAsync(PdxDetailsVersionFilterRequest filter, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", filter.DeptCode);
        p.Add("@DatabaseName", filter.DatabaseName);
        p.Add("@MBVID", filter.MBVID);
        p.Add("@MBDID", filter.MBDID);
        p.Add("@Id", filter.Id);

        return (await connection.QueryAsync<PdxDetailsVersionDto>(new CommandDefinition(
            "dbo.API_PDX_DetailsVersion_Select_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ))).ToList();
    }

    public async Task<PdxMutationResultDto> InsertDetailsVersionAsync(PdxDetailsVersionInsertRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", request.DeptCode);
        p.Add("@DatabaseName", request.DatabaseName);
        p.Add("@MBVID", request.MBVID);
        p.Add("@MBDID", request.MBDID);
        p.Add("@CotThayDoi", request.CotThayDoi);
        p.Add("@NoiDungCu", request.NoiDungCu);
        p.Add("@NoiDungMoi", request.NoiDungMoi);
        p.Add("@KieuDuLieu", request.KieuDuLieu);
        p.Add("@LoaiThayDoi", request.LoaiThayDoi);
        p.Add("@ItemsJson", request.Items is { Count: > 0 } ? SerializeJson(request.Items) : null);
        p.Add("@NewId", null, dbType: DbType.Int64, direction: ParameterDirection.Output);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_DetailsVersion_Insert_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Thêm mới chi tiết thay đổi Details Version thành công.",
            MBVID = request.MBVID,
            MBDID = request.MBDID,
            NewID = p.Get<long?>("@NewId")
        };
    }

    public async Task<PdxMutationResultDto> UpdateDetailsVersionAsync(long id, PdxDetailsVersionUpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", request.DeptCode);
        p.Add("@DatabaseName", request.DatabaseName);
        p.Add("@Id", id);
        p.Add("@MBDID", request.MBDID);
        p.Add("@MBVID", request.MBVID);
        p.Add("@CotThayDoi", request.CotThayDoi);
        p.Add("@NoiDungCu", request.NoiDungCu);
        p.Add("@NoiDungMoi", request.NoiDungMoi);
        p.Add("@KieuDuLieu", request.KieuDuLieu);
        p.Add("@LoaiThayDoi", request.LoaiThayDoi);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_DetailsVersion_Update_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Cập nhật chi tiết thay đổi Details Version thành công.",
            NewID = id
        };
    }

    public async Task<PdxMutationResultDto> DeleteDetailsVersionAsync(PdxDetailsVersionDeleteRequest filter, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("@DeptCode", filter.DeptCode);
        p.Add("@DatabaseName", filter.DatabaseName);
        p.Add("@Id", filter.Id);
        p.Add("@MBVID", filter.MBVID);
        p.Add("@MBDID", filter.MBDID);

        await connection.ExecuteAsync(new CommandDefinition(
            "dbo.API_PDX_DetailsVersion_Delete_Dynamic", p, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken
        ));

        return new PdxMutationResultDto
        {
            Success = true,
            StatusCode = 200,
            Message = "Xóa chi tiết thay đổi Details Version thành công.",
            MBVID = filter.MBVID,
            MBDID = filter.MBDID,
            NewID = filter.Id
        };
    }

    #endregion
}

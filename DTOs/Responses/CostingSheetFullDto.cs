namespace API_AIDI.DTOs.Responses;

/// <summary>
/// Trọn bộ dữ liệu Costing Sheet bao gồm Header, danh sách vật tư chi tiết và chi phí khác
/// </summary>
public class CostingSheetFullDto
{
    public CostingSheetHeaderDto? Header { get; set; }
    public IEnumerable<CostingSheetDetailDto> Materials { get; set; } = [];
    public IEnumerable<CostingSheetOtherCostDto> OtherCosts { get; set; } = [];
    public IEnumerable<CostingSheetExplanationAttachmentDto> ExplanationAttachments { get; set; } = [];
}


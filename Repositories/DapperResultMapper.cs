namespace API_AIDI.Repositories;

/// <summary>
/// Hỗ trợ chuyển đổi các dòng kết quả dynamic của Dapper sang Dictionary chuẩn hóa JSON.
/// </summary>
internal static class DapperResultMapper
{
    public static IReadOnlyList<Dictionary<string, object?>> ToDictionaryList(IEnumerable<dynamic> rows)
    {
        var list = new List<Dictionary<string, object?>>();
        foreach (var row in rows)
        {
            var source = (IDictionary<string, object>)row;
            var dict = new Dictionary<string, object?>(source.Count, StringComparer.OrdinalIgnoreCase);
            foreach (var kvp in source)
            {
                dict[kvp.Key] = kvp.Value is DBNull ? null : kvp.Value;
            }
            list.Add(dict);
        }
        return list;
    }
}

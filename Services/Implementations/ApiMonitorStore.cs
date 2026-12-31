using System.Collections.Concurrent;
using System.Threading.Channels;
using API_AIDI.Models;

namespace API_AIDI.Services.Implementations;

/// <summary>
/// Lưu trữ Ring Buffer trong RAM, phát sự kiện real-time cho SSE subscribers và đưa log vào hàng đợi ghi SQL Server.
/// </summary>
public sealed class ApiMonitorStore
{
    private const int MaxBufferSize = 500;
    private readonly ConcurrentQueue<ApiLogEntry> _recentLogs = new();
    private readonly ConcurrentDictionary<Guid, Channel<ApiLogEntry>> _subscribers = new();
    private readonly Channel<ApiLogEntry> _dbQueue;
    private long _totalRequests;
    private long _totalErrors;
    private long _totalDurationMs;

    public ApiMonitorStore()
    {
        _dbQueue = Channel.CreateBounded<ApiLogEntry>(new BoundedChannelOptions(5000)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = false
        });
    }

    public ChannelReader<ApiLogEntry> DbQueueReader => _dbQueue.Reader;

    public void Record(ApiLogEntry entry)
    {
        Interlocked.Increment(ref _totalRequests);
        Interlocked.Add(ref _totalDurationMs, entry.DurationMs);
        if (entry.StatusCode >= 400)
        {
            Interlocked.Increment(ref _totalErrors);
        }

        _recentLogs.Enqueue(entry);
        while (_recentLogs.Count > MaxBufferSize && _recentLogs.TryDequeue(out _)) { }

        // Đẩy vào hàng đợi ghi SQL Server (không block thread request)
        _dbQueue.Writer.TryWrite(entry);

        // Phát sự kiện tới tất cả SSE client đang mở /monitor
        foreach (var kvp in _subscribers)
        {
            if (!kvp.Value.Writer.TryWrite(entry))
            {
                // Client quá chậm hoặc đã đầy buffer, bỏ qua entry để không chặn API
            }
        }
    }

    public (Guid ClientId, ChannelReader<ApiLogEntry> Reader) Subscribe()
    {
        var id = Guid.NewGuid();
        var channel = Channel.CreateBounded<ApiLogEntry>(new BoundedChannelOptions(200)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = false
        });
        _subscribers[id] = channel;
        return (id, channel.Reader);
    }

    public void Unsubscribe(Guid clientId)
    {
        if (_subscribers.TryRemove(clientId, out var channel))
        {
            channel.Writer.TryComplete();
        }
    }

    public object GetLiveSnapshot(int take = 200)
    {
        var nowUtc = DateTime.UtcNow;
        var logs = _recentLogs.ToArray();
        Array.Reverse(logs);

        var lastMin = logs.Where(l => (nowUtc - l.TimestampUtc).TotalSeconds <= 60).ToList();
        var total = Interlocked.Read(ref _totalRequests);
        var errors = Interlocked.Read(ref _totalErrors);
        var totalDur = Interlocked.Read(ref _totalDurationMs);

        var topEndpoints = logs
            .GroupBy(l => $"{l.Method} {l.Path}")
            .Select(g => new
            {
                endpoint = g.Key,
                count = g.Count(),
                errorCount = g.Count(x => x.StatusCode >= 400),
                avgMs = Math.Round(g.Average(x => x.DurationMs), 1),
                maxMs = g.Max(x => x.DurationMs)
            })
            .OrderByDescending(x => x.count)
            .Take(10)
            .ToList();

        return new
        {
            serverTimeLocal = DateTime.Now,
            activeSubscribers = _subscribers.Count,
            totalRequests = total,
            requestsPerMinute = lastMin.Count,
            totalErrors = errors,
            errorRatePercent = total > 0 ? Math.Round(errors * 100.0 / total, 2) : 0,
            avgDurationMs = total > 0 ? Math.Round((double)totalDur / total, 1) : 0,
            topEndpoints,
            recentLogs = logs.Take(Math.Clamp(take, 1, MaxBufferSize)).ToList()
        };
    }
}

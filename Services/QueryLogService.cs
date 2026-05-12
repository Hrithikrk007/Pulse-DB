using Microsoft.EntityFrameworkCore;
using PulseDB.Data;
using PulseDB.Models;

namespace PulseDB.Services;

public interface IQueryLogService
{
    /// <summary>Called after every API operation to record which DB handled it</summary>
    Task LogAsync(string queryType, string port, string role, string endpoint, long ms);

    /// <summary>Returns most recent N query logs — read from STANDBY</summary>
    Task<List<QueryLog>> GetRecentAsync(int count = 25);

    /// <summary>Aggregated stats for dashboard — read from STANDBY</summary>
    Task<QueryStats> GetStatsAsync();
}

public class QueryLogService : IQueryLogService
{
    private readonly WriteDbContext _write;
    private readonly ReadDbContext _read;

    public QueryLogService(WriteDbContext write, ReadDbContext read)
    {
        _write = write;
        _read = read;
    }

    public async Task LogAsync(string queryType, string port, string role, string endpoint, long ms)
    {
        // Always write logs to PRIMARY
        _write.QueryLogs.Add(new QueryLog
        {
            QueryType = queryType,
            ServerPort = port,
            ServerRole = role,
            Endpoint = endpoint,
            ExecutionTimeMs = ms,
            Timestamp = DateTime.UtcNow
        });
        await _write.SaveChangesAsync();
    }

    public async Task<List<QueryLog>> GetRecentAsync(int count = 25)
    {
        // Always read from STANDBY
        return await _read.QueryLogs
            .OrderByDescending(q => q.Timestamp)
            .Take(count)
            .ToListAsync();
    }

    public async Task<QueryStats> GetStatsAsync()
    {
        // Always read from STANDBY
        var logs = await _read.QueryLogs.ToListAsync();

        int total = logs.Count == 0 ? 1 : logs.Count;
        int reads = logs.Count(l => l.QueryType == "READ");
        int writes = logs.Count(l => l.QueryType == "WRITE");

        return new QueryStats
        {
            TotalQueries = logs.Count,
            ReadQueries = reads,
            WriteQueries = writes,
            StandbyQueries = logs.Count(l => l.ServerRole == "STANDBY"),
            PrimaryQueries = logs.Count(l => l.ServerRole == "PRIMARY"),
            AvgMs = logs.Any() ? Math.Round(logs.Average(l => l.ExecutionTimeMs), 1) : 0,
            ReadPct = reads * 100 / total,
            WritePct = writes * 100 / total
        };
    }
}
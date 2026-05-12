using Microsoft.EntityFrameworkCore;
using PulseDB.Data;
using PulseDB.Models;
using System.Diagnostics;

namespace PulseDB.Services;

public interface IMetricService
{
    Task<(List<Metric> data, long ms)> GetLatestAsync(string? host = null);
    Task<(List<Metric> data, long ms)> GetHistoryAsync(string metricName, string host, int minutes = 60);
    Task<(Metric data, long ms)> RecordAsync(CreateMetricDto dto);
    Task<(object data, long ms)> GetSnapshotAsync();
}

public class MetricService : IMetricService
{
    private readonly WriteDbContext _write;
    private readonly ReadDbContext _read;
    private readonly IQueryLogService _log;

    public MetricService(WriteDbContext write, ReadDbContext read, IQueryLogService log)
    {
        _write = write;
        _read = read;
        _log = log;
    }

    // ── READS → STANDBY :5433 ────────────────────────────────────

    public async Task<(List<Metric> data, long ms)> GetLatestAsync(string? host = null)
    {
        var sw = Stopwatch.StartNew();
        var q = _read.Metrics.AsQueryable();
        if (!string.IsNullOrEmpty(host)) q = q.Where(m => m.Host == host);
        var data = await q.OrderByDescending(m => m.RecordedAt).Take(200).ToListAsync();
        sw.Stop();
        await _log.LogAsync("READ", "5433", "STANDBY", "GET /api/metrics", sw.ElapsedMilliseconds);
        return (data, sw.ElapsedMilliseconds);
    }

    public async Task<(List<Metric> data, long ms)> GetHistoryAsync(string metricName, string host, int minutes = 60)
    {
        var sw = Stopwatch.StartNew();
        var cutoff = DateTime.UtcNow.AddMinutes(-minutes);
        var data = await _read.Metrics
            .Where(m => m.MetricName == metricName && m.Host == host && m.RecordedAt >= cutoff)
            .OrderBy(m => m.RecordedAt)
            .ToListAsync();
        sw.Stop();
        await _log.LogAsync("READ", "5433", "STANDBY", $"GET /api/metrics/{metricName}/{host}", sw.ElapsedMilliseconds);
        return (data, sw.ElapsedMilliseconds);
    }

    public async Task<(object data, long ms)> GetSnapshotAsync()
    {
        var sw = Stopwatch.StartNew();

        // Latest value per metric per host
        var all = await _read.Metrics.OrderByDescending(m => m.RecordedAt).Take(500).ToListAsync();
        var snapshot = all
            .GroupBy(m => new { m.MetricName, m.Host })
            .Select(g => new
            {
                MetricName = g.Key.MetricName,
                Host = g.Key.Host,
                Latest = g.First().Value,
                Unit = g.First().Unit,
                Avg = Math.Round((double)g.Average(x => x.Value), 2),
                Max = g.Max(x => x.Value),
                Min = g.Min(x => x.Value),
                RecordedAt = g.First().RecordedAt
            })
            .ToList();

        sw.Stop();
        await _log.LogAsync("READ", "5433", "STANDBY", "GET /api/metrics/snapshot", sw.ElapsedMilliseconds);
        return (snapshot, sw.ElapsedMilliseconds);
    }

    // ── WRITES → PRIMARY :5432 ───────────────────────────────────

    public async Task<(Metric data, long ms)> RecordAsync(CreateMetricDto dto)
    {
        var sw = Stopwatch.StartNew();
        var entity = new Metric
        {
            MetricName = dto.MetricName,
            Host = dto.Host,
            Value = dto.Value,
            Unit = dto.Unit,
            RecordedAt = DateTime.UtcNow
        };
        _write.Metrics.Add(entity);
        await _write.SaveChangesAsync();
        sw.Stop();
        await _log.LogAsync("WRITE", "5432", "PRIMARY", "POST /api/metrics", sw.ElapsedMilliseconds);
        return (entity, sw.ElapsedMilliseconds);
    }
}
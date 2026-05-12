using Microsoft.EntityFrameworkCore;
using PulseDB.Data;
using PulseDB.Models;
using System.Diagnostics;

namespace PulseDB.Services;

public interface IEventService
{
    Task<(List<Event> data, long ms)> GetAllAsync(string? severity = null, string? category = null);
    Task<(Event? data, long ms)> GetByIdAsync(int id);
    Task<(Event data, long ms)> CreateAsync(CreateEventDto dto);
    Task<(Event? data, long ms)> ResolveAsync(int id);
    Task<(bool success, long ms)> DeleteAsync(int id);
    Task<(object data, long ms)> GetSummaryAsync();
}

public class EventService : IEventService
{
    private readonly WriteDbContext _write;
    private readonly ReadDbContext _read;
    private readonly IQueryLogService _log;

    public EventService(WriteDbContext write, ReadDbContext read, IQueryLogService log)
    {
        _write = write;
        _read = read;
        _log = log;
    }

    // ── READS → STANDBY :5433 ────────────────────────────────────

    public async Task<(List<Event> data, long ms)> GetAllAsync(string? severity = null, string? category = null)
    {
        var sw = Stopwatch.StartNew();
        var q = _read.Events.AsQueryable();
        if (!string.IsNullOrEmpty(severity)) q = q.Where(e => e.Severity == severity);
        if (!string.IsNullOrEmpty(category)) q = q.Where(e => e.Category == category);
        var data = await q.OrderByDescending(e => e.CreatedAt).ToListAsync();
        sw.Stop();
        await _log.LogAsync("READ", "5433", "STANDBY", "GET /api/events", sw.ElapsedMilliseconds);
        return (data, sw.ElapsedMilliseconds);
    }

    public async Task<(Event? data, long ms)> GetByIdAsync(int id)
    {
        var sw = Stopwatch.StartNew();
        var data = await _read.Events.FindAsync(id);
        sw.Stop();
        await _log.LogAsync("READ", "5433", "STANDBY", $"GET /api/events/{id}", sw.ElapsedMilliseconds);
        return (data, sw.ElapsedMilliseconds);
    }

    public async Task<(object data, long ms)> GetSummaryAsync()
    {
        var sw = Stopwatch.StartNew();
        var events = await _read.Events.ToListAsync();
        var summary = new
        {
            Total = events.Count,
            Unresolved = events.Count(e => !e.IsResolved),
            Critical = events.Count(e => e.Severity == "critical"),
            Warnings = events.Count(e => e.Severity == "warning"),
            BySeverity = events.GroupBy(e => e.Severity).ToDictionary(g => g.Key, g => g.Count()),
            ByCategory = events.GroupBy(e => e.Category).ToDictionary(g => g.Key, g => g.Count())
        };
        sw.Stop();
        await _log.LogAsync("READ", "5433", "STANDBY", "GET /api/events/summary", sw.ElapsedMilliseconds);
        return (summary, sw.ElapsedMilliseconds);
    }

    // ── WRITES → PRIMARY :5432 ───────────────────────────────────

    public async Task<(Event data, long ms)> CreateAsync(CreateEventDto dto)
    {
        var sw = Stopwatch.StartNew();
        var entity = new Event
        {
            Title = dto.Title,
            Description = dto.Description,
            Category = dto.Category,
            Severity = dto.Severity,
            Source = dto.Source,
            CreatedAt = DateTime.UtcNow
        };
        _write.Events.Add(entity);
        await _write.SaveChangesAsync();
        sw.Stop();
        await _log.LogAsync("WRITE", "5432", "PRIMARY", "POST /api/events", sw.ElapsedMilliseconds);
        return (entity, sw.ElapsedMilliseconds);
    }

    public async Task<(Event? data, long ms)> ResolveAsync(int id)
    {
        var sw = Stopwatch.StartNew();
        var entity = await _write.Events.FindAsync(id);
        if (entity == null) return (null, 0);
        entity.IsResolved = true;
        entity.ResolvedAt = DateTime.UtcNow;
        await _write.SaveChangesAsync();
        sw.Stop();
        await _log.LogAsync("WRITE", "5432", "PRIMARY", $"PATCH /api/events/{id}/resolve", sw.ElapsedMilliseconds);
        return (entity, sw.ElapsedMilliseconds);
    }

    public async Task<(bool success, long ms)> DeleteAsync(int id)
    {
        var sw = Stopwatch.StartNew();
        var entity = await _write.Events.FindAsync(id);
        if (entity == null) return (false, 0);
        _write.Events.Remove(entity);
        await _write.SaveChangesAsync();
        sw.Stop();
        await _log.LogAsync("WRITE", "5432", "PRIMARY", $"DELETE /api/events/{id}", sw.ElapsedMilliseconds);
        return (true, sw.ElapsedMilliseconds);
    }
}
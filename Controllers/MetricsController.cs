using Microsoft.AspNetCore.Mvc;
using PulseDB.Models;
using PulseDB.Services;

namespace PulseDB.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MetricsController : ControllerBase
{
    private readonly IMetricService _metrics;

    public MetricsController(IMetricService metrics) => _metrics = metrics;

    /// <summary>
    /// Get latest metrics, optionally filtered by host.
    /// READ → routed to STANDBY :5433
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetLatest([FromQuery] string? host)
    {
        var (data, ms) = await _metrics.GetLatestAsync(host);
        return Ok(new ApiResponse<List<Metric>>
        {
            Data = data,
            Meta = new Meta { Server = "STANDBY:5433", QueryType = "READ", ExecutionMs = ms, Count = data.Count }
        });
    }

    /// <summary>
    /// Get metric history for a specific metric + host over N minutes.
    /// READ → routed to STANDBY :5433
    /// </summary>
    [HttpGet("{metricName}/{host}")]
    public async Task<IActionResult> GetHistory(string metricName, string host, [FromQuery] int minutes = 60)
    {
        var (data, ms) = await _metrics.GetHistoryAsync(metricName, host, minutes);
        return Ok(new ApiResponse<List<Metric>>
        {
            Data = data,
            Meta = new Meta { Server = "STANDBY:5433", QueryType = "READ", ExecutionMs = ms, Count = data.Count }
        });
    }

    /// <summary>
    /// Latest + avg + min + max per metric per host (dashboard snapshot).
    /// READ → routed to STANDBY :5433
    /// </summary>
    [HttpGet("snapshot")]
    public async Task<IActionResult> GetSnapshot()
    {
        var (data, ms) = await _metrics.GetSnapshotAsync();
        return Ok(new ApiResponse<object>
        {
            Data = data,
            Meta = new Meta { Server = "STANDBY:5433", QueryType = "READ", ExecutionMs = ms }
        });
    }

    /// <summary>
    /// Record a new metric datapoint.
    /// WRITE → routed to PRIMARY :5432 → replicated to STANDBY via WAL
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Record([FromBody] CreateMetricDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.MetricName) || string.IsNullOrWhiteSpace(dto.Host))
            return BadRequest(new { message = "MetricName and Host are required" });

        var (data, ms) = await _metrics.RecordAsync(dto);
        return CreatedAtAction(nameof(GetLatest), new ApiResponse<Metric>
        {
            Data = data,
            Meta = new Meta { Server = "PRIMARY:5432", QueryType = "WRITE", ExecutionMs = ms }
        });
    }
}
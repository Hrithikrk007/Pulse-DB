using Microsoft.AspNetCore.Mvc;
using PulseDB.Models;
using PulseDB.Services;

namespace PulseDB.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ReplicationController : ControllerBase
{
    private readonly IReplicationService _replication;
    private readonly IQueryLogService _logs;

    public ReplicationController(IReplicationService replication, IQueryLogService logs)
    {
        _replication = replication;
        _logs = logs;
    }

    /// <summary>
    /// Live WAL streaming status from pg_stat_replication on PRIMARY.
    /// Shows: state, sent_lsn, replay_lsn, lag in bytes, lag in time.
    /// </summary>
    [HttpGet("status")]
    public async Task<IActionResult> GetStatus()
    {
        var status = await _replication.GetStatusAsync();
        return Ok(status);
    }

    /// <summary>
    /// Runtime info from BOTH primary (:5432) and standby (:5433).
    /// Shows: version, active connections, is_in_recovery.
    /// </summary>
    [HttpGet("servers")]
    public async Task<IActionResult> GetServers()
    {
        var (primary, standby) = await _replication.GetServersAsync();
        return Ok(new { primary, standby });
    }

    /// <summary>
    /// Recent query log showing Read/Write splitting in action.
    /// Every API call is logged with which server (PRIMARY/STANDBY) handled it.
    /// READ → routed to STANDBY :5433
    /// </summary>
    [HttpGet("logs")]
    public async Task<IActionResult> GetLogs([FromQuery] int count = 25)
    {
        var logs = await _logs.GetRecentAsync(count);
        return Ok(new ApiResponse<List<QueryLog>>
        {
            Data = logs,
            Meta = new Meta { Server = "STANDBY:5433", QueryType = "READ", ExecutionMs = 0, Count = logs.Count }
        });
    }

    /// <summary>
    /// Aggregated stats: total reads vs writes, which DB handled what, avg execution time.
    /// This is the core proof that load balancing is working.
    /// READ → routed to STANDBY :5433
    /// </summary>
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _logs.GetStatsAsync();
        return Ok(stats);
    }
}
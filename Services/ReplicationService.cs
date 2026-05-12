using Microsoft.EntityFrameworkCore;
using PulseDB.Data;
using PulseDB.Models;

namespace PulseDB.Services;

public interface IReplicationService
{
    Task<ReplicationStatus> GetStatusAsync();
    Task<(ServerInfo primary, ServerInfo standby)> GetServersAsync();
}

public class ReplicationService : IReplicationService
{
    private readonly WriteDbContext _write;
    private readonly ReadDbContext _read;

    public ReplicationService(WriteDbContext write, ReadDbContext read)
    {
        _write = write;
        _read = read;
    }

    /// <summary>
    /// Queries pg_stat_replication on PRIMARY to get live WAL streaming status.
    /// </summary>
    public async Task<ReplicationStatus> GetStatusAsync()
    {
        try
        {
            var rows = await _write.Database
                .SqlQueryRaw<ReplicationStatusRaw>(@"
                    SELECT
                        state,
                        sent_lsn::text   AS sent_lsn,
                        replay_lsn::text AS replay_lsn,
                        pg_size_pretty(pg_wal_lsn_diff(sent_lsn, replay_lsn)) AS replication_lag,
                        COALESCE(replay_lag::text, '0')                        AS lag_time
                    FROM pg_stat_replication
                    LIMIT 1
                ")
                .ToListAsync();

            if (!rows.Any())
                return new ReplicationStatus { State = "no_standby_connected", IsStreaming = false };

            var r = rows.First();
            return new ReplicationStatus
            {
                State = r.state,
                SentLsn = r.sent_lsn,
                ReplayLsn = r.replay_lsn,
                ReplicationLag = r.replication_lag,
                LagTime = r.lag_time,
                IsStreaming = r.state == "streaming"
            };
        }
        catch (Exception ex)
        {
            return new ReplicationStatus { State = $"error: {ex.Message}", IsStreaming = false };
        }
    }

    /// <summary>
    /// Gets runtime info from BOTH primary and standby servers.
    /// </summary>
    public async Task<(ServerInfo primary, ServerInfo standby)> GetServersAsync()
    {
        ServerInfo primary, standby;

        try
        {
            var p = await _write.Database
                .SqlQueryRaw<ServerInfoRaw>(@"
                    SELECT
                        'PRIMARY'  AS role,
                        5432       AS port,
                        version()  AS version,
                        pg_is_in_recovery() AS is_in_recovery,
                        (SELECT count(*)::int FROM pg_stat_activity WHERE state = 'active') AS active_connections
                ")
                .FirstOrDefaultAsync();

            primary = new ServerInfo
            {
                Role = "PRIMARY",
                Port = 5432,
                Version = p?.version?.Split(' ').ElementAtOrDefault(1) ?? "16",
                IsInRecovery = false,
                ActiveConnections = p?.active_connections ?? 0
            };
        }
        catch { primary = new ServerInfo { Role = "PRIMARY", Port = 5432, Version = "16" }; }

        try
        {
            var s = await _read.Database
                .SqlQueryRaw<ServerInfoRaw>(@"
                    SELECT
                        'STANDBY'  AS role,
                        5433       AS port,
                        version()  AS version,
                        pg_is_in_recovery() AS is_in_recovery,
                        (SELECT count(*)::int FROM pg_stat_activity WHERE state = 'active') AS active_connections
                ")
                .FirstOrDefaultAsync();

            standby = new ServerInfo
            {
                Role = "STANDBY",
                Port = 5433,
                Version = s?.version?.Split(' ').ElementAtOrDefault(1) ?? "16",
                IsInRecovery = true,
                ActiveConnections = s?.active_connections ?? 0
            };
        }
        catch { standby = new ServerInfo { Role = "STANDBY", Port = 5433, Version = "16", IsInRecovery = true }; }

        return (primary, standby);
    }
}
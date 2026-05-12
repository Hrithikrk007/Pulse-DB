namespace PulseDB.Models;

// ─── Request DTOs ────────────────────────────────────────────────────────────

public class CreateEventDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = "info";
    public string Severity { get; set; } = "info";
    public string Source { get; set; } = string.Empty;
}

public class CreateMetricDto
{
    public string MetricName { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public string Unit { get; set; } = string.Empty;
}

// ─── Response wrappers ───────────────────────────────────────────────────────

public class ApiResponse<T>
{
    public T? Data { get; set; }
    public Meta Meta { get; set; } = new();
}

public class Meta
{
    public string Server { get; set; } = string.Empty;
    public string QueryType { get; set; } = string.Empty;
    public long ExecutionMs { get; set; }
    public int? Count { get; set; }
}

// ─── Replication raw query result types ─────────────────────────────────────

public class ReplicationStatusRaw
{
    public string state { get; set; } = "";
    public string sent_lsn { get; set; } = "";
    public string replay_lsn { get; set; } = "";
    public string replication_lag { get; set; } = "";
    public string lag_time { get; set; } = "";
}

public class ServerInfoRaw
{
    public string role { get; set; } = "";
    public int port { get; set; }
    public string version { get; set; } = "";
    public bool is_in_recovery { get; set; }
    public int active_connections { get; set; }
}

// ─── Replication response types ──────────────────────────────────────────────

public class ReplicationStatus
{
    public string State { get; set; } = string.Empty;
    public string SentLsn { get; set; } = string.Empty;
    public string ReplayLsn { get; set; } = string.Empty;
    public string ReplicationLag { get; set; } = string.Empty;
    public string LagTime { get; set; } = "0";
    public bool IsStreaming { get; set; }
}

public class ServerInfo
{
    public string Role { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Version { get; set; } = string.Empty;
    public bool IsInRecovery { get; set; }
    public int ActiveConnections { get; set; }
}

public class QueryStats
{
    public int TotalQueries { get; set; }
    public int ReadQueries { get; set; }
    public int WriteQueries { get; set; }
    public int StandbyQueries { get; set; }
    public int PrimaryQueries { get; set; }
    public double AvgMs { get; set; }
    public int ReadPct { get; set; }
    public int WritePct { get; set; }
}
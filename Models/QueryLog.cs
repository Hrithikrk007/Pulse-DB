using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PulseDB.Models;

/// <summary>
/// Logs every API call showing which DB server handled it.
/// This is the core proof of Read/Write splitting in action.
/// Always WRITTEN to PRIMARY, READ from STANDBY.
/// </summary>
public class QueryLog
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    /// <summary>READ | WRITE</summary>
    [MaxLength(10)]
    public string QueryType { get; set; } = string.Empty;

    /// <summary>5432 (primary) | 5433 (standby)</summary>
    [MaxLength(10)]
    public string ServerPort { get; set; } = string.Empty;

    /// <summary>PRIMARY | STANDBY</summary>
    [MaxLength(10)]
    public string ServerRole { get; set; } = string.Empty;

    /// <summary>e.g. GET /api/events</summary>
    [MaxLength(200)]
    public string Endpoint { get; set; } = string.Empty;

    public long ExecutionTimeMs { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
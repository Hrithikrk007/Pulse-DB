using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PulseDB.Models;

/// <summary>
/// Time-series metric snapshot (cpu, memory, latency, connections, etc.)
/// Heavy READ workload — always read from STANDBY
/// </summary>
public class Metric
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    /// <summary>cpu | memory | latency | connections | throughput</summary>
    [Required]
    [MaxLength(50)]
    public string MetricName { get; set; } = string.Empty;

    /// <summary>primary | standby | pgbouncer</summary>
    [MaxLength(50)]
    public string Host { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,4)")]
    public decimal Value { get; set; }

    /// <summary>% | ms | conn | req/s | MB</summary>
    [MaxLength(20)]
    public string Unit { get; set; } = string.Empty;

    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
}
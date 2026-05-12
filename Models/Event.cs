using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PulseDB.Models;

/// <summary>
/// Represents a system event (incident, deployment, alert, info)
/// Stored on PRIMARY, read from STANDBY
/// </summary>
public class Event
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    /// <summary>incident | deployment | alert | info</summary>
    [MaxLength(50)]
    public string Category { get; set; } = "info";

    /// <summary>critical | warning | info | success</summary>
    [MaxLength(20)]
    public string Severity { get; set; } = "info";

    /// <summary>Which host/service fired this event</summary>
    [MaxLength(100)]
    public string Source { get; set; } = string.Empty;

    public bool IsResolved { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ResolvedAt { get; set; }
}
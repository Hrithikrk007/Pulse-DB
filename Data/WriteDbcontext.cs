using Microsoft.EntityFrameworkCore;
using PulseDB.Models;
using System.Reflection.Emit;

namespace PulseDB.Data;

/// <summary>
/// WriteDbContext connects to PRIMARY (port 5432).
/// Used for ALL INSERT / UPDATE / DELETE operations.
/// Also used for seeding and migrations.
/// </summary>
public class WriteDbContext : DbContext
{
    public WriteDbContext(DbContextOptions<WriteDbContext> options) : base(options) { }

    public DbSet<Event> Events { get; set; }
    public DbSet<Metric> Metrics { get; set; }
    public DbSet<QueryLog> QueryLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Table names (snake_case convention for PostgreSQL)
        modelBuilder.Entity<Event>().ToTable("events");
        modelBuilder.Entity<Metric>().ToTable("metrics");
        modelBuilder.Entity<QueryLog>().ToTable("query_logs");

        // ── Seed Events ──────────────────────────────────────────
        modelBuilder.Entity<Event>().HasData(
            new Event
            {
                Id = 1,
                Title = "Primary Database Online",
                Description = "PostgreSQL 16 primary server started on port 5432. WAL level set to replica.",
                Category = "deployment",
                Severity = "success",
                Source = "postgres:5432",
                IsResolved = true,
                CreatedAt = new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc),
                ResolvedAt = new DateTime(2026, 1, 1, 8, 0, 5, DateTimeKind.Utc)
            },
            new Event
            {
                Id = 2,
                Title = "Streaming Replication Established",
                Description = "Standby connected to primary. WAL streaming active. Replication lag: 0 bytes.",
                Category = "info",
                Severity = "success",
                Source = "pg_stat_replication",
                IsResolved = true,
                CreatedAt = new DateTime(2026, 1, 1, 8, 5, 0, DateTimeKind.Utc),
                ResolvedAt = new DateTime(2026, 1, 1, 8, 5, 2, DateTimeKind.Utc)
            },
            new Event
            {
                Id = 3,
                Title = "PgBouncer Load Balancer Active",
                Description = "Connection pooler online on port 6432. Pool size: 20. Max clients: 100.",
                Category = "deployment",
                Severity = "success",
                Source = "pgbouncer:6432",
                IsResolved = true,
                CreatedAt = new DateTime(2026, 1, 1, 8, 10, 0, DateTimeKind.Utc),
                ResolvedAt = new DateTime(2026, 1, 1, 8, 10, 1, DateTimeKind.Utc)
            },
            new Event
            {
                Id = 4,
                Title = "High Read Load Detected",
                Description = "Read queries reached 94% of total workload. Standby absorbing load correctly via PgBouncer.",
                Category = "alert",
                Severity = "warning",
                Source = "monitor",
                IsResolved = true,
                CreatedAt = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc),
                ResolvedAt = new DateTime(2026, 1, 1, 10, 30, 0, DateTimeKind.Utc)
            },
            new Event
            {
                Id = 5,
                Title = "Replication Lag Spike",
                Description = "Momentary lag of 512 bytes during bulk insert. Auto-resolved within 200ms.",
                Category = "incident",
                Severity = "warning",
                Source = "postgres:5433",
                IsResolved = true,
                CreatedAt = new DateTime(2026, 1, 1, 11, 0, 0, DateTimeKind.Utc),
                ResolvedAt = new DateTime(2026, 1, 1, 11, 0, 1, DateTimeKind.Utc)
            },
            new Event
            {
                Id = 6,
                Title = "All Systems Operational",
                Description = "Primary, standby, and PgBouncer all healthy. Read/Write splitting functioning correctly.",
                Category = "info",
                Severity = "success",
                Source = "monitor",
                IsResolved = false,
                CreatedAt = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc)
            }
        );

        // ── Seed Metrics ─────────────────────────────────────────
        var metrics = new List<Metric>();
        int id = 1;
        var baseTime = new DateTime(2026, 1, 1, 11, 0, 0, DateTimeKind.Utc);

        string[] hosts = { "primary", "standby" };
        string[] names = { "cpu", "memory", "latency", "connections" };

        foreach (var host in hosts)
        {
            for (int i = 0; i < 20; i++)
            {
                var rng = new Random(id * 7 + i);
                metrics.Add(new Metric { Id = id++, MetricName = "cpu", Host = host, Value = host == "primary" ? (decimal)(30 + rng.NextDouble() * 40) : (decimal)(10 + rng.NextDouble() * 20), Unit = "%", RecordedAt = baseTime.AddMinutes(i * 3) });
                metrics.Add(new Metric { Id = id++, MetricName = "memory", Host = host, Value = (decimal)(40 + rng.NextDouble() * 30), Unit = "%", RecordedAt = baseTime.AddMinutes(i * 3) });
                metrics.Add(new Metric { Id = id++, MetricName = "latency", Host = host, Value = host == "primary" ? (decimal)(1 + rng.NextDouble() * 8) : (decimal)(0.5 + rng.NextDouble() * 3), Unit = "ms", RecordedAt = baseTime.AddMinutes(i * 3) });
                metrics.Add(new Metric { Id = id++, MetricName = "connections", Host = host, Value = host == "primary" ? (decimal)(5 + rng.Next(15)) : (decimal)(2 + rng.Next(8)), Unit = "conn", RecordedAt = baseTime.AddMinutes(i * 3) });
            }
        }

        modelBuilder.Entity<Metric>().HasData(metrics);
    }
}
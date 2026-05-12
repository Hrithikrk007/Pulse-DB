using Microsoft.EntityFrameworkCore;
using PulseDB.Models;
using System.Reflection.Emit;

namespace PulseDB.Data;

/// <summary>
/// ReadDbContext connects to STANDBY (port 5433).
/// Used for ALL SELECT / GET operations.
/// Never runs migrations — standby is read-only, data comes via WAL replication.
/// </summary>
public class ReadDbContext : DbContext
{
    public ReadDbContext(DbContextOptions<ReadDbContext> options) : base(options) { }

    public DbSet<Event> Events { get; set; }
    public DbSet<Metric> Metrics { get; set; }
    public DbSet<QueryLog> QueryLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Must match WriteDbContext table names exactly
        modelBuilder.Entity<Event>().ToTable("events");
        modelBuilder.Entity<Metric>().ToTable("metrics");
        modelBuilder.Entity<QueryLog>().ToTable("query_logs");
    }
}
using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PulseDB.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Severity = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Source = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsResolved = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_events", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "metrics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MetricName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Host = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Value = table.Column<decimal>(type: "numeric(10,4)", nullable: false),
                    Unit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metrics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "query_logs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    QueryType = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ServerPort = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ServerRole = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Endpoint = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ExecutionTimeMs = table.Column<long>(type: "bigint", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_query_logs", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "events",
                columns: new[] { "Id", "Category", "CreatedAt", "Description", "IsResolved", "ResolvedAt", "Severity", "Source", "Title" },
                values: new object[,]
                {
                    { 1, "deployment", new DateTime(2026, 1, 1, 8, 0, 0, 0, DateTimeKind.Utc), "PostgreSQL 16 primary server started on port 5432. WAL level set to replica.", true, new DateTime(2026, 1, 1, 8, 0, 5, 0, DateTimeKind.Utc), "success", "postgres:5432", "Primary Database Online" },
                    { 2, "info", new DateTime(2026, 1, 1, 8, 5, 0, 0, DateTimeKind.Utc), "Standby connected to primary. WAL streaming active. Replication lag: 0 bytes.", true, new DateTime(2026, 1, 1, 8, 5, 2, 0, DateTimeKind.Utc), "success", "pg_stat_replication", "Streaming Replication Established" },
                    { 3, "deployment", new DateTime(2026, 1, 1, 8, 10, 0, 0, DateTimeKind.Utc), "Connection pooler online on port 6432. Pool size: 20. Max clients: 100.", true, new DateTime(2026, 1, 1, 8, 10, 1, 0, DateTimeKind.Utc), "success", "pgbouncer:6432", "PgBouncer Load Balancer Active" },
                    { 4, "alert", new DateTime(2026, 1, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Read queries reached 94% of total workload. Standby absorbing load correctly via PgBouncer.", true, new DateTime(2026, 1, 1, 10, 30, 0, 0, DateTimeKind.Utc), "warning", "monitor", "High Read Load Detected" },
                    { 5, "incident", new DateTime(2026, 1, 1, 11, 0, 0, 0, DateTimeKind.Utc), "Momentary lag of 512 bytes during bulk insert. Auto-resolved within 200ms.", true, new DateTime(2026, 1, 1, 11, 0, 1, 0, DateTimeKind.Utc), "warning", "postgres:5433", "Replication Lag Spike" },
                    { 6, "info", new DateTime(2026, 1, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Primary, standby, and PgBouncer all healthy. Read/Write splitting functioning correctly.", false, null, "success", "monitor", "All Systems Operational" }
                });

            migrationBuilder.InsertData(
                table: "metrics",
                columns: new[] { "Id", "Host", "MetricName", "RecordedAt", "Unit", "Value" },
                values: new object[,]
                {
                    { 1, "primary", "cpu", new DateTime(2026, 1, 1, 11, 0, 0, 0, DateTimeKind.Utc), "%", 45.3288187716756m },
                    { 2, "primary", "memory", new DateTime(2026, 1, 1, 11, 0, 0, 0, DateTimeKind.Utc), "%", 66.1376704816416m },
                    { 3, "primary", "latency", new DateTime(2026, 1, 1, 11, 0, 0, 0, DateTimeKind.Utc), "ms", 6.28750898190192m },
                    { 4, "primary", "connections", new DateTime(2026, 1, 1, 11, 0, 0, 0, DateTimeKind.Utc), "conn", 5m },
                    { 5, "primary", "cpu", new DateTime(2026, 1, 1, 11, 3, 0, 0, DateTimeKind.Utc), "%", 51.3421832310698m },
                    { 6, "primary", "memory", new DateTime(2026, 1, 1, 11, 3, 0, 0, DateTimeKind.Utc), "%", 51.4118677849937m },
                    { 7, "primary", "latency", new DateTime(2026, 1, 1, 11, 3, 0, 0, DateTimeKind.Utc), "ms", 8.45272277270105m },
                    { 8, "primary", "connections", new DateTime(2026, 1, 1, 11, 3, 0, 0, DateTimeKind.Utc), "conn", 8m },
                    { 9, "primary", "cpu", new DateTime(2026, 1, 1, 11, 6, 0, 0, DateTimeKind.Utc), "%", 57.355547690464m },
                    { 10, "primary", "memory", new DateTime(2026, 1, 1, 11, 6, 0, 0, DateTimeKind.Utc), "%", 66.6860650883457m },
                    { 11, "primary", "latency", new DateTime(2026, 1, 1, 11, 6, 0, 0, DateTimeKind.Utc), "ms", 2.61793656350017m },
                    { 12, "primary", "connections", new DateTime(2026, 1, 1, 11, 6, 0, 0, DateTimeKind.Utc), "conn", 11m },
                    { 13, "primary", "cpu", new DateTime(2026, 1, 1, 11, 9, 0, 0, DateTimeKind.Utc), "%", 63.3689121498582m },
                    { 14, "primary", "memory", new DateTime(2026, 1, 1, 11, 9, 0, 0, DateTimeKind.Utc), "%", 51.9602623916977m },
                    { 15, "primary", "latency", new DateTime(2026, 1, 1, 11, 9, 0, 0, DateTimeKind.Utc), "ms", 4.7831503542993m },
                    { 16, "primary", "connections", new DateTime(2026, 1, 1, 11, 9, 0, 0, DateTimeKind.Utc), "conn", 14m },
                    { 17, "primary", "cpu", new DateTime(2026, 1, 1, 11, 12, 0, 0, DateTimeKind.Utc), "%", 69.3822766092523m },
                    { 18, "primary", "memory", new DateTime(2026, 1, 1, 11, 12, 0, 0, DateTimeKind.Utc), "%", 67.2344596950498m },
                    { 19, "primary", "latency", new DateTime(2026, 1, 1, 11, 12, 0, 0, DateTimeKind.Utc), "ms", 6.94836414509842m },
                    { 20, "primary", "connections", new DateTime(2026, 1, 1, 11, 12, 0, 0, DateTimeKind.Utc), "conn", 17m },
                    { 21, "primary", "cpu", new DateTime(2026, 1, 1, 11, 15, 0, 0, DateTimeKind.Utc), "%", 35.3956410686465m },
                    { 22, "primary", "memory", new DateTime(2026, 1, 1, 11, 15, 0, 0, DateTimeKind.Utc), "%", 52.5086569984018m },
                    { 23, "primary", "latency", new DateTime(2026, 1, 1, 11, 15, 0, 0, DateTimeKind.Utc), "ms", 1.11357793589755m },
                    { 24, "primary", "connections", new DateTime(2026, 1, 1, 11, 15, 0, 0, DateTimeKind.Utc), "conn", 5m },
                    { 25, "primary", "cpu", new DateTime(2026, 1, 1, 11, 18, 0, 0, DateTimeKind.Utc), "%", 41.4090055280407m },
                    { 26, "primary", "memory", new DateTime(2026, 1, 1, 11, 18, 0, 0, DateTimeKind.Utc), "%", 67.7828543017539m },
                    { 27, "primary", "latency", new DateTime(2026, 1, 1, 11, 18, 0, 0, DateTimeKind.Utc), "ms", 3.27879172669667m },
                    { 28, "primary", "connections", new DateTime(2026, 1, 1, 11, 18, 0, 0, DateTimeKind.Utc), "conn", 7m },
                    { 29, "primary", "cpu", new DateTime(2026, 1, 1, 11, 21, 0, 0, DateTimeKind.Utc), "%", 47.4223699874349m },
                    { 30, "primary", "memory", new DateTime(2026, 1, 1, 11, 21, 0, 0, DateTimeKind.Utc), "%", 53.0570516051059m },
                    { 31, "primary", "latency", new DateTime(2026, 1, 1, 11, 21, 0, 0, DateTimeKind.Utc), "ms", 5.4440055174958m },
                    { 32, "primary", "connections", new DateTime(2026, 1, 1, 11, 21, 0, 0, DateTimeKind.Utc), "conn", 10m },
                    { 33, "primary", "cpu", new DateTime(2026, 1, 1, 11, 24, 0, 0, DateTimeKind.Utc), "%", 53.4357344468291m },
                    { 34, "primary", "memory", new DateTime(2026, 1, 1, 11, 24, 0, 0, DateTimeKind.Utc), "%", 68.3312489084579m },
                    { 35, "primary", "latency", new DateTime(2026, 1, 1, 11, 24, 0, 0, DateTimeKind.Utc), "ms", 7.60921930829492m },
                    { 36, "primary", "connections", new DateTime(2026, 1, 1, 11, 24, 0, 0, DateTimeKind.Utc), "conn", 13m },
                    { 37, "primary", "cpu", new DateTime(2026, 1, 1, 11, 27, 0, 0, DateTimeKind.Utc), "%", 59.4490989062232m },
                    { 38, "primary", "memory", new DateTime(2026, 1, 1, 11, 27, 0, 0, DateTimeKind.Utc), "%", 53.60544621181m },
                    { 39, "primary", "latency", new DateTime(2026, 1, 1, 11, 27, 0, 0, DateTimeKind.Utc), "ms", 1.77443309909405m },
                    { 40, "primary", "connections", new DateTime(2026, 1, 1, 11, 27, 0, 0, DateTimeKind.Utc), "conn", 16m },
                    { 41, "primary", "cpu", new DateTime(2026, 1, 1, 11, 30, 0, 0, DateTimeKind.Utc), "%", 65.4624633656174m },
                    { 42, "primary", "memory", new DateTime(2026, 1, 1, 11, 30, 0, 0, DateTimeKind.Utc), "%", 68.879643515162m },
                    { 43, "primary", "latency", new DateTime(2026, 1, 1, 11, 30, 0, 0, DateTimeKind.Utc), "ms", 3.93964688989317m },
                    { 44, "primary", "connections", new DateTime(2026, 1, 1, 11, 30, 0, 0, DateTimeKind.Utc), "conn", 19m },
                    { 45, "primary", "cpu", new DateTime(2026, 1, 1, 11, 33, 0, 0, DateTimeKind.Utc), "%", 31.4758278250116m },
                    { 46, "primary", "memory", new DateTime(2026, 1, 1, 11, 33, 0, 0, DateTimeKind.Utc), "%", 54.153840818514m },
                    { 47, "primary", "latency", new DateTime(2026, 1, 1, 11, 33, 0, 0, DateTimeKind.Utc), "ms", 6.1048606806923m },
                    { 48, "primary", "connections", new DateTime(2026, 1, 1, 11, 33, 0, 0, DateTimeKind.Utc), "conn", 7m },
                    { 49, "primary", "cpu", new DateTime(2026, 1, 1, 11, 36, 0, 0, DateTimeKind.Utc), "%", 37.4891922844058m },
                    { 50, "primary", "memory", new DateTime(2026, 1, 1, 11, 36, 0, 0, DateTimeKind.Utc), "%", 69.4280381218661m },
                    { 51, "primary", "latency", new DateTime(2026, 1, 1, 11, 36, 0, 0, DateTimeKind.Utc), "ms", 8.27007447149142m },
                    { 52, "primary", "connections", new DateTime(2026, 1, 1, 11, 36, 0, 0, DateTimeKind.Utc), "conn", 9m },
                    { 53, "primary", "cpu", new DateTime(2026, 1, 1, 11, 39, 0, 0, DateTimeKind.Utc), "%", 43.5025567438m },
                    { 54, "primary", "memory", new DateTime(2026, 1, 1, 11, 39, 0, 0, DateTimeKind.Utc), "%", 54.7022354252181m },
                    { 55, "primary", "latency", new DateTime(2026, 1, 1, 11, 39, 0, 0, DateTimeKind.Utc), "ms", 2.43528826229055m },
                    { 56, "primary", "connections", new DateTime(2026, 1, 1, 11, 39, 0, 0, DateTimeKind.Utc), "conn", 12m },
                    { 57, "primary", "cpu", new DateTime(2026, 1, 1, 11, 42, 0, 0, DateTimeKind.Utc), "%", 49.5159212031942m },
                    { 58, "primary", "memory", new DateTime(2026, 1, 1, 11, 42, 0, 0, DateTimeKind.Utc), "%", 69.9764327285702m },
                    { 59, "primary", "latency", new DateTime(2026, 1, 1, 11, 42, 0, 0, DateTimeKind.Utc), "ms", 4.60050205308967m },
                    { 60, "primary", "connections", new DateTime(2026, 1, 1, 11, 42, 0, 0, DateTimeKind.Utc), "conn", 15m },
                    { 61, "primary", "cpu", new DateTime(2026, 1, 1, 11, 45, 0, 0, DateTimeKind.Utc), "%", 55.5292856625883m },
                    { 62, "primary", "memory", new DateTime(2026, 1, 1, 11, 45, 0, 0, DateTimeKind.Utc), "%", 55.2506300319222m },
                    { 63, "primary", "latency", new DateTime(2026, 1, 1, 11, 45, 0, 0, DateTimeKind.Utc), "ms", 6.7657158438888m },
                    { 64, "primary", "connections", new DateTime(2026, 1, 1, 11, 45, 0, 0, DateTimeKind.Utc), "conn", 18m },
                    { 65, "primary", "cpu", new DateTime(2026, 1, 1, 11, 48, 0, 0, DateTimeKind.Utc), "%", 61.5426501219825m },
                    { 66, "primary", "memory", new DateTime(2026, 1, 1, 11, 48, 0, 0, DateTimeKind.Utc), "%", 40.5248273352742m },
                    { 67, "primary", "latency", new DateTime(2026, 1, 1, 11, 48, 0, 0, DateTimeKind.Utc), "ms", 8.93092963468792m },
                    { 68, "primary", "connections", new DateTime(2026, 1, 1, 11, 48, 0, 0, DateTimeKind.Utc), "conn", 6m },
                    { 69, "primary", "cpu", new DateTime(2026, 1, 1, 11, 51, 0, 0, DateTimeKind.Utc), "%", 67.5560145813767m },
                    { 70, "primary", "memory", new DateTime(2026, 1, 1, 11, 51, 0, 0, DateTimeKind.Utc), "%", 55.7990246386263m },
                    { 71, "primary", "latency", new DateTime(2026, 1, 1, 11, 51, 0, 0, DateTimeKind.Utc), "ms", 3.09614342548705m },
                    { 72, "primary", "connections", new DateTime(2026, 1, 1, 11, 51, 0, 0, DateTimeKind.Utc), "conn", 9m },
                    { 73, "primary", "cpu", new DateTime(2026, 1, 1, 11, 54, 0, 0, DateTimeKind.Utc), "%", 33.5693790407709m },
                    { 74, "primary", "memory", new DateTime(2026, 1, 1, 11, 54, 0, 0, DateTimeKind.Utc), "%", 41.0732219419783m },
                    { 75, "primary", "latency", new DateTime(2026, 1, 1, 11, 54, 0, 0, DateTimeKind.Utc), "ms", 5.26135721628617m },
                    { 76, "primary", "connections", new DateTime(2026, 1, 1, 11, 54, 0, 0, DateTimeKind.Utc), "conn", 12m },
                    { 77, "primary", "cpu", new DateTime(2026, 1, 1, 11, 57, 0, 0, DateTimeKind.Utc), "%", 39.5827435001651m },
                    { 78, "primary", "memory", new DateTime(2026, 1, 1, 11, 57, 0, 0, DateTimeKind.Utc), "%", 56.3474192453303m },
                    { 79, "primary", "latency", new DateTime(2026, 1, 1, 11, 57, 0, 0, DateTimeKind.Utc), "ms", 7.4265710070853m },
                    { 80, "primary", "connections", new DateTime(2026, 1, 1, 11, 57, 0, 0, DateTimeKind.Utc), "conn", 14m },
                    { 81, "standby", "cpu", new DateTime(2026, 1, 1, 11, 0, 0, 0, DateTimeKind.Utc), "%", 28.8279283041264m },
                    { 82, "standby", "memory", new DateTime(2026, 1, 1, 11, 0, 0, 0, DateTimeKind.Utc), "%", 45.5704459946465m },
                    { 83, "standby", "latency", new DateTime(2026, 1, 1, 11, 0, 0, 0, DateTimeKind.Utc), "ms", 0.782639870551713m },
                    { 84, "standby", "connections", new DateTime(2026, 1, 1, 11, 0, 0, 0, DateTimeKind.Utc), "conn", 6m },
                    { 85, "standby", "cpu", new DateTime(2026, 1, 1, 11, 3, 0, 0, DateTimeKind.Utc), "%", 11.8346105338235m },
                    { 86, "standby", "memory", new DateTime(2026, 1, 1, 11, 3, 0, 0, DateTimeKind.Utc), "%", 60.8446432979985m },
                    { 87, "standby", "latency", new DateTime(2026, 1, 1, 11, 3, 0, 0, DateTimeKind.Utc), "ms", 1.59459504210138m },
                    { 88, "standby", "connections", new DateTime(2026, 1, 1, 11, 3, 0, 0, DateTimeKind.Utc), "conn", 8m },
                    { 89, "standby", "cpu", new DateTime(2026, 1, 1, 11, 6, 0, 0, DateTimeKind.Utc), "%", 14.8412927635206m },
                    { 90, "standby", "memory", new DateTime(2026, 1, 1, 11, 6, 0, 0, DateTimeKind.Utc), "%", 46.1188406013506m },
                    { 91, "standby", "latency", new DateTime(2026, 1, 1, 11, 6, 0, 0, DateTimeKind.Utc), "ms", 2.40655021365106m },
                    { 92, "standby", "connections", new DateTime(2026, 1, 1, 11, 6, 0, 0, DateTimeKind.Utc), "conn", 9m },
                    { 93, "standby", "cpu", new DateTime(2026, 1, 1, 11, 9, 0, 0, DateTimeKind.Utc), "%", 17.8479749932177m },
                    { 94, "standby", "memory", new DateTime(2026, 1, 1, 11, 9, 0, 0, DateTimeKind.Utc), "%", 61.3930379047026m },
                    { 95, "standby", "latency", new DateTime(2026, 1, 1, 11, 9, 0, 0, DateTimeKind.Utc), "ms", 3.21850538520073m },
                    { 96, "standby", "connections", new DateTime(2026, 1, 1, 11, 9, 0, 0, DateTimeKind.Utc), "conn", 3m },
                    { 97, "standby", "cpu", new DateTime(2026, 1, 1, 11, 12, 0, 0, DateTimeKind.Utc), "%", 20.8546572229148m },
                    { 98, "standby", "memory", new DateTime(2026, 1, 1, 11, 12, 0, 0, DateTimeKind.Utc), "%", 46.6672352080546m },
                    { 99, "standby", "latency", new DateTime(2026, 1, 1, 11, 12, 0, 0, DateTimeKind.Utc), "ms", 1.0304605567504m },
                    { 100, "standby", "connections", new DateTime(2026, 1, 1, 11, 12, 0, 0, DateTimeKind.Utc), "conn", 4m },
                    { 101, "standby", "cpu", new DateTime(2026, 1, 1, 11, 15, 0, 0, DateTimeKind.Utc), "%", 23.8613394526119m },
                    { 102, "standby", "memory", new DateTime(2026, 1, 1, 11, 15, 0, 0, DateTimeKind.Utc), "%", 61.9414325114067m },
                    { 103, "standby", "latency", new DateTime(2026, 1, 1, 11, 15, 0, 0, DateTimeKind.Utc), "ms", 1.84241572830007m },
                    { 104, "standby", "connections", new DateTime(2026, 1, 1, 11, 15, 0, 0, DateTimeKind.Utc), "conn", 6m },
                    { 105, "standby", "cpu", new DateTime(2026, 1, 1, 11, 18, 0, 0, DateTimeKind.Utc), "%", 26.868021682309m },
                    { 106, "standby", "memory", new DateTime(2026, 1, 1, 11, 18, 0, 0, DateTimeKind.Utc), "%", 47.2156298147587m },
                    { 107, "standby", "latency", new DateTime(2026, 1, 1, 11, 18, 0, 0, DateTimeKind.Utc), "ms", 2.65437089984974m },
                    { 108, "standby", "connections", new DateTime(2026, 1, 1, 11, 18, 0, 0, DateTimeKind.Utc), "conn", 7m },
                    { 109, "standby", "cpu", new DateTime(2026, 1, 1, 11, 21, 0, 0, DateTimeKind.Utc), "%", 29.8747039120061m },
                    { 110, "standby", "memory", new DateTime(2026, 1, 1, 11, 21, 0, 0, DateTimeKind.Utc), "%", 62.4898271181108m },
                    { 111, "standby", "latency", new DateTime(2026, 1, 1, 11, 21, 0, 0, DateTimeKind.Utc), "ms", 3.46632607139942m },
                    { 112, "standby", "connections", new DateTime(2026, 1, 1, 11, 21, 0, 0, DateTimeKind.Utc), "conn", 9m },
                    { 113, "standby", "cpu", new DateTime(2026, 1, 1, 11, 24, 0, 0, DateTimeKind.Utc), "%", 12.8813861417032m },
                    { 114, "standby", "memory", new DateTime(2026, 1, 1, 11, 24, 0, 0, DateTimeKind.Utc), "%", 47.7640244214628m },
                    { 115, "standby", "latency", new DateTime(2026, 1, 1, 11, 24, 0, 0, DateTimeKind.Utc), "ms", 1.27828124294909m },
                    { 116, "standby", "connections", new DateTime(2026, 1, 1, 11, 24, 0, 0, DateTimeKind.Utc), "conn", 2m },
                    { 117, "standby", "cpu", new DateTime(2026, 1, 1, 11, 27, 0, 0, DateTimeKind.Utc), "%", 15.8880683714003m },
                    { 118, "standby", "memory", new DateTime(2026, 1, 1, 11, 27, 0, 0, DateTimeKind.Utc), "%", 63.0382217248148m },
                    { 119, "standby", "latency", new DateTime(2026, 1, 1, 11, 27, 0, 0, DateTimeKind.Utc), "ms", 2.09023641449876m },
                    { 120, "standby", "connections", new DateTime(2026, 1, 1, 11, 27, 0, 0, DateTimeKind.Utc), "conn", 4m },
                    { 121, "standby", "cpu", new DateTime(2026, 1, 1, 11, 30, 0, 0, DateTimeKind.Utc), "%", 18.8947506010974m },
                    { 122, "standby", "memory", new DateTime(2026, 1, 1, 11, 30, 0, 0, DateTimeKind.Utc), "%", 48.3124190281669m },
                    { 123, "standby", "latency", new DateTime(2026, 1, 1, 11, 30, 0, 0, DateTimeKind.Utc), "ms", 2.90219158604843m },
                    { 124, "standby", "connections", new DateTime(2026, 1, 1, 11, 30, 0, 0, DateTimeKind.Utc), "conn", 5m },
                    { 125, "standby", "cpu", new DateTime(2026, 1, 1, 11, 33, 0, 0, DateTimeKind.Utc), "%", 21.9014328307944m },
                    { 126, "standby", "memory", new DateTime(2026, 1, 1, 11, 33, 0, 0, DateTimeKind.Utc), "%", 63.5866163315189m },
                    { 127, "standby", "latency", new DateTime(2026, 1, 1, 11, 33, 0, 0, DateTimeKind.Utc), "ms", 0.714146757598103m },
                    { 128, "standby", "connections", new DateTime(2026, 1, 1, 11, 33, 0, 0, DateTimeKind.Utc), "conn", 7m },
                    { 129, "standby", "cpu", new DateTime(2026, 1, 1, 11, 36, 0, 0, DateTimeKind.Utc), "%", 24.9081150604915m },
                    { 130, "standby", "memory", new DateTime(2026, 1, 1, 11, 36, 0, 0, DateTimeKind.Utc), "%", 48.860813634871m },
                    { 131, "standby", "latency", new DateTime(2026, 1, 1, 11, 36, 0, 0, DateTimeKind.Utc), "ms", 1.52610192914778m },
                    { 132, "standby", "connections", new DateTime(2026, 1, 1, 11, 36, 0, 0, DateTimeKind.Utc), "conn", 8m },
                    { 133, "standby", "cpu", new DateTime(2026, 1, 1, 11, 39, 0, 0, DateTimeKind.Utc), "%", 27.9147972901886m },
                    { 134, "standby", "memory", new DateTime(2026, 1, 1, 11, 39, 0, 0, DateTimeKind.Utc), "%", 64.135010938223m },
                    { 135, "standby", "latency", new DateTime(2026, 1, 1, 11, 39, 0, 0, DateTimeKind.Utc), "ms", 2.33805710069745m },
                    { 136, "standby", "connections", new DateTime(2026, 1, 1, 11, 39, 0, 0, DateTimeKind.Utc), "conn", 2m },
                    { 137, "standby", "cpu", new DateTime(2026, 1, 1, 11, 42, 0, 0, DateTimeKind.Utc), "%", 10.9214795198857m },
                    { 138, "standby", "memory", new DateTime(2026, 1, 1, 11, 42, 0, 0, DateTimeKind.Utc), "%", 49.409208241575m },
                    { 139, "standby", "latency", new DateTime(2026, 1, 1, 11, 42, 0, 0, DateTimeKind.Utc), "ms", 3.15001227224712m },
                    { 140, "standby", "connections", new DateTime(2026, 1, 1, 11, 42, 0, 0, DateTimeKind.Utc), "conn", 3m },
                    { 141, "standby", "cpu", new DateTime(2026, 1, 1, 11, 45, 0, 0, DateTimeKind.Utc), "%", 13.9281617495828m },
                    { 142, "standby", "memory", new DateTime(2026, 1, 1, 11, 45, 0, 0, DateTimeKind.Utc), "%", 64.6834055449271m },
                    { 143, "standby", "latency", new DateTime(2026, 1, 1, 11, 45, 0, 0, DateTimeKind.Utc), "ms", 0.961967443796791m },
                    { 144, "standby", "connections", new DateTime(2026, 1, 1, 11, 45, 0, 0, DateTimeKind.Utc), "conn", 5m },
                    { 145, "standby", "cpu", new DateTime(2026, 1, 1, 11, 48, 0, 0, DateTimeKind.Utc), "%", 16.9348439792799m },
                    { 146, "standby", "memory", new DateTime(2026, 1, 1, 11, 48, 0, 0, DateTimeKind.Utc), "%", 49.9576028482791m },
                    { 147, "standby", "latency", new DateTime(2026, 1, 1, 11, 48, 0, 0, DateTimeKind.Utc), "ms", 1.77392261534646m },
                    { 148, "standby", "connections", new DateTime(2026, 1, 1, 11, 48, 0, 0, DateTimeKind.Utc), "conn", 6m },
                    { 149, "standby", "cpu", new DateTime(2026, 1, 1, 11, 51, 0, 0, DateTimeKind.Utc), "%", 19.941526208977m },
                    { 150, "standby", "memory", new DateTime(2026, 1, 1, 11, 51, 0, 0, DateTimeKind.Utc), "%", 65.2318001516312m },
                    { 151, "standby", "latency", new DateTime(2026, 1, 1, 11, 51, 0, 0, DateTimeKind.Utc), "ms", 2.58587778689614m },
                    { 152, "standby", "connections", new DateTime(2026, 1, 1, 11, 51, 0, 0, DateTimeKind.Utc), "conn", 8m },
                    { 153, "standby", "cpu", new DateTime(2026, 1, 1, 11, 54, 0, 0, DateTimeKind.Utc), "%", 22.9482084386741m },
                    { 154, "standby", "memory", new DateTime(2026, 1, 1, 11, 54, 0, 0, DateTimeKind.Utc), "%", 50.5059974549832m },
                    { 155, "standby", "latency", new DateTime(2026, 1, 1, 11, 54, 0, 0, DateTimeKind.Utc), "ms", 3.39783295844581m },
                    { 156, "standby", "connections", new DateTime(2026, 1, 1, 11, 54, 0, 0, DateTimeKind.Utc), "conn", 9m },
                    { 157, "standby", "cpu", new DateTime(2026, 1, 1, 11, 57, 0, 0, DateTimeKind.Utc), "%", 25.9548906683712m },
                    { 158, "standby", "memory", new DateTime(2026, 1, 1, 11, 57, 0, 0, DateTimeKind.Utc), "%", 65.7801947583352m },
                    { 159, "standby", "latency", new DateTime(2026, 1, 1, 11, 57, 0, 0, DateTimeKind.Utc), "ms", 1.20978812999548m },
                    { 160, "standby", "connections", new DateTime(2026, 1, 1, 11, 57, 0, 0, DateTimeKind.Utc), "conn", 3m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "events");

            migrationBuilder.DropTable(
                name: "metrics");

            migrationBuilder.DropTable(
                name: "query_logs");
        }
    }
}

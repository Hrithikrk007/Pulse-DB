using Microsoft.EntityFrameworkCore;
using PulseDB.Data;
using PulseDB.Services;

var builder = WebApplication.CreateBuilder(args);

const string WriteConn = "Host=172.19.40.215;Port=5432;Database=pulsedb;Username=postgres;Password=pgpass123;Include Error Detail=true";
const string ReadConn = "Host=172.19.40.215;Port=5433;Database=pulsedb;Username=postgres;Password=pgpass123;Include Error Detail=true";

builder.Services.AddDbContext<WriteDbContext>(opt => opt.UseNpgsql(WriteConn));
builder.Services.AddDbContext<ReadDbContext>(opt => opt.UseNpgsql(ReadConn));

builder.Services.AddScoped<IQueryLogService, QueryLogService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IMetricService, MetricService>();
builder.Services.AddScoped<IReplicationService, ReplicationService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "PulseDB API",
        Version = "v1",
        Description = "Demonstrates PostgreSQL Streaming Replication + PgBouncer Read/Write splitting."
    });
});

builder.Services.AddCors(opt =>
    opt.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WriteDbContext>();
    db.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI(c => {
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PulseDB API v1");
    c.RoutePrefix = "swagger";
});

app.UseCors("AllowAll");
app.UseStaticFiles();
app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run("http://0.0.0.0:5000");
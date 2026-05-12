using Microsoft.AspNetCore.Mvc;
using PulseDB.Models;
using PulseDB.Services;

namespace PulseDB.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EventsController : ControllerBase
{
    private readonly IEventService _events;

    public EventsController(IEventService events) => _events = events;

    /// <summary>
    /// Get all events. Optionally filter by severity or category.
    /// READ → routed to STANDBY :5433
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? severity, [FromQuery] string? category)
    {
        var (data, ms) = await _events.GetAllAsync(severity, category);
        return Ok(new ApiResponse<List<Event>>
        {
            Data = data,
            Meta = new Meta { Server = "STANDBY:5433", QueryType = "READ", ExecutionMs = ms, Count = data.Count }
        });
    }

    /// <summary>
    /// Get a single event by ID.
    /// READ → routed to STANDBY :5433
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var (data, ms) = await _events.GetByIdAsync(id);
        if (data == null) return NotFound(new { message = $"Event {id} not found" });
        return Ok(new ApiResponse<Event>
        {
            Data = data,
            Meta = new Meta { Server = "STANDBY:5433", QueryType = "READ", ExecutionMs = ms }
        });
    }

    /// <summary>
    /// Get event count summary grouped by severity and category.
    /// READ → routed to STANDBY :5433
    /// </summary>
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var (data, ms) = await _events.GetSummaryAsync();
        return Ok(new ApiResponse<object>
        {
            Data = data,
            Meta = new Meta { Server = "STANDBY:5433", QueryType = "READ", ExecutionMs = ms }
        });
    }

    /// <summary>
    /// Create a new event.
    /// WRITE → routed to PRIMARY :5432 → replicated to STANDBY via WAL
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEventDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest(new { message = "Title is required" });

        var (data, ms) = await _events.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = data.Id }, new ApiResponse<Event>
        {
            Data = data,
            Meta = new Meta { Server = "PRIMARY:5432", QueryType = "WRITE", ExecutionMs = ms }
        });
    }

    /// <summary>
    /// Mark an event as resolved.
    /// WRITE → routed to PRIMARY :5432
    /// </summary>
    [HttpPatch("{id:int}/resolve")]
    public async Task<IActionResult> Resolve(int id)
    {
        var (data, ms) = await _events.ResolveAsync(id);
        if (data == null) return NotFound(new { message = $"Event {id} not found" });
        return Ok(new ApiResponse<Event>
        {
            Data = data,
            Meta = new Meta { Server = "PRIMARY:5432", QueryType = "WRITE", ExecutionMs = ms }
        });
    }

    /// <summary>
    /// Delete an event permanently.
    /// WRITE → routed to PRIMARY :5432
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (success, ms) = await _events.DeleteAsync(id);
        if (!success) return NotFound(new { message = $"Event {id} not found" });
        return Ok(new { message = "Event deleted", Meta = new Meta { Server = "PRIMARY:5432", QueryType = "WRITE", ExecutionMs = ms } });
    }
}
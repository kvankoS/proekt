using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UAVTelemetry.Domain;
using UAVTelemetry.Infrastructure.Data;

namespace UAVTelemetry.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessionsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public SessionsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var sessions = await _db.Sessions
                .Select(s => new SessionDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    StartedAt = s.StartedAt,
                    EndedAt = s.EndedAt,
                    SampleCount = _db.TelemetrySamples.Count(ts => ts.SessionId == s.Id)
                })
                .ToListAsync();
            return Ok(sessions);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var session = await _db.Sessions.FindAsync(id);
            if (session == null) return NotFound();
            return Ok(session);
        }

        [HttpPost]
        public async Task<IActionResult> Create()
        {
            var session = new Session
            {
                Name = $"Flight_{DateTime.Now:yyyyMMdd_HHmmss}"
            };
            _db.Sessions.Add(session);
            await _db.SaveChangesAsync();
            return Ok(session);
        }

        [HttpPut("{id}/stop")]
        public async Task<IActionResult> Stop(Guid id)
        {
            var session = await _db.Sessions.FindAsync(id);
            if (session == null) return NotFound();

            session.EndedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(session);
        }

        [HttpPost("{sessionId}/telemetry")]
        public async Task<IActionResult> SaveTelemetry(Guid sessionId, [FromBody] TelemetryData data)
        {
            var session = await _db.Sessions.FindAsync(sessionId);
            if (session == null) return NotFound();

            var sample = new TelemetrySample
            {
                SessionId = sessionId,
                Timestamp = DateTime.UtcNow,
                GroundSpeed = data.Speed,
                BatteryVoltage = data.Voltage,
                LinkQuality = data.SignalQuality
            };

            _db.TelemetrySamples.Add(sample);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var session = await _db.Sessions.FindAsync(id);
            if (session == null) return NotFound();

            _db.Sessions.Remove(session);
            await _db.SaveChangesAsync();
            return Ok();
        }

        public class SessionDto
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = "";
            public DateTime StartedAt { get; set; }
            public DateTime? EndedAt { get; set; }
            public int SampleCount { get; set; }
        }

        public class TelemetryData
        {
            public double Altitude { get; set; }
            public double Speed { get; set; }
            public double Voltage { get; set; }
            public int SignalQuality { get; set; }
        }
    }
}
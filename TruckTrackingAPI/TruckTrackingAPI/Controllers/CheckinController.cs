using Microsoft.AspNetCore.Mvc;
using TruckTrackingAPI.Services;

namespace TruckTrackingAPI.Controllers
{
    [ApiController]
    [Route("api")]
    public class CheckinController : ControllerBase
    {
        private readonly TrackingService _service;
        public CheckinController(TrackingService service) => _service = service;

        // Dispatcher-style call:
        [HttpPost("vehicles/{vehicleId}/checkpoints/{checkpointId}/arrival")]
        public IActionResult LogArrival(int vehicleId, int checkpointId, [FromBody] ArrivalDto body)
        {
            try
            {
                var newEta = _service.UpdateCheckpointArrival(vehicleId, checkpointId, body.ActualArrival);
                return Ok(new { message = "Arrival logged", expectedArrival = newEta });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // Driver-style call (alternate)
        [HttpPost("checkin")]
        public IActionResult Checkin([FromBody] CheckinDto body)
        {
            try
            {
                var newEta = _service.UpdateCheckpointArrival(body.VehicleId, body.CheckpointId, body.ActualArrival, body.LocationDescription);
                return Ok(new { message = "Check-in recorded", expectedArrival = newEta });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        public class ArrivalDto { public DateTime ActualArrival { get; set; } }
        public class CheckinDto { public int VehicleId { get; set; } public int CheckpointId { get; set; } public DateTime ActualArrival { get; set; } public string? LocationDescription { get; set; } }
    }
}

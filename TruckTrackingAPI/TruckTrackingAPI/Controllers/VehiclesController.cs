using Microsoft.AspNetCore.Mvc;
using TruckTrackingAPI.Data;

namespace TruckTrackingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        private readonly InMemoryStore _store;
        public VehiclesController(InMemoryStore store) => _store = store;

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _store.Vehicles.Select(v => new
            {
                v.VehicleId,
                v.DriverName,
                v.Destination,
                v.PlannedArrival,
                v.ExpectedArrival,
                v.Status
            }).ToList();

            return Ok(list);
        }

        [HttpGet("{vehicleId}/checkpoints")]
        public IActionResult GetCheckpoints(int vehicleId)
        {
            var cps = _store.GetCheckpointsForVehicle(vehicleId)
                .Select(c => new
                {
                    c.CheckpointId,
                    c.Sequence,
                    c.Name,
                    c.PlannedArrival,
                    c.ActualArrival
                }).ToList();

            return Ok(cps);
        }
    }
}

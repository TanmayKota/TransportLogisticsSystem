using System;

namespace TruckTrackingAPI.Models
{
    public class Checkpoint
    {
        public int CheckpointId { get; set; }
        public int VehicleId { get; set; }

        public int Sequence { get; set; }
        public string Name { get; set; } = "";
        public DateTime PlannedArrival { get; set; }
        public DateTime? ActualArrival { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}

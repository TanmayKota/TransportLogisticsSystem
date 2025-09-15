using System;
using System.Collections.Generic;

namespace TruckTrackingAPI.Models
{
    public class Vehicle
    {
        public int VehicleId { get; set; }
        public string DriverName { get; set; } = "";
        public string Destination { get; set; } = "";

        public DateTime PlannedArrival { get; set; }
        public DateTime ExpectedArrival { get; set; }

        public string Status { get; set; } = "On time";

        public List<Checkpoint> Checkpoints { get; set; } = new();
        public List<Position> Positions { get; set; } = new();
    }
}

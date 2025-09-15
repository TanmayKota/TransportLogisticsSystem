using System;

namespace TruckTrackingAPI.Models
{
    public class Position
    {
        public int PositionId { get; set; }
        public int VehicleId { get; set; }
        public string CurrentLocation { get; set; } = "";
        public DateTime TimeLogged { get; set; }
    }
}

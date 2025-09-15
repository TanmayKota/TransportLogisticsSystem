using System;
using System.Linq;
using TruckTrackingAPI.Data;
using TruckTrackingAPI.Models;

namespace TruckTrackingAPI.Services
{
    public class TrackingService
    {
        private readonly InMemoryStore _store;

        public TrackingService(InMemoryStore store)
        {
            _store = store;
        }

        /// <summary>
        /// Logs actual arrival at checkpoint and updates vehicle expected arrival and status.
        /// Returns new expected arrival.
        /// </summary>
        public DateTime UpdateCheckpointArrival(int vehicleId, int checkpointId, DateTime actualArrival, string? locationDescription = null)
        {
            var vehicle = _store.GetVehicle(vehicleId)
                ?? throw new ArgumentException("Vehicle not found");

            var checkpoint = _store.GetCheckpoint(vehicleId, checkpointId)
                ?? throw new ArgumentException("Checkpoint not found for this vehicle");

            // Set actual arrival on checkpoint
            checkpoint.ActualArrival = actualArrival;
            _store.SaveCheckpoint(checkpoint);

            // Add a position log
            _store.AddPosition(new Position
            {
                VehicleId = vehicleId,
                CurrentLocation = locationDescription ?? checkpoint.Name,
                TimeLogged = actualArrival
            });

            // Compute remaining planned duration from this checkpoint to final arrival
            var remainingPlanned = vehicle.PlannedArrival - checkpoint.PlannedArrival;
            if (remainingPlanned < TimeSpan.Zero) remainingPlanned = TimeSpan.Zero;

            // New expected final arrival
            var newExpected = actualArrival + remainingPlanned;
            vehicle.ExpectedArrival = newExpected;

            // Update status
            if (newExpected > vehicle.PlannedArrival) vehicle.Status = "Delayed";
            else if (newExpected < vehicle.PlannedArrival) vehicle.Status = "Early";
            else vehicle.Status = "On time";

            // Refresh vehicle checkpoint list
            vehicle.Checkpoints = _store.GetCheckpointsForVehicle(vehicleId).ToList();

            _store.SaveVehicle(vehicle);

            return newExpected;
        }
    }
}

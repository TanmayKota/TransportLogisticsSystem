using System;
using System.Collections.Generic;
using System.Linq;
using TruckTrackingAPI.Models;

namespace TruckTrackingAPI.Data
{
    // Thread-safe in-memory store for demo / development use.
    public class InMemoryStore
    {
        private readonly object _lock = new();
        private int _nextVehicleId = 1;
        private int _nextCheckpointId = 1;
        private int _nextPositionId = 1;

        public List<Vehicle> Vehicles { get; } = new();
        public List<Checkpoint> Checkpoints { get; } = new();
        public List<Position> Positions { get; } = new();

        public InMemoryStore()
        {
            SeedDemoData();
        }

        private void SeedDemoData()
        {
            lock (_lock)
            {
                var now = DateTime.Now;

                // === Vehicle 1: John (Berlin) ===
                var v1 = new Vehicle
                {
                    VehicleId = _nextVehicleId++,
                    DriverName = "John",
                    Destination = "Berlin",
                    PlannedArrival = now.AddHours(6),
                    ExpectedArrival = now.AddHours(6),
                    Status = "On time"
                };

                // === Vehicle 2: Maria (Munich) ===
                var v2 = new Vehicle
                {
                    VehicleId = _nextVehicleId++,
                    DriverName = "Maria",
                    Destination = "Munich",
                    PlannedArrival = now.AddHours(9),
                    ExpectedArrival = now.AddHours(9),
                    Status = "On time"
                };

                // === Vehicle 3: Ali (Hamburg, delayed) ===
                var v3 = new Vehicle
                {
                    VehicleId = _nextVehicleId++,
                    DriverName = "Ali",
                    Destination = "Hamburg",
                    PlannedArrival = now.AddHours(6),
                    ExpectedArrival = now.AddHours(7),
                    Status = "Delayed"
                };

                // === Vehicle 4: Sophia (Frankfurt, early) ===
                var v4 = new Vehicle
                {
                    VehicleId = _nextVehicleId++,
                    DriverName = "Sophia",
                    Destination = "Frankfurt",
                    PlannedArrival = now.AddHours(7),
                    ExpectedArrival = now.AddHours(6.5),
                    Status = "Early"
                };

                // === Vehicle 5: Lukas (Cologne, on time) ===
                var v5 = new Vehicle
                {
                    VehicleId = _nextVehicleId++,
                    DriverName = "Lukas",
                    Destination = "Cologne",
                    PlannedArrival = now.AddHours(9),
                    ExpectedArrival = now.AddHours(9),
                    Status = "On time"
                };

                Vehicles.AddRange(new[] { v1, v2, v3, v4, v5 });

                // === Checkpoints for each vehicle ===
                var cps = new List<Checkpoint>
                {
                    // John
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v1.VehicleId, Sequence = 1, Name = "Leipzig", PlannedArrival = now.AddHours(1) },
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v1.VehicleId, Sequence = 2, Name = "Potsdam", PlannedArrival = now.AddHours(3) },
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v1.VehicleId, Sequence = 3, Name = "Berlin (final)", PlannedArrival = now.AddHours(6) },

                    // Maria
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v2.VehicleId, Sequence = 1, Name = "Nuremberg", PlannedArrival = now.AddHours(2) },
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v2.VehicleId, Sequence = 2, Name = "Ingolstadt", PlannedArrival = now.AddHours(5) },
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v2.VehicleId, Sequence = 3, Name = "Munich (final)", PlannedArrival = now.AddHours(9) },

                    // Ali (already late in Hannover)
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v3.VehicleId, Sequence = 1, Name = "Hannover", PlannedArrival = now.AddHours(2), ActualArrival = now.AddHours(2.5) },
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v3.VehicleId, Sequence = 2, Name = "Lüneburg", PlannedArrival = now.AddHours(4) },
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v3.VehicleId, Sequence = 3, Name = "Hamburg (final)", PlannedArrival = now.AddHours(6) },

                    // Sophia (early in Mannheim)
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v4.VehicleId, Sequence = 1, Name = "Mannheim", PlannedArrival = now.AddHours(2), ActualArrival = now.AddHours(1.5) },
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v4.VehicleId, Sequence = 2, Name = "Darmstadt", PlannedArrival = now.AddHours(5) },
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v4.VehicleId, Sequence = 3, Name = "Frankfurt (final)", PlannedArrival = now.AddHours(7) },

                    // Lukas
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v5.VehicleId, Sequence = 1, Name = "Düsseldorf", PlannedArrival = now.AddHours(3) },
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v5.VehicleId, Sequence = 2, Name = "Bonn", PlannedArrival = now.AddHours(6) },
                    new Checkpoint { CheckpointId = _nextCheckpointId++, VehicleId = v5.VehicleId, Sequence = 3, Name = "Cologne (final)", PlannedArrival = now.AddHours(9) }
                };

                Checkpoints.AddRange(cps);

                // attach checkpoint lists to vehicles
                foreach (var v in Vehicles)
                {
                    v.Checkpoints = Checkpoints
                        .Where(c => c.VehicleId == v.VehicleId)
                        .OrderBy(c => c.Sequence)
                        .ToList();
                }

                // Initial positions
                Positions.Add(new Position
                {
                    PositionId = _nextPositionId++,
                    VehicleId = v1.VehicleId,
                    CurrentLocation = "A9 near Leipzig",
                    TimeLogged = now.AddMinutes(-30)
                });

                Positions.Add(new Position
                {
                    PositionId = _nextPositionId++,
                    VehicleId = v3.VehicleId,
                    CurrentLocation = "Near Hannover",
                    TimeLogged = now.AddMinutes(-10)
                });
            }
        }

        public Vehicle? GetVehicle(int vehicleId)
        {
            lock (_lock) { return Vehicles.FirstOrDefault(v => v.VehicleId == vehicleId); }
        }

        public Checkpoint? GetCheckpoint(int vehicleId, int checkpointId)
        {
            lock (_lock) { return Checkpoints.FirstOrDefault(c => c.VehicleId == vehicleId && c.CheckpointId == checkpointId); }
        }

        public IEnumerable<Checkpoint> GetCheckpointsForVehicle(int vehicleId)
        {
            lock (_lock) { return Checkpoints.Where(c => c.VehicleId == vehicleId).OrderBy(c => c.Sequence).ToList(); }
        }

        public void AddPosition(Position p)
        {
            lock (_lock)
            {
                p.PositionId = _nextPositionId++;
                Positions.Add(p);
            }
        }

        public void SaveVehicle(Vehicle v)
        {
            lock (_lock)
            {
                var idx = Vehicles.FindIndex(x => x.VehicleId == v.VehicleId);
                if (idx >= 0) Vehicles[idx] = v;
                else Vehicles.Add(v);
            }
        }

        public void SaveCheckpoint(Checkpoint c)
        {
            lock (_lock)
            {
                var idx = Checkpoints.FindIndex(x => x.CheckpointId == c.CheckpointId && x.VehicleId == c.VehicleId);
                if (idx >= 0) Checkpoints[idx] = c;
                else Checkpoints.Add(c);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace TransportLogisticsApp
{
    public partial class MainWindow : Window
    {
        private readonly HttpClient _http;
        private DispatcherTimer _refreshTimer;

        public MainWindow()
        {
            InitializeComponent();
            _http = new HttpClient { BaseAddress = new Uri("https://localhost:7133/") };
            Loaded += MainWindow_Loaded;

            // Optional: auto-refresh every 15 seconds
            _refreshTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(15) };
            _refreshTimer.Tick += async (_, __) => await LoadVehicles();
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadVehicles();
            _refreshTimer.Start();
        }

        private async Task LoadVehicles()
        {
            try
            {
                var vehicles = await _http.GetFromJsonAsync<List<VehicleDto>>("api/vehicles");
                VehiclesGrid.ItemsSource = vehicles;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load vehicles: " + ex.Message);
            }
        }

        private async void VehiclesGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (VehiclesGrid.SelectedItem == null) return;
            if (VehiclesGrid.SelectedItem is VehicleDto v)
            {
                try
                {
                    var cps = await _http.GetFromJsonAsync<List<CheckpointDto>>(
                        $"api/vehicles/{v.VehicleId}/checkpoints");
                    CheckpointGrid.ItemsSource = cps;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load checkpoints: " + ex.Message);
                }
            }
        }

        // ✅ New: Log Arrival button handler
        private async void BtnLogNow_Click(object sender, RoutedEventArgs e)
        {
            if (CheckpointGrid.SelectedItem is not CheckpointDto cp ||
                VehiclesGrid.SelectedItem is not VehicleDto v)
            {
                MessageBox.Show("Please select a vehicle and a checkpoint first.");
                return;
            }

            try
            {
                // Call API endpoint to log arrival
                var resp = await _http.PostAsJsonAsync(
                    $"api/vehicles/{v.VehicleId}/checkpoints/{cp.CheckpointId}/arrival",
                    new { ActualArrival = DateTime.Now });

                if (resp.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Arrival logged at checkpoint '{cp.Name}'");
                    // Refresh checkpoints for the selected vehicle
                    var cps = await _http.GetFromJsonAsync<List<CheckpointDto>>(
                        $"api/vehicles/{v.VehicleId}/checkpoints");
                    CheckpointGrid.ItemsSource = cps;
                }
                else
                {
                    var err = await resp.Content.ReadAsStringAsync();
                    MessageBox.Show($"Failed to log arrival: {err}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error logging arrival: " + ex.Message);
            }
        }

        // Local DTOs
        public class VehicleDto
        {
            public int VehicleId { get; set; }
            public string DriverName { get; set; }
            public string Destination { get; set; }
            public DateTime PlannedArrival { get; set; }
            public DateTime ExpectedArrival { get; set; }
            public string Status { get; set; }
        }

        public class CheckpointDto
        {
            public int CheckpointId { get; set; }
            public int Sequence { get; set; }
            public string Name { get; set; }
            public DateTime PlannedArrival { get; set; }
            public DateTime? ActualArrival { get; set; }
        }
    }
}

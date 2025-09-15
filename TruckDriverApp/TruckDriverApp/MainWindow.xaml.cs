using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;

namespace TruckDriverApp
{
    public partial class MainWindow : Window
    {
        // change this if your API runs on a different port
        private readonly HttpClient _http = new HttpClient { BaseAddress = new Uri("https://localhost:7133/") };

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadVehicles();
        }

        private async Task LoadVehicles()
        {
            try
            {
                StatusText.Text = "Loading vehicles...";
                var vehicles = await _http.GetFromJsonAsync<List<VehicleDto>>("api/vehicles");
                VehicleCombo.ItemsSource = vehicles;
                StatusText.Text = $"Loaded {vehicles?.Count ?? 0} vehicles.";
            }
            catch (Exception ex)
            {
                StatusText.Text = "Failed to load vehicles: " + ex.Message;
            }
        }

        private async void VehicleCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            CheckpointCombo.ItemsSource = null;
            if (!(VehicleCombo.SelectedValue is int vehicleId)) return;

            try
            {
                StatusText.Text = "Loading checkpoints...";
                var cps = await _http.GetFromJsonAsync<List<CheckpointDto>>($"api/vehicles/{vehicleId}/checkpoints");
                CheckpointCombo.ItemsSource = cps;
                StatusText.Text = $"Loaded {cps?.Count ?? 0} checkpoints.";
            }
            catch (Exception ex)
            {
                StatusText.Text = "Failed to load checkpoints: " + ex.Message;
            }
        }

        private async void SubmitCheckin_Click(object sender, RoutedEventArgs e)
        {
            if (!(VehicleCombo.SelectedValue is int vehicleId))
            {
                MessageBox.Show("Please select a vehicle.");
                return;
            }
            if (!(CheckpointCombo.SelectedValue is int checkpointId))
            {
                MessageBox.Show("Please select a checkpoint.");
                return;
            }
            if (!ArrivalDate.SelectedDate.HasValue || !TimeSpan.TryParse(ArrivalTime.Text, out var t))
            {
                MessageBox.Show("Please enter a valid date and time (HH:mm).");
                return;
            }

            var actualArrival = ArrivalDate.SelectedDate.Value.Date + t;

            var payload = new
            {
                VehicleId = vehicleId,
                CheckpointId = checkpointId,
                ActualArrival = actualArrival
            };

            try
            {
                StatusText.Text = "Submitting check-in...";
                var resp = await _http.PostAsJsonAsync("api/checkin", payload);

                if (resp.IsSuccessStatusCode)
                {
                    var body = await resp.Content.ReadFromJsonAsync<CheckinResponse>();
                    MessageBox.Show($"Check-in recorded.\nNew expected arrival: {body.expectedArrival:G}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    // refresh vehicles (so next read shows updated ETA) and checkpoints
                    await LoadVehicles();
                    if (VehicleCombo.SelectedValue is int v) await RefreshCheckpoints(v);
                    StatusText.Text = "Check-in submitted.";
                }
                else
                {
                    var text = await resp.Content.ReadAsStringAsync();
                    MessageBox.Show("Server error: " + text, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    StatusText.Text = "Server returned error.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to send check-in: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusText.Text = "Failed to send check-in.";
            }
        }

        private async Task RefreshCheckpoints(int vehicleId)
        {
            try
            {
                var cps = await _http.GetFromJsonAsync<List<CheckpointDto>>($"api/vehicles/{vehicleId}/checkpoints");
                CheckpointCombo.ItemsSource = cps;
            }
            catch { /* ignore */ }
        }

        private void BtnNow_Click(object sender, RoutedEventArgs e)
        {
            var now = DateTime.Now;
            ArrivalDate.SelectedDate = now.Date;
            ArrivalTime.Text = now.ToString("HH:mm");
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

        public class CheckinResponse
        {
            public string message { get; set; }
            public DateTime expectedArrival { get; set; }
        }
    }
}

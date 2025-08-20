using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using TravelAgency.Managers;

namespace TravelAgency
{
    public partial class FlightSearchForm : Form
    {
        private readonly FlightManager flightManager;
        private readonly ReservationManager reservationManager;
        private Flight selectedFlight;
        private List<Flight> allFlights = new List<Flight>();

        public FlightSearchForm(FlightManager flightManager, ReservationManager reservationManager)
        {
            InitializeComponent();
            this.flightManager = flightManager;
            this.reservationManager = reservationManager;

            // Load flight data from file
            LoadFlightsFromFile();

            // Initialize UI
            cmbDayOfWeek.Items.AddRange(new string[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });

            // Populate airports from available flight data
            PopulateAirports();
        }

        private void LoadFlightsFromFile()
        {
            try
            {
                string filePath = "C:\\Users\\tkbkr\\source\\repos\\TravelAgency\\TravelAgency\\Data\\Flights.txt";

                if (!File.Exists(filePath))
                {
                    MessageBox.Show("Flights data file not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    string[] data = line.Split(',');
                    if (data.Length == 8)
                    {
                        Flight flight = new Flight
                        {
                            FlightCode = data[0],
                            Airline = data[1],
                            Origin = data[2],
                            Destination = data[3],
                            DayOfWeek = data[4],
                            Time = data[5],
                            AvailableSeats = int.Parse(data[6]),
                            Cost = decimal.Parse(data[7])
                        };

                        allFlights.Add(flight);

                        // Also add to FlightManager if needed
                        flightManager.AddFlight(flight);
                    }
                }

                // Changed from Console.WriteLine to Debug.WriteLine or removed
                // Debug.WriteLine($"Loaded {allFlights.Count} flights from file.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading flight data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateAirports()
        {
            HashSet<string> origins = new HashSet<string>();
            HashSet<string> destinations = new HashSet<string>();

            foreach (Flight flight in flightManager.GetAllFlights())
            {
                origins.Add(flight.Origin);
                destinations.Add(flight.Destination);
            }

            cmbOrigin.Items.AddRange(origins.ToArray());
            cmbDestination.Items.AddRange(destinations.ToArray());
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string origin = cmbOrigin.Text.Trim();
            string destination = cmbDestination.Text.Trim();
            string dayOfWeek = cmbDayOfWeek.Text.Trim();


            // Display flights in the list view
            lstFlights.Items.Clear();
            foreach (Flight flight in flights)
            {
                ListViewItem item = new ListViewItem(flight.FlightCode);
                item.SubItems.Add(flight.Airline);
                item.SubItems.Add(flight.Origin);
                item.SubItems.Add(flight.Destination);
                item.SubItems.Add(flight.DayOfWeek);
                item.SubItems.Add(flight.Time);
                item.SubItems.Add(flight.AvailableSeats.ToString());
                item.SubItems.Add(flight.Cost.ToString("C"));
                item.Tag = flight;

                lstFlights.Items.Add(item);
            }

            // Clear selection details
            ClearReservationDetails();
        }

        // Implement missing ClearReservationDetails method
        private void ClearReservationDetails()
        {
            // Clear reservation detail fields
            selectedFlight = null;
            // Clear UI elements related to reservation details
            // For example:
            // txtPassengerName.Text = string.Empty;
            // txtPassengerCitizenship.Text = string.Empty;
            // Update UI state as needed
        }

        // Other methods remain the same...
    }

    // Update the Flight model if needed to match the file structure
    public class Flight
    {
        public Flight(string v1, string v2, string v3, string v4, string v5, string v6, int v7, decimal v8)
        {
            V1 = v1;
            V2 = v2;
            V3 = v3;
            V4 = v4;
            V5 = v5;
            V6 = v6;
            V7 = v7;
            V8 = v8;
        }

        public string FlightCode { get; set; }
        public string Airline { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string DayOfWeek { get; set; }
        public string Time { get; set; }
        public int AvailableSeats { get; set; }
        public decimal Cost { get; set; }
        public string V1 { get; }
        public string V2 { get; }
        public string V3 { get; }
        public string V4 { get; }
        public string V5 { get; }
        public string V6 { get; }
        public int V7 { get; }
        public decimal V8 { get; }
    }
}
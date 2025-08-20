using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TravelAgency.Models;

namespace TravelAgency.Managers
{
    public class FlightManager
    {
        private List<Flight> flights;
        private readonly string flightDataFile;

        // Constructor
        public FlightManager(string dataFile)
        {
            flightDataFile = dataFile;
            flights = new List<Flight>();
            LoadFlights();
        }

        // Load flights from CSV file
        private void LoadFlights()
        {
            try
            {
                if (File.Exists(flightDataFile))
                {
                    string[] lines = File.ReadAllLines(flightDataFile);

                    foreach (string line in lines)
                    {
                        string[] parts = line.Split(',');
                        if (parts.Length == 8)
                        {
                            try
                            {
                                Flight flight = new Flight(
                                    parts[0].Trim(),                    // Flight Code
                                    parts[1].Trim(),                    // Airline
                                    parts[2].Trim(),                    // Origin
                                    parts[3].Trim(),                    // Destination
                                    parts[4].Trim(),                    // Day of Week
                                    parts[5].Trim(),                    // Time
                                    int.Parse(parts[6].Trim()),         // Seats
                                    decimal.Parse(parts[7].Trim())      // Cost
                                );
                                flights.Add(flight);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error parsing flight data: {ex.Message}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading flight data: {ex.Message}");
            }
        }

        // Find flights based on origin, destination, and day of week
        public List<Flight> FindFlights(string origin, string destination, string dayOfWeek)
        {
            return flights
                .Where(f =>
                    (string.IsNullOrEmpty(origin) || f.Origin.Equals(origin, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrEmpty(destination) || f.Destination.Equals(destination, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrEmpty(dayOfWeek) || f.DayOfWeek.Equals(dayOfWeek, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        // Get flight by flight code
        public Flight GetFlightByCode(string flightCode)
        {
            return flights.FirstOrDefault(f => f.FlightCode.Equals(flightCode, StringComparison.OrdinalIgnoreCase));
        }

        // Get all flights
        public List<Flight> GetAllFlights()
        {
            return new List<Flight>(flights);
        }

        public void AddFlight(Flight flight)
        {
            // Assuming the FlightManager has a list of flights
            this.flights.Add(flight);
        }

        // Method to filter flights (removed duplicate method that was causing error on line 94)
        public List<Flight> FilterFlights(string origin, string destination, string dayOfWeek)
        {
            var query = flights.AsQueryable();

            if (!string.IsNullOrEmpty(origin))
            {
                query = query.Where(f => f.Origin.Equals(origin, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(destination))
            {
                query = query.Where(f => f.Destination.Equals(destination, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(dayOfWeek))
            {
                query = query.Where(f => f.DayOfWeek.Equals(dayOfWeek, StringComparison.OrdinalIgnoreCase));
            }

            return query.ToList();
        }
    }
}
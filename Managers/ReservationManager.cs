using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using TravelAgency.Models;

namespace TravelAgency.Managers
{
    public class ReservationManager
    {
        private List<Reservation> reservations;
        private readonly string reservationDataFile;
        private int nextReservationNumber;

        // Constructor
        public ReservationManager(string dataFile)
        {
            reservationDataFile = dataFile;
            reservations = new List<Reservation>();
            LoadReservations();

            // Determine the next reservation number
            if (reservations.Any())
            {
                // Extract the numeric part of the highest reservation code
                int maxCode = reservations
                    .Select(r => int.Parse(r.Code.Substring(1)))
                    .Max();
                nextReservationNumber = maxCode + 1;
            }
            else
            {
                nextReservationNumber = 1000; // Start from 1000
            }
        }

        // Load reservations from binary file
        private void LoadReservations()
        {
            try
            {
                if (File.Exists(reservationDataFile))
                {
                    using (FileStream fs = new FileStream(reservationDataFile, FileMode.Open))
                    {
                        BinaryFormatter formatter = new BinaryFormatter();
                        reservations = (List<Reservation>)formatter.Deserialize(fs);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading reservation data: {ex.Message}");
                // Start with an empty list if there's an error
                reservations = new List<Reservation>();
            }
        }

        // Save reservations to binary file
        public void Persist()
        {
            try
            {
                using (FileStream fs = new FileStream(reservationDataFile, FileMode.Create))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    formatter.Serialize(fs, reservations);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving reservation data: {ex.Message}");
                throw;
            }
        }

        // Generate a unique reservation code
        private string GenerateReservationCode()
        {
            string code = "R" + nextReservationNumber.ToString();
            nextReservationNumber++;
            return code;
        }

        // Make a new reservation
        public Reservation MakeReservation(Flight flight, string travelerName, string citizenship)
        {
            if (flight == null)
                throw new ArgumentNullException(nameof(flight), "Flight cannot be null.");

            if (string.IsNullOrWhiteSpace(travelerName))
                throw new ArgumentException("Traveler name cannot be empty.");

            if (string.IsNullOrWhiteSpace(citizenship))
                throw new ArgumentException("Citizenship cannot be empty.");

            string code = GenerateReservationCode();
            Reservation reservation = new Reservation(code, flight, travelerName, citizenship);
            reservations.Add(reservation);

            // Save changes
            Persist();

            return reservation;
        }

        // Find reservations based on code, airline, and/or traveler name
        public List<Reservation> FindReservations(string code, string airline, string travelerName)
        {
            return reservations
                .Where(r =>
                    (string.IsNullOrEmpty(code) || r.Code.Equals(code, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrEmpty(airline) || r.Flight.Airline.Equals(airline, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrEmpty(travelerName) || r.TravelerName.IndexOf(travelerName, StringComparison.OrdinalIgnoreCase) >= 0))
                .ToList();
        }

        // Get reservation by code
        public Reservation GetReservationByCode(string code)
        {
            return reservations.FirstOrDefault(r => r.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
        }

        // Update an existing reservation
        public void UpdateReservation(string code, string newName, string newCitizenship, bool isActive)
        {
            Reservation reservation = GetReservationByCode(code);

            if (reservation == null)
                throw new ArgumentException($"Reservation with code {code} not found.");

            if (!string.IsNullOrWhiteSpace(newName) && newName != reservation.TravelerName)
                reservation.UpdateTravelerName(newName);

            if (!string.IsNullOrWhiteSpace(newCitizenship) && newCitizenship != reservation.Citizenship)
                reservation.UpdateCitizenship(newCitizenship);

            reservation.SetStatus(isActive);

            // Save changes
            Persist();
        }

        // Get all reservations
        public List<Reservation> GetAllReservations()
        {
            return new List<Reservation>(reservations);
        }
    }
}

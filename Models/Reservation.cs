using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelAgency.Models
{
    [Serializable]
    public class Reservation
    {
        // Properties
        public string Code { get; private set; }
        public Flight Flight { get; private set; }
        public string TravelerName { get; private set; }
        public string Citizenship { get; private set; }
        public bool IsActive { get; private set; }
        public TravelAgency.Flight Flight1 { get; }

        // Constructor
        public Reservation(string code, Flight flight, string travelerName, string citizenship)
        {
            if (flight == null)
                throw new ArgumentNullException(nameof(flight), "Flight cannot be null.");

            if (string.IsNullOrWhiteSpace(travelerName))
                throw new ArgumentException("Traveler name cannot be empty or null.");

            if (string.IsNullOrWhiteSpace(citizenship))
                throw new ArgumentException("Citizenship cannot be empty or null.");

            Code = code;
            Flight = flight;
            TravelerName = travelerName;
            Citizenship = citizenship;
            IsActive = true; // New reservations are active by default

            // Book a seat on the flight
            flight.BookSeat();
        }

        public Reservation(string code, TravelAgency.Flight flight, string travelerName, string citizenship)
        {
            Code = code;
            Flight1 = flight;
            TravelerName = travelerName;
            Citizenship = citizenship;
        }

        // Methods
        public void UpdateTravelerName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Traveler name cannot be empty or null.");

            TravelerName = newName;
        }

        public void UpdateCitizenship(string newCitizenship)
        {
            if (string.IsNullOrWhiteSpace(newCitizenship))
                throw new ArgumentException("Citizenship cannot be empty or null.");

            Citizenship = newCitizenship;
        }

        public void SetStatus(bool isActive)
        {
            // If status is changing from active to inactive, free up a seat
            if (IsActive && !isActive)
                Flight.CancelSeat();
            // If status is changing from inactive to active, book a seat
            else if (!IsActive && isActive)
                Flight.BookSeat();

            IsActive = isActive;
        }

        public override string ToString()
        {
            string status = IsActive ? "Active" : "Inactive";
            return $"Reservation {Code}: {TravelerName} ({Citizenship}) - {Flight.FlightCode} - {status}";
        }
    }
}

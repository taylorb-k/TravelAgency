using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelAgency.Models
{
    [Serializable]
    public class Flight
    {
        // Properties
        public string FlightCode { get; private set; }
        public string Airline { get; private set; }
        public string Origin { get; private set; }
        public string Destination { get; private set; }
        public string DayOfWeek { get; private set; }
        public string Time { get; private set; }
        public int Seats { get; private set; }
        public decimal Cost { get; private set; }
        public int AvailableSeats { get; private set; }

        // Constructor
        public Flight(string flightCode, string airline, string origin, string destination,
                     string dayOfWeek, string time, int seats, decimal cost)
        {
            if (!IsValidFlightCode(flightCode))
                throw new ArgumentException("Invalid flight code format. Must be LL-DDDD format.");

            FlightCode = flightCode;
            Airline = airline;
            Origin = origin;
            Destination = destination;
            DayOfWeek = dayOfWeek;
            Time = time;
            Seats = seats;
            Cost = cost;
            AvailableSeats = seats; // Initially all seats are available
        }

        // Methods
        public bool IsValidFlightCode(string code)
        {
            // Validate flight code format: LL-DDDD
            if (code.Length != 7) return false;
            if (code[2] != '-') return false;

            // First two characters should be letters
            if (!char.IsLetter(code[0]) || !char.IsLetter(code[1])) return false;

            // Last four characters should be digits
            for (int i = 3; i < 7; i++)
            {
                if (!char.IsDigit(code[i])) return false;
            }

            return true;
        }

        public void BookSeat()
        {
            if (AvailableSeats <= 0)
                throw new InvalidOperationException("No available seats on this flight.");

            AvailableSeats--;
        }

        public void CancelSeat()
        {
            if (AvailableSeats < Seats)
                AvailableSeats++;
        }

        public override string ToString()
        {
            return $"{FlightCode} - {Airline} from {Origin} to {Destination} on {DayOfWeek} at {Time}, Cost: ${Cost}";
        }
    }
}

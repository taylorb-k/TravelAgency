using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TravelAgency.Managers;

namespace TravelAgency
{
    public partial class MainForm : Form
    {
        private readonly FlightManager flightManager;
        private readonly ReservationManager reservationManager;

        public MainForm()
        {
            InitializeComponent();

            // Initialize managers with data file paths
            flightManager = new FlightManager("flights.csv");
            reservationManager = new ReservationManager("reservations.bin");
        }

        private void btnSearchFlights_Click(object sender, EventArgs e)
        {
            // Open the Flight Search Form
            FlightSearchForm flightSearchForm = new FlightSearchForm(flightManager, reservationManager);
            flightSearchForm.ShowDialog();
        }

        private void btnManageReservations_Click(object sender, EventArgs e)
        {
            // Open the Reservation Management Form
            ReservationManagementForm reservationForm = new ReservationManagementForm(reservationManager);
            reservationForm.ShowDialog();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Ensure all changes are saved when closing the application
            try
            {
                reservationManager.Persist();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

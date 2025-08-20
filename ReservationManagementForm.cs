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
using TravelAgency.Models;

namespace TravelAgency
{
    public partial class ReservationManagementForm : Form
    {
        private readonly ReservationManager reservationManager;
        private Reservation selectedReservation;

        public ReservationManagementForm(ReservationManager reservationManager)
        {
            InitializeComponent();
            this.reservationManager = reservationManager;

            // Initialize the form
            PopulateAirlines();
        }

        private void PopulateAirlines()
        {
            HashSet<string> airlines = new HashSet<string>();

            foreach (Reservation reservation in reservationManager.GetAllReservations())
            {
                airlines.Add(reservation.Flight.Airline);
            }

            cmbAirline.Items.AddRange(airlines.ToArray());
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string code = txtReservationCode.Text.Trim();
            string airline = cmbAirline.Text.Trim();
            string name = txtTravelerName.Text.Trim();

            List<Reservation> reservations = reservationManager.FindReservations(code, airline, name);

            // Display reservations in the list view
            lstReservations.Items.Clear();
            foreach (Reservation reservation in reservations)
            {
                ListViewItem item = new ListViewItem(reservation.Code);
                item.SubItems.Add(reservation.Flight.FlightCode);
                item.SubItems.Add(reservation.Flight.Airline);
                item.SubItems.Add(reservation.TravelerName);
                item.SubItems.Add(reservation.IsActive ? "Active" : "Inactive");
                item.Tag = reservation;

                lstReservations.Items.Add(item);
            }

            // Clear selection details
            ClearReservationDetails();
        }

        private void lstReservations_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstReservations.SelectedItems.Count > 0)
            {
                selectedReservation = (Reservation)lstReservations.SelectedItems[0].Tag;

                // Display reservation details
                txtSelectedCode.Text = selectedReservation.Code;
                txtSelectedFlightCode.Text = selectedReservation.Flight.FlightCode;
                txtSelectedAirline.Text = selectedReservation.Flight.Airline;
                txtSelectedCost.Text = selectedReservation.Flight.Cost.ToString("C");
                txtSelectedName.Text = selectedReservation.TravelerName;
                txtSelectedCitizenship.Text = selectedReservation.Citizenship;
                chkActive.Checked = selectedReservation.IsActive;

                // Enable editing fields
                txtSelectedName.Enabled = true;
                txtSelectedCitizenship.Enabled = true;
                chkActive.Enabled = true;
                btnUpdate.Enabled = true;
            }
            else
            {
                ClearReservationDetails();
            }
        }

        private void ClearReservationDetails()
        {
            selectedReservation = null;
            txtSelectedCode.Text = string.Empty;
            txtSelectedFlightCode.Text = string.Empty;
            txtSelectedAirline.Text = string.Empty;
            txtSelectedCost.Text = string.Empty;
            txtSelectedName.Text = string.Empty;
            txtSelectedCitizenship.Text = string.Empty;
            chkActive.Checked = false;

            txtSelectedName.Enabled = false;
            txtSelectedCitizenship.Enabled = false;
            chkActive.Enabled = false;
            btnUpdate.Enabled = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedReservation == null)
                {
                    MessageBox.Show("Please select a reservation to update.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string name = txtSelectedName.Text.Trim();
                string citizenship = txtSelectedCitizenship.Text.Trim();
                bool isActive = chkActive.Checked;

                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Traveler name cannot be empty.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(citizenship))
                {
                    MessageBox.Show("Citizenship cannot be empty.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                reservationManager.UpdateReservation(selectedReservation.Code, name, citizenship, isActive);

                MessageBox.Show("Reservation updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh the reservation list
                btnSearch_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating reservation: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtReservationCode.Text = string.Empty;
            cmbAirline.Text = string.Empty;
            txtTravelerName.Text = string.Empty;

            // Show all reservations
            btnSearch_Click(sender, e);
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}

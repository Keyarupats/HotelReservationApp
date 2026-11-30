using HotelReservation.BusinessLogic.Controller;
using Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using UI.Dialogs;
using UI.Dialogs.Billing;
using UI.Helpers;

namespace UI.Controls
{
    public partial class ArrivingReservation : UserControl
    {
        private readonly ReservationController reservationController;
        private List<ArrivingGuestRowModel> currentRows = new List<ArrivingGuestRowModel>();
        private bool isLoading = false;

        public ArrivingReservation()
        {
            InitializeComponent();
            reservationController = new ReservationController();
            ModernUiHelper.StyleDataGridView(dgvReservations);
        }

        private void ArrivingReservation_Load(object sender, EventArgs e)
        {
            rbToday.Checked = true;
            LoadReservations();
        }

        private string GetSelectedDateFilter()
        {
            if (rbToday.Checked) return "Today";
            if (rbPast.Checked) return "Past";
            if (rbFuture.Checked) return "Future";
            return "All";
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && !rb.Checked) return;
            LoadReservations();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadReservations();
        }

        private void LoadReservations()
        {
            if (isLoading) return;
            isLoading = true;

            try
            {
                string dateFilter = GetSelectedDateFilter();
                string keyword = txtSearch.Text.Trim();
                currentRows = reservationController.GetArrivingGuests(dateFilter, keyword);

                dgvReservations.Rows.Clear();
                foreach (ArrivingGuestRowModel r in currentRows)
                {
                    string checkInDisplay = r.CheckInDate.Date == DateTime.Today
                        ? "Today"
                        : r.CheckInDate.ToString("MM/dd/yyyy");

                    string checkOutDisplay = r.CheckOutDate.Date == DateTime.Today
                        ? "Today"
                        : r.CheckOutDate.ToString("MM/dd/yyyy");

                    int idx = dgvReservations.Rows.Add(
                        r.GuestFullName,
                        r.Rooms,
                        r.BookedDate.ToString("MM/dd/yyyy"),
                        checkInDisplay,
                        checkOutDisplay,
                        r.IDType,
                        r.IDNum,
                        $"₱{r.BalanceDue:#,##0.00}",
                        r.Status);

                    dgvReservations.Rows[idx].Tag = r;
                }

                dgvReservations.ClearSelection();
                UpdateActionButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading reservations: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
            }
        }

        private ArrivingGuestRowModel? GetSelectedReservation()
        {
            if (dgvReservations.SelectedRows.Count == 0) return null;
            return dgvReservations.SelectedRows[0].Tag as ArrivingGuestRowModel;
        }

        private void dgvReservations_SelectionChanged(object sender, EventArgs e)
        {
            UpdateActionButtons();
        }

        private void UpdateActionButtons()
        {
            ArrivingGuestRowModel? row = GetSelectedReservation();
            bool isConfirmed = row != null && string.Equals(row.Status?.Trim(), "Confirmed", StringComparison.OrdinalIgnoreCase);

            btnCancelReservation.Enabled = isConfirmed;
            btnCancelReservation.BackColor = isConfirmed ? Color.FromArgb(220, 53, 69) : Color.FromArgb(148, 163, 184);

            bool canCheckIn = isConfirmed && rbToday.Checked;
            btnVerifyCheckIn.Enabled = canCheckIn;
            btnVerifyCheckIn.BackColor = canCheckIn ? Color.FromArgb(40, 167, 69) : Color.FromArgb(148, 163, 184);
        }

        private void btnVerifyCheckIn_Click(object sender, EventArgs e)
        {
            ArrivingGuestRowModel? row = GetSelectedReservation();
            if (row == null || !rbToday.Checked) return;

            if (!string.Equals(row.Status?.Trim(), "Confirmed", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Only Confirmed reservations scheduled for Today can be checked in.",
                    "Check-In Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult idVerified = MessageBox.Show(
                $"Verify Guest Physical ID before settlement:\n\n" +
                $"Guest: {row.GuestFullName}\n" +
                $"ID Type: {row.IDType}\n" +
                $"ID Number: {row.IDNum}\n\n" +
                $"Does the physical ID match?",
                "Verify Guest ID",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (idVerified != DialogResult.Yes) return;

            using (BillingDialog dlg = new BillingDialog(
                BillingDialogMode.CheckIn,
                row.GuestFullName,
                row.Rooms,
                row.Adults,
                row.Children,
                row.CheckInDate,
                row.CheckOutDate,
                row.RoomCharge,
                row.Nights,
                row.RollawayCount,
                row.RoomCount,
                row.TotalPaid,
                row.DiscountType))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                if (!reservationController.CheckInArrivingGuest(
                    row.ReservationId,
                    dlg.UpdatedRollawayCount,
                    dlg.PaymentResult.AmountDue,
                    dlg.PaymentResult,
                    out string receiptPath,
                    out string message))
                {
                    MessageBox.Show(message, "Check-In Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ReceiptPreviewDialog.ShowForReservation(this, row.ReservationId, $"Check-In Receipt Preview — {row.GuestFullName}");
                LoadReservations();
            }
        }

        private void btnCancelReservation_Click(object sender, EventArgs e)
        {
            ArrivingGuestRowModel? row = GetSelectedReservation();
            if (row == null) return;

            if (!string.Equals(row.Status?.Trim(), "Confirmed", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Only Confirmed reservations can be cancelled.",
                    "Invalid Action", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Cancel Reservation {row.ReservationCode} for {row.GuestFullName}?\n\n" +
                $"Room(s): {row.Rooms}\n" +
                $"Amount Paid: ₱{row.TotalPaid:#,##0.00}\n\n" +
                $"This will set the reservation to Cancelled and release any Reserved room(s) back to Available.",
                "Cancel Reservation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            if (!reservationController.CancelReservation(row.ReservationId, out string message))
            {
                MessageBox.Show(message, "Cancel Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(message, "Reservation Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadReservations();
        }
    }
}

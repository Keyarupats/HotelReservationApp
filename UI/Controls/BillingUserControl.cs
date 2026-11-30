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
    public partial class BillingUserControl : UserControl
    {
        private readonly BillingController billingController;
        private List<TodayCheckOutRowModel> checkOutRows = new List<TodayCheckOutRowModel>();

        public BillingUserControl()
        {
            InitializeComponent();
            billingController = new BillingController();
            ModernUiHelper.StyleDataGridView(dgvCheckOuts);
        }

        private void BillingUserControl_Load(object sender, EventArgs e)
        {
            RefreshBillingData();
        }

        public void RefreshBillingData()
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                checkOutRows = billingController.GetTodayCheckOuts(keyword);

                dgvCheckOuts.Rows.Clear();
                foreach (TodayCheckOutRowModel r in checkOutRows)
                {
                    string checkOutText = r.CheckOutDate.Date == DateTime.Today
                        ? "Today"
                        : r.CheckOutDate.ToString("MM/dd/yyyy");

                    int idx = dgvCheckOuts.Rows.Add(
                        r.GuestFullName,
                        r.ContactNo,
                        r.Rooms,
                        r.CheckInDate.ToString("MM/dd/yyyy"),
                        checkOutText,
                        $"₱{r.FoodTotal:#,##0.00}",
                        $"₱{r.GrossTotal:#,##0.00}");

                    dgvCheckOuts.Rows[idx].Tag = r;
                }

                dgvCheckOuts.ClearSelection();
                UpdateCheckOutButtonState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading check-out stays: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshBillingData();
        }

        private void dgvCheckOuts_SelectionChanged(object sender, EventArgs e)
        {
            UpdateCheckOutButtonState();
        }

        private TodayCheckOutRowModel? GetSelectedRow()
        {
            if (dgvCheckOuts.SelectedRows.Count == 0) return null;
            return dgvCheckOuts.SelectedRows[0].Tag as TodayCheckOutRowModel;
        }

        private void UpdateCheckOutButtonState()
        {
            TodayCheckOutRowModel? row = GetSelectedRow();
            bool hasSelection = row != null;

            btnCheckOut.Enabled = hasSelection;
            btnCheckOut.BackColor = hasSelection ? Color.FromArgb(40, 167, 69) : Color.FromArgb(148, 163, 184);

            if (row == null)
            {
                lblStatusNote.Text = "Select a checked-in guest to settle add-ons and complete check-out.";
            }
            else if (row.CheckOutDate.Date > DateTime.Today)
            {
                lblStatusNote.Text = $"Early Check-Out selected (scheduled {row.CheckOutDate:MM/dd/yyyy}).";
            }
            else if (row.CheckOutDate.Date < DateTime.Today)
            {
                lblStatusNote.Text = $"Overdue Check-Out selected (scheduled {row.CheckOutDate:MM/dd/yyyy}) — add overstay charges if applicable.";
            }
            else
            {
                lblStatusNote.Text = "Guest is scheduled for Check-Out Today.";
            }
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            TodayCheckOutRowModel? row = GetSelectedRow();
            if (row == null) return;

            using (CheckOutAddOnsDialog dlg = new CheckOutAddOnsDialog(row))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    ReceiptPreviewDialog.ShowForReservation(this, row.ReservationId, $"Final Check-Out Receipt — {row.GuestFullName}");
                    RefreshBillingData();
                }
            }
        }
    }
}

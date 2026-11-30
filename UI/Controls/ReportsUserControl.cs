using HotelReservation.BusinessLogic.Controller;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using UI.Helpers;

namespace UI.Controls
{
    public partial class ReportsUserControl : UserControl
    {
        private readonly ReportController reportController;
        private readonly GuestController guestController;
        private string activeReport = "Revenue";
        private bool isInitializing = true;

        public ReportsUserControl()
        {
            InitializeComponent();
            reportController = new ReportController();
            guestController = new GuestController();
            ModernUiHelper.StyleDataGridView(dgvReport);
        }

        private void ReportsUserControl_Load(object sender, EventArgs e)
        {
            isInitializing = true;

            cmbMonth.Items.Clear();
            for (int m = 1; m <= 12; m++)
            {
                cmbMonth.Items.Add(new DateTime(2000, m, 1).ToString("MMMM"));
            }
            cmbMonth.SelectedIndex = DateTime.Today.Month - 1;

            cbThisYear.Checked = true;
            cmbMonth.Enabled = false;
            rbAllTier.Checked = true;

            isInitializing = false;

            if (!string.Equals(UserSession.CurrentRole?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                lblTotalRevenueVal.Text = "₱0.00";
                lblDistinctGuestsVal.Text = "0";
                lblGuestStatusBreakdown.Text = "Reports are available to Administrators only.";
                return;
            }

            LoadGuestSummaryStrip();
            SwitchReport("Revenue");
        }

        private void LoadGuestSummaryStrip()
        {
            try
            {
                List<GuestModel> allGuests = guestController.GetGuests(includeInactive: true, statusFilter: "ALL");
                int distinctCount = allGuests.Select(g => g.GuestId).Distinct().Count();
                int activeCount = allGuests.Count(g => string.Equals(g.GuestStatus, "Active", StringComparison.OrdinalIgnoreCase));
                int offlineCount = allGuests.Count(g => string.Equals(g.GuestStatus, "Offline", StringComparison.OrdinalIgnoreCase));
                int bookedCount = allGuests.Count(g => string.Equals(g.GuestStatus, "Booked", StringComparison.OrdinalIgnoreCase));
                int checkedInCount = allGuests.Count(g => string.Equals(g.GuestStatus, "Checked-In", StringComparison.OrdinalIgnoreCase));

                lblDistinctGuestsVal.Text = distinctCount.ToString();
                lblGuestStatusBreakdown.Text = $"Active: {activeCount}   •   Booked: {bookedCount}   •   Checked-In: {checkedInCount}   •   Offline: {offlineCount}";
            }
            catch
            {
                lblDistinctGuestsVal.Text = "0";
                lblGuestStatusBreakdown.Text = "Unable to load guest breakdown.";
            }
        }

        private string GetSelectedTier()
        {
            if (rbEconomy.Checked) return "Economy";
            if (rbDeluxe.Checked) return "Deluxe";
            if (rbSuite.Checked) return "Suite";
            return "ALL";
        }

        private int? GetSelectedMonth()
        {
            if (cbThisYear.Checked) return null;
            return cmbMonth.SelectedIndex + 1;
        }

        private void cbThisYear_CheckedChanged(object sender, EventArgs e)
        {
            cmbMonth.Enabled = !cbThisYear.Checked;
            if (!isInitializing)
            {
                LoadActiveReport();
            }
        }

        private void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isInitializing && !cbThisYear.Checked)
            {
                LoadActiveReport();
            }
        }

        private void TierFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            if (sender is RadioButton rb && !rb.Checked) return;
            LoadActiveReport();
        }

        private void btnRevenueReport_Click(object sender, EventArgs e) => SwitchReport("Revenue");
        private void btnOccupancyReport_Click(object sender, EventArgs e) => SwitchReport("Occupancy");
        private void btnGuestReport_Click(object sender, EventArgs e) => SwitchReport("Guest");
        private void btnReservationReport_Click(object sender, EventArgs e) => SwitchReport("Reservation");

        private void SwitchReport(string reportName)
        {
            activeReport = reportName;

            Color activeColor = Color.FromArgb(0, 120, 215);
            Color idleColor = Color.FromArgb(100, 116, 139);

            btnRevenueReport.BackColor = reportName == "Revenue" ? activeColor : idleColor;
            btnOccupancyReport.BackColor = reportName == "Occupancy" ? activeColor : idleColor;
            btnGuestReport.BackColor = reportName == "Guest" ? activeColor : idleColor;
            btnReservationReport.BackColor = reportName == "Reservation" ? activeColor : idleColor;

            bool tierApplies = reportName != "Guest";
            pnlTierRadios.Enabled = tierApplies;

            LoadGuestSummaryStrip();
            LoadActiveReport();
        }

        private void LoadActiveReport()
        {
            try
            {
                int year = DateTime.Today.Year;
                int? month = GetSelectedMonth();
                string tier = GetSelectedTier();

                RevenueReportSummary revSummary = reportController.GetRevenueReport(year, month, tier);
                lblTotalRevenueVal.Text = $"₱{revSummary.TotalRevenue:#,##0.00}";

                DataTable dt = new DataTable();

                if (activeReport == "Revenue")
                {
                    lblReportTitle.Text = "Revenue Report";
                    dt.Columns.Add("Guest Name");
                    dt.Columns.Add("Room(s)");
                    dt.Columns.Add("Tier(s)");
                    dt.Columns.Add("Check-In");
                    dt.Columns.Add("Check-Out");
                    dt.Columns.Add("Revenue");

                    foreach (RevenueReportRow r in revSummary.Rows)
                    {
                        dt.Rows.Add(
                            r.GuestName,
                            r.Rooms,
                            r.Tiers,
                            r.CheckInDate.ToString("MM/dd/yyyy"),
                            r.CheckOutDate.ToString("MM/dd/yyyy"),
                            $"₱{r.Revenue:#,##0.00}");
                    }
                }
                else if (activeReport == "Occupancy")
                {
                    lblReportTitle.Text = "Occupancy Report";
                    List<OccupancyReportRow> rows = reportController.GetOccupancyReport(year, month, tier);

                    dt.Columns.Add("Room #");
                    dt.Columns.Add("Tier");
                    dt.Columns.Add("Bed Setup");
                    dt.Columns.Add("Occupied Nights");
                    dt.Columns.Add("Available Nights");
                    dt.Columns.Add("Occupancy Rate");

                    foreach (OccupancyReportRow r in rows)
                    {
                        dt.Rows.Add(
                            r.RoomId,
                            r.TypeName,
                            $"{r.BedCount} Queen Bed{(r.BedCount > 1 ? "s" : "")}",
                            r.OccupiedNights,
                            r.AvailableNights,
                            $"{r.OccupancyRate:0.00}%");
                    }
                }
                else if (activeReport == "Guest")
                {
                    lblReportTitle.Text = "Guest Report";
                    List<GuestReportRow> rows = reportController.GetGuestReport(year, month, "ALL");

                    dt.Columns.Add("Guest Name");
                    dt.Columns.Add("Contact No.");
                    dt.Columns.Add("ID Type");
                    dt.Columns.Add("ID Number");
                    dt.Columns.Add("Bookings");
                    dt.Columns.Add("Rooms Booked");
                    dt.Columns.Add("Total Billed");
                    dt.Columns.Add("Last Stay");

                    foreach (GuestReportRow r in rows)
                    {
                        dt.Rows.Add(
                            r.GuestName,
                            r.ContactNo,
                            r.IDType,
                            r.IDNum,
                            r.TotalBookings,
                            r.TotalRoomsBooked,
                            $"₱{r.TotalBilled:#,##0.00}",
                            r.LastStay == default ? "-" : r.LastStay.ToString("MM/dd/yyyy"));
                    }
                }
                else
                {
                    lblReportTitle.Text = "Reservation Report";
                    List<ReservationReportRow> rows = reportController.GetReservationReport(year, month, tier);

                    dt.Columns.Add("Guest Name");
                    dt.Columns.Add("Room(s)");
                    dt.Columns.Add("Tier(s)");
                    dt.Columns.Add("Booked Date");
                    dt.Columns.Add("Check-In");
                    dt.Columns.Add("Check-Out");
                    dt.Columns.Add("Nights");
                    dt.Columns.Add("Status");
                    dt.Columns.Add("Gross Total");
                    dt.Columns.Add("Down Payment");

                    foreach (ReservationReportRow r in rows)
                    {
                        dt.Rows.Add(
                            r.GuestName,
                            r.Rooms,
                            r.Tiers,
                            r.BookedDate.ToString("MM/dd/yyyy"),
                            r.CheckInDate.ToString("MM/dd/yyyy"),
                            r.CheckOutDate.ToString("MM/dd/yyyy"),
                            r.Nights,
                            r.Status,
                            $"₱{r.GrossTotal:#,##0.00}",
                            $"₱{r.DownPayment:#,##0.00}");
                    }
                }

                dgvReport.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

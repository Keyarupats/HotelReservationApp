using HotelReservation.BusinessLogic.Controller;
using Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using UI.Dialogs;
using UI.Dialogs.Billing;
using UI.Dialogs.Guests;
using UI.Helpers;

namespace UI.Controls
{
    public partial class BookNowControl : UserControl
    {
        private readonly GuestController guestController;
        private readonly ReservationController reservationController;
        private readonly BookNowNavigationEventArgs bookingContext;

        private GuestModel? selectedGuest = null;

        public event EventHandler? BackRequested;
        public event EventHandler? BookingCompleted;

        public BookNowControl(BookNowNavigationEventArgs context)
        {
            InitializeComponent();
            guestController = new GuestController();
            reservationController = new ReservationController();
            bookingContext = context ?? new BookNowNavigationEventArgs();
            ModernUiHelper.StyleDataGridView(dgvGuests);
        }

        private void BookNowControl_Load(object sender, EventArgs e)
        {
            nudRollaway.Minimum = 0;
            nudRollaway.Maximum = Math.Max(0, bookingContext.SelectedRooms.Count);
            nudRollaway.Value = 0;
            cmbDiscountType.SelectedIndex = 0;

            LoadGuests(string.Empty);
            UpdateRightPanelState();
        }

        private void LoadGuests(string keyword, int? autoSelectGuestId = null)
        {
            try
            {
                List<GuestModel> guests = guestController.SearchGuests(
                    keyword,
                    includeInactive: false,
                    excludeActiveBookings: true);

                dgvGuests.Rows.Clear();
                int targetRowIdx = -1;

                foreach (GuestModel g in guests)
                {
                    int idx = dgvGuests.Rows.Add(
                        g.DisplayFullName,
                        g.ContactNo,
                        g.Email,
                        g.IDType,
                        g.IDNum,
                        g.Age);

                    dgvGuests.Rows[idx].Tag = g;
                    if (autoSelectGuestId.HasValue && g.GuestId == autoSelectGuestId.Value)
                    {
                        targetRowIdx = idx;
                    }
                }

                dgvGuests.ClearSelection();
                if (targetRowIdx >= 0)
                {
                    dgvGuests.Rows[targetRowIdx].Selected = true;
                    selectedGuest = dgvGuests.Rows[targetRowIdx].Tag as GuestModel;
                }
                else
                {
                    selectedGuest = null;
                }

                UpdateRightPanelState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading guests: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtGuestSearch_TextChanged(object sender, EventArgs e)
        {
            selectedGuest = null;
            LoadGuests(txtGuestSearch.Text.Trim());
        }

        private void dgvGuests_SelectionChanged(object sender, EventArgs e)
        {
            selectedGuest = dgvGuests.SelectedRows.Count > 0
                ? dgvGuests.SelectedRows[0].Tag as GuestModel
                : null;
            UpdateRightPanelState();
        }

        private void nudRollaway_ValueChanged(object sender, EventArgs e)
        {
            UpdateRightPanelState();
        }

        private void cmbDiscountType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateRightPanelState();
        }

        private string GetSelectedDiscountType()
        {
            return cmbDiscountType.SelectedIndex == 1
                ? ReservationController.DiscountSeniorPwd
                : ReservationController.DiscountRegular;
        }

        private void UpdateRightPanelState()
        {
            bool hasGuest = selectedGuest != null;

            pnlRightSummary.BackColor = hasGuest ? Color.White : Color.FromArgb(241, 245, 249);
            nudRollaway.Enabled = hasGuest && bookingContext.SelectedRooms.Count > 0;
            cmbDiscountType.Enabled = hasGuest;
            btnProceedPayment.Enabled = hasGuest;
            btnProceedPayment.BackColor = hasGuest ? Color.FromArgb(40, 167, 69) : Color.FromArgb(148, 163, 184);

            if (!hasGuest)
            {
                lblSelectedGuestInfo.Text = "Select a guest on the left or register a new guest.";
                lblSelectedGuestInfo.ForeColor = Color.FromArgb(100, 116, 139);
                lblRoomsSummaryVal.Text = "-";
                lblDatesSummaryVal.Text = "-";
                lblPartySummaryVal.Text = "-";
                lblRoomChargeVal.Text = "₱0.00";
                lblRollawayVal.Text = "₱0.00";
                lblSubtotalVal.Text = "₱0.00";
                lblDiscountTitle.Text = "Discount (0%):";
                lblDiscountVal.Text = "₱0.00";
                lblVatTitle.Text = "VAT (12%):";
                lblVatVal.Text = "₱0.00";
                lblGrossTotalVal.Text = "₱0.00";
                lblDownPaymentVal.Text = "₱0.00";
                return;
            }

            lblSelectedGuestInfo.Text = $"{selectedGuest!.DisplayFullName} • {selectedGuest.ContactNo} • {selectedGuest.IDType}: {selectedGuest.IDNum}";
            lblSelectedGuestInfo.ForeColor = Color.FromArgb(0, 120, 215);

            lblRoomsSummaryVal.Text = string.Join(", ", bookingContext.SelectedRooms.Select(r => $"Room {r.RoomId} ({r.TypeName})"));
            int nights = Math.Max(1, (bookingContext.CheckOutDate.Date - bookingContext.CheckInDate.Date).Days);
            lblDatesSummaryVal.Text = $"{bookingContext.CheckInDate:MM/dd/yyyy} (2:00 PM) → {bookingContext.CheckOutDate:MM/dd/yyyy} (10:00 AM) • {nights} {(nights == 1 ? "Night" : "Nights")}";
            lblPartySummaryVal.Text = $"{bookingContext.Adults} {(bookingContext.Adults == 1 ? "Adult" : "Adults")}, {bookingContext.Children} {(bookingContext.Children == 1 ? "Kid" : "Kids")} (4 & Under Free)";

            string discountType = GetSelectedDiscountType();
            BookingQuoteModel quote = reservationController.CalculateQuote(
                bookingContext.SelectedRooms,
                bookingContext.CheckInDate,
                bookingContext.CheckOutDate,
                (int)nudRollaway.Value,
                discountType);

            lblRoomChargeVal.Text = $"₱{quote.RoomCharge:#,##0.00}";
            lblRollawayVal.Text = $"₱{quote.RollawayFee:#,##0.00}";
            lblSubtotalVal.Text = $"₱{quote.Subtotal:#,##0.00}";
            if (quote.DiscountAmount > 0)
            {
                lblDiscountTitle.Text = $"Discount ({quote.DiscountType}, {quote.DiscountRate * 100:0}%):";
                lblDiscountVal.Text = $"-₱{quote.DiscountAmount:#,##0.00}";
                lblVatTitle.Text = "VAT (Exempt):";
            }
            else
            {
                lblDiscountTitle.Text = "Discount (0%):";
                lblDiscountVal.Text = "₱0.00";
                lblVatTitle.Text = "VAT (12%):";
            }
            lblVatVal.Text = $"₱{quote.VatAmount:#,##0.00}";
            lblGrossTotalVal.Text = $"₱{quote.GrossTotal:#,##0.00}";
            lblDownPaymentVal.Text = $"₱{quote.DownPayment:#,##0.00}";
        }

        private void btnAddGuest_Click(object sender, EventArgs e)
        {
            using (AddGuestDialog dlg = new AddGuestDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.CreatedGuest != null)
                {
                    txtGuestSearch.Text = string.Empty;
                    LoadGuests(string.Empty, dlg.CreatedGuest.GuestId);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnProceedPayment_Click(object sender, EventArgs e)
        {
            if (selectedGuest == null) return;

            int rollawayCount = (int)nudRollaway.Value;
            string discountType = GetSelectedDiscountType();
            BookingQuoteModel quote = reservationController.CalculateQuote(
                bookingContext.SelectedRooms,
                bookingContext.CheckInDate,
                bookingContext.CheckOutDate,
                rollawayCount,
                discountType);

            string roomsText = string.Join(", ", bookingContext.SelectedRooms.Select(r => $"Room {r.RoomId} ({r.TypeName})"));

            using (BillingDialog dlg = new BillingDialog(
                BillingDialogMode.DownPayment,
                selectedGuest.DisplayFullName,
                roomsText,
                bookingContext.Adults,
                bookingContext.Children,
                bookingContext.CheckInDate,
                bookingContext.CheckOutDate,
                quote.RoomCharge,
                quote.Nights,
                rollawayCount,
                bookingContext.SelectedRooms.Count,
                0.00m,
                discountType))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                BookingRequestModel request = new BookingRequestModel
                {
                    GuestId = selectedGuest.GuestId,
                    CheckInDate = bookingContext.CheckInDate.Date,
                    CheckOutDate = bookingContext.CheckOutDate.Date,
                    Adults = bookingContext.Adults,
                    Children = bookingContext.Children,
                    RollawayCount = rollawayCount,
                    DiscountType = discountType,
                    SelectedRooms = bookingContext.SelectedRooms.ToList(),
                    PaymentMode = dlg.PaymentResult.PaymentMode,
                    AmountPaid = dlg.PaymentResult.AmountPaid,
                    ReferenceNo = dlg.PaymentResult.ReferenceNo
                };

                if (!reservationController.CreateBooking(request, out BookingResultModel? result, out string message) || result == null)
                {
                    MessageBox.Show(message, "Booking Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ReceiptPreviewDialog.ShowForReservation(this, result.ReservationId, $"Booking Receipt Preview — {selectedGuest.DisplayFullName}");
                BookingCompleted?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}

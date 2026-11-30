using HotelReservation.BusinessLogic.Controller;
using Model;
using System;
using System.Drawing;
using System.Windows.Forms;
using UI.Helpers;

namespace UI.Dialogs.Billing
{
    public partial class BillingDialog : Form
    {
        private readonly BillingDialogMode dialogMode;
        private readonly decimal baseRoomCharge;
        private readonly int nights;
        private readonly decimal alreadyPaid;
        private readonly int maxRollawayCount;
        private readonly string discountType;
        private bool isUpdatingAmount = false;

        public PaymentInputModel PaymentResult { get; private set; } = new PaymentInputModel();
        public int UpdatedRollawayCount { get; private set; }

        public BillingDialog(
            BillingDialogMode mode,
            string guestName,
            string roomsDisplay,
            int adults,
            int children,
            DateTime checkInDate,
            DateTime checkOutDate,
            decimal roomCharge,
            int nights,
            int rollawayCount,
            int roomCount,
            decimal downPaymentPaid = 0.00m,
            string discountType = ReservationController.DiscountRegular)
        {
            InitializeComponent();
            ModernUiHelper.ApplyDialogBorder(this);

            dialogMode = mode;
            baseRoomCharge = roomCharge;
            this.nights = Math.Max(1, nights);
            alreadyPaid = downPaymentPaid;
            maxRollawayCount = Math.Max(0, roomCount);
            this.discountType = ReservationController.NormalizeDiscountType(discountType);
            UpdatedRollawayCount = Math.Clamp(rollawayCount, 0, maxRollawayCount);

            lblModeTitle.Text = mode switch
            {
                BillingDialogMode.DownPayment => "50% Down-Payment Billing",
                BillingDialogMode.CheckIn => "Check-In Settlement & Rollaway",
                BillingDialogMode.FullPay => "Walk-In Full Payment",
                _ => "Billing Settlement"
            };

            lblGuestVal.Text = guestName;
            lblRoomsVal.Text = roomsDisplay;
            lblPartyVal.Text = $"{adults} Adult(s), {children} {(children == 1 ? "Child" : "Children")} (4 & Under Free)";
            lblCheckInVal.Text = checkInDate.Date == DateTime.Today
                ? "Today (2:00 PM)"
                : $"{checkInDate:MM/dd/yyyy} (2:00 PM)";
            lblCheckOutVal.Text = checkOutDate.Date == DateTime.Today
                ? "Today (10:00 AM)"
                : $"{checkOutDate:MM/dd/yyyy} (10:00 AM)";

            bool allowRollawayEdit = mode == BillingDialogMode.CheckIn && maxRollawayCount > 0;
            pnlRollawayEdit.Visible = allowRollawayEdit;
            nudRollawayCheckIn.Minimum = UpdatedRollawayCount;
            nudRollawayCheckIn.Maximum = maxRollawayCount;
            nudRollawayCheckIn.Value = UpdatedRollawayCount;

            rdoCash.Checked = true;
            RecalculateSummary(resetTendered: true);
        }

        private void nudRollawayCheckIn_ValueChanged(object sender, EventArgs e)
        {
            UpdatedRollawayCount = (int)nudRollawayCheckIn.Value;
            RecalculateSummary(resetTendered: true);
        }

        private void RecalculateSummary(bool resetTendered)
        {
            decimal rollawayFee = UpdatedRollawayCount * ReservationController.RollawayFeePerNight * nights;
            decimal subtotal = baseRoomCharge + rollawayFee;
            bool isSeniorPwd = discountType == ReservationController.DiscountSeniorPwd;
            decimal discountRate = isSeniorPwd ? ReservationController.SeniorPwdDiscountRate : 0.00m;
            decimal discountAmount = Math.Round(subtotal * discountRate, 2, MidpointRounding.AwayFromZero);
            decimal vat = isSeniorPwd ? 0.00m : Math.Round(subtotal * ReservationController.VatRate, 2, MidpointRounding.AwayFromZero);
            decimal gross = (subtotal - discountAmount) + vat;

            decimal due = dialogMode switch
            {
                BillingDialogMode.DownPayment => Math.Round(gross * ReservationController.DownPaymentRate, 2, MidpointRounding.AwayFromZero),
                BillingDialogMode.CheckIn => Math.Max(0m, gross - alreadyPaid),
                BillingDialogMode.FullPay => gross,
                _ => gross
            };

            lblRoomChargeVal.Text = $"₱{baseRoomCharge:#,##0.00}";
            lblRollawayVal.Text = $"₱{rollawayFee:#,##0.00} ({UpdatedRollawayCount} bed/s)";
            lblSubtotalVal.Text = $"₱{subtotal:#,##0.00}";
            if (isSeniorPwd)
            {
                lblDiscountTitle.Text = $"Discount ({discountType}, 20%):";
                lblDiscountVal.Text = $"-₱{discountAmount:#,##0.00}";
                lblVatTitle.Text = "VAT (Exempt):";
            }
            else
            {
                lblDiscountTitle.Text = "Discount (0%):";
                lblDiscountVal.Text = "₱0.00";
                lblVatTitle.Text = "VAT (12%):";
            }
            lblVatVal.Text = $"₱{vat:#,##0.00}";
            lblGrossVal.Text = $"₱{gross:#,##0.00}";
            lblPaidVal.Text = $"₱{alreadyPaid:#,##0.00}";
            lblAmountDueVal.Text = $"₱{due:#,##0.00}";

            if (resetTendered && rdoCash.Checked)
            {
                isUpdatingAmount = true;
                txtAmountTendered.Text = SuggestPesoBill(due).ToString("0.00");
                isUpdatingAmount = false;
            }

            UpdatePaymentInputs(due);
        }

        private static decimal SuggestPesoBill(decimal due)
        {
            decimal amt = Math.Ceiling(due);
            if (amt <= 0) return 0m;

            decimal[] bills = { 5m, 10m, 20m, 50m, 100m, 200m, 500m, 1000m };
            if (amt <= 1000m)
            {
                foreach (decimal b in bills)
                {
                    if (b >= amt) return b;
                }
                return 1000m;
            }

            return Math.Ceiling(amt / 500m) * 500m;
        }

        private void PaymentMode_Changed(object sender, EventArgs e)
        {
            RecalculateSummary(resetTendered: true);
        }

        private void txtAmountTendered_TextChanged(object sender, EventArgs e)
        {
            if (isUpdatingAmount) return;
            UpdateChangeOnly();
        }

        private void UpdatePaymentInputs(decimal due)
        {
            bool isCash = rdoCash.Checked;
            lblTendered.Visible = isCash;
            txtAmountTendered.Visible = isCash;
            lblChange.Visible = isCash;
            txtChange.Visible = isCash;

            lblRefNo.Visible = !isCash;
            txtReferenceNo.Visible = !isCash;

            if (isCash)
            {
                UpdateChangeOnly();
            }
            else
            {
                txtChange.Text = "₱0.00";
            }
        }

        private void UpdateChangeOnly()
        {
            decimal due = ParsePesoLabel(lblAmountDueVal.Text);
            if (decimal.TryParse(txtAmountTendered.Text.Trim(), out decimal tendered))
            {
                decimal change = Math.Max(0m, tendered - due);
                txtChange.Text = $"₱{change:#,##0.00}";
            }
            else
            {
                txtChange.Text = "₱0.00";
            }
        }

        private static decimal ParsePesoLabel(string text)
        {
            string cleaned = (text ?? string.Empty).Replace("₱", "").Replace(",", "").Trim();
            return decimal.TryParse(cleaned, out decimal val) ? val : 0m;
        }

        private void txtReferenceNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            decimal due = ParsePesoLabel(lblAmountDueVal.Text);

            PaymentInputModel input = new PaymentInputModel
            {
                PaymentMode = rdoCash.Checked ? "Cash" : "Debit/Credit/E-Wallet",
                AmountDue = due
            };

            if (rdoCash.Checked)
            {
                if (!decimal.TryParse(txtAmountTendered.Text.Trim(), out decimal tendered))
                {
                    MessageBox.Show("Please enter a valid cash amount tendered.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                input.AmountPaid = tendered;
            }
            else
            {
                input.AmountPaid = due;
                input.ReferenceNo = txtReferenceNo.Text.Trim();
            }

            if (!ReservationController.ValidatePayment(input, due, out string error))
            {
                MessageBox.Show(error, "Payment Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PaymentResult = input;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}

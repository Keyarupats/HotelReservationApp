using HotelReservation.BusinessLogic.Controller;
using Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using UI.Helpers;

namespace UI.Dialogs.Billing
{
    public partial class CheckOutAddOnsDialog : Form
    {
        private readonly BillingController billingController;
        private readonly TodayCheckOutRowModel checkOutRow;
        private readonly List<FoodOrderItemModel> foodOrders = new List<FoodOrderItemModel>();
        private bool isUpdatingTendered = false;

        public string ReceiptFilePath { get; private set; } = string.Empty;

        public CheckOutAddOnsDialog(TodayCheckOutRowModel row)
        {
            InitializeComponent();
            ModernUiHelper.ApplyDialogBorder(this);
            billingController = new BillingController();
            checkOutRow = row;
        }

        private void CheckOutAddOnsDialog_Load(object sender, EventArgs e)
        {
            lblGuestVal.Text = $"{checkOutRow.GuestFullName} ({checkOutRow.ContactNo})";
            lblRoomsVal.Text = checkOutRow.Rooms;
            lblCheckInVal.Text = $"{checkOutRow.CheckInDate:MM/dd/yyyy} (2:00 PM)";
            lblCheckOutVal.Text = checkOutRow.CheckOutDate.Date == DateTime.Today
                ? "Today (10:00 AM)"
                : $"{checkOutRow.CheckOutDate:MM/dd/yyyy} (10:00 AM)";
            lblOverstayRateNote.Text = $"(₱{checkOutRow.OverstayRatePer30Min:#,##0.00} per 30 mins)";

            List<MenuItemModel> menuItems = billingController.GetMenuItems();
            cmbMenu.DataSource = null;
            cmbMenu.DataSource = menuItems;
            cmbMenu.DisplayMember = "ItemName";
            cmbMenu.ValueMember = "MenuItemId";

            rdoCash.Checked = true;
            RecalculateTotals(resetTendered: true);
        }

        private void btnAddFood_Click(object sender, EventArgs e)
        {
            if (!(cmbMenu.SelectedItem is MenuItemModel menu)) return;

            int qty = (int)nudFoodQty.Value;
            if (qty <= 0) return;

            FoodOrderItemModel? existing = foodOrders.FirstOrDefault(f => f.MenuItemId == menu.MenuItemId);
            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                foodOrders.Add(new FoodOrderItemModel
                {
                    MenuItemId = menu.MenuItemId,
                    ItemName = menu.ItemName,
                    Quantity = qty,
                    UnitPrice = menu.UnitPrice
                });
            }

            RefreshFoodGrid();
            RecalculateTotals(resetTendered: true);
        }

        private void btnRemoveFood_Click(object sender, EventArgs e)
        {
            if (dgvFoodOrders.SelectedRows.Count == 0) return;
            if (dgvFoodOrders.SelectedRows[0].Tag is FoodOrderItemModel item)
            {
                foodOrders.Remove(item);
                RefreshFoodGrid();
                RecalculateTotals(resetTendered: true);
            }
        }

        private void RefreshFoodGrid()
        {
            dgvFoodOrders.Rows.Clear();
            foreach (FoodOrderItemModel f in foodOrders)
            {
                int idx = dgvFoodOrders.Rows.Add(
                    f.ItemName,
                    f.Quantity,
                    $"₱{f.UnitPrice:#,##0.00}",
                    $"₱{f.LineTotal:#,##0.00}");
                dgvFoodOrders.Rows[idx].Tag = f;
            }
        }

        private void AddOnInput_Changed(object sender, EventArgs e)
        {
            RecalculateTotals(resetTendered: true);
        }

        private void PaymentMode_Changed(object sender, EventArgs e)
        {
            RecalculateTotals(resetTendered: true);
        }

        private void txtAmountTendered_TextChanged(object sender, EventArgs e)
        {
            if (isUpdatingTendered) return;
            UpdateChangeText();
        }

        private void txtDamageAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
            if (e.KeyChar == '.' && txtDamageAmount.Text.Contains('.'))
            {
                e.Handled = true;
            }
        }

        private void txtReferenceNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private decimal GetDamageAmount()
        {
            string raw = txtDamageAmount.Text.Trim();
            if (string.IsNullOrEmpty(raw)) return 0m;
            return decimal.TryParse(raw, out decimal val) && val >= 0 ? val : -1m;
        }

        private void RecalculateTotals(bool resetTendered)
        {
            decimal damage = Math.Max(0m, GetDamageAmount());
            var totals = billingController.CalculateCheckOutAddOns(
                foodOrders,
                (int)nudTowels.Value,
                (int)nudOverstay.Value,
                checkOutRow.OverstayRatePer30Min,
                damage);

            lblFoodTotalVal.Text = $"₱{totals.FoodTotal:#,##0.00}";
            lblTowelTotalVal.Text = $"₱{totals.TowelTotal:#,##0.00}";
            lblOverstayTotalVal.Text = $"₱{totals.OverstayTotal:#,##0.00}";
            lblDamageTotalVal.Text = $"₱{totals.DamageTotal:#,##0.00}";
            lblAddOnsTotalVal.Text = $"₱{totals.AddOnsTotal:#,##0.00}";

            bool hasDue = totals.AddOnsTotal > 0;
            pnlPayment.Enabled = hasDue;

            bool isCash = rdoCash.Checked;
            lblTendered.Visible = hasDue && isCash;
            txtAmountTendered.Visible = hasDue && isCash;
            lblChange.Visible = hasDue && isCash;
            txtChange.Visible = hasDue && isCash;
            lblRefNo.Visible = hasDue && !isCash;
            txtReferenceNo.Visible = hasDue && !isCash;
            lblNoChargesNote.Visible = !hasDue;

            if (hasDue && isCash && resetTendered)
            {
                isUpdatingTendered = true;
                txtAmountTendered.Text = SuggestPesoBill(totals.AddOnsTotal).ToString("0.00");
                isUpdatingTendered = false;
            }

            UpdateChangeText();
        }

        private void UpdateChangeText()
        {
            decimal due = ParsePesoLabel(lblAddOnsTotalVal.Text);
            if (due <= 0m)
            {
                txtChange.Text = "₱0.00";
                return;
            }

            if (decimal.TryParse(txtAmountTendered.Text.Trim(), out decimal tendered))
            {
                txtChange.Text = $"₱{Math.Max(0m, tendered - due):#,##0.00}";
            }
            else
            {
                txtChange.Text = "₱0.00";
            }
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

        private static decimal ParsePesoLabel(string text)
        {
            string cleaned = (text ?? string.Empty).Replace("₱", "").Replace(",", "").Trim();
            return decimal.TryParse(cleaned, out decimal val) ? val : 0m;
        }

        private void btnConfirmCheckOut_Click(object sender, EventArgs e)
        {
            decimal damage = GetDamageAmount();
            if (damage < 0)
            {
                MessageBox.Show("Item Damage estimated amount must be a valid non-negative number.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal due = ParsePesoLabel(lblAddOnsTotalVal.Text);
            string? payMode = null;
            decimal amountPaid = 0m;
            string? refNo = null;

            if (due > 0)
            {
                if (rdoCash.Checked)
                {
                    payMode = "Cash";
                    if (!decimal.TryParse(txtAmountTendered.Text.Trim(), out amountPaid))
                    {
                        MessageBox.Show("Please enter a valid cash amount tendered.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                else
                {
                    payMode = "Debit/Credit/E-Wallet";
                    amountPaid = due;
                    refNo = txtReferenceNo.Text.Trim();
                }
            }

            CheckOutRequestModel request = new CheckOutRequestModel
            {
                ReservationId = checkOutRow.ReservationId,
                FoodOrders = foodOrders.ToList(),
                TowelQty = (int)nudTowels.Value,
                OverstayIntervals = (int)nudOverstay.Value,
                DamageDescription = string.IsNullOrWhiteSpace(txtDamageDesc.Text) ? null : txtDamageDesc.Text.Trim(),
                DamageAmount = damage,
                PaymentMode = payMode,
                AmountPaid = amountPaid,
                ReferenceNo = refNo
            };

            if (!billingController.ProcessCheckOut(request, checkOutRow.OverstayRatePer30Min, out string receiptPath, out string message))
            {
                MessageBox.Show(message, "Check-Out Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ReceiptFilePath = receiptPath;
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

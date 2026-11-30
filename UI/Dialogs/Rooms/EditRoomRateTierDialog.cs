using HotelReservation.BusinessLogic.Controller;
using Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using UI.Helpers;

namespace UI.Dialogs.Rooms
{
    public partial class EditRoomRateTierDialog : Form
    {
        private readonly RoomController roomController;
        private List<RoomTypeModel> tiers = new List<RoomTypeModel>();

        public EditRoomRateTierDialog()
        {
            InitializeComponent();
            ModernUiHelper.ApplyDialogBorder(this);
            roomController = new RoomController();
        }

        private void EditRoomRateTierDialog_Load(object sender, EventArgs e)
        {
            tiers = roomController.GetRoomTypes();
            cmbTier.DataSource = null;
            cmbTier.DataSource = tiers;
            cmbTier.DisplayMember = "TypeName";
            cmbTier.ValueMember = "RoomTypeId";
            if (tiers.Count > 0)
            {
                cmbTier.SelectedIndex = 0;
                LoadSelectedTierValues();
            }
        }

        private void cmbTier_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSelectedTierValues();
        }

        private void LoadSelectedTierValues()
        {
            if (cmbTier.SelectedItem is RoomTypeModel tier)
            {
                txtBaseRate.Text = ((int)Math.Round(tier.Rate2Pax)).ToString();
                txtOverstayRate.Text = ((int)Math.Round(tier.OverstayRatePer30Min)).ToString();
                UpdateCalculatedPreview();
            }
        }

        private void DigitsOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtBaseRate_TextChanged(object sender, EventArgs e)
        {
            UpdateCalculatedPreview();
        }

        private void UpdateCalculatedPreview()
        {
            decimal rate2 = decimal.TryParse(txtBaseRate.Text.Trim(), out decimal r) ? r : 0m;
            decimal rate4 = rate2 * 2m;
            decimal rate6 = rate2 * 3m;
            lblPreview2Pax.Text = $"2 Pax (1×): ₱{rate2:#,##0.00}";
            lblPreview4Pax.Text = $"4 Pax (2×): ₱{rate4:#,##0.00}";
            lblPreview6Pax.Text = $"6 Pax (3×): ₱{rate6:#,##0.00}";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!(cmbTier.SelectedItem is RoomTypeModel selectedTier)) return;

            if (!decimal.TryParse(txtBaseRate.Text.Trim(), out decimal baseRate) || baseRate <= 0)
            {
                MessageBox.Show("Please enter a valid Base Rate (digits only, greater than 0).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtOverstayRate.Text.Trim(), out decimal overstayRate) || overstayRate < 0)
            {
                MessageBox.Show("Please enter a valid Overstay Rate (digits only).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RoomTypeModel updated = new RoomTypeModel
            {
                RoomTypeId = selectedTier.RoomTypeId,
                TypeName = selectedTier.TypeName,
                Rate2Pax = baseRate,
                Rate4Pax = baseRate * 2m,
                Rate6Pax = baseRate * 3m,
                OverstayRatePer30Min = overstayRate
            };

            if (!roomController.UpdateTierRates(updated, out string message))
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(message, "Tier Rates Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

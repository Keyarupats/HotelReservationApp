using HotelReservation.BusinessLogic.Controller;
using Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using UI.Helpers;

namespace UI
{
    public partial class GuestDirectoryControl : UserControl
    {
        private readonly GuestController guestController;
        private int selectedGuestId = 0;
        private string selectedGuestStatus = string.Empty;
        private bool isInitializing = true;

        public GuestDirectoryControl()
        {
            InitializeComponent();
            guestController = new GuestController();
            ModernUiHelper.StyleDataGridView(dgvGuests);
        }

        private void GuestDirectoryControl_Load(object sender, EventArgs e)
        {
            isInitializing = true;

            bool isAdmin = string.Equals(UserSession.CurrentRole?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase);
            chkShowDeleted.Visible = isAdmin;
            btnRestore.Visible = isAdmin;

            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.AddRange(new object[] { "ALL", "Booked", "Checked-In", "Active", "Offline" });
            cmbStatusFilter.SelectedIndex = 0;

            cmbMonth.Items.Clear();
            for (int m = 1; m <= 12; m++)
            {
                cmbMonth.Items.Add(new DateTime(2000, m, 1).ToString("MMMM"));
            }
            cmbMonth.SelectedIndex = 0;

            int maxYear = DateTime.Today.Year - 19;
            nudYear.Minimum = 1946;
            nudYear.Maximum = maxYear;
            nudYear.Value = Math.Min(1995, maxYear);

            if (cmbIDType.Items.Count > 0 && cmbIDType.SelectedIndex < 0)
            {
                cmbIDType.SelectedIndex = 0;
            }

            isInitializing = false;
            SyncDayMaximumAndAge();
            LoadGuests();
        }

        private void DobPart_Changed(object sender, EventArgs e)
        {
            if (isInitializing) return;
            SyncDayMaximumAndAge();
        }

        private void SyncDayMaximumAndAge()
        {
            int month = Math.Max(1, cmbMonth.SelectedIndex + 1);
            int year = (int)nudYear.Value;
            int daysInMonth = DateTime.DaysInMonth(year, month);

            if (nudDay.Value > daysInMonth)
            {
                nudDay.Value = daysInMonth;
            }
            nudDay.Maximum = daysInMonth;

            DateTime dob = new DateTime(year, month, (int)nudDay.Value);
            txtAge.Text = GuestModel.ComputeAge(dob).ToString();
        }

        private DateTime GetSelectedDateOfBirth()
        {
            int month = Math.Max(1, cmbMonth.SelectedIndex + 1);
            int year = (int)nudYear.Value;
            int day = Math.Min((int)nudDay.Value, DateTime.DaysInMonth(year, month));
            return new DateTime(year, month, day);
        }

        private void SetDobControls(DateTime dob)
        {
            isInitializing = true;
            if (dob == default || dob.Year < 1946)
            {
                dob = new DateTime(1995, 1, 1);
            }

            int clampedYear = Math.Clamp(dob.Year, (int)nudYear.Minimum, (int)nudYear.Maximum);
            nudYear.Value = clampedYear;
            cmbMonth.SelectedIndex = Math.Clamp(dob.Month - 1, 0, 11);
            int maxDay = DateTime.DaysInMonth(clampedYear, dob.Month);
            nudDay.Maximum = maxDay;
            nudDay.Value = Math.Clamp(dob.Day, 1, maxDay);
            isInitializing = false;
            SyncDayMaximumAndAge();
        }

        private void LoadGuests()
        {
            try
            {
                bool includeInactive = chkShowDeleted.Visible && chkShowDeleted.Checked;
                string statusFilter = cmbStatusFilter.SelectedItem?.ToString() ?? "ALL";
                string keyword = txtSearch.Text.Trim();

                List<GuestModel> guests = string.IsNullOrWhiteSpace(keyword)
                    ? guestController.GetGuests(includeInactive, statusFilter)
                    : guestController.SearchGuests(keyword, includeInactive, false, statusFilter);

                dgvGuests.DataSource = null;
                dgvGuests.DataSource = guests;

                string[] hiddenCols = { "GuestId", "GuestCode", "FirstName", "LastName", "MI", "Address", "IDType", "IDNum", "IsActive", "DisplayFullName", "DateOfBirth" };
                foreach (string col in hiddenCols)
                {
                    if (dgvGuests.Columns[col] != null) dgvGuests.Columns[col].Visible = false;
                }

                ConfigureColumn("FullName", "Full Name", 0);
                ConfigureColumn("ContactNo", "Mobile Number", 1);
                ConfigureColumn("Email", "Email", 2);
                ConfigureColumn("Age", "Age", 3);
                ConfigureColumn("GuestStatus", "Status", 4);
                if (dgvGuests.Columns["CreatedAt"] != null)
                {
                    dgvGuests.Columns["CreatedAt"].Visible = true;
                    dgvGuests.Columns["CreatedAt"].HeaderText = "Date Added";
                    dgvGuests.Columns["CreatedAt"].DefaultCellStyle.Format = "MM/dd/yyyy";
                    dgvGuests.Columns["CreatedAt"].DisplayIndex = 5;
                }

                lblTotalCount.Text = $"Total Guests: {guests.Count}";
                UpdateActionButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading guests: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureColumn(string name, string header, int displayIndex)
        {
            if (dgvGuests.Columns[name] != null)
            {
                dgvGuests.Columns[name].Visible = true;
                dgvGuests.Columns[name].HeaderText = header;
                dgvGuests.Columns[name].DisplayIndex = displayIndex;
            }
        }

        private GuestModel BuildGuestFromForm()
        {
            DateTime dob = GetSelectedDateOfBirth();
            return new GuestModel
            {
                GuestId = selectedGuestId,
                GuestCode = txtGuestCode.Text.Trim(),
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                MI = string.IsNullOrWhiteSpace(txtMI.Text) ? null : txtMI.Text.Trim(),
                ContactNo = txtMobileNumber.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim(),
                IDType = cmbIDType.SelectedItem?.ToString() ?? string.Empty,
                IDNum = txtIDNumber.Text.Trim(),
                DateOfBirth = dob,
                Age = GuestModel.ComputeAge(dob),
                IsActive = true
            };
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            GuestModel guest = BuildGuestFromForm();
            if (!guestController.AddGuest(guest, out _, out string message))
            {
                MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(message, "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadGuests();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedGuestId <= 0)
            {
                MessageBox.Show("Please select a guest from the table to update.", "No Guest Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GuestModel guest = BuildGuestFromForm();
            if (!guestController.UpdateGuest(guest, out string message))
            {
                MessageBox.Show(message, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(message, "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadGuests();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedGuestId <= 0)
            {
                MessageBox.Show("Please select a guest first.", "No Guest Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.Equals(selectedGuestStatus, "Booked", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(selectedGuestStatus, "Checked-In", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"Cannot set this guest to Offline because their status is currently '{selectedGuestStatus}'.",
                    "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Set this guest profile to Offline?", "Confirm Set Offline", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            if (!guestController.ArchiveGuest(selectedGuestId, out string message))
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(message, "Guest Set Offline", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadGuests();
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (selectedGuestId <= 0) return;

            if (!guestController.RestoreGuest(selectedGuestId, out string message))
            {
                MessageBox.Show(message, "Restore Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(message, "Restored", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadGuests();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            selectedGuestId = 0;
            selectedGuestStatus = string.Empty;
            txtGuestCode.Text = string.Empty;
            txtMobileNumber.Text = string.Empty;
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtMI.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtIDNumber.Text = string.Empty;
            if (cmbIDType.Items.Count > 0) cmbIDType.SelectedIndex = 0;
            SetDobControls(new DateTime(1995, 1, 1));
            UpdateActionButtons();
        }

        private void dgvGuests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvGuests.Rows.Count) return;

            if (dgvGuests.Rows[e.RowIndex].DataBoundItem is GuestModel g)
            {
                selectedGuestId = g.GuestId;
                selectedGuestStatus = g.GuestStatus;
                txtGuestCode.Text = g.GuestCode;
                txtMobileNumber.Text = g.ContactNo;
                txtFirstName.Text = g.FirstName;
                txtLastName.Text = g.LastName;
                txtMI.Text = g.MI ?? string.Empty;
                txtEmail.Text = g.Email;
                txtAddress.Text = g.Address ?? string.Empty;
                txtIDNumber.Text = g.IDNum;

                int idIdx = cmbIDType.Items.IndexOf(g.IDType);
                cmbIDType.SelectedIndex = idIdx >= 0 ? idIdx : 0;

                SetDobControls(g.DateOfBirth);
                UpdateActionButtons();
            }
        }

        private void UpdateActionButtons()
        {
            bool hasSelection = selectedGuestId > 0;
            bool isOffline = string.Equals(selectedGuestStatus, "Offline", StringComparison.OrdinalIgnoreCase);
            bool isBookedOrCheckedIn =
                string.Equals(selectedGuestStatus, "Booked", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(selectedGuestStatus, "Checked-In", StringComparison.OrdinalIgnoreCase);

            btnDelete.Enabled = hasSelection && !isOffline && !isBookedOrCheckedIn;
            btnRestore.Enabled = hasSelection && isOffline && btnRestore.Visible;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadGuests();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadGuests();
        }

        private void chkShowDeleted_CheckedChanged(object sender, EventArgs e)
        {
            LoadGuests();
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            LoadGuests();
        }
    }
}

using HotelReservation.BusinessLogic.Controller;
using Model;
using System;
using System.Windows.Forms;
using UI.Helpers;

namespace UI.Dialogs.Guests
{
    public partial class AddGuestDialog : Form
    {
        private readonly GuestController guestController;
        private bool isInitializing = true;

        public GuestModel? CreatedGuest { get; private set; }

        public AddGuestDialog()
        {
            InitializeComponent();
            ModernUiHelper.ApplyDialogBorder(this);
            guestController = new GuestController();
        }

        private void AddGuestDialog_Load(object sender, EventArgs e)
        {
            isInitializing = true;

            cmbIdType.Items.Clear();
            cmbIdType.Items.AddRange(new object[]
            {
                "National ID",
                "Driver License",
                "Passport",
                "UMID",
                "Postal ID"
            });
            cmbIdType.SelectedIndex = 0;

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

            isInitializing = false;
            SyncDayMaximumAndAge();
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
            int age = GuestModel.ComputeAge(dob);
            txtAge.Text = $"{age} yrs old ({dob:MM/dd/yyyy})";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int month = Math.Max(1, cmbMonth.SelectedIndex + 1);
            int year = (int)nudYear.Value;
            int day = (int)nudDay.Value;
            DateTime dob = new DateTime(year, month, day);

            GuestModel guest = new GuestModel
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                MI = string.IsNullOrWhiteSpace(txtMI.Text) ? null : txtMI.Text.Trim(),
                ContactNo = txtMobile.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                IDType = cmbIdType.SelectedItem?.ToString() ?? string.Empty,
                IDNum = txtIdNumber.Text.Trim(),
                Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim(),
                DateOfBirth = dob,
                Age = GuestModel.ComputeAge(dob),
                IsActive = true
            };

            if (!guestController.AddGuest(guest, out int newGuestId, out string message))
            {
                MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            guest.GuestId = newGuestId;
            guest.FullName = string.IsNullOrWhiteSpace(guest.MI)
                ? $"{guest.FirstName} {guest.LastName}"
                : $"{guest.FirstName} {guest.MI}. {guest.LastName}";
            CreatedGuest = guest;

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

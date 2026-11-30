using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HotelReservation.BusinessLogic.Controller;
using Model;
using UI.Dialogs.Rooms;

namespace UI
{
    public partial class RoomsUserControl : UserControl
    {
        private RoomController roomController;
        private RoomCardControl selectedCardControl = null;
        private string activeStatusFilter = "All";

        public RoomsUserControl()
        {
            InitializeComponent();
            roomController = new RoomController();

            cmbRoomType.Items.Clear();
            cmbRoomType.Items.Add("ALL");
            cmbRoomType.Items.Add("Economy");
            cmbRoomType.Items.Add("Deluxe");
            cmbRoomType.Items.Add("Suite");
            cmbRoomType.SelectedIndex = 0;

            lblViewDate.Text = "Date:";
            dtpViewDate.Format = DateTimePickerFormat.Custom;
            dtpViewDate.CustomFormat = "MMM dd, yyyy";
            dtpViewDate.Value = DateTime.Today;

            ResetStatusIndicators();
            LoadRooms();
        }

        private void RoomsUserControl_Load(object sender, EventArgs e)
        {
            if (flpRooms != null && flpRooms.Controls.Count == 0)
            {
                LoadRooms();
            }
        }

        private void cmbRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRooms();
        }

        private void dtpViewDate_ValueChanged(object sender, EventArgs e)
        {
            LoadRooms();
        }

        private void ResetStatusIndicators()
        {
            pnlUnderlineAvailable.Visible = false;
            pnlUnderlineReserved.Visible = false;
            pnlUnderlineOccupied.Visible = false;
            pnlUnderlineCleaning.Visible = false;
            pnlUnderlineMaintenance.Visible = false;

            lblAvailable.Top = 30;
            lblReserved.Top = 30;
            lblOccupied.Top = 30;
            lblCleaning.Top = 30;
            lblMaintenance.Top = 30;

            SetLabelClickable(lblAvailable, true);
            SetLabelClickable(lblReserved, true);
            SetLabelClickable(lblOccupied, true);
            SetLabelClickable(lblCleaning, true);
            SetLabelClickable(lblMaintenance, true);

            bool isAdmin = string.Equals(UserSession.CurrentRole?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase);
            btnEditRates.Visible = isAdmin;
        }

        private void SetLabelClickable(Label lbl, bool clickable)
        {
            lbl.Enabled = clickable;
            lbl.Cursor = clickable ? Cursors.Hand : Cursors.Default;
        }

        private void lblAvailable_Click(object sender, EventArgs e)
        {
            ResetStatusIndicators();

            lblAvailable.Top = 25;
            pnlUnderlineAvailable.Visible = true;
            SetLabelClickable(lblAvailable, false);
            activeStatusFilter = "Available";

            if (UserSession.CurrentRole == "Admin")
            {
                btnEditRates.Visible = true;
            }

            LoadRooms();
        }

        private void lblReserved_Click(object sender, EventArgs e)
        {
            ResetStatusIndicators();

            lblReserved.Top = 25;
            pnlUnderlineReserved.Visible = true;
            SetLabelClickable(lblReserved, false);
            activeStatusFilter = "Reserved";

            LoadRooms();
        }

        private void lblOccupied_Click(object sender, EventArgs e)
        {
            ResetStatusIndicators();

            lblOccupied.Top = 25;
            pnlUnderlineOccupied.Visible = true;
            SetLabelClickable(lblOccupied, false);
            activeStatusFilter = "Occupied";

            LoadRooms();
        }

        private void lblCleaning_Click(object sender, EventArgs e)
        {
            ResetStatusIndicators();

            lblCleaning.Top = 25;
            pnlUnderlineCleaning.Visible = true;
            SetLabelClickable(lblCleaning, false);
            activeStatusFilter = "Cleaning";

            LoadRooms();
        }

        private void lblMaintenance_Click(object sender, EventArgs e)
        {
            ResetStatusIndicators();

            lblMaintenance.Top = 25;
            pnlUnderlineMaintenance.Visible = true;
            SetLabelClickable(lblMaintenance, false);
            activeStatusFilter = "Maintenance";

            LoadRooms();
        }

        public void LoadRooms()
        {
            if (flpRooms == null || roomController == null)
            {
                return;
            }

            flpRooms.Controls.Clear();
            selectedCardControl = null;

            string tierFilter = "ALL";
            if (cmbRoomType.SelectedItem != null)
            {
                tierFilter = cmbRoomType.SelectedItem.ToString().Trim();
            }

            DateTime viewDate = dtpViewDate != null ? dtpViewDate.Value.Date : DateTime.Today;
            List<RoomModel> allRooms = roomController.GetRoomStatusByDate(viewDate, tierFilter, activeStatusFilter);

            if (allRooms == null || allRooms.Count == 0)
            {
                Label lblEmpty = new Label();
                lblEmpty.Text = "No rooms match the selected date and filters.";
                lblEmpty.AutoSize = true;
                lblEmpty.Font = new Font("Segoe UI", 14F);
                flpRooms.Controls.Add(lblEmpty);
                return;
            }

            flpRooms.SuspendLayout();

            for (int i = 0; i < allRooms.Count; i++)
            {
                RoomModel room = allRooms[i];
                RoomCardControl card = new RoomCardControl();
                card.SetRoomData(room);
                card.RoomCardClicked += new EventHandler(OnRoomCard_Clicked);
                flpRooms.Controls.Add(card);
            }

            flpRooms.ResumeLayout();
        }

        public void RefreshRoomView()
        {
            LoadRooms();
        }

        private void OnRoomCard_Clicked(object sender, EventArgs e)
        {
            if (selectedCardControl != null)
            {
                selectedCardControl.HighlightSelected(false);
            }

            selectedCardControl = (RoomCardControl)sender;
            selectedCardControl.HighlightSelected(true);

            RoomModel room = selectedCardControl.CurrentRoom;
            ShowRoomActionDialog(room);
        }

        private void ShowRoomActionDialog(RoomModel room)
        {
            if (room == null) return;

            DateTime viewDate = dtpViewDate != null ? dtpViewDate.Value.Date : DateTime.Today;

            if (string.Equals(room.Status, "Reserved", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(room.Status, "Occupied", StringComparison.OrdinalIgnoreCase))
            {
                RoomGuestInfoModel? info = roomController.GetRoomGuestInfo(room.RoomId, viewDate);
                if (info == null)
                {
                    MessageBox.Show($"No active guest details found for Room {room.RoomId} on {viewDate:MM/dd/yyyy}.",
                        "Room Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (RoomGuestInfoDialog dlg = new RoomGuestInfoDialog(info, viewDate))
                {
                    dlg.ShowDialog(this);
                }
                return;
            }

            if (!string.Equals(UserSession.CurrentRole?.Trim(), "Front Desk Staff", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Only Front Desk Staff can toggle Available, Cleaning, or Maintenance statuses.",
                    "Front Desk Action Only", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string prompt = room.Status switch
            {
                "Cleaning" => $"Mark Room {room.RoomId} ({room.TypeName}) as AVAILABLE?",
                "Maintenance" => $"Restore Room {room.RoomId} ({room.TypeName}) to AVAILABLE?",
                "Available" => $"Set Room {room.RoomId} ({room.TypeName}) to MAINTENANCE?",
                _ => string.Empty
            };

            if (string.IsNullOrEmpty(prompt)) return;

            if (MessageBox.Show(prompt, "Room Status Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (roomController.ToggleOperationalStatus(room.RoomId, room.Status, out _, out string message))
                {
                    MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRooms();
                }
                else
                {
                    MessageBox.Show(message, "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnEditRates_Click(object sender, EventArgs e)
        {
            if (!string.Equals(UserSession.CurrentRole?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Only Administrators can update room rates.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (EditRoomRateTierDialog dlg = new EditRoomRateTierDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadRooms();
                }
            }
        }
    }
}
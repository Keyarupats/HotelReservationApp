using HotelReservation.BusinessLogic.Controller;
using Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using UI.Dialogs;
using UI.Dialogs.Billing;
using UI.Dialogs.Guests;
using UI.Helpers;

namespace UI.Controls
{
    public partial class WalkInCheckIn : UserControl
    {
        private readonly GuestController guestController;
        private readonly RoomController roomController;
        private readonly ReservationController reservationController;

        private GuestModel? selectedGuest = null;
        private List<RoomModel> availableRooms = new List<RoomModel>();
        private readonly List<SelectedRoomItem> selectedRooms = new List<SelectedRoomItem>();
        private bool isInitializing = true;

        public WalkInCheckIn()
        {
            InitializeComponent();
            guestController = new GuestController();
            roomController = new RoomController();
            reservationController = new ReservationController();
            ModernUiHelper.StyleDataGridView(dgvGuests);
        }

        private void WalkInCheckIn_Load(object sender, EventArgs e)
        {
            isInitializing = true;

            dtpCheckOut.MinDate = DateTime.Today.AddDays(1);
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
            cmbDiscountType.SelectedIndex = 0;

            cmbAdults.Items.Clear();
            for (int i = 1; i <= 6; i++) cmbAdults.Items.Add(i);
            cmbAdults.SelectedItem = 2;

            RebuildPartyDependentDropdowns();
            isInitializing = false;

            LoadGuests(string.Empty);
            LoadWalkInRooms();
            UpdateSummary();
        }

        private void RebuildPartyDependentDropdowns()
        {
            int adults = GetSelectedAdults();

            int maxChildren = Math.Min(4, adults + 1);
            int prevChildren = cmbChildren.SelectedItem is int c ? c : 0;
            cmbChildren.Items.Clear();
            for (int i = 0; i <= maxChildren; i++) cmbChildren.Items.Add(i);
            cmbChildren.SelectedItem = Math.Min(prevChildren, maxChildren);

            int maxRooms = Math.Min(ReservationController.MaxRoomsPerBooking, adults);
            int prevRooms = cmbRoomsNeeded.SelectedItem is int r ? r : 1;
            cmbRoomsNeeded.Items.Clear();
            for (int i = 1; i <= maxRooms; i++) cmbRoomsNeeded.Items.Add(i);
            int targetRooms = Math.Max(1, Math.Min(prevRooms, maxRooms));
            cmbRoomsNeeded.SelectedItem = targetRooms;

            TrimIncompatibleSelections(adults, targetRooms);
        }

        private void TrimIncompatibleSelections(int adults, int roomsNeeded)
        {
            while (selectedRooms.Count > roomsNeeded)
            {
                selectedRooms.RemoveAt(selectedRooms.Count - 1);
            }

            if (roomsNeeded == 1 && selectedRooms.Count == 1 && selectedRooms[0].PaxCount < adults)
            {
                selectedRooms.Clear();
            }
        }

        private int GetSelectedAdults() => cmbAdults.SelectedItem is int a ? a : 2;
        private int GetSelectedChildren() => cmbChildren.SelectedItem is int c ? c : 0;
        private int GetRoomsNeeded() => cmbRoomsNeeded.SelectedItem is int r ? r : 1;

        private bool CanRoomFitRemainingParty(int roomPax, out string reason)
        {
            reason = string.Empty;
            int adults = GetSelectedAdults();
            int roomsNeeded = GetRoomsNeeded();

            if (roomsNeeded == 1)
            {
                if (roomPax < adults)
                {
                    int minBeds = adults <= 2 ? 1 : (adults <= 4 ? 2 : 3);
                    reason = $"Need {minBeds}+ Queen Beds ({minBeds * 2} Pax)";
                    return false;
                }
                return true;
            }

            int alreadyCoveredPax = selectedRooms.Sum(r => r.PaxCount);
            int remainingSlotsAfterThis = Math.Max(0, (roomsNeeded - selectedRooms.Count) - 1);
            int maxPossibleTotal = alreadyCoveredPax + roomPax + (remainingSlotsAfterThis * 6);
            if (maxPossibleTotal < adults)
            {
                reason = "Pick larger bed room for group";
                return false;
            }

            return true;
        }

        private bool IsRecommendedRoom(int roomPax)
        {
            int adults = GetSelectedAdults();
            int roomsNeeded = GetRoomsNeeded();
            int minPerRoom = (int)Math.Ceiling((double)adults / roomsNeeded);
            int recommendedPax = minPerRoom <= 2 ? 2 : (minPerRoom <= 4 ? 4 : 6);
            return roomPax == recommendedPax;
        }

        private void cmbAdults_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            isInitializing = true;
            RebuildPartyDependentDropdowns();
            isInitializing = false;
            RenderRoomCards();
            UpdateSummary();
        }

        private void cmbChildren_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            UpdateSummary();
        }

        private void cmbRoomsNeeded_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            TrimIncompatibleSelections(GetSelectedAdults(), GetRoomsNeeded());
            RenderRoomCards();
            UpdateSummary();
        }

        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            selectedRooms.Clear();
            LoadWalkInRooms();
            UpdateSummary();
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

                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading guests: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadWalkInRooms()
        {
            try
            {
                availableRooms = roomController.GetWalkInRooms(dtpCheckOut.Value.Date);
                RenderRoomCards();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading walk-in rooms: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderRoomCards()
        {
            int roomsNeeded = GetRoomsNeeded();
            int adults = GetSelectedAdults();
            lblRoomsTitle.Text = $"Available Rooms Today ({availableRooms.Count}) — Pick {roomsNeeded} for {adults} {(adults == 1 ? "Adult" : "Adults")}";

            flpRooms.SuspendLayout();
            flpRooms.Controls.Clear();

            if (availableRooms.Count == 0)
            {
                flpRooms.Controls.Add(new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Margin = new Padding(14),
                    Text = "No available rooms for immediate Walk-In today."
                });
                flpRooms.ResumeLayout();
                return;
            }

            foreach (RoomModel room in availableRooms)
            {
                int pax = Math.Clamp(room.BedCount * 2, 2, 6);
                decimal nightlyRate = room.GetRateForPax(pax);
                bool isSelected = selectedRooms.Any(r => r.RoomId == room.RoomId);
                bool fitsParty = isSelected || CanRoomFitRemainingParty(pax, out _);
                CanRoomFitRemainingParty(pax, out string fitReason);
                bool isRecommended = fitsParty && IsRecommendedRoom(pax);

                Panel card = new Panel
                {
                    Size = new Size(458, 336),
                    Margin = new Padding(12),
                    Padding = new Padding(14),
                    BackColor = isSelected
                        ? Color.FromArgb(239, 246, 255)
                        : (!fitsParty ? Color.FromArgb(248, 250, 252) : Color.White),
                    BorderStyle = BorderStyle.FixedSingle
                };

                PictureBox pic = new PictureBox
                {
                    Location = new Point(14, 14),
                    Size = new Size(428, 164),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Image = LoadRoomImage(room.TypeName, room.BedCount, room.ImagePath, !fitsParty)
                };

                Label lblRoom = new Label
                {
                    Location = new Point(14, 188),
                    Size = new Size(270, 28),
                    Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    Text = $"Room {room.RoomId} • {room.TypeName}"
                };

                Label lblBadge = new Label
                {
                    Location = new Point(292, 189),
                    Size = new Size(150, 26),
                    Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Visible = isRecommended || isSelected,
                    BackColor = isSelected ? Color.FromArgb(220, 252, 231) : Color.FromArgb(219, 234, 254),
                    ForeColor = isSelected ? Color.FromArgb(22, 101, 52) : Color.FromArgb(30, 64, 175),
                    Text = isSelected ? "Selected" : "Recommended"
                };

                Label lblBeds = new Label
                {
                    Location = new Point(14, 222),
                    Size = new Size(428, 24),
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.FromArgb(71, 85, 105),
                    Text = $"{room.BedCount} Queen Bed{(room.BedCount > 1 ? "s" : "")} • Up to {pax} Guests"
                };

                Label lblPrice = new Label
                {
                    Location = new Point(14, 248),
                    Size = new Size(428, 28),
                    Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold),
                    ForeColor = fitsParty ? Color.FromArgb(40, 167, 69) : Color.FromArgb(148, 163, 184),
                    Text = $"₱{nightlyRate:#,##0.00} / night"
                };

                Button btnToggle = new Button
                {
                    Location = new Point(14, 282),
                    Size = new Size(428, 40),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                    Cursor = fitsParty ? Cursors.Hand : Cursors.Default,
                    Enabled = fitsParty,
                    UseMnemonic = false,
                    BackColor = isSelected
                        ? Color.FromArgb(40, 167, 69)
                        : (fitsParty ? Color.FromArgb(0, 120, 215) : Color.FromArgb(203, 213, 225)),
                    ForeColor = fitsParty ? Color.White : Color.FromArgb(100, 116, 139),
                    Text = isSelected ? "Remove Room" : (fitsParty ? "Select Room" : fitReason)
                };
                btnToggle.FlatAppearance.BorderSize = 0;

                RoomModel captured = room;
                int capturedPax = pax;
                decimal capturedRate = nightlyRate;
                btnToggle.Click += (s, ev) =>
                {
                    int idx = selectedRooms.FindIndex(r => r.RoomId == captured.RoomId);
                    if (idx >= 0)
                    {
                        selectedRooms.RemoveAt(idx);
                    }
                    else
                    {
                        if (selectedRooms.Count >= GetRoomsNeeded())
                        {
                            MessageBox.Show($"You already selected {GetRoomsNeeded()} room(s).", "Room Limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        if (!CanRoomFitRemainingParty(capturedPax, out string reason))
                        {
                            MessageBox.Show(reason, "Room Capacity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        selectedRooms.Add(new SelectedRoomItem
                        {
                            RoomId = captured.RoomId,
                            RoomTypeId = captured.RoomTypeId,
                            TypeName = captured.TypeName,
                            BedCount = captured.BedCount,
                            PaxCount = capturedPax,
                            RatePerNight = capturedRate,
                            OverstayRatePer30Min = captured.OverstayRatePer30Min
                        });
                    }
                    RenderRoomCards();
                    UpdateSummary();
                };

                card.Controls.Add(btnToggle);
                card.Controls.Add(lblPrice);
                card.Controls.Add(lblBeds);
                card.Controls.Add(lblBadge);
                card.Controls.Add(lblRoom);
                card.Controls.Add(pic);
                flpRooms.Controls.Add(card);
            }

            flpRooms.ResumeLayout();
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
            UpdateSummary();
        }

        private void nudRollaway_ValueChanged(object sender, EventArgs e)
        {
            UpdateSummary();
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

        private void cmbDiscountType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateSummary();
        }

        private string GetSelectedDiscountType()
        {
            return cmbDiscountType.SelectedIndex == 1
                ? ReservationController.DiscountSeniorPwd
                : ReservationController.DiscountRegular;
        }

        private void UpdateSummary()
        {
            int maxRollaway = selectedRooms.Count;
            if (nudRollaway.Value > maxRollaway) nudRollaway.Value = maxRollaway;
            nudRollaway.Maximum = maxRollaway;
            nudRollaway.Enabled = selectedRooms.Count > 0;

            lblSelectedGuestVal.Text = selectedGuest != null
                ? $"{selectedGuest.DisplayFullName} ({selectedGuest.ContactNo})"
                : "Select a guest from the list";
            lblSelectedGuestVal.ForeColor = selectedGuest != null ? Color.FromArgb(0, 120, 215) : Color.FromArgb(100, 116, 139);

            lblSelectedRoomsVal.Text = selectedRooms.Count > 0
                ? string.Join(", ", selectedRooms.Select(r => $"Room {r.RoomId}"))
                : "No room selected";

            string discountType = GetSelectedDiscountType();
            BookingQuoteModel quote = reservationController.CalculateQuote(
                selectedRooms,
                DateTime.Today,
                dtpCheckOut.Value.Date,
                (int)nudRollaway.Value,
                discountType);

            lblGrossTitle.Text = discountType == ReservationController.DiscountSeniorPwd
                ? "Total Due (20% Off, VAT-Exempt):"
                : "Total Due (Incl. 12% VAT):";
            lblGrossTotalVal.Text = $"₱{quote.GrossTotal:#,##0.00}";

            int adults = GetSelectedAdults();
            bool enoughPax = selectedRooms.Sum(r => r.PaxCount) >= adults;
            bool ready = selectedGuest != null && selectedRooms.Count == GetRoomsNeeded() && GetRoomsNeeded() > 0 && enoughPax;
            btnProceedPayment.Enabled = ready;
            btnProceedPayment.BackColor = ready ? Color.FromArgb(40, 167, 69) : Color.FromArgb(148, 163, 184);
        }

        private void btnProceedPayment_Click(object sender, EventArgs e)
        {
            if (selectedGuest == null || selectedRooms.Count != GetRoomsNeeded()) return;

            int adults = GetSelectedAdults();
            if (selectedRooms.Sum(r => r.PaxCount) < adults)
            {
                MessageBox.Show($"Selected room(s) cannot accommodate {adults} adult(s).", "Room Capacity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rollawayCount = (int)nudRollaway.Value;
            string discountType = GetSelectedDiscountType();
            BookingQuoteModel quote = reservationController.CalculateQuote(
                selectedRooms,
                DateTime.Today,
                dtpCheckOut.Value.Date,
                rollawayCount,
                discountType);

            string roomsText = string.Join(", ", selectedRooms.Select(r => $"Room {r.RoomId} ({r.TypeName})"));

            using (BillingDialog dlg = new BillingDialog(
                BillingDialogMode.FullPay,
                selectedGuest.DisplayFullName,
                roomsText,
                adults,
                GetSelectedChildren(),
                DateTime.Today,
                dtpCheckOut.Value.Date,
                quote.RoomCharge,
                quote.Nights,
                rollawayCount,
                selectedRooms.Count,
                0.00m,
                discountType))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                BookingRequestModel request = new BookingRequestModel
                {
                    GuestId = selectedGuest.GuestId,
                    CheckInDate = DateTime.Today,
                    CheckOutDate = dtpCheckOut.Value.Date,
                    Adults = adults,
                    Children = GetSelectedChildren(),
                    RollawayCount = rollawayCount,
                    DiscountType = discountType,
                    SelectedRooms = selectedRooms.ToList(),
                    PaymentMode = dlg.PaymentResult.PaymentMode,
                    AmountPaid = dlg.PaymentResult.AmountPaid,
                    ReferenceNo = dlg.PaymentResult.ReferenceNo
                };

                if (!reservationController.CreateWalkIn(request, out BookingResultModel? result, out string message) || result == null)
                {
                    MessageBox.Show(message, "Walk-In Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ReceiptPreviewDialog.ShowForReservation(this, result.ReservationId, $"Walk-In Receipt Preview — {selectedGuest.DisplayFullName}");

                selectedGuest = null;
                selectedRooms.Clear();
                cmbDiscountType.SelectedIndex = 0;
                txtGuestSearch.Text = string.Empty;
                LoadGuests(string.Empty);
                LoadWalkInRooms();
                UpdateSummary();
            }
        }

        private static Image? LoadRoomImage(string typeName, int bedCount, string? dbImagePath, bool darken)
        {
            string? resolved = ResolveImagePath(typeName, bedCount, dbImagePath);
            if (string.IsNullOrEmpty(resolved) || !File.Exists(resolved)) return null;

            try
            {
                using (Image src = Image.FromFile(resolved))
                {
                    Bitmap bmp = new Bitmap(src);
                    if (darken)
                    {
                        using (Graphics g = Graphics.FromImage(bmp))
                        using (SolidBrush overlay = new SolidBrush(Color.FromArgb(145, 15, 23, 42)))
                        {
                            g.FillRectangle(overlay, 0, 0, bmp.Width, bmp.Height);
                        }
                    }
                    return bmp;
                }
            }
            catch
            {
                return null;
            }
        }

        private static string? ResolveImagePath(string typeName, int bedCount, string? dbImagePath)
        {
            DirectoryInfo? dir = new DirectoryInfo(Application.StartupPath);
            string? imagesDir = null;
            for (int i = 0; i < 6 && dir != null; i++)
            {
                string candidate = Path.Combine(dir.FullName, "Images");
                if (Directory.Exists(candidate))
                {
                    imagesDir = candidate;
                    break;
                }
                dir = dir.Parent;
            }
            if (string.IsNullOrEmpty(imagesDir)) return null;

            string safeTier = string.IsNullOrWhiteSpace(typeName) ? "Economy" : typeName.Trim();
            int safeBed = Math.Clamp(bedCount, 1, 3);

            string[] candidates =
            {
                !string.IsNullOrWhiteSpace(dbImagePath) ? Path.Combine(imagesDir, Path.GetFileName(dbImagePath)) : string.Empty,
                Path.Combine(imagesDir, $"{safeTier}{safeBed}Bed.jpg"),
                Path.Combine(imagesDir, $"{safeTier}{safeBed}Bed.png"),
                Path.Combine(imagesDir, $"{safeTier}1Bed.jpg"),
                Path.Combine(imagesDir, $"{safeTier}1Bed.png")
            };

            return candidates.FirstOrDefault(p => !string.IsNullOrEmpty(p) && File.Exists(p));
        }
    }
}

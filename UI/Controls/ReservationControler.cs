using HotelReservation.BusinessLogic.Controller;
using Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace UI.Controls
{
    public partial class ReservationControl : UserControl
    {
        private readonly RoomController roomController;
        private readonly ReservationController reservationController;

        private List<TierAvailabilityModel> currentTiers = new List<TierAvailabilityModel>();
        private List<RoomModel> currentTierRooms = new List<RoomModel>();
        private readonly List<SelectedRoomItem> selectedRooms = new List<SelectedRoomItem>();
        private int activeTierId = 0;
        private string activeTierName = string.Empty;
        private bool isInitializing = true;

        public event EventHandler<BookNowNavigationEventArgs>? BookNowRequested;

        public ReservationControl()
        {
            InitializeComponent();
            roomController = new RoomController();
            reservationController = new ReservationController();
        }

        private void ReservationControl_Load(object sender, EventArgs e)
        {
            isInitializing = true;

            dtpCheckIn.MinDate = DateTime.Today;
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.MinDate = DateTime.Today.AddDays(1);
            dtpCheckOut.Value = DateTime.Today.AddDays(1);

            cmbAdults.Items.Clear();
            for (int i = 1; i <= 6; i++) cmbAdults.Items.Add(i);
            cmbAdults.SelectedItem = 2;

            RebuildPartyDependentDropdowns();
            isInitializing = false;

            RefreshAllData();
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

        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;

            DateTime minOut = dtpCheckIn.Value.Date.AddDays(1);
            dtpCheckOut.MinDate = minOut;
            if (dtpCheckOut.Value.Date < minOut)
            {
                dtpCheckOut.Value = minOut;
            }

            selectedRooms.Clear();
            RefreshAllData();
        }

        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            selectedRooms.Clear();
            RefreshAllData();
        }

        private void cmbAdults_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            isInitializing = true;
            RebuildPartyDependentDropdowns();
            isInitializing = false;
            RenderSelectedRoomsGrid();
            RenderRoomCards();
        }

        private void cmbChildren_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            RenderSelectedRoomsGrid();
        }

        private void cmbRoomsNeeded_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            TrimIncompatibleSelections(GetSelectedAdults(), GetRoomsNeeded());
            RenderSelectedRoomsGrid();
            RenderRoomCards();
        }

        private void RefreshAllData()
        {
            try
            {
                DateTime checkIn = dtpCheckIn.Value.Date;
                DateTime checkOut = dtpCheckOut.Value.Date;
                int nights = Math.Max(1, (checkOut - checkIn).Days);
                lblNightsBadge.Text = nights == 1 ? "1 Night" : $"{nights} Nights";

                currentTiers = roomController.GetTierAvailability(checkIn, checkOut);
                RenderTierCards();

                if (activeTierId <= 0 || !currentTiers.Any(t => t.RoomTypeId == activeTierId && !t.IsFullyBooked))
                {
                    var firstAvailable = currentTiers.FirstOrDefault(t => !t.IsFullyBooked) ?? currentTiers.FirstOrDefault();
                    if (firstAvailable != null)
                    {
                        activeTierId = firstAvailable.RoomTypeId;
                        activeTierName = firstAvailable.TypeName;
                    }
                }

                if (activeTierId > 0)
                {
                    LoadTierRoomsAndAmenities(activeTierId, activeTierName);
                }

                RenderSelectedRoomsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading room availability: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderTierCards()
        {
            tlpTiers.SuspendLayout();
            tlpTiers.Controls.Clear();

            for (int i = 0; i < currentTiers.Count && i < 3; i++)
            {
                TierAvailabilityModel tier = currentTiers[i];
                bool isSelectedTier = tier.RoomTypeId == activeTierId;

                Panel card = new Panel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(8),
                    BackColor = tier.IsFullyBooked ? Color.FromArgb(241, 245, 249) : Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Padding = new Padding(12)
                };

                if (isSelectedTier && !tier.IsFullyBooked)
                {
                    card.BackColor = Color.FromArgb(239, 246, 255);
                }

                PictureBox pic = new PictureBox
                {
                    Location = new Point(16, 16),
                    Size = new Size(390, 232),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Image = LoadRoomImage(tier.TypeName, 1, tier.ImagePath, tier.IsFullyBooked)
                };

                Label lblName = new Label
                {
                    Location = new Point(16, 264),
                    Size = new Size(185, 32),
                    Font = new Font("Segoe UI Semibold", 14.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    Text = tier.TypeName
                };

                Label lblAvail = new Label
                {
                    Location = new Point(204, 266),
                    Size = new Size(202, 28),
                    Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleRight,
                    ForeColor = tier.IsFullyBooked ? Color.Crimson : Color.FromArgb(40, 167, 69),
                    Text = tier.IsFullyBooked ? "Fully Booked" : $"{tier.AvailableRooms} of {tier.TotalRooms} Available"
                };

                Label lblRates = new Label
                {
                    Location = new Point(16, 306),
                    Size = new Size(390, 56),
                    Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 64, 175),
                    UseMnemonic = false,
                    Text = $"2 Pax: ₱{tier.Rate2Pax:#,##0.00}   |   4 Pax: ₱{tier.Rate4Pax:#,##0.00}\n6 Pax: ₱{tier.Rate6Pax:#,##0.00}   •   Excl. 12% VAT"
                };

                Label lblBeds = new Label
                {
                    Location = new Point(16, 370),
                    Size = new Size(390, 24),
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = Color.FromArgb(71, 85, 105),
                    Text = "Queen Size beds available in 1, 2, or 3-bed layouts"
                };

                Button btnView = new Button
                {
                    Location = new Point(16, 412),
                    Size = new Size(390, 50),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                    Cursor = tier.IsFullyBooked ? Cursors.Default : Cursors.Hand,
                    Enabled = !tier.IsFullyBooked,
                    UseMnemonic = false,
                    BackColor = tier.IsFullyBooked
                        ? Color.FromArgb(203, 213, 225)
                        : (isSelectedTier ? Color.FromArgb(0, 120, 215) : Color.FromArgb(37, 99, 235)),
                    ForeColor = tier.IsFullyBooked ? Color.FromArgb(100, 116, 139) : Color.White,
                    Text = tier.IsFullyBooked ? "Fully Booked" : (isSelectedTier ? "Showing Rooms" : "View Rooms →")
                };
                btnView.FlatAppearance.BorderSize = 0;

                int capturedTierId = tier.RoomTypeId;
                string capturedTierName = tier.TypeName;
                btnView.Click += (s, ev) =>
                {
                    activeTierId = capturedTierId;
                    activeTierName = capturedTierName;
                    RenderTierCards();
                    LoadTierRoomsAndAmenities(capturedTierId, capturedTierName);
                };

                card.Controls.Add(btnView);
                card.Controls.Add(lblBeds);
                card.Controls.Add(lblRates);
                card.Controls.Add(lblAvail);
                card.Controls.Add(lblName);
                card.Controls.Add(pic);

                tlpTiers.Controls.Add(card, i, 0);
            }

            tlpTiers.ResumeLayout();
        }

        private void LoadTierRoomsAndAmenities(int tierId, string tierName)
        {
            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = dtpCheckOut.Value.Date;

            currentTierRooms = roomController.GetAvailableRoomsByTier(tierId, checkIn, checkOut);
            RenderRoomCards();

            List<AmenityModel> amenities = roomController.GetAmenitiesByTier(tierId);
            lblAmenitiesHeader.Text = $"{tierName} Amenities ({amenities.Count})";
            flpAmenities.SuspendLayout();
            flpAmenities.Controls.Clear();

            foreach (AmenityModel amenity in amenities)
            {
                Label pill = new Label
                {
                    AutoSize = true,
                    BackColor = Color.FromArgb(241, 245, 249),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    Font = new Font("Segoe UI", 9.5F),
                    Padding = new Padding(10, 5, 10, 5),
                    Margin = new Padding(4),
                    Text = amenity.Name
                };
                flpAmenities.Controls.Add(pill);
            }

            flpAmenities.ResumeLayout();
        }

        private void RenderRoomCards()
        {
            int roomsNeeded = GetRoomsNeeded();
            int adults = GetSelectedAdults();
            lblRoomsHeader.Text = string.IsNullOrEmpty(activeTierName)
                ? "Choose a room tier above"
                : $"{activeTierName} Rooms Available ({currentTierRooms.Count}) — Pick {roomsNeeded} for {adults} {(adults == 1 ? "Adult" : "Adults")}";

            flpRooms.SuspendLayout();
            flpRooms.Controls.Clear();

            if (currentTierRooms.Count == 0)
            {
                Label emptyLbl = new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Margin = new Padding(14),
                    Text = "No available rooms in this tier for the chosen dates."
                };
                flpRooms.Controls.Add(emptyLbl);
                flpRooms.ResumeLayout();
                return;
            }

            foreach (RoomModel room in currentTierRooms)
            {
                int paxCapacity = Math.Clamp(room.BedCount * 2, 2, 6);
                decimal nightlyRate = room.GetRateForPax(paxCapacity);
                bool isSelected = selectedRooms.Any(r => r.RoomId == room.RoomId);
                bool fitsParty = isSelected || CanRoomFitRemainingParty(paxCapacity, out string fitReason);
                fitReason = isSelected ? string.Empty : (fitsParty ? string.Empty : "Needs Larger Bed");
                if (!fitsParty)
                {
                    CanRoomFitRemainingParty(paxCapacity, out fitReason);
                }
                bool isRecommended = fitsParty && IsRecommendedRoom(paxCapacity);

                Panel card = new Panel
                {
                    Size = new Size(376, 344),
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
                    Size = new Size(346, 168),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Image = LoadRoomImage(room.TypeName, room.BedCount, room.ImagePath, !fitsParty)
                };

                Label lblRoomNo = new Label
                {
                    Location = new Point(14, 194),
                    Size = new Size(195, 28),
                    Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    Text = $"Room {room.RoomId}"
                };

                Label lblBadge = new Label
                {
                    Location = new Point(220, 195),
                    Size = new Size(140, 26),
                    Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Visible = isRecommended || isSelected,
                    BackColor = isSelected ? Color.FromArgb(220, 252, 231) : Color.FromArgb(219, 234, 254),
                    ForeColor = isSelected ? Color.FromArgb(22, 101, 52) : Color.FromArgb(30, 64, 175),
                    Text = isSelected ? "Selected" : "Recommended"
                };

                Label lblBedInfo = new Label
                {
                    Location = new Point(14, 228),
                    Size = new Size(346, 24),
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.FromArgb(71, 85, 105),
                    Text = $"{room.BedCount} Queen Bed{(room.BedCount > 1 ? "s" : "")} • Up to {paxCapacity} Guests"
                };

                Label lblPrice = new Label
                {
                    Location = new Point(14, 256),
                    Size = new Size(346, 28),
                    Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold),
                    ForeColor = fitsParty ? Color.FromArgb(40, 167, 69) : Color.FromArgb(148, 163, 184),
                    Text = $"₱{nightlyRate:#,##0.00} / night"
                };

                Button btnSelect = new Button
                {
                    Location = new Point(14, 290),
                    Size = new Size(346, 42),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                    Cursor = fitsParty ? Cursors.Hand : Cursors.Default,
                    Enabled = fitsParty,
                    UseMnemonic = false,
                    BackColor = isSelected
                        ? Color.FromArgb(40, 167, 69)
                        : (fitsParty ? Color.FromArgb(0, 120, 215) : Color.FromArgb(203, 213, 225)),
                    ForeColor = fitsParty ? Color.White : Color.FromArgb(100, 116, 139),
                    Text = isSelected ? "Remove Room" : (fitsParty ? "Select Room" : fitReason)
                };
                btnSelect.FlatAppearance.BorderSize = 0;

                RoomModel capturedRoom = room;
                int capturedPax = paxCapacity;
                decimal capturedRate = nightlyRate;
                btnSelect.Click += (s, ev) => ToggleRoomSelection(capturedRoom, capturedPax, capturedRate);

                card.Controls.Add(btnSelect);
                card.Controls.Add(lblPrice);
                card.Controls.Add(lblBedInfo);
                card.Controls.Add(lblBadge);
                card.Controls.Add(lblRoomNo);
                card.Controls.Add(pic);

                flpRooms.Controls.Add(card);
            }

            flpRooms.ResumeLayout();
        }

        private void ToggleRoomSelection(RoomModel room, int paxCapacity, decimal nightlyRate)
        {
            int existingIndex = selectedRooms.FindIndex(r => r.RoomId == room.RoomId);
            if (existingIndex >= 0)
            {
                selectedRooms.RemoveAt(existingIndex);
            }
            else
            {
                int roomsNeeded = GetRoomsNeeded();
                if (selectedRooms.Count >= roomsNeeded)
                {
                    MessageBox.Show($"You already picked {roomsNeeded} room(s). Remove one first or increase Rooms Needed.",
                        "Room Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!CanRoomFitRemainingParty(paxCapacity, out string reason))
                {
                    MessageBox.Show(reason, "Room Capacity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                selectedRooms.Add(new SelectedRoomItem
                {
                    RoomId = room.RoomId,
                    RoomTypeId = room.RoomTypeId,
                    TypeName = room.TypeName,
                    BedCount = room.BedCount,
                    PaxCount = paxCapacity,
                    RatePerNight = nightlyRate,
                    OverstayRatePer30Min = room.OverstayRatePer30Min
                });
            }

            RenderRoomCards();
            RenderSelectedRoomsGrid();
        }

        private void RenderSelectedRoomsGrid()
        {
            int roomsNeeded = GetRoomsNeeded();
            int nights = Math.Max(1, (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days);

            tlpSelectedRooms.SuspendLayout();
            tlpSelectedRooms.Controls.Clear();

            for (int slot = 0; slot < 4; slot++)
            {
                int col = slot % 2;
                int row = slot / 2;

                Panel slotPanel = new Panel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(5),
                    BorderStyle = BorderStyle.FixedSingle,
                    Padding = new Padding(8)
                };

                if (slot < selectedRooms.Count)
                {
                    SelectedRoomItem item = selectedRooms[slot];
                    slotPanel.BackColor = Color.FromArgb(239, 246, 255);

                    Label lblSlot = new Label
                    {
                        Location = new Point(8, 8),
                        Size = new Size(175, 22),
                        Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                        ForeColor = Color.FromArgb(30, 64, 175),
                        Text = $"Room {item.RoomId} ({item.TypeName})"
                    };

                    Button btnRemove = new Button
                    {
                        Location = new Point(195, 6),
                        Size = new Size(28, 24),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = Color.FromArgb(220, 53, 69),
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
                        Text = "X",
                        Cursor = Cursors.Hand
                    };
                    btnRemove.FlatAppearance.BorderSize = 0;
                    int capturedId = item.RoomId;
                    btnRemove.Click += (s, ev) =>
                    {
                        selectedRooms.RemoveAll(r => r.RoomId == capturedId);
                        RenderRoomCards();
                        RenderSelectedRoomsGrid();
                    };

                    Label lblDetail = new Label
                    {
                        Location = new Point(8, 34),
                        Size = new Size(215, 44),
                        Font = new Font("Segoe UI", 9F),
                        ForeColor = Color.FromArgb(51, 65, 85),
                        Text = $"{item.BedCount} Queen Bed{(item.BedCount > 1 ? "s" : "")} ({item.PaxCount} Pax)\n₱{item.RatePerNight:#,##0.00} / night"
                    };

                    slotPanel.Controls.Add(btnRemove);
                    slotPanel.Controls.Add(lblDetail);
                    slotPanel.Controls.Add(lblSlot);
                }
                else
                {
                    bool needed = slot < roomsNeeded;
                    slotPanel.BackColor = needed ? Color.FromArgb(248, 250, 252) : Color.FromArgb(241, 245, 249);

                    Label lblEmpty = new Label
                    {
                        Dock = DockStyle.Fill,
                        Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
                        ForeColor = needed ? Color.FromArgb(100, 116, 139) : Color.FromArgb(148, 163, 184),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Text = needed ? $"Room {slot + 1}\nNot Selected Yet" : $"Slot {slot + 1}\nOptional"
                    };
                    slotPanel.Controls.Add(lblEmpty);
                }

                tlpSelectedRooms.Controls.Add(slotPanel, col, row);
            }

            tlpSelectedRooms.ResumeLayout();

            BookingQuoteModel quote = reservationController.CalculateQuote(
                selectedRooms,
                dtpCheckIn.Value.Date,
                dtpCheckOut.Value.Date,
                0);

            int adults = GetSelectedAdults();
            int kids = GetSelectedChildren();
            lblStaySummary.Text = $"{nights} {(nights == 1 ? "Night" : "Nights")} • {adults} {(adults == 1 ? "Adult" : "Adults")}, {kids} {(kids == 1 ? "Kid" : "Kids")} • {selectedRooms.Count}/{roomsNeeded} Room(s)";
            lblRoomSubtotal.Text = $"₱{quote.RoomCharge:#,##0.00}";

            bool enoughPax = selectedRooms.Sum(r => r.PaxCount) >= adults;
            bool readyToBook = selectedRooms.Count == roomsNeeded && roomsNeeded > 0 && enoughPax;
            btnBookNow.Enabled = readyToBook;
            btnBookNow.BackColor = readyToBook ? Color.FromArgb(40, 167, 69) : Color.FromArgb(148, 163, 184);
        }

        private void btnBookNow_Click(object sender, EventArgs e)
        {
            int roomsNeeded = GetRoomsNeeded();
            if (selectedRooms.Count != roomsNeeded)
            {
                MessageBox.Show($"Please select {roomsNeeded} room(s) before proceeding.",
                    "Selection Incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int adults = GetSelectedAdults();
            if (selectedRooms.Sum(r => r.PaxCount) < adults)
            {
                MessageBox.Show($"Selected room capacity must accommodate at least {adults} adult(s).",
                    "Room Capacity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BookNowNavigationEventArgs args = new BookNowNavigationEventArgs
            {
                CheckInDate = dtpCheckIn.Value.Date,
                CheckOutDate = dtpCheckOut.Value.Date,
                Adults = adults,
                Children = GetSelectedChildren(),
                RoomsNeeded = roomsNeeded,
                SelectedRooms = selectedRooms.ToList()
            };

            BookNowRequested?.Invoke(this, args);
        }

        private Image? LoadRoomImage(string typeName, int bedCount, string? dbImagePath, bool darken)
        {
            string? resolved = ResolveImagePath(typeName, bedCount, dbImagePath);
            if (string.IsNullOrEmpty(resolved) || !File.Exists(resolved))
            {
                return null;
            }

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
            string? imagesDir = FindImagesDirectory();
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

        private static string? FindImagesDirectory()
        {
            DirectoryInfo? dir = new DirectoryInfo(Application.StartupPath);
            for (int i = 0; i < 6 && dir != null; i++)
            {
                string candidate = Path.Combine(dir.FullName, "Images");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }
                dir = dir.Parent;
            }
            return null;
        }
    }

    public class BookNowNavigationEventArgs : EventArgs
    {
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public int RoomsNeeded { get; set; }
        public List<SelectedRoomItem> SelectedRooms { get; set; } = new List<SelectedRoomItem>();
    }
}

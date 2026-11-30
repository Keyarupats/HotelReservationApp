using Model;
using System;
using System.Drawing;
using System.Windows.Forms;
using UI.Helpers;

namespace UI.Dialogs.Rooms
{
    public partial class RoomGuestInfoDialog : Form
    {
        public RoomGuestInfoDialog(RoomGuestInfoModel info, DateTime statusDate)
        {
            InitializeComponent();
            ModernUiHelper.ApplyDialogBorder(this);

            int bedCount = Math.Clamp(info.PaxCount / 2, 1, 3);
            lblHeader.Text = $"Room {info.RoomId} ({info.RoomsBooked}) — {info.Status}";
            lblDateSub.Text = $"Viewing Date: {(statusDate.Date == DateTime.Today ? "Today" : statusDate.ToString("MM/dd/yyyy"))}";

            lblResCodeVal.Text = info.ReservationCode;
            lblGuestNameVal.Text = info.GuestFullName;
            lblContactVal.Text = $"{info.ContactNo}  |  {info.Email}";
            lblIdVal.Text = $"{info.IDType} — {info.IDNum}";
            lblStayDatesVal.Text = $"{info.CheckInDate:MM/dd/yyyy} (2:00 PM) → {info.CheckOutDate:MM/dd/yyyy} (10:00 AM) • {info.Nights} Night(s)";
            lblPartyVal.Text = $"{info.Adults} Adult(s), {info.Children} Child(ren ≤4 Free) • {info.RollawayCount} Rollaway Bed(s)";
            lblRoomDetailVal.Text = $"{bedCount} Queen Bed{(bedCount > 1 ? "s" : "")} ({info.PaxCount} Pax) • Booked Rate: ₱{info.RatePerNight:#,##0.00}/night";
            lblPaymentVal.Text = $"Gross: ₱{info.GrossTotal:#,##0.00}  |  Paid: ₱{info.TotalPaid:#,##0.00}  |  Balance: ₱{info.BalanceDue:#,##0.00}";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

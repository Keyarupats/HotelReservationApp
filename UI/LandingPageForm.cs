using HotelReservation;
using HotelReservation.BusinessLogic.Controller;
using Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using UI.Controls;

namespace UI
{
    public partial class LandingPageForm : Form
    {
        private Label activeNavLabel = null;
        private readonly Dictionary<Label, Padding> restingMargins = new Dictionary<Label, Padding>();
        private bool isAdmin = false;

        // Neutral monochrome shadow palette
        private readonly Color activeShadowBackColor = Color.FromArgb(232, 236, 241);
        private readonly Color activeTextColor = Color.FromArgb(30, 34, 38);
        private readonly Color inactiveTextColor = Color.FromArgb(95, 103, 112);

        public LandingPageForm()
        {
            InitializeComponent();
        }

        private void LandingPageForm_Load(object sender, EventArgs e)
        {
            RegisterNavLabels();
            ApplyRoleBasedNavigation();
        }

        private void ApplyRoleBasedNavigation()
        {
            isAdmin = string.Equals(UserSession.CurrentRole?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase);

            lblRoleName.Text = isAdmin ? "ADMIN" : "FRONTDESK";

            flpNav.SuspendLayout();

            if (isAdmin)
            {
                // Admin: Home (Reports), Room Status, Guest Directory, Receipt Summary
                lblHome.Visible = true;
                lblReservation.Visible = false;
                lblWalkIn.Visible = false;
                lblBilling.Visible = false;
                lblRoom.Visible = true;
                lblGuests.Visible = true;
                lblReceipt.Visible = true;
            }
            else
            {
                // Front Desk: Home, Reservation, Walk-In, Check-Out, Room Status, Guest Directory, Receipt Summary
                lblHome.Visible = true;
                lblReservation.Visible = true;
                lblWalkIn.Visible = true;
                lblBilling.Visible = true;
                lblRoom.Visible = true;
                lblGuests.Visible = true;
                lblReceipt.Visible = true;
            }

            flpNav.ResumeLayout();

            // Set default active tab and initial view per role
            SetActiveNav(lblHome);
            if (isAdmin)
            {
                LoadUserControl(new ReportsUserControl());
            }
            else
            {
                LoadFrontDeskHome();
            }
        }

        private void RegisterNavLabels()
        {
            Label[] navLabels =
            {
                lblHome,
                lblReservation,
                lblWalkIn,
                lblBilling,
                lblRoom,
                lblGuests,
                lblReceipt
            };

            foreach (Label lbl in navLabels)
            {
                if (lbl == null) continue;

                restingMargins[lbl] = lbl.Margin;
                lbl.Cursor = Cursors.Hand;
                lbl.ForeColor = inactiveTextColor;
                lbl.BackColor = Color.Transparent;
            }
        }

        private void SetActiveNav(Label targetLabel)
        {
            if (targetLabel == null || activeNavLabel == targetLabel)
            {
                return;
            }

            flpNav.SuspendLayout();

            // Reset all navigation labels to resting shadowless state
            foreach (var entry in restingMargins)
            {
                Label lbl = entry.Key;
                lbl.Margin = entry.Value;
                lbl.BackColor = Color.Transparent;
                lbl.ForeColor = inactiveTextColor;
                lbl.Font = new Font(lbl.Font.FontFamily, lbl.Font.Size, FontStyle.Regular);
                lbl.Cursor = Cursors.Hand;
            }

            // Lift active label by reducing top margin inside FlowLayoutPanel and apply neutral shadow fill
            if (restingMargins.TryGetValue(targetLabel, out Padding baseMargin))
            {
                int liftedTop = Math.Max(0, baseMargin.Top - 4);
                targetLabel.Margin = new Padding(baseMargin.Left, liftedTop, baseMargin.Right, baseMargin.Bottom + 4);
            }

            targetLabel.BackColor = activeShadowBackColor;
            targetLabel.ForeColor = activeTextColor;
            targetLabel.Font = new Font(targetLabel.Font.FontFamily, targetLabel.Font.Size, FontStyle.Bold);
            targetLabel.Cursor = Cursors.Default;

            flpNav.ResumeLayout();
            activeNavLabel = targetLabel;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new UserController().Logout();
            this.Close();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        private void LoadUserControl(UserControl uc)
        {
            pnlContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
            uc.BringToFront();
        }

        private void LoadFrontDeskHome()
        {
            ReservationControl home = new ReservationControl();
            home.BookNowRequested += (s, args) => LoadBookNow(args);
            LoadUserControl(home);
        }

        private void LoadBookNow(BookNowNavigationEventArgs args)
        {
            BookNowControl bookNow = new BookNowControl(args);
            bookNow.BackRequested += (s, e) => LoadFrontDeskHome();
            bookNow.BookingCompleted += (s, e) => LoadFrontDeskHome();
            LoadUserControl(bookNow);
        }

        private void lblHome_Click(object sender, EventArgs e)
        {
            if (activeNavLabel == lblHome) return;
            SetActiveNav(lblHome);
            if (isAdmin)
            {
                LoadUserControl(new ReportsUserControl());
            }
            else
            {
                LoadFrontDeskHome();
            }
        }

        private void lblReservation_Click(object sender, EventArgs e)
        {
            if (activeNavLabel == lblReservation) return;
            SetActiveNav(lblReservation);
            LoadUserControl(new ArrivingReservation());
        }

        private void lblWalkIn_Click(object sender, EventArgs e)
        {
            if (activeNavLabel == lblWalkIn) return;
            SetActiveNav(lblWalkIn);
            LoadUserControl(new WalkInCheckIn());
        }

        private void lblBilling_Click(object sender, EventArgs e)
        {
            if (activeNavLabel == lblBilling) return;
            SetActiveNav(lblBilling);
            LoadUserControl(new BillingUserControl());
        }

        private void lblRoom_Click(object sender, EventArgs e)
        {
            if (activeNavLabel == lblRoom) return;
            SetActiveNav(lblRoom);
            LoadUserControl(new RoomsUserControl());
        }

        private void lblGuests_Click(object sender, EventArgs e)
        {
            if (activeNavLabel == lblGuests) return;
            SetActiveNav(lblGuests);
            LoadUserControl(new GuestDirectoryControl());
        }

        private void lblReceipt_Click(object sender, EventArgs e)
        {
            if (activeNavLabel == lblReceipt) return;
            SetActiveNav(lblReceipt);
            LoadUserControl(new ReceiptUserControl());
        }
    }
}

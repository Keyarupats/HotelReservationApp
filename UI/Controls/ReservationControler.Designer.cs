namespace UI.Controls
{
    partial class ReservationControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlMainScroll = new Panel();
            pnlRightSummary = new Panel();
            pnlBookingFooter = new Panel();
            btnBookNow = new Button();
            lblRoomSubtotal = new Label();
            lblSubtotalTitle = new Label();
            lblStaySummary = new Label();
            flpAmenities = new FlowLayoutPanel();
            lblAmenitiesHeader = new Label();
            tlpSelectedRooms = new TableLayoutPanel();
            lblSelectedHeader = new Label();
            pnlRoomsContainer = new Panel();
            flpRooms = new FlowLayoutPanel();
            lblRoomsHeader = new Label();
            tlpTiers = new TableLayoutPanel();
            pnlTopBar = new Panel();
            cmbRoomsNeeded = new ComboBox();
            lblRoomsNeededTitle = new Label();
            cmbChildren = new ComboBox();
            lblChildrenTitle = new Label();
            cmbAdults = new ComboBox();
            lblAdultsTitle = new Label();
            lblNightsBadge = new Label();
            dtpCheckOut = new DateTimePicker();
            lblCheckOutTitle = new Label();
            dtpCheckIn = new DateTimePicker();
            lblCheckInTitle = new Label();
            pnlMainScroll.SuspendLayout();
            pnlRightSummary.SuspendLayout();
            pnlBookingFooter.SuspendLayout();
            pnlRoomsContainer.SuspendLayout();
            pnlTopBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMainScroll
            // 
            pnlMainScroll.AutoScroll = true;
            pnlMainScroll.BackColor = Color.Silver;
            pnlMainScroll.Controls.Add(pnlRightSummary);
            pnlMainScroll.Controls.Add(pnlRoomsContainer);
            pnlMainScroll.Controls.Add(tlpTiers);
            pnlMainScroll.Controls.Add(pnlTopBar);
            pnlMainScroll.Dock = DockStyle.Fill;
            pnlMainScroll.Location = new Point(0, 0);
            pnlMainScroll.Name = "pnlMainScroll";
            pnlMainScroll.Padding = new Padding(0, 0, 0, 24);
            pnlMainScroll.Size = new Size(1920, 881);
            pnlMainScroll.TabIndex = 0;
            // 
            // pnlRightSummary
            // 
            pnlRightSummary.BackColor = Color.White;
            pnlRightSummary.BorderStyle = BorderStyle.FixedSingle;
            pnlRightSummary.Controls.Add(pnlBookingFooter);
            pnlRightSummary.Controls.Add(flpAmenities);
            pnlRightSummary.Controls.Add(lblAmenitiesHeader);
            pnlRightSummary.Controls.Add(tlpSelectedRooms);
            pnlRightSummary.Controls.Add(lblSelectedHeader);
            pnlRightSummary.Location = new Point(1344, 112);
            pnlRightSummary.Name = "pnlRightSummary";
            pnlRightSummary.Size = new Size(536, 1224);
            pnlRightSummary.TabIndex = 3;
            // 
            // pnlBookingFooter
            // 
            pnlBookingFooter.BackColor = Color.FromArgb(248, 250, 252);
            pnlBookingFooter.BorderStyle = BorderStyle.FixedSingle;
            pnlBookingFooter.Controls.Add(btnBookNow);
            pnlBookingFooter.Controls.Add(lblRoomSubtotal);
            pnlBookingFooter.Controls.Add(lblSubtotalTitle);
            pnlBookingFooter.Controls.Add(lblStaySummary);
            pnlBookingFooter.Location = new Point(12, 1044);
            pnlBookingFooter.Name = "pnlBookingFooter";
            pnlBookingFooter.Size = new Size(510, 162);
            pnlBookingFooter.TabIndex = 4;
            // 
            // btnBookNow
            // 
            btnBookNow.BackColor = Color.FromArgb(148, 163, 184);
            btnBookNow.Cursor = Cursors.Hand;
            btnBookNow.Enabled = false;
            btnBookNow.FlatAppearance.BorderSize = 0;
            btnBookNow.FlatStyle = FlatStyle.Flat;
            btnBookNow.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnBookNow.ForeColor = Color.White;
            btnBookNow.Location = new Point(14, 94);
            btnBookNow.Name = "btnBookNow";
            btnBookNow.Size = new Size(480, 52);
            btnBookNow.TabIndex = 3;
            btnBookNow.Text = "Book Selected Rooms →";
            btnBookNow.UseMnemonic = false;
            btnBookNow.UseVisualStyleBackColor = false;
            btnBookNow.Click += btnBookNow_Click;
            // 
            // lblRoomSubtotal
            // 
            lblRoomSubtotal.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lblRoomSubtotal.ForeColor = Color.FromArgb(40, 167, 69);
            lblRoomSubtotal.Location = new Point(250, 41);
            lblRoomSubtotal.Name = "lblRoomSubtotal";
            lblRoomSubtotal.Size = new Size(246, 38);
            lblRoomSubtotal.TabIndex = 2;
            lblRoomSubtotal.Text = "₱0.00";
            lblRoomSubtotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSubtotalTitle
            // 
            lblSubtotalTitle.AutoSize = true;
            lblSubtotalTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblSubtotalTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblSubtotalTitle.Location = new Point(14, 48);
            lblSubtotalTitle.Name = "lblSubtotalTitle";
            lblSubtotalTitle.Size = new Size(230, 25);
            lblSubtotalTitle.TabIndex = 1;
            lblSubtotalTitle.Text = "Room Subtotal (Excl. VAT):";
            // 
            // lblStaySummary
            // 
            lblStaySummary.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblStaySummary.ForeColor = Color.FromArgb(71, 85, 105);
            lblStaySummary.Location = new Point(14, 12);
            lblStaySummary.Name = "lblStaySummary";
            lblStaySummary.Size = new Size(482, 24);
            lblStaySummary.TabIndex = 0;
            lblStaySummary.Text = "1 Night • 2 Adults, 0 Kids • 0/1 Room(s)";
            // 
            // flpAmenities
            // 
            flpAmenities.AutoScroll = true;
            flpAmenities.Location = new Point(12, 344);
            flpAmenities.Name = "flpAmenities";
            flpAmenities.Padding = new Padding(6);
            flpAmenities.Size = new Size(510, 686);
            flpAmenities.TabIndex = 3;
            // 
            // lblAmenitiesHeader
            // 
            lblAmenitiesHeader.BackColor = Color.FromArgb(248, 250, 252);
            lblAmenitiesHeader.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            lblAmenitiesHeader.ForeColor = Color.FromArgb(15, 23, 42);
            lblAmenitiesHeader.Location = new Point(0, 294);
            lblAmenitiesHeader.Name = "lblAmenitiesHeader";
            lblAmenitiesHeader.Padding = new Padding(16, 0, 0, 0);
            lblAmenitiesHeader.Size = new Size(534, 42);
            lblAmenitiesHeader.TabIndex = 2;
            lblAmenitiesHeader.Text = "Included Amenities";
            lblAmenitiesHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpSelectedRooms
            // 
            tlpSelectedRooms.ColumnCount = 2;
            tlpSelectedRooms.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpSelectedRooms.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpSelectedRooms.Location = new Point(12, 56);
            tlpSelectedRooms.Name = "tlpSelectedRooms";
            tlpSelectedRooms.RowCount = 2;
            tlpSelectedRooms.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpSelectedRooms.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpSelectedRooms.Size = new Size(510, 224);
            tlpSelectedRooms.TabIndex = 1;
            // 
            // lblSelectedHeader
            // 
            lblSelectedHeader.BackColor = Color.FromArgb(248, 250, 252);
            lblSelectedHeader.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblSelectedHeader.ForeColor = Color.FromArgb(15, 23, 42);
            lblSelectedHeader.Location = new Point(0, 0);
            lblSelectedHeader.Name = "lblSelectedHeader";
            lblSelectedHeader.Padding = new Padding(16, 0, 0, 0);
            lblSelectedHeader.Size = new Size(534, 46);
            lblSelectedHeader.TabIndex = 0;
            lblSelectedHeader.Text = "Your Selected Rooms";
            lblSelectedHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlRoomsContainer
            // 
            pnlRoomsContainer.BackColor = Color.White;
            pnlRoomsContainer.BorderStyle = BorderStyle.FixedSingle;
            pnlRoomsContainer.Controls.Add(flpRooms);
            pnlRoomsContainer.Controls.Add(lblRoomsHeader);
            pnlRoomsContainer.Location = new Point(20, 616);
            pnlRoomsContainer.Name = "pnlRoomsContainer";
            pnlRoomsContainer.Size = new Size(1304, 720);
            pnlRoomsContainer.TabIndex = 2;
            // 
            // flpRooms
            // 
            flpRooms.AutoScroll = true;
            flpRooms.Dock = DockStyle.Fill;
            flpRooms.Location = new Point(0, 52);
            flpRooms.Name = "flpRooms";
            flpRooms.Padding = new Padding(22);
            flpRooms.Size = new Size(1302, 666);
            flpRooms.TabIndex = 1;
            // 
            // lblRoomsHeader
            // 
            lblRoomsHeader.BackColor = Color.FromArgb(248, 250, 252);
            lblRoomsHeader.Dock = DockStyle.Top;
            lblRoomsHeader.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblRoomsHeader.ForeColor = Color.FromArgb(15, 23, 42);
            lblRoomsHeader.Location = new Point(0, 0);
            lblRoomsHeader.Name = "lblRoomsHeader";
            lblRoomsHeader.Padding = new Padding(18, 0, 0, 0);
            lblRoomsHeader.Size = new Size(1302, 52);
            lblRoomsHeader.TabIndex = 0;
            lblRoomsHeader.Text = "Available Rooms";
            lblRoomsHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpTiers
            // 
            tlpTiers.ColumnCount = 3;
            tlpTiers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpTiers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpTiers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpTiers.Location = new Point(12, 104);
            tlpTiers.Name = "tlpTiers";
            tlpTiers.RowCount = 1;
            tlpTiers.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTiers.Size = new Size(1320, 500);
            tlpTiers.TabIndex = 1;
            // 
            // pnlTopBar
            // 
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.BorderStyle = BorderStyle.FixedSingle;
            pnlTopBar.Controls.Add(cmbRoomsNeeded);
            pnlTopBar.Controls.Add(lblRoomsNeededTitle);
            pnlTopBar.Controls.Add(cmbChildren);
            pnlTopBar.Controls.Add(lblChildrenTitle);
            pnlTopBar.Controls.Add(cmbAdults);
            pnlTopBar.Controls.Add(lblAdultsTitle);
            pnlTopBar.Controls.Add(lblNightsBadge);
            pnlTopBar.Controls.Add(dtpCheckOut);
            pnlTopBar.Controls.Add(lblCheckOutTitle);
            pnlTopBar.Controls.Add(dtpCheckIn);
            pnlTopBar.Controls.Add(lblCheckInTitle);
            pnlTopBar.Location = new Point(20, 14);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(1860, 80);
            pnlTopBar.TabIndex = 0;
            // 
            // cmbRoomsNeeded
            // 
            cmbRoomsNeeded.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomsNeeded.Font = new Font("Segoe UI", 10.5F);
            cmbRoomsNeeded.FormattingEnabled = true;
            cmbRoomsNeeded.Location = new Point(1050, 36);
            cmbRoomsNeeded.Name = "cmbRoomsNeeded";
            cmbRoomsNeeded.Size = new Size(160, 31);
            cmbRoomsNeeded.TabIndex = 10;
            cmbRoomsNeeded.SelectedIndexChanged += cmbRoomsNeeded_SelectedIndexChanged;
            // 
            // lblRoomsNeededTitle
            // 
            lblRoomsNeededTitle.AutoSize = true;
            lblRoomsNeededTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblRoomsNeededTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblRoomsNeededTitle.Location = new Point(1050, 10);
            lblRoomsNeededTitle.Name = "lblRoomsNeededTitle";
            lblRoomsNeededTitle.Size = new Size(124, 21);
            lblRoomsNeededTitle.TabIndex = 9;
            lblRoomsNeededTitle.Text = "Rooms Needed";
            // 
            // cmbChildren
            // 
            cmbChildren.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChildren.Font = new Font("Segoe UI", 10.5F);
            cmbChildren.FormattingEnabled = true;
            cmbChildren.Location = new Point(830, 36);
            cmbChildren.Name = "cmbChildren";
            cmbChildren.Size = new Size(185, 31);
            cmbChildren.TabIndex = 8;
            cmbChildren.SelectedIndexChanged += cmbChildren_SelectedIndexChanged;
            // 
            // lblChildrenTitle
            // 
            lblChildrenTitle.AutoSize = true;
            lblChildrenTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblChildrenTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblChildrenTitle.Location = new Point(830, 10);
            lblChildrenTitle.Name = "lblChildrenTitle";
            lblChildrenTitle.Size = new Size(164, 21);
            lblChildrenTitle.TabIndex = 7;
            lblChildrenTitle.Text = "Kids 4 & Under (Free)";
            lblChildrenTitle.UseMnemonic = false;
            // 
            // cmbAdults
            // 
            cmbAdults.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAdults.Font = new Font("Segoe UI", 10.5F);
            cmbAdults.FormattingEnabled = true;
            cmbAdults.Location = new Point(650, 36);
            cmbAdults.Name = "cmbAdults";
            cmbAdults.Size = new Size(145, 31);
            cmbAdults.TabIndex = 6;
            cmbAdults.SelectedIndexChanged += cmbAdults_SelectedIndexChanged;
            // 
            // lblAdultsTitle
            // 
            lblAdultsTitle.AutoSize = true;
            lblAdultsTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblAdultsTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblAdultsTitle.Location = new Point(650, 10);
            lblAdultsTitle.Name = "lblAdultsTitle";
            lblAdultsTitle.Size = new Size(92, 21);
            lblAdultsTitle.TabIndex = 5;
            lblAdultsTitle.Text = "Adults (1-6)";
            // 
            // lblNightsBadge
            // 
            lblNightsBadge.BackColor = Color.FromArgb(219, 234, 254);
            lblNightsBadge.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblNightsBadge.ForeColor = Color.FromArgb(30, 64, 175);
            lblNightsBadge.Location = new Point(490, 22);
            lblNightsBadge.Name = "lblNightsBadge";
            lblNightsBadge.Size = new Size(125, 40);
            lblNightsBadge.TabIndex = 4;
            lblNightsBadge.Text = "1 Night";
            lblNightsBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.CustomFormat = "MMM dd, yyyy";
            dtpCheckOut.Font = new Font("Segoe UI", 10.5F);
            dtpCheckOut.Format = DateTimePickerFormat.Custom;
            dtpCheckOut.Location = new Point(255, 36);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(210, 31);
            dtpCheckOut.TabIndex = 3;
            dtpCheckOut.ValueChanged += dtpCheckOut_ValueChanged;
            // 
            // lblCheckOutTitle
            // 
            lblCheckOutTitle.AutoSize = true;
            lblCheckOutTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblCheckOutTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblCheckOutTitle.Location = new Point(255, 10);
            lblCheckOutTitle.Name = "lblCheckOutTitle";
            lblCheckOutTitle.Size = new Size(205, 21);
            lblCheckOutTitle.TabIndex = 2;
            lblCheckOutTitle.Text = "Check-Out Date (10:00 AM)";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.CustomFormat = "MMM dd, yyyy";
            dtpCheckIn.Font = new Font("Segoe UI", 10.5F);
            dtpCheckIn.Format = DateTimePickerFormat.Custom;
            dtpCheckIn.Location = new Point(18, 36);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(210, 31);
            dtpCheckIn.TabIndex = 1;
            dtpCheckIn.ValueChanged += dtpCheckIn_ValueChanged;
            // 
            // lblCheckInTitle
            // 
            lblCheckInTitle.AutoSize = true;
            lblCheckInTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblCheckInTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblCheckInTitle.Location = new Point(18, 10);
            lblCheckInTitle.Name = "lblCheckInTitle";
            lblCheckInTitle.Size = new Size(184, 21);
            lblCheckInTitle.TabIndex = 0;
            lblCheckInTitle.Text = "Check-In Date (2:00 PM)";
            // 
            // ReservationControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(pnlMainScroll);
            Name = "ReservationControl";
            Size = new Size(1920, 881);
            Load += ReservationControl_Load;
            pnlMainScroll.ResumeLayout(false);
            pnlRightSummary.ResumeLayout(false);
            pnlBookingFooter.ResumeLayout(false);
            pnlBookingFooter.PerformLayout();
            pnlRoomsContainer.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMainScroll;
        private Panel pnlTopBar;
        private Label lblCheckInTitle;
        private DateTimePicker dtpCheckIn;
        private Label lblCheckOutTitle;
        private DateTimePicker dtpCheckOut;
        private Label lblNightsBadge;
        private Label lblAdultsTitle;
        private ComboBox cmbAdults;
        private Label lblChildrenTitle;
        private ComboBox cmbChildren;
        private Label lblRoomsNeededTitle;
        private ComboBox cmbRoomsNeeded;
        private TableLayoutPanel tlpTiers;
        private Panel pnlRoomsContainer;
        private Label lblRoomsHeader;
        private FlowLayoutPanel flpRooms;
        private Panel pnlRightSummary;
        private Label lblSelectedHeader;
        private TableLayoutPanel tlpSelectedRooms;
        private Label lblAmenitiesHeader;
        private FlowLayoutPanel flpAmenities;
        private Panel pnlBookingFooter;
        private Label lblStaySummary;
        private Label lblSubtotalTitle;
        private Label lblRoomSubtotal;
        private Button btnBookNow;
    }
}

namespace UI.Controls
{
    partial class WalkInCheckIn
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
            pnlTopBar = new Panel();
            lblCheckInToday = new Label();
            lblCheckOutTitle = new Label();
            dtpCheckOut = new DateTimePicker();
            lblAdultsTitle = new Label();
            cmbAdults = new ComboBox();
            lblChildrenTitle = new Label();
            cmbChildren = new ComboBox();
            lblRoomsNeededTitle = new Label();
            cmbRoomsNeeded = new ComboBox();
            pnlLeftGuests = new Panel();
            lblGuestTitle = new Label();
            txtGuestSearch = new TextBox();
            btnAddGuest = new Button();
            dgvGuests = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colMobile = new DataGridViewTextBoxColumn();
            colIdType = new DataGridViewTextBoxColumn();
            colIdNo = new DataGridViewTextBoxColumn();
            colAge = new DataGridViewTextBoxColumn();
            pnlRightRooms = new Panel();
            lblRoomsTitle = new Label();
            flpRooms = new FlowLayoutPanel();
            pnlFooterSummary = new Panel();
            lblSelectedGuestTitle = new Label();
            lblSelectedGuestVal = new Label();
            lblSelectedRoomsTitle = new Label();
            lblSelectedRoomsVal = new Label();
            lblRollawayTitle = new Label();
            nudRollaway = new NumericUpDown();
            lblDiscountTypeTitle = new Label();
            cmbDiscountType = new ComboBox();
            lblGrossTitle = new Label();
            lblGrossTotalVal = new Label();
            btnProceedPayment = new Button();
            pnlTopBar.SuspendLayout();
            pnlLeftGuests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGuests).BeginInit();
            pnlRightRooms.SuspendLayout();
            pnlFooterSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRollaway).BeginInit();
            SuspendLayout();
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
            pnlTopBar.Controls.Add(dtpCheckOut);
            pnlTopBar.Controls.Add(lblCheckOutTitle);
            pnlTopBar.Controls.Add(lblCheckInToday);
            pnlTopBar.Location = new Point(20, 14);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(1880, 78);
            pnlTopBar.TabIndex = 0;
            // 
            // lblCheckInToday
            // 
            lblCheckInToday.BackColor = Color.FromArgb(219, 234, 254);
            lblCheckInToday.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblCheckInToday.ForeColor = Color.FromArgb(30, 64, 175);
            lblCheckInToday.Location = new Point(16, 18);
            lblCheckInToday.Name = "lblCheckInToday";
            lblCheckInToday.Size = new Size(260, 42);
            lblCheckInToday.TabIndex = 0;
            lblCheckInToday.Text = "Check-In: Today (2:00 PM)";
            lblCheckInToday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCheckOutTitle
            // 
            lblCheckOutTitle.AutoSize = true;
            lblCheckOutTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblCheckOutTitle.Location = new Point(300, 10);
            lblCheckOutTitle.Name = "lblCheckOutTitle";
            lblCheckOutTitle.Size = new Size(195, 21);
            lblCheckOutTitle.TabIndex = 1;
            lblCheckOutTitle.Text = "Check-Out Date (10:00 AM)";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.CustomFormat = "MMM dd, yyyy";
            dtpCheckOut.Font = new Font("Segoe UI", 10.5F);
            dtpCheckOut.Format = DateTimePickerFormat.Custom;
            dtpCheckOut.Location = new Point(300, 35);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(215, 31);
            dtpCheckOut.TabIndex = 2;
            dtpCheckOut.ValueChanged += dtpCheckOut_ValueChanged;
            // 
            // lblAdultsTitle
            // 
            lblAdultsTitle.AutoSize = true;
            lblAdultsTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblAdultsTitle.Location = new Point(550, 10);
            lblAdultsTitle.Name = "lblAdultsTitle";
            lblAdultsTitle.Size = new Size(92, 21);
            lblAdultsTitle.TabIndex = 3;
            lblAdultsTitle.Text = "Adults (1-6)";
            // 
            // cmbAdults
            // 
            cmbAdults.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAdults.Font = new Font("Segoe UI", 10.5F);
            cmbAdults.FormattingEnabled = true;
            cmbAdults.Location = new Point(550, 35);
            cmbAdults.Name = "cmbAdults";
            cmbAdults.Size = new Size(140, 32);
            cmbAdults.TabIndex = 4;
            cmbAdults.SelectedIndexChanged += cmbAdults_SelectedIndexChanged;
            // 
            // lblChildrenTitle
            // 
            lblChildrenTitle.AutoSize = true;
            lblChildrenTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblChildrenTitle.Location = new Point(725, 10);
            lblChildrenTitle.Name = "lblChildrenTitle";
            lblChildrenTitle.Size = new Size(185, 21);
            lblChildrenTitle.TabIndex = 5;
            lblChildrenTitle.Text = "Kids 4 & Under (Free)";
            lblChildrenTitle.UseMnemonic = false;
            // 
            // cmbChildren
            // 
            cmbChildren.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChildren.Font = new Font("Segoe UI", 10.5F);
            cmbChildren.FormattingEnabled = true;
            cmbChildren.Location = new Point(725, 35);
            cmbChildren.Name = "cmbChildren";
            cmbChildren.Size = new Size(175, 32);
            cmbChildren.TabIndex = 6;
            cmbChildren.SelectedIndexChanged += cmbChildren_SelectedIndexChanged;
            // 
            // lblRoomsNeededTitle
            // 
            lblRoomsNeededTitle.AutoSize = true;
            lblRoomsNeededTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblRoomsNeededTitle.Location = new Point(935, 10);
            lblRoomsNeededTitle.Name = "lblRoomsNeededTitle";
            lblRoomsNeededTitle.Size = new Size(125, 21);
            lblRoomsNeededTitle.TabIndex = 7;
            lblRoomsNeededTitle.Text = "Rooms Needed";
            // 
            // cmbRoomsNeeded
            // 
            cmbRoomsNeeded.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomsNeeded.Font = new Font("Segoe UI", 10.5F);
            cmbRoomsNeeded.FormattingEnabled = true;
            cmbRoomsNeeded.Location = new Point(935, 35);
            cmbRoomsNeeded.Name = "cmbRoomsNeeded";
            cmbRoomsNeeded.Size = new Size(155, 32);
            cmbRoomsNeeded.TabIndex = 8;
            cmbRoomsNeeded.SelectedIndexChanged += cmbRoomsNeeded_SelectedIndexChanged;
            // 
            // pnlLeftGuests
            // 
            pnlLeftGuests.BackColor = Color.White;
            pnlLeftGuests.BorderStyle = BorderStyle.FixedSingle;
            pnlLeftGuests.Controls.Add(dgvGuests);
            pnlLeftGuests.Controls.Add(btnAddGuest);
            pnlLeftGuests.Controls.Add(txtGuestSearch);
            pnlLeftGuests.Controls.Add(lblGuestTitle);
            pnlLeftGuests.Location = new Point(20, 104);
            pnlLeftGuests.Name = "pnlLeftGuests";
            pnlLeftGuests.Size = new Size(820, 760);
            pnlLeftGuests.TabIndex = 1;
            // 
            // lblGuestTitle
            // 
            lblGuestTitle.AutoSize = true;
            lblGuestTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblGuestTitle.Location = new Point(16, 14);
            lblGuestTitle.Name = "lblGuestTitle";
            lblGuestTitle.Size = new Size(215, 30);
            lblGuestTitle.TabIndex = 0;
            lblGuestTitle.Text = "Select Walk-In Guest";
            // 
            // txtGuestSearch
            // 
            txtGuestSearch.Font = new Font("Segoe UI", 10.5F);
            txtGuestSearch.Location = new Point(16, 54);
            txtGuestSearch.Name = "txtGuestSearch";
            txtGuestSearch.PlaceholderText = "Search by Name, Mobile, or ID...";
            txtGuestSearch.Size = new Size(604, 31);
            txtGuestSearch.TabIndex = 1;
            txtGuestSearch.TextChanged += txtGuestSearch_TextChanged;
            // 
            // btnAddGuest
            // 
            btnAddGuest.BackColor = Color.FromArgb(0, 120, 215);
            btnAddGuest.Cursor = Cursors.Hand;
            btnAddGuest.FlatAppearance.BorderSize = 0;
            btnAddGuest.FlatStyle = FlatStyle.Flat;
            btnAddGuest.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnAddGuest.ForeColor = Color.White;
            btnAddGuest.Location = new Point(634, 50);
            btnAddGuest.Name = "btnAddGuest";
            btnAddGuest.Size = new Size(168, 38);
            btnAddGuest.TabIndex = 2;
            btnAddGuest.Text = "Add New Guest";
            btnAddGuest.UseVisualStyleBackColor = false;
            btnAddGuest.Click += btnAddGuest_Click;
            // 
            // dgvGuests
            // 
            dgvGuests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGuests.Columns.AddRange(new DataGridViewColumn[] { colName, colMobile, colIdType, colIdNo, colAge });
            dgvGuests.Location = new Point(16, 102);
            dgvGuests.Name = "dgvGuests";
            dgvGuests.Size = new Size(786, 640);
            dgvGuests.TabIndex = 3;
            dgvGuests.SelectionChanged += dgvGuests_SelectionChanged;
            // 
            // colName
            // 
            colName.HeaderText = "Full Name";
            colName.Name = "colName";
            colName.FillWeight = 145F;
            // 
            // colMobile
            // 
            colMobile.HeaderText = "Mobile";
            colMobile.Name = "colMobile";
            colMobile.FillWeight = 105F;
            // 
            // colIdType
            // 
            colIdType.HeaderText = "ID Type";
            colIdType.Name = "colIdType";
            colIdType.FillWeight = 100F;
            // 
            // colIdNo
            // 
            colIdNo.HeaderText = "ID Number";
            colIdNo.Name = "colIdNo";
            colIdNo.FillWeight = 105F;
            // 
            // colAge
            // 
            colAge.HeaderText = "Age";
            colAge.Name = "colAge";
            colAge.FillWeight = 55F;
            // 
            // pnlRightRooms
            // 
            pnlRightRooms.BackColor = Color.White;
            pnlRightRooms.BorderStyle = BorderStyle.FixedSingle;
            pnlRightRooms.Controls.Add(flpRooms);
            pnlRightRooms.Controls.Add(pnlFooterSummary);
            pnlRightRooms.Controls.Add(lblRoomsTitle);
            pnlRightRooms.Location = new Point(858, 104);
            pnlRightRooms.Name = "pnlRightRooms";
            pnlRightRooms.Size = new Size(1042, 760);
            pnlRightRooms.TabIndex = 2;
            // 
            // lblRoomsTitle
            // 
            lblRoomsTitle.BackColor = Color.FromArgb(248, 250, 252);
            lblRoomsTitle.Dock = DockStyle.Top;
            lblRoomsTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            lblRoomsTitle.Location = new Point(0, 0);
            lblRoomsTitle.Name = "lblRoomsTitle";
            lblRoomsTitle.Padding = new Padding(18, 0, 0, 0);
            lblRoomsTitle.Size = new Size(1040, 48);
            lblRoomsTitle.TabIndex = 0;
            lblRoomsTitle.Text = "Available Rooms Today";
            lblRoomsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flpRooms
            // 
            flpRooms.AutoScroll = true;
            flpRooms.Dock = DockStyle.Fill;
            flpRooms.Location = new Point(0, 48);
            flpRooms.Name = "flpRooms";
            flpRooms.Padding = new Padding(22);
            flpRooms.Size = new Size(1040, 520);
            flpRooms.TabIndex = 1;
            // 
            // pnlFooterSummary
            // 
            pnlFooterSummary.BackColor = Color.FromArgb(248, 250, 252);
            pnlFooterSummary.BorderStyle = BorderStyle.FixedSingle;
            pnlFooterSummary.Controls.Add(btnProceedPayment);
            pnlFooterSummary.Controls.Add(lblGrossTotalVal);
            pnlFooterSummary.Controls.Add(lblGrossTitle);
            pnlFooterSummary.Controls.Add(cmbDiscountType);
            pnlFooterSummary.Controls.Add(lblDiscountTypeTitle);
            pnlFooterSummary.Controls.Add(nudRollaway);
            pnlFooterSummary.Controls.Add(lblRollawayTitle);
            pnlFooterSummary.Controls.Add(lblSelectedRoomsVal);
            pnlFooterSummary.Controls.Add(lblSelectedRoomsTitle);
            pnlFooterSummary.Controls.Add(lblSelectedGuestVal);
            pnlFooterSummary.Controls.Add(lblSelectedGuestTitle);
            pnlFooterSummary.Dock = DockStyle.Bottom;
            pnlFooterSummary.Location = new Point(0, 568);
            pnlFooterSummary.Name = "pnlFooterSummary";
            pnlFooterSummary.Size = new Size(1040, 190);
            pnlFooterSummary.TabIndex = 2;
            // 
            // lblSelectedGuestTitle
            // 
            lblSelectedGuestTitle.AutoSize = true;
            lblSelectedGuestTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblSelectedGuestTitle.Location = new Point(18, 14);
            lblSelectedGuestTitle.Name = "lblSelectedGuestTitle";
            lblSelectedGuestTitle.Size = new Size(120, 23);
            lblSelectedGuestTitle.TabIndex = 0;
            lblSelectedGuestTitle.Text = "Walk-In Guest:";
            // 
            // lblSelectedGuestVal
            // 
            lblSelectedGuestVal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblSelectedGuestVal.Location = new Point(160, 14);
            lblSelectedGuestVal.Name = "lblSelectedGuestVal";
            lblSelectedGuestVal.Size = new Size(560, 24);
            lblSelectedGuestVal.TabIndex = 1;
            lblSelectedGuestVal.Text = "Select a guest from the list";
            // 
            // lblSelectedRoomsTitle
            // 
            lblSelectedRoomsTitle.AutoSize = true;
            lblSelectedRoomsTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblSelectedRoomsTitle.Location = new Point(18, 46);
            lblSelectedRoomsTitle.Name = "lblSelectedRoomsTitle";
            lblSelectedRoomsTitle.Size = new Size(134, 23);
            lblSelectedRoomsTitle.TabIndex = 2;
            lblSelectedRoomsTitle.Text = "Selected Room(s):";
            // 
            // lblSelectedRoomsVal
            // 
            lblSelectedRoomsVal.Font = new Font("Segoe UI", 10F);
            lblSelectedRoomsVal.Location = new Point(160, 46);
            lblSelectedRoomsVal.Name = "lblSelectedRoomsVal";
            lblSelectedRoomsVal.Size = new Size(560, 23);
            lblSelectedRoomsVal.TabIndex = 3;
            lblSelectedRoomsVal.Text = "No room selected";
            // 
            // lblRollawayTitle
            // 
            lblRollawayTitle.AutoSize = true;
            lblRollawayTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblRollawayTitle.Location = new Point(18, 82);
            lblRollawayTitle.Name = "lblRollawayTitle";
            lblRollawayTitle.Size = new Size(275, 23);
            lblRollawayTitle.TabIndex = 4;
            lblRollawayTitle.Text = "Extra Rollaway Beds (₱800/night/bed):";
            // 
            // nudRollaway
            // 
            nudRollaway.Enabled = false;
            nudRollaway.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            nudRollaway.Location = new Point(345, 79);
            nudRollaway.Name = "nudRollaway";
            nudRollaway.Size = new Size(95, 31);
            nudRollaway.TabIndex = 5;
            nudRollaway.ValueChanged += nudRollaway_ValueChanged;
            // 
            // lblDiscountTypeTitle
            // 
            lblDiscountTypeTitle.AutoSize = true;
            lblDiscountTypeTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblDiscountTypeTitle.Location = new Point(452, 82);
            lblDiscountTypeTitle.Name = "lblDiscountTypeTitle";
            lblDiscountTypeTitle.Size = new Size(80, 23);
            lblDiscountTypeTitle.TabIndex = 9;
            lblDiscountTypeTitle.Text = "Discount:";
            // 
            // cmbDiscountType
            // 
            cmbDiscountType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiscountType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            cmbDiscountType.FormattingEnabled = true;
            cmbDiscountType.Items.AddRange(new object[] { "Regular (0%)", "Senior/PWD (20% VAT-Exempt)" });
            cmbDiscountType.Location = new Point(535, 79);
            cmbDiscountType.Name = "cmbDiscountType";
            cmbDiscountType.Size = new Size(170, 29);
            cmbDiscountType.TabIndex = 10;
            cmbDiscountType.SelectedIndexChanged += cmbDiscountType_SelectedIndexChanged;
            // 
            // lblGrossTitle
            // 
            lblGrossTitle.AutoSize = true;
            lblGrossTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblGrossTitle.Location = new Point(715, 14);
            lblGrossTitle.Name = "lblGrossTitle";
            lblGrossTitle.Size = new Size(260, 28);
            lblGrossTitle.TabIndex = 6;
            lblGrossTitle.Text = "Total Due (Incl. 12% VAT):";
            // 
            // lblGrossTotalVal
            // 
            lblGrossTotalVal.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblGrossTotalVal.ForeColor = Color.FromArgb(40, 167, 69);
            lblGrossTotalVal.Location = new Point(715, 48);
            lblGrossTotalVal.Name = "lblGrossTotalVal";
            lblGrossTotalVal.Size = new Size(305, 42);
            lblGrossTotalVal.TabIndex = 7;
            lblGrossTotalVal.Text = "₱0.00";
            lblGrossTotalVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnProceedPayment
            // 
            btnProceedPayment.BackColor = Color.FromArgb(148, 163, 184);
            btnProceedPayment.Cursor = Cursors.Hand;
            btnProceedPayment.Enabled = false;
            btnProceedPayment.FlatAppearance.BorderSize = 0;
            btnProceedPayment.FlatStyle = FlatStyle.Flat;
            btnProceedPayment.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            btnProceedPayment.ForeColor = Color.White;
            btnProceedPayment.Location = new Point(18, 122);
            btnProceedPayment.Name = "btnProceedPayment";
            btnProceedPayment.Size = new Size(1002, 52);
            btnProceedPayment.TabIndex = 8;
            btnProceedPayment.Text = "Proceed to Payment & Check-In →";
            btnProceedPayment.UseMnemonic = false;
            btnProceedPayment.UseVisualStyleBackColor = false;
            btnProceedPayment.Click += btnProceedPayment_Click;
            // 
            // WalkInCheckIn
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(pnlRightRooms);
            Controls.Add(pnlLeftGuests);
            Controls.Add(pnlTopBar);
            Name = "WalkInCheckIn";
            Size = new Size(1920, 881);
            Load += WalkInCheckIn_Load;
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            pnlLeftGuests.ResumeLayout(false);
            pnlLeftGuests.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGuests).EndInit();
            pnlRightRooms.ResumeLayout(false);
            pnlFooterSummary.ResumeLayout(false);
            pnlFooterSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRollaway).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopBar;
        private Label lblCheckInToday;
        private Label lblCheckOutTitle;
        private DateTimePicker dtpCheckOut;
        private Label lblAdultsTitle;
        private ComboBox cmbAdults;
        private Label lblChildrenTitle;
        private ComboBox cmbChildren;
        private Label lblRoomsNeededTitle;
        private ComboBox cmbRoomsNeeded;
        private Panel pnlLeftGuests;
        private Label lblGuestTitle;
        private TextBox txtGuestSearch;
        private Button btnAddGuest;
        private DataGridView dgvGuests;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colMobile;
        private DataGridViewTextBoxColumn colIdType;
        private DataGridViewTextBoxColumn colIdNo;
        private DataGridViewTextBoxColumn colAge;
        private Panel pnlRightRooms;
        private Label lblRoomsTitle;
        private FlowLayoutPanel flpRooms;
        private Panel pnlFooterSummary;
        private Label lblSelectedGuestTitle;
        private Label lblSelectedGuestVal;
        private Label lblSelectedRoomsTitle;
        private Label lblSelectedRoomsVal;
        private Label lblRollawayTitle;
        private NumericUpDown nudRollaway;
        private Label lblDiscountTypeTitle;
        private ComboBox cmbDiscountType;
        private Label lblGrossTitle;
        private Label lblGrossTotalVal;
        private Button btnProceedPayment;
    }
}

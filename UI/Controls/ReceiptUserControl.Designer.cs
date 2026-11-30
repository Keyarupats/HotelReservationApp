namespace UI.Controls
{
    partial class ReceiptUserControl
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
            pnlLeft = new Panel();
            lblLeftTitle = new Label();
            txtSearch = new TextBox();
            dgvHistory = new DataGridView();
            colGuest = new DataGridViewTextBoxColumn();
            colMode = new DataGridViewTextBoxColumn();
            colRooms = new DataGridViewTextBoxColumn();
            colCheckIn = new DataGridViewTextBoxColumn();
            colCheckOut = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            pnlRight = new Panel();
            pnlRightHeader = new Panel();
            btnReprint = new Button();
            btnPreview = new Button();
            lblRightTitle = new Label();
            lblResCodeTitle = new Label();
            lblResCodeVal = new Label();
            lblGuestTitle = new Label();
            lblGuestVal = new Label();
            lblContactTitle = new Label();
            lblContactVal = new Label();
            lblIdTitle = new Label();
            lblIdVal = new Label();
            lblRoomsTitle = new Label();
            lblRoomsVal = new Label();
            lblDatesTitle = new Label();
            lblDatesVal = new Label();
            lblPartyTitle = new Label();
            lblPartyVal = new Label();
            pnlBreakdown = new Panel();
            lblSubtotalTitle = new Label();
            lblSubtotalVal = new Label();
            lblDiscountTitle = new Label();
            lblDiscountVal = new Label();
            lblVatTitle = new Label();
            lblVatVal = new Label();
            lblGrossTitle = new Label();
            lblGrossVal = new Label();
            lblPaidTitle = new Label();
            lblPaidVal = new Label();
            lblAddOnsTitle = new Label();
            lblAddOnsVal = new Label();
            lblGrandTotalTitle = new Label();
            lblGrandTotalVal = new Label();
            lblPayStatusTitle = new Label();
            lblPayStatusVal = new Label();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            pnlRight.SuspendLayout();
            pnlRightHeader.SuspendLayout();
            pnlBreakdown.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.White;
            pnlLeft.BorderStyle = BorderStyle.FixedSingle;
            pnlLeft.Controls.Add(dgvHistory);
            pnlLeft.Controls.Add(txtSearch);
            pnlLeft.Controls.Add(lblLeftTitle);
            pnlLeft.Location = new Point(22, 18);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(1130, 845);
            pnlLeft.TabIndex = 0;
            // 
            // lblLeftTitle
            // 
            lblLeftTitle.AutoSize = true;
            lblLeftTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblLeftTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblLeftTitle.Location = new Point(18, 16);
            lblLeftTitle.Name = "lblLeftTitle";
            lblLeftTitle.Size = new Size(270, 35);
            lblLeftTitle.TabIndex = 0;
            lblLeftTitle.Text = "Receipt & Billing History";
            lblLeftTitle.UseMnemonic = false;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(18, 60);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by Reservation No, Guest Name, Payment Mode, or Room...";
            txtSearch.Size = new Size(1092, 31);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = Color.FromArgb(248, 250, 252);
            dgvHistory.ColumnHeadersHeight = 40;
            dgvHistory.Columns.AddRange(new DataGridViewColumn[] { colGuest, colMode, colRooms, colCheckIn, colCheckOut, colTotal });
            dgvHistory.Font = new Font("Segoe UI", 9.5F);
            dgvHistory.Location = new Point(18, 106);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.RowTemplate.Height = 36;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(1092, 720);
            dgvHistory.TabIndex = 2;
            dgvHistory.SelectionChanged += dgvHistory_SelectionChanged;
            // 
            // colGuest
            // 
            colGuest.HeaderText = "Guest Name";
            colGuest.Name = "colGuest";
            colGuest.FillWeight = 135F;
            // 
            // colMode
            // 
            colMode.HeaderText = "Payment Mode";
            colMode.Name = "colMode";
            colMode.FillWeight = 105F;
            // 
            // colRooms
            // 
            colRooms.HeaderText = "Room(s)";
            colRooms.Name = "colRooms";
            colRooms.FillWeight = 80F;
            // 
            // colCheckIn
            // 
            colCheckIn.HeaderText = "Check-In";
            colCheckIn.Name = "colCheckIn";
            colCheckIn.FillWeight = 80F;
            // 
            // colCheckOut
            // 
            colCheckOut.HeaderText = "Check-Out";
            colCheckOut.Name = "colCheckOut";
            colCheckOut.FillWeight = 80F;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "Total Paid";
            colTotal.Name = "colTotal";
            colTotal.FillWeight = 90F;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.BorderStyle = BorderStyle.FixedSingle;
            pnlRight.Controls.Add(pnlBreakdown);
            pnlRight.Controls.Add(lblPartyVal);
            pnlRight.Controls.Add(lblPartyTitle);
            pnlRight.Controls.Add(lblDatesVal);
            pnlRight.Controls.Add(lblDatesTitle);
            pnlRight.Controls.Add(lblRoomsVal);
            pnlRight.Controls.Add(lblRoomsTitle);
            pnlRight.Controls.Add(lblIdVal);
            pnlRight.Controls.Add(lblIdTitle);
            pnlRight.Controls.Add(lblContactVal);
            pnlRight.Controls.Add(lblContactTitle);
            pnlRight.Controls.Add(lblGuestVal);
            pnlRight.Controls.Add(lblGuestTitle);
            pnlRight.Controls.Add(lblResCodeVal);
            pnlRight.Controls.Add(lblResCodeTitle);
            pnlRight.Controls.Add(pnlRightHeader);
            pnlRight.Location = new Point(1170, 18);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(728, 845);
            pnlRight.TabIndex = 1;
            // 
            // pnlRightHeader
            // 
            pnlRightHeader.BackColor = Color.FromArgb(248, 250, 252);
            pnlRightHeader.Controls.Add(lblRightTitle);
            pnlRightHeader.Controls.Add(btnPreview);
            pnlRightHeader.Controls.Add(btnReprint);
            pnlRightHeader.Dock = DockStyle.Top;
            pnlRightHeader.Location = new Point(0, 0);
            pnlRightHeader.Name = "pnlRightHeader";
            pnlRightHeader.Size = new Size(726, 112);
            pnlRightHeader.TabIndex = 0;
            // 
            // btnReprint
            // 
            btnReprint.BackColor = Color.FromArgb(40, 167, 69);
            btnReprint.Cursor = Cursors.Hand;
            btnReprint.Enabled = false;
            btnReprint.FlatAppearance.BorderSize = 0;
            btnReprint.FlatStyle = FlatStyle.Flat;
            btnReprint.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnReprint.ForeColor = Color.White;
            btnReprint.Location = new Point(20, 56);
            btnReprint.Name = "btnReprint";
            btnReprint.Size = new Size(210, 42);
            btnReprint.TabIndex = 0;
            btnReprint.Text = "Download PDF";
            btnReprint.UseMnemonic = false;
            btnReprint.UseVisualStyleBackColor = false;
            btnReprint.Click += btnReprint_Click;
            // 
            // btnPreview
            // 
            btnPreview.BackColor = Color.FromArgb(0, 120, 215);
            btnPreview.Cursor = Cursors.Hand;
            btnPreview.Enabled = false;
            btnPreview.FlatAppearance.BorderSize = 0;
            btnPreview.FlatStyle = FlatStyle.Flat;
            btnPreview.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnPreview.ForeColor = Color.White;
            btnPreview.Location = new Point(496, 56);
            btnPreview.Name = "btnPreview";
            btnPreview.Size = new Size(210, 42);
            btnPreview.TabIndex = 1;
            btnPreview.Text = "Preview Receipt →";
            btnPreview.UseVisualStyleBackColor = false;
            btnPreview.Click += btnPreview_Click;
            // 
            // lblRightTitle
            // 
            lblRightTitle.AutoSize = true;
            lblRightTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblRightTitle.Location = new Point(20, 14);
            lblRightTitle.Name = "lblRightTitle";
            lblRightTitle.Size = new Size(205, 30);
            lblRightTitle.TabIndex = 2;
            lblRightTitle.Text = "Transaction Summary";
            // 
            // lblResCodeTitle
            // 
            lblResCodeTitle.AutoSize = true;
            lblResCodeTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblResCodeTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblResCodeTitle.Location = new Point(22, 132);
            lblResCodeTitle.Name = "lblResCodeTitle";
            lblResCodeTitle.Size = new Size(134, 21);
            lblResCodeTitle.TabIndex = 1;
            lblResCodeTitle.Text = "Reservation No.:";
            // 
            // lblResCodeVal
            // 
            lblResCodeVal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblResCodeVal.ForeColor = Color.FromArgb(0, 120, 215);
            lblResCodeVal.Location = new Point(175, 130);
            lblResCodeVal.Name = "lblResCodeVal";
            lblResCodeVal.Size = new Size(530, 24);
            lblResCodeVal.TabIndex = 2;
            lblResCodeVal.Text = "-";
            // 
            // lblGuestTitle
            // 
            lblGuestTitle.AutoSize = true;
            lblGuestTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblGuestTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblGuestTitle.Location = new Point(22, 168);
            lblGuestTitle.Name = "lblGuestTitle";
            lblGuestTitle.Size = new Size(105, 21);
            lblGuestTitle.TabIndex = 3;
            lblGuestTitle.Text = "Guest Name:";
            // 
            // lblGuestVal
            // 
            lblGuestVal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblGuestVal.Location = new Point(175, 166);
            lblGuestVal.Name = "lblGuestVal";
            lblGuestVal.Size = new Size(530, 24);
            lblGuestVal.TabIndex = 4;
            lblGuestVal.Text = "-";
            // 
            // lblContactTitle
            // 
            lblContactTitle.AutoSize = true;
            lblContactTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblContactTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblContactTitle.Location = new Point(22, 204);
            lblContactTitle.Name = "lblContactTitle";
            lblContactTitle.Size = new Size(118, 21);
            lblContactTitle.TabIndex = 5;
            lblContactTitle.Text = "Mobile / Email:";
            // 
            // lblContactVal
            // 
            lblContactVal.Font = new Font("Segoe UI", 9.5F);
            lblContactVal.Location = new Point(175, 204);
            lblContactVal.Name = "lblContactVal";
            lblContactVal.Size = new Size(530, 22);
            lblContactVal.TabIndex = 6;
            lblContactVal.Text = "-";
            // 
            // lblIdTitle
            // 
            lblIdTitle.AutoSize = true;
            lblIdTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblIdTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblIdTitle.Location = new Point(22, 240);
            lblIdTitle.Name = "lblIdTitle";
            lblIdTitle.Size = new Size(106, 21);
            lblIdTitle.TabIndex = 7;
            lblIdTitle.Text = "ID Presented:";
            // 
            // lblIdVal
            // 
            lblIdVal.Font = new Font("Segoe UI", 9.5F);
            lblIdVal.Location = new Point(175, 240);
            lblIdVal.Name = "lblIdVal";
            lblIdVal.Size = new Size(530, 22);
            lblIdVal.TabIndex = 8;
            lblIdVal.Text = "-";
            // 
            // lblRoomsTitle
            // 
            lblRoomsTitle.AutoSize = true;
            lblRoomsTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblRoomsTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblRoomsTitle.Location = new Point(22, 276);
            lblRoomsTitle.Name = "lblRoomsTitle";
            lblRoomsTitle.Size = new Size(125, 21);
            lblRoomsTitle.TabIndex = 9;
            lblRoomsTitle.Text = "Booked Room(s):";
            // 
            // lblRoomsVal
            // 
            lblRoomsVal.Font = new Font("Segoe UI", 9.5F);
            lblRoomsVal.Location = new Point(175, 276);
            lblRoomsVal.Name = "lblRoomsVal";
            lblRoomsVal.Size = new Size(530, 38);
            lblRoomsVal.TabIndex = 10;
            lblRoomsVal.Text = "-";
            // 
            // lblDatesTitle
            // 
            lblDatesTitle.AutoSize = true;
            lblDatesTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDatesTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblDatesTitle.Location = new Point(22, 322);
            lblDatesTitle.Name = "lblDatesTitle";
            lblDatesTitle.Size = new Size(92, 21);
            lblDatesTitle.TabIndex = 11;
            lblDatesTitle.Text = "Stay Dates:";
            // 
            // lblDatesVal
            // 
            lblDatesVal.Font = new Font("Segoe UI", 9.5F);
            lblDatesVal.Location = new Point(175, 322);
            lblDatesVal.Name = "lblDatesVal";
            lblDatesVal.Size = new Size(530, 22);
            lblDatesVal.TabIndex = 12;
            lblDatesVal.Text = "-";
            // 
            // lblPartyTitle
            // 
            lblPartyTitle.AutoSize = true;
            lblPartyTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPartyTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblPartyTitle.Location = new Point(22, 358);
            lblPartyTitle.Name = "lblPartyTitle";
            lblPartyTitle.Size = new Size(125, 21);
            lblPartyTitle.TabIndex = 13;
            lblPartyTitle.Text = "Guests / Extra:";
            // 
            // lblPartyVal
            // 
            lblPartyVal.Font = new Font("Segoe UI", 9.5F);
            lblPartyVal.Location = new Point(175, 358);
            lblPartyVal.Name = "lblPartyVal";
            lblPartyVal.Size = new Size(530, 22);
            lblPartyVal.TabIndex = 14;
            lblPartyVal.Text = "-";
            // 
            // pnlBreakdown
            // 
            pnlBreakdown.BackColor = Color.FromArgb(248, 250, 252);
            pnlBreakdown.BorderStyle = BorderStyle.FixedSingle;
            pnlBreakdown.Controls.Add(lblPayStatusVal);
            pnlBreakdown.Controls.Add(lblPayStatusTitle);
            pnlBreakdown.Controls.Add(lblGrandTotalVal);
            pnlBreakdown.Controls.Add(lblGrandTotalTitle);
            pnlBreakdown.Controls.Add(lblAddOnsVal);
            pnlBreakdown.Controls.Add(lblAddOnsTitle);
            pnlBreakdown.Controls.Add(lblPaidVal);
            pnlBreakdown.Controls.Add(lblPaidTitle);
            pnlBreakdown.Controls.Add(lblGrossVal);
            pnlBreakdown.Controls.Add(lblGrossTitle);
            pnlBreakdown.Controls.Add(lblVatVal);
            pnlBreakdown.Controls.Add(lblVatTitle);
            pnlBreakdown.Controls.Add(lblDiscountVal);
            pnlBreakdown.Controls.Add(lblDiscountTitle);
            pnlBreakdown.Controls.Add(lblSubtotalVal);
            pnlBreakdown.Controls.Add(lblSubtotalTitle);
            pnlBreakdown.Location = new Point(22, 404);
            pnlBreakdown.Name = "pnlBreakdown";
            pnlBreakdown.Size = new Size(684, 412);
            pnlBreakdown.TabIndex = 15;
            // 
            // lblSubtotalTitle
            // 
            lblSubtotalTitle.AutoSize = true;
            lblSubtotalTitle.Font = new Font("Segoe UI", 10.5F);
            lblSubtotalTitle.Location = new Point(20, 20);
            lblSubtotalTitle.Name = "lblSubtotalTitle";
            lblSubtotalTitle.Size = new Size(140, 25);
            lblSubtotalTitle.TabIndex = 0;
            lblSubtotalTitle.Text = "Room Subtotal:";
            // 
            // lblSubtotalVal
            // 
            lblSubtotalVal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblSubtotalVal.Location = new Point(340, 20);
            lblSubtotalVal.Name = "lblSubtotalVal";
            lblSubtotalVal.Size = new Size(320, 25);
            lblSubtotalVal.TabIndex = 1;
            lblSubtotalVal.Text = "₱0.00";
            lblSubtotalVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDiscountTitle
            // 
            lblDiscountTitle.AutoSize = true;
            lblDiscountTitle.Font = new Font("Segoe UI", 10.5F);
            lblDiscountTitle.ForeColor = Color.FromArgb(22, 163, 74);
            lblDiscountTitle.Location = new Point(20, 56);
            lblDiscountTitle.Name = "lblDiscountTitle";
            lblDiscountTitle.Size = new Size(120, 25);
            lblDiscountTitle.TabIndex = 14;
            lblDiscountTitle.Text = "Discount (0%):";
            // 
            // lblDiscountVal
            // 
            lblDiscountVal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblDiscountVal.ForeColor = Color.FromArgb(22, 163, 74);
            lblDiscountVal.Location = new Point(340, 56);
            lblDiscountVal.Name = "lblDiscountVal";
            lblDiscountVal.Size = new Size(320, 25);
            lblDiscountVal.TabIndex = 15;
            lblDiscountVal.Text = "₱0.00";
            lblDiscountVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVatTitle
            // 
            lblVatTitle.AutoSize = true;
            lblVatTitle.Font = new Font("Segoe UI", 10.5F);
            lblVatTitle.Location = new Point(20, 90);
            lblVatTitle.Name = "lblVatTitle";
            lblVatTitle.Size = new Size(92, 25);
            lblVatTitle.TabIndex = 2;
            lblVatTitle.Text = "VAT (12%):";
            // 
            // lblVatVal
            // 
            lblVatVal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblVatVal.Location = new Point(340, 90);
            lblVatVal.Name = "lblVatVal";
            lblVatVal.Size = new Size(320, 25);
            lblVatVal.TabIndex = 3;
            lblVatVal.Text = "₱0.00";
            lblVatVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGrossTitle
            // 
            lblGrossTitle.AutoSize = true;
            lblGrossTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblGrossTitle.Location = new Point(20, 126);
            lblGrossTitle.Name = "lblGrossTitle";
            lblGrossTitle.Size = new Size(116, 26);
            lblGrossTitle.TabIndex = 4;
            lblGrossTitle.Text = "Gross Total:";
            // 
            // lblGrossVal
            // 
            lblGrossVal.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblGrossVal.Location = new Point(340, 126);
            lblGrossVal.Name = "lblGrossVal";
            lblGrossVal.Size = new Size(320, 26);
            lblGrossVal.TabIndex = 5;
            lblGrossVal.Text = "₱0.00";
            lblGrossVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPaidTitle
            // 
            lblPaidTitle.AutoSize = true;
            lblPaidTitle.Font = new Font("Segoe UI", 10.5F);
            lblPaidTitle.Location = new Point(20, 164);
            lblPaidTitle.Name = "lblPaidTitle";
            lblPaidTitle.Size = new Size(165, 25);
            lblPaidTitle.TabIndex = 6;
            lblPaidTitle.Text = "Room Payments Paid:";
            // 
            // lblPaidVal
            // 
            lblPaidVal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblPaidVal.Location = new Point(340, 164);
            lblPaidVal.Name = "lblPaidVal";
            lblPaidVal.Size = new Size(320, 25);
            lblPaidVal.TabIndex = 7;
            lblPaidVal.Text = "₱0.00";
            lblPaidVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAddOnsTitle
            // 
            lblAddOnsTitle.AutoSize = true;
            lblAddOnsTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblAddOnsTitle.Location = new Point(20, 202);
            lblAddOnsTitle.Name = "lblAddOnsTitle";
            lblAddOnsTitle.Size = new Size(168, 25);
            lblAddOnsTitle.TabIndex = 8;
            lblAddOnsTitle.Text = "Check-Out Add-Ons:";
            // 
            // lblAddOnsVal
            // 
            lblAddOnsVal.Font = new Font("Segoe UI", 9.5F);
            lblAddOnsVal.Location = new Point(20, 230);
            lblAddOnsVal.Name = "lblAddOnsVal";
            lblAddOnsVal.Size = new Size(640, 44);
            lblAddOnsVal.TabIndex = 9;
            lblAddOnsVal.Text = "₱0.00";
            // 
            // lblGrandTotalTitle
            // 
            lblGrandTotalTitle.AutoSize = true;
            lblGrandTotalTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblGrandTotalTitle.ForeColor = Color.FromArgb(40, 167, 69);
            lblGrandTotalTitle.Location = new Point(20, 290);
            lblGrandTotalTitle.Name = "lblGrandTotalTitle";
            lblGrandTotalTitle.Size = new Size(158, 33);
            lblGrandTotalTitle.TabIndex = 10;
            lblGrandTotalTitle.Text = "GRAND TOTAL:";
            // 
            // lblGrandTotalVal
            // 
            lblGrandTotalVal.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblGrandTotalVal.ForeColor = Color.FromArgb(40, 167, 69);
            lblGrandTotalVal.Location = new Point(280, 284);
            lblGrandTotalVal.Name = "lblGrandTotalVal";
            lblGrandTotalVal.Size = new Size(380, 44);
            lblGrandTotalVal.TabIndex = 11;
            lblGrandTotalVal.Text = "₱0.00";
            lblGrandTotalVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPayStatusTitle
            // 
            lblPayStatusTitle.AutoSize = true;
            lblPayStatusTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblPayStatusTitle.Location = new Point(20, 352);
            lblPayStatusTitle.Name = "lblPayStatusTitle";
            lblPayStatusTitle.Size = new Size(140, 25);
            lblPayStatusTitle.TabIndex = 12;
            lblPayStatusTitle.Text = "Payment Status:";
            // 
            // lblPayStatusVal
            // 
            lblPayStatusVal.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblPayStatusVal.ForeColor = Color.FromArgb(0, 120, 215);
            lblPayStatusVal.Location = new Point(340, 350);
            lblPayStatusVal.Name = "lblPayStatusVal";
            lblPayStatusVal.Size = new Size(320, 28);
            lblPayStatusVal.TabIndex = 13;
            lblPayStatusVal.Text = "-";
            lblPayStatusVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ReceiptUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            Name = "ReceiptUserControl";
            Size = new Size(1920, 881);
            Load += ReceiptUserControl_Load;
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlRightHeader.ResumeLayout(false);
            pnlRightHeader.PerformLayout();
            pnlBreakdown.ResumeLayout(false);
            pnlBreakdown.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private Label lblLeftTitle;
        private TextBox txtSearch;
        private DataGridView dgvHistory;
        private DataGridViewTextBoxColumn colGuest;
        private DataGridViewTextBoxColumn colMode;
        private DataGridViewTextBoxColumn colRooms;
        private DataGridViewTextBoxColumn colCheckIn;
        private DataGridViewTextBoxColumn colCheckOut;
        private DataGridViewTextBoxColumn colTotal;
        private Panel pnlRight;
        private Panel pnlRightHeader;
        private Button btnReprint;
        private Button btnPreview;
        private Label lblRightTitle;
        private Label lblResCodeTitle;
        private Label lblResCodeVal;
        private Label lblGuestTitle;
        private Label lblGuestVal;
        private Label lblContactTitle;
        private Label lblContactVal;
        private Label lblIdTitle;
        private Label lblIdVal;
        private Label lblRoomsTitle;
        private Label lblRoomsVal;
        private Label lblDatesTitle;
        private Label lblDatesVal;
        private Label lblPartyTitle;
        private Label lblPartyVal;
        private Panel pnlBreakdown;
        private Label lblSubtotalTitle;
        private Label lblSubtotalVal;
        private Label lblDiscountTitle;
        private Label lblDiscountVal;
        private Label lblVatTitle;
        private Label lblVatVal;
        private Label lblGrossTitle;
        private Label lblGrossVal;
        private Label lblPaidTitle;
        private Label lblPaidVal;
        private Label lblAddOnsTitle;
        private Label lblAddOnsVal;
        private Label lblGrandTotalTitle;
        private Label lblGrandTotalVal;
        private Label lblPayStatusTitle;
        private Label lblPayStatusVal;
    }
}

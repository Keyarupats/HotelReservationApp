namespace UI.Controls
{
    partial class ArrivingReservation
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
            pnlCard = new Panel();
            pnlHeader = new Panel();
            lblTitle = new Label();
            rbToday = new RadioButton();
            rbPast = new RadioButton();
            rbFuture = new RadioButton();
            rbAll = new RadioButton();
            txtSearch = new TextBox();
            btnCancelReservation = new Button();
            btnVerifyCheckIn = new Button();
            dgvReservations = new DataGridView();
            colGuest = new DataGridViewTextBoxColumn();
            colRooms = new DataGridViewTextBoxColumn();
            colBookedDate = new DataGridViewTextBoxColumn();
            colCheckIn = new DataGridViewTextBoxColumn();
            colCheckOut = new DataGridViewTextBoxColumn();
            colIdType = new DataGridViewTextBoxColumn();
            colIdNum = new DataGridViewTextBoxColumn();
            colBalance = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlCard.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(dgvReservations);
            pnlCard.Controls.Add(pnlHeader);
            pnlCard.Location = new Point(22, 18);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(1876, 845);
            pnlCard.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnVerifyCheckIn);
            pnlHeader.Controls.Add(btnCancelReservation);
            pnlHeader.Controls.Add(txtSearch);
            pnlHeader.Controls.Add(rbAll);
            pnlHeader.Controls.Add(rbFuture);
            pnlHeader.Controls.Add(rbPast);
            pnlHeader.Controls.Add(rbToday);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1874, 118);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(20, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(290, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Reservation Records";
            // 
            // rbToday
            // 
            rbToday.AutoSize = true;
            rbToday.Checked = true;
            rbToday.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            rbToday.Location = new Point(22, 66);
            rbToday.Name = "rbToday";
            rbToday.Size = new Size(84, 29);
            rbToday.TabIndex = 1;
            rbToday.TabStop = true;
            rbToday.Text = "Today";
            rbToday.UseVisualStyleBackColor = true;
            rbToday.CheckedChanged += FilterChanged;
            // 
            // rbPast
            // 
            rbPast.AutoSize = true;
            rbPast.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            rbPast.Location = new Point(122, 66);
            rbPast.Name = "rbPast";
            rbPast.Size = new Size(69, 29);
            rbPast.TabIndex = 2;
            rbPast.Text = "Past";
            rbPast.UseVisualStyleBackColor = true;
            rbPast.CheckedChanged += FilterChanged;
            // 
            // rbFuture
            // 
            rbFuture.AutoSize = true;
            rbFuture.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            rbFuture.Location = new Point(210, 66);
            rbFuture.Name = "rbFuture";
            rbFuture.Size = new Size(88, 29);
            rbFuture.TabIndex = 3;
            rbFuture.Text = "Future";
            rbFuture.UseVisualStyleBackColor = true;
            rbFuture.CheckedChanged += FilterChanged;
            // 
            // rbAll
            // 
            rbAll.AutoSize = true;
            rbAll.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            rbAll.Location = new Point(316, 66);
            rbAll.Name = "rbAll";
            rbAll.Size = new Size(56, 29);
            rbAll.TabIndex = 4;
            rbAll.Text = "All";
            rbAll.UseVisualStyleBackColor = true;
            rbAll.CheckedChanged += FilterChanged;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.Location = new Point(405, 62);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by Reservation No, Guest Name, Room, or ID Number...";
            txtSearch.Size = new Size(760, 32);
            txtSearch.TabIndex = 5;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnCancelReservation
            // 
            btnCancelReservation.BackColor = Color.FromArgb(148, 163, 184);
            btnCancelReservation.Cursor = Cursors.Hand;
            btnCancelReservation.Enabled = false;
            btnCancelReservation.FlatAppearance.BorderSize = 0;
            btnCancelReservation.FlatStyle = FlatStyle.Flat;
            btnCancelReservation.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnCancelReservation.ForeColor = Color.White;
            btnCancelReservation.Location = new Point(1270, 50);
            btnCancelReservation.Name = "btnCancelReservation";
            btnCancelReservation.Size = new Size(260, 50);
            btnCancelReservation.TabIndex = 6;
            btnCancelReservation.Text = "Cancel Reservation";
            btnCancelReservation.UseVisualStyleBackColor = false;
            btnCancelReservation.Click += btnCancelReservation_Click;
            // 
            // btnVerifyCheckIn
            // 
            btnVerifyCheckIn.BackColor = Color.FromArgb(148, 163, 184);
            btnVerifyCheckIn.Cursor = Cursors.Hand;
            btnVerifyCheckIn.Enabled = false;
            btnVerifyCheckIn.FlatAppearance.BorderSize = 0;
            btnVerifyCheckIn.FlatStyle = FlatStyle.Flat;
            btnVerifyCheckIn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnVerifyCheckIn.ForeColor = Color.White;
            btnVerifyCheckIn.Location = new Point(1550, 50);
            btnVerifyCheckIn.Name = "btnVerifyCheckIn";
            btnVerifyCheckIn.Size = new Size(300, 50);
            btnVerifyCheckIn.TabIndex = 7;
            btnVerifyCheckIn.Text = "Verify & Check-In →";
            btnVerifyCheckIn.UseMnemonic = false;
            btnVerifyCheckIn.UseVisualStyleBackColor = false;
            btnVerifyCheckIn.Click += btnVerifyCheckIn_Click;
            // 
            // dgvReservations
            // 
            dgvReservations.AllowUserToAddRows = false;
            dgvReservations.AllowUserToDeleteRows = false;
            dgvReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservations.BackgroundColor = Color.FromArgb(248, 250, 252);
            dgvReservations.ColumnHeadersHeight = 44;
            dgvReservations.Columns.AddRange(new DataGridViewColumn[] { colGuest, colRooms, colBookedDate, colCheckIn, colCheckOut, colIdType, colIdNum, colBalance, colStatus });
            dgvReservations.Dock = DockStyle.Fill;
            dgvReservations.Font = new Font("Segoe UI", 10F);
            dgvReservations.Location = new Point(0, 118);
            dgvReservations.MultiSelect = false;
            dgvReservations.Name = "dgvReservations";
            dgvReservations.ReadOnly = true;
            dgvReservations.RowHeadersVisible = false;
            dgvReservations.RowTemplate.Height = 38;
            dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.Size = new Size(1874, 725);
            dgvReservations.TabIndex = 1;
            dgvReservations.SelectionChanged += dgvReservations_SelectionChanged;
            // 
            // colGuest
            // 
            colGuest.HeaderText = "Guest Full Name";
            colGuest.Name = "colGuest";
            colGuest.FillWeight = 135F;
            // 
            // colRooms
            // 
            colRooms.HeaderText = "Room(s)";
            colRooms.Name = "colRooms";
            colRooms.FillWeight = 90F;
            // 
            // colBookedDate
            // 
            colBookedDate.HeaderText = "Booked Date";
            colBookedDate.Name = "colBookedDate";
            colBookedDate.FillWeight = 80F;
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
            // colIdType
            // 
            colIdType.HeaderText = "ID Type";
            colIdType.Name = "colIdType";
            colIdType.FillWeight = 85F;
            // 
            // colIdNum
            // 
            colIdNum.HeaderText = "ID Reference / No.";
            colIdNum.Name = "colIdNum";
            colIdNum.FillWeight = 100F;
            // 
            // colBalance
            // 
            colBalance.HeaderText = "Balance Due";
            colBalance.Name = "colBalance";
            colBalance.FillWeight = 85F;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.FillWeight = 75F;
            // 
            // ArrivingReservation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(pnlCard);
            Name = "ArrivingReservation";
            Size = new Size(1920, 881);
            Load += ArrivingReservation_Load;
            pnlCard.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Panel pnlHeader;
        private Label lblTitle;
        private RadioButton rbToday;
        private RadioButton rbPast;
        private RadioButton rbFuture;
        private RadioButton rbAll;
        private TextBox txtSearch;
        private Button btnCancelReservation;
        private Button btnVerifyCheckIn;
        private DataGridView dgvReservations;
        private DataGridViewTextBoxColumn colGuest;
        private DataGridViewTextBoxColumn colRooms;
        private DataGridViewTextBoxColumn colBookedDate;
        private DataGridViewTextBoxColumn colCheckIn;
        private DataGridViewTextBoxColumn colCheckOut;
        private DataGridViewTextBoxColumn colIdType;
        private DataGridViewTextBoxColumn colIdNum;
        private DataGridViewTextBoxColumn colBalance;
        private DataGridViewTextBoxColumn colStatus;
    }
}

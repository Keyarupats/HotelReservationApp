namespace UI.Controls
{
    partial class BillingUserControl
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
            lblStatusNote = new Label();
            txtSearch = new TextBox();
            btnCheckOut = new Button();
            dgvCheckOuts = new DataGridView();
            colGuest = new DataGridViewTextBoxColumn();
            colContact = new DataGridViewTextBoxColumn();
            colRooms = new DataGridViewTextBoxColumn();
            colCheckIn = new DataGridViewTextBoxColumn();
            colCheckOut = new DataGridViewTextBoxColumn();
            colFood = new DataGridViewTextBoxColumn();
            colGross = new DataGridViewTextBoxColumn();
            pnlCard.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCheckOuts).BeginInit();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(dgvCheckOuts);
            pnlCard.Controls.Add(pnlHeader);
            pnlCard.Location = new Point(22, 18);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(1876, 845);
            pnlCard.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnCheckOut);
            pnlHeader.Controls.Add(txtSearch);
            pnlHeader.Controls.Add(lblStatusNote);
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
            lblTitle.Text = "Check-Out & Extra Charges";
            lblTitle.UseMnemonic = false;
            // 
            // lblStatusNote
            // 
            lblStatusNote.AutoSize = true;
            lblStatusNote.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblStatusNote.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatusNote.Location = new Point(20, 52);
            lblStatusNote.Name = "lblStatusNote";
            lblStatusNote.Size = new Size(510, 21);
            lblStatusNote.TabIndex = 1;
            lblStatusNote.Text = "Select a guest scheduled for Check-Out Today to settle add-ons and complete check-out.";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.Location = new Point(20, 78);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search checked-in guests by Name, Mobile, Room, or Reservation No...";
            txtSearch.Size = new Size(760, 32);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnCheckOut
            // 
            btnCheckOut.BackColor = Color.FromArgb(148, 163, 184);
            btnCheckOut.Cursor = Cursors.Hand;
            btnCheckOut.Enabled = false;
            btnCheckOut.FlatAppearance.BorderSize = 0;
            btnCheckOut.FlatStyle = FlatStyle.Flat;
            btnCheckOut.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            btnCheckOut.ForeColor = Color.White;
            btnCheckOut.Location = new Point(1560, 48);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Size = new Size(290, 54);
            btnCheckOut.TabIndex = 3;
            btnCheckOut.Text = "Check-Out →";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // dgvCheckOuts
            // 
            dgvCheckOuts.AllowUserToAddRows = false;
            dgvCheckOuts.AllowUserToDeleteRows = false;
            dgvCheckOuts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCheckOuts.BackgroundColor = Color.FromArgb(248, 250, 252);
            dgvCheckOuts.ColumnHeadersHeight = 44;
            dgvCheckOuts.Columns.AddRange(new DataGridViewColumn[] { colGuest, colContact, colRooms, colCheckIn, colCheckOut, colFood, colGross });
            dgvCheckOuts.Dock = DockStyle.Fill;
            dgvCheckOuts.Font = new Font("Segoe UI", 10F);
            dgvCheckOuts.Location = new Point(0, 118);
            dgvCheckOuts.MultiSelect = false;
            dgvCheckOuts.Name = "dgvCheckOuts";
            dgvCheckOuts.ReadOnly = true;
            dgvCheckOuts.RowHeadersVisible = false;
            dgvCheckOuts.RowTemplate.Height = 38;
            dgvCheckOuts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCheckOuts.Size = new Size(1874, 725);
            dgvCheckOuts.TabIndex = 1;
            dgvCheckOuts.SelectionChanged += dgvCheckOuts_SelectionChanged;
            // 
            // colGuest
            // 
            colGuest.HeaderText = "Guest Full Name";
            colGuest.Name = "colGuest";
            colGuest.FillWeight = 140F;
            // 
            // colContact
            // 
            colContact.HeaderText = "Contact No.";
            colContact.Name = "colContact";
            colContact.FillWeight = 95F;
            // 
            // colRooms
            // 
            colRooms.HeaderText = "Room(s)";
            colRooms.Name = "colRooms";
            colRooms.FillWeight = 95F;
            // 
            // colCheckIn
            // 
            colCheckIn.HeaderText = "Check-In";
            colCheckIn.Name = "colCheckIn";
            colCheckIn.FillWeight = 85F;
            // 
            // colCheckOut
            // 
            colCheckOut.HeaderText = "Check-Out";
            colCheckOut.Name = "colCheckOut";
            colCheckOut.FillWeight = 85F;
            // 
            // colFood
            // 
            colFood.HeaderText = "Pre-Add Food";
            colFood.Name = "colFood";
            colFood.FillWeight = 80F;
            // 
            // colGross
            // 
            colGross.HeaderText = "Room Gross Total";
            colGross.Name = "colGross";
            colGross.FillWeight = 95F;
            // 
            // BillingUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(pnlCard);
            Name = "BillingUserControl";
            Size = new Size(1920, 881);
            Load += BillingUserControl_Load;
            pnlCard.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCheckOuts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblStatusNote;
        private TextBox txtSearch;
        private Button btnCheckOut;
        private DataGridView dgvCheckOuts;
        private DataGridViewTextBoxColumn colGuest;
        private DataGridViewTextBoxColumn colContact;
        private DataGridViewTextBoxColumn colRooms;
        private DataGridViewTextBoxColumn colCheckIn;
        private DataGridViewTextBoxColumn colCheckOut;
        private DataGridViewTextBoxColumn colFood;
        private DataGridViewTextBoxColumn colGross;
    }
}

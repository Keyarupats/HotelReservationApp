namespace UI.Controls
{
    partial class ReportsUserControl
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
            pnlTopSummary = new Panel();
            pnlRevCard = new Panel();
            lblTotalRevenueTitle = new Label();
            lblTotalRevenueVal = new Label();
            pnlGuestCard = new Panel();
            lblDistinctGuestsTitle = new Label();
            lblDistinctGuestsVal = new Label();
            lblGuestStatusBreakdown = new Label();
            pnlFilterBar = new Panel();
            cbThisYear = new CheckBox();
            cmbMonth = new ComboBox();
            pnlTierRadios = new Panel();
            rbAllTier = new RadioButton();
            rbEconomy = new RadioButton();
            rbDeluxe = new RadioButton();
            rbSuite = new RadioButton();
            btnRevenueReport = new Button();
            btnOccupancyReport = new Button();
            btnGuestReport = new Button();
            btnReservationReport = new Button();
            pnlReportBody = new Panel();
            lblReportTitle = new Label();
            dgvReport = new DataGridView();
            pnlTopSummary.SuspendLayout();
            pnlRevCard.SuspendLayout();
            pnlGuestCard.SuspendLayout();
            pnlFilterBar.SuspendLayout();
            pnlTierRadios.SuspendLayout();
            pnlReportBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // pnlTopSummary
            // 
            pnlTopSummary.BackColor = Color.Silver;
            pnlTopSummary.Controls.Add(pnlGuestCard);
            pnlTopSummary.Controls.Add(pnlRevCard);
            pnlTopSummary.Location = new Point(22, 16);
            pnlTopSummary.Name = "pnlTopSummary";
            pnlTopSummary.Size = new Size(1876, 118);
            pnlTopSummary.TabIndex = 0;
            // 
            // pnlRevCard
            // 
            pnlRevCard.BackColor = Color.White;
            pnlRevCard.BorderStyle = BorderStyle.FixedSingle;
            pnlRevCard.Controls.Add(lblTotalRevenueVal);
            pnlRevCard.Controls.Add(lblTotalRevenueTitle);
            pnlRevCard.Location = new Point(0, 0);
            pnlRevCard.Name = "pnlRevCard";
            pnlRevCard.Size = new Size(640, 118);
            pnlRevCard.TabIndex = 0;
            // 
            // lblTotalRevenueTitle
            // 
            lblTotalRevenueTitle.AutoSize = true;
            lblTotalRevenueTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTotalRevenueTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblTotalRevenueTitle.Location = new Point(20, 14);
            lblTotalRevenueTitle.Name = "lblTotalRevenueTitle";
            lblTotalRevenueTitle.Size = new Size(210, 25);
            lblTotalRevenueTitle.TabIndex = 0;
            lblTotalRevenueTitle.Text = "TOTAL REVENUE (FILTERED)";
            // 
            // lblTotalRevenueVal
            // 
            lblTotalRevenueVal.Font = new Font("Segoe UI Semibold", 26F, FontStyle.Bold);
            lblTotalRevenueVal.ForeColor = Color.FromArgb(40, 167, 69);
            lblTotalRevenueVal.Location = new Point(20, 44);
            lblTotalRevenueVal.Name = "lblTotalRevenueVal";
            lblTotalRevenueVal.Size = new Size(595, 58);
            lblTotalRevenueVal.TabIndex = 1;
            lblTotalRevenueVal.Text = "₱0.00";
            // 
            // pnlGuestCard
            // 
            pnlGuestCard.BackColor = Color.White;
            pnlGuestCard.BorderStyle = BorderStyle.FixedSingle;
            pnlGuestCard.Controls.Add(lblGuestStatusBreakdown);
            pnlGuestCard.Controls.Add(lblDistinctGuestsVal);
            pnlGuestCard.Controls.Add(lblDistinctGuestsTitle);
            pnlGuestCard.Location = new Point(660, 0);
            pnlGuestCard.Name = "pnlGuestCard";
            pnlGuestCard.Size = new Size(1216, 118);
            pnlGuestCard.TabIndex = 1;
            // 
            // lblDistinctGuestsTitle
            // 
            lblDistinctGuestsTitle.AutoSize = true;
            lblDistinctGuestsTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblDistinctGuestsTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblDistinctGuestsTitle.Location = new Point(22, 14);
            lblDistinctGuestsTitle.Name = "lblDistinctGuestsTitle";
            lblDistinctGuestsTitle.Size = new Size(340, 25);
            lblDistinctGuestsTitle.TabIndex = 0;
            lblDistinctGuestsTitle.Text = "TOTAL DISTINCT GUESTS & STATUS SUMMARY";
            // 
            // lblDistinctGuestsVal
            // 
            lblDistinctGuestsVal.AutoSize = true;
            lblDistinctGuestsVal.Font = new Font("Segoe UI Semibold", 26F, FontStyle.Bold);
            lblDistinctGuestsVal.ForeColor = Color.FromArgb(0, 120, 215);
            lblDistinctGuestsVal.Location = new Point(22, 44);
            lblDistinctGuestsVal.Name = "lblDistinctGuestsVal";
            lblDistinctGuestsVal.Size = new Size(55, 58);
            lblDistinctGuestsVal.TabIndex = 1;
            lblDistinctGuestsVal.Text = "0";
            // 
            // lblGuestStatusBreakdown
            // 
            lblGuestStatusBreakdown.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblGuestStatusBreakdown.ForeColor = Color.FromArgb(30, 41, 59);
            lblGuestStatusBreakdown.Location = new Point(190, 56);
            lblGuestStatusBreakdown.Name = "lblGuestStatusBreakdown";
            lblGuestStatusBreakdown.Size = new Size(1000, 34);
            lblGuestStatusBreakdown.TabIndex = 2;
            lblGuestStatusBreakdown.Text = "Active: 0   •   Booked: 0   •   Checked-In: 0   •   Offline: 0";
            lblGuestStatusBreakdown.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlFilterBar
            // 
            pnlFilterBar.BackColor = Color.White;
            pnlFilterBar.BorderStyle = BorderStyle.FixedSingle;
            pnlFilterBar.Controls.Add(btnReservationReport);
            pnlFilterBar.Controls.Add(btnGuestReport);
            pnlFilterBar.Controls.Add(btnOccupancyReport);
            pnlFilterBar.Controls.Add(btnRevenueReport);
            pnlFilterBar.Controls.Add(pnlTierRadios);
            pnlFilterBar.Controls.Add(cmbMonth);
            pnlFilterBar.Controls.Add(cbThisYear);
            pnlFilterBar.Location = new Point(22, 148);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new Size(1876, 72);
            pnlFilterBar.TabIndex = 1;
            // 
            // cbThisYear
            // 
            cbThisYear.AutoSize = true;
            cbThisYear.Checked = true;
            cbThisYear.CheckState = CheckState.Checked;
            cbThisYear.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            cbThisYear.Location = new Point(20, 21);
            cbThisYear.Name = "cbThisYear";
            cbThisYear.Size = new Size(110, 29);
            cbThisYear.TabIndex = 0;
            cbThisYear.Text = "This Year";
            cbThisYear.UseVisualStyleBackColor = true;
            cbThisYear.CheckedChanged += cbThisYear_CheckedChanged;
            // 
            // cmbMonth
            // 
            cmbMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMonth.Enabled = false;
            cmbMonth.Font = new Font("Segoe UI", 10.5F);
            cmbMonth.FormattingEnabled = true;
            cmbMonth.Location = new Point(145, 19);
            cmbMonth.Name = "cmbMonth";
            cmbMonth.Size = new Size(175, 32);
            cmbMonth.TabIndex = 1;
            cmbMonth.SelectedIndexChanged += cmbMonth_SelectedIndexChanged;
            // 
            // pnlTierRadios
            // 
            pnlTierRadios.Controls.Add(rbSuite);
            pnlTierRadios.Controls.Add(rbDeluxe);
            pnlTierRadios.Controls.Add(rbEconomy);
            pnlTierRadios.Controls.Add(rbAllTier);
            pnlTierRadios.Location = new Point(345, 15);
            pnlTierRadios.Name = "pnlTierRadios";
            pnlTierRadios.Size = new Size(430, 42);
            pnlTierRadios.TabIndex = 2;
            // 
            // rbAllTier
            // 
            rbAllTier.AutoSize = true;
            rbAllTier.Checked = true;
            rbAllTier.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            rbAllTier.Location = new Point(8, 8);
            rbAllTier.Name = "rbAllTier";
            rbAllTier.Size = new Size(92, 27);
            rbAllTier.TabIndex = 0;
            rbAllTier.TabStop = true;
            rbAllTier.Text = "All Tiers";
            rbAllTier.UseVisualStyleBackColor = true;
            rbAllTier.CheckedChanged += TierFilter_CheckedChanged;
            // 
            // rbEconomy
            // 
            rbEconomy.AutoSize = true;
            rbEconomy.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            rbEconomy.Location = new Point(112, 8);
            rbEconomy.Name = "rbEconomy";
            rbEconomy.Size = new Size(102, 27);
            rbEconomy.TabIndex = 1;
            rbEconomy.Text = "Economy";
            rbEconomy.UseVisualStyleBackColor = true;
            rbEconomy.CheckedChanged += TierFilter_CheckedChanged;
            // 
            // rbDeluxe
            // 
            rbDeluxe.AutoSize = true;
            rbDeluxe.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            rbDeluxe.Location = new Point(226, 8);
            rbDeluxe.Name = "rbDeluxe";
            rbDeluxe.Size = new Size(84, 27);
            rbDeluxe.TabIndex = 2;
            rbDeluxe.Text = "Deluxe";
            rbDeluxe.UseVisualStyleBackColor = true;
            rbDeluxe.CheckedChanged += TierFilter_CheckedChanged;
            // 
            // rbSuite
            // 
            rbSuite.AutoSize = true;
            rbSuite.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            rbSuite.Location = new Point(322, 8);
            rbSuite.Name = "rbSuite";
            rbSuite.Size = new Size(72, 27);
            rbSuite.TabIndex = 3;
            rbSuite.Text = "Suite";
            rbSuite.UseVisualStyleBackColor = true;
            rbSuite.CheckedChanged += TierFilter_CheckedChanged;
            // 
            // btnRevenueReport
            // 
            btnRevenueReport.BackColor = Color.FromArgb(0, 120, 215);
            btnRevenueReport.Cursor = Cursors.Hand;
            btnRevenueReport.FlatAppearance.BorderSize = 0;
            btnRevenueReport.FlatStyle = FlatStyle.Flat;
            btnRevenueReport.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnRevenueReport.ForeColor = Color.White;
            btnRevenueReport.Location = new Point(980, 14);
            btnRevenueReport.Name = "btnRevenueReport";
            btnRevenueReport.Size = new Size(210, 42);
            btnRevenueReport.TabIndex = 3;
            btnRevenueReport.Text = "Revenue Report";
            btnRevenueReport.UseVisualStyleBackColor = false;
            btnRevenueReport.Click += btnRevenueReport_Click;
            // 
            // btnOccupancyReport
            // 
            btnOccupancyReport.BackColor = Color.FromArgb(100, 116, 139);
            btnOccupancyReport.Cursor = Cursors.Hand;
            btnOccupancyReport.FlatAppearance.BorderSize = 0;
            btnOccupancyReport.FlatStyle = FlatStyle.Flat;
            btnOccupancyReport.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnOccupancyReport.ForeColor = Color.White;
            btnOccupancyReport.Location = new Point(1204, 14);
            btnOccupancyReport.Name = "btnOccupancyReport";
            btnOccupancyReport.Size = new Size(210, 42);
            btnOccupancyReport.TabIndex = 4;
            btnOccupancyReport.Text = "Occupancy Report";
            btnOccupancyReport.UseVisualStyleBackColor = false;
            btnOccupancyReport.Click += btnOccupancyReport_Click;
            // 
            // btnGuestReport
            // 
            btnGuestReport.BackColor = Color.FromArgb(100, 116, 139);
            btnGuestReport.Cursor = Cursors.Hand;
            btnGuestReport.FlatAppearance.BorderSize = 0;
            btnGuestReport.FlatStyle = FlatStyle.Flat;
            btnGuestReport.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnGuestReport.ForeColor = Color.White;
            btnGuestReport.Location = new Point(1428, 14);
            btnGuestReport.Name = "btnGuestReport";
            btnGuestReport.Size = new Size(205, 42);
            btnGuestReport.TabIndex = 5;
            btnGuestReport.Text = "Guest Report";
            btnGuestReport.UseVisualStyleBackColor = false;
            btnGuestReport.Click += btnGuestReport_Click;
            // 
            // btnReservationReport
            // 
            btnReservationReport.BackColor = Color.FromArgb(100, 116, 139);
            btnReservationReport.Cursor = Cursors.Hand;
            btnReservationReport.FlatAppearance.BorderSize = 0;
            btnReservationReport.FlatStyle = FlatStyle.Flat;
            btnReservationReport.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnReservationReport.ForeColor = Color.White;
            btnReservationReport.Location = new Point(1647, 14);
            btnReservationReport.Name = "btnReservationReport";
            btnReservationReport.Size = new Size(210, 42);
            btnReservationReport.TabIndex = 6;
            btnReservationReport.Text = "Reservation Report";
            btnReservationReport.UseVisualStyleBackColor = false;
            btnReservationReport.Click += btnReservationReport_Click;
            // 
            // pnlReportBody
            // 
            pnlReportBody.BackColor = Color.White;
            pnlReportBody.BorderStyle = BorderStyle.FixedSingle;
            pnlReportBody.Controls.Add(dgvReport);
            pnlReportBody.Controls.Add(lblReportTitle);
            pnlReportBody.Location = new Point(22, 234);
            pnlReportBody.Name = "pnlReportBody";
            pnlReportBody.Size = new Size(1876, 629);
            pnlReportBody.TabIndex = 2;
            // 
            // lblReportTitle
            // 
            lblReportTitle.BackColor = Color.FromArgb(248, 250, 252);
            lblReportTitle.Dock = DockStyle.Top;
            lblReportTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblReportTitle.Location = new Point(0, 0);
            lblReportTitle.Name = "lblReportTitle";
            lblReportTitle.Padding = new Padding(16, 0, 0, 0);
            lblReportTitle.Size = new Size(1874, 46);
            lblReportTitle.TabIndex = 0;
            lblReportTitle.Text = "Revenue Report";
            lblReportTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.FromArgb(248, 250, 252);
            dgvReport.ColumnHeadersHeight = 42;
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.Font = new Font("Segoe UI", 10F);
            dgvReport.Location = new Point(0, 46);
            dgvReport.MultiSelect = false;
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.RowTemplate.Height = 36;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(1874, 581);
            dgvReport.TabIndex = 1;
            // 
            // ReportsUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(pnlReportBody);
            Controls.Add(pnlFilterBar);
            Controls.Add(pnlTopSummary);
            Name = "ReportsUserControl";
            Size = new Size(1920, 881);
            Load += ReportsUserControl_Load;
            pnlTopSummary.ResumeLayout(false);
            pnlRevCard.ResumeLayout(false);
            pnlRevCard.PerformLayout();
            pnlGuestCard.ResumeLayout(false);
            pnlGuestCard.PerformLayout();
            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
            pnlTierRadios.ResumeLayout(false);
            pnlTierRadios.PerformLayout();
            pnlReportBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopSummary;
        private Panel pnlRevCard;
        private Label lblTotalRevenueTitle;
        private Label lblTotalRevenueVal;
        private Panel pnlGuestCard;
        private Label lblDistinctGuestsTitle;
        private Label lblDistinctGuestsVal;
        private Label lblGuestStatusBreakdown;
        private Panel pnlFilterBar;
        private CheckBox cbThisYear;
        private ComboBox cmbMonth;
        private Panel pnlTierRadios;
        private RadioButton rbAllTier;
        private RadioButton rbEconomy;
        private RadioButton rbDeluxe;
        private RadioButton rbSuite;
        private Button btnRevenueReport;
        private Button btnOccupancyReport;
        private Button btnGuestReport;
        private Button btnReservationReport;
        private Panel pnlReportBody;
        private Label lblReportTitle;
        private DataGridView dgvReport;
    }
}

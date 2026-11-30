namespace UI.Dialogs.Rooms
{
    partial class EditRoomRateTierDialog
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlCard = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
            txtOverstayRate = new TextBox();
            lblOverstayRate = new Label();
            pnlPreview = new Panel();
            lblPreview6Pax = new Label();
            lblPreview4Pax = new Label();
            lblPreview2Pax = new Label();
            txtBaseRate = new TextBox();
            lblBaseRate = new Label();
            cmbTier = new ComboBox();
            lblTier = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlCard.SuspendLayout();
            pnlPreview.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(btnCancel);
            pnlCard.Controls.Add(btnSave);
            pnlCard.Controls.Add(txtOverstayRate);
            pnlCard.Controls.Add(lblOverstayRate);
            pnlCard.Controls.Add(pnlPreview);
            pnlCard.Controls.Add(txtBaseRate);
            pnlCard.Controls.Add(lblBaseRate);
            pnlCard.Controls.Add(cmbTier);
            pnlCard.Controls.Add(lblTier);
            pnlCard.Controls.Add(lblSubtitle);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(2, 2);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(496, 473);
            pnlCard.TabIndex = 0;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
            btnCancel.Location = new Point(22, 384);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(160, 46);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(248, 384);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(220, 46);
            btnSave.TabIndex = 9;
            btnSave.Text = "Save Tier Rates";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtOverstayRate
            // 
            txtOverstayRate.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            txtOverstayRate.Location = new Point(22, 330);
            txtOverstayRate.Name = "txtOverstayRate";
            txtOverstayRate.Size = new Size(446, 33);
            txtOverstayRate.TabIndex = 8;
            txtOverstayRate.KeyPress += DigitsOnly_KeyPress;
            // 
            // lblOverstayRate
            // 
            lblOverstayRate.AutoSize = true;
            lblOverstayRate.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblOverstayRate.Location = new Point(22, 302);
            lblOverstayRate.Name = "lblOverstayRate";
            lblOverstayRate.Size = new Size(327, 23);
            lblOverstayRate.TabIndex = 7;
            lblOverstayRate.Text = "Overstay Rate / 30 Mins (₱, Digits Only) *";
            // 
            // pnlPreview
            // 
            pnlPreview.BackColor = Color.FromArgb(248, 250, 252);
            pnlPreview.BorderStyle = BorderStyle.FixedSingle;
            pnlPreview.Controls.Add(lblPreview6Pax);
            pnlPreview.Controls.Add(lblPreview4Pax);
            pnlPreview.Controls.Add(lblPreview2Pax);
            pnlPreview.Location = new Point(248, 202);
            pnlPreview.Name = "pnlPreview";
            pnlPreview.Size = new Size(222, 92);
            pnlPreview.TabIndex = 6;
            // 
            // lblPreview6Pax
            // 
            lblPreview6Pax.AutoSize = true;
            lblPreview6Pax.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPreview6Pax.Location = new Point(10, 62);
            lblPreview6Pax.Name = "lblPreview6Pax";
            lblPreview6Pax.Size = new Size(131, 21);
            lblPreview6Pax.TabIndex = 2;
            lblPreview6Pax.Text = "6 Pax (3×): ₱0.00";
            // 
            // lblPreview4Pax
            // 
            lblPreview4Pax.AutoSize = true;
            lblPreview4Pax.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPreview4Pax.Location = new Point(10, 36);
            lblPreview4Pax.Name = "lblPreview4Pax";
            lblPreview4Pax.Size = new Size(131, 21);
            lblPreview4Pax.TabIndex = 1;
            lblPreview4Pax.Text = "4 Pax (2×): ₱0.00";
            // 
            // lblPreview2Pax
            // 
            lblPreview2Pax.AutoSize = true;
            lblPreview2Pax.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPreview2Pax.Location = new Point(10, 10);
            lblPreview2Pax.Name = "lblPreview2Pax";
            lblPreview2Pax.Size = new Size(128, 21);
            lblPreview2Pax.TabIndex = 0;
            lblPreview2Pax.Text = "2 Pax (1×): ₱0.00";
            // 
            // txtBaseRate
            // 
            txtBaseRate.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            txtBaseRate.Location = new Point(24, 202);
            txtBaseRate.Name = "txtBaseRate";
            txtBaseRate.Size = new Size(210, 33);
            txtBaseRate.TabIndex = 5;
            txtBaseRate.TextChanged += txtBaseRate_TextChanged;
            txtBaseRate.KeyPress += DigitsOnly_KeyPress;
            // 
            // lblBaseRate
            // 
            lblBaseRate.AutoSize = true;
            lblBaseRate.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblBaseRate.Location = new Point(24, 174);
            lblBaseRate.Name = "lblBaseRate";
            lblBaseRate.Size = new Size(266, 23);
            lblBaseRate.TabIndex = 4;
            lblBaseRate.Text = "Base Rate 2-Pax (₱, Digits Only) *";
            // 
            // cmbTier
            // 
            cmbTier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTier.Font = new Font("Segoe UI", 11F);
            cmbTier.FormattingEnabled = true;
            cmbTier.Location = new Point(24, 128);
            cmbTier.Name = "cmbTier";
            cmbTier.Size = new Size(446, 33);
            cmbTier.TabIndex = 3;
            cmbTier.SelectedIndexChanged += cmbTier_SelectedIndexChanged;
            // 
            // lblTier
            // 
            lblTier.AutoSize = true;
            lblTier.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblTier.Location = new Point(24, 100);
            lblTier.Name = "lblTier";
            lblTier.Size = new Size(101, 23);
            lblTier.TabIndex = 2;
            lblTier.Text = "Room Tier *";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 54);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(446, 36);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Reserved and Occupied rooms retain their original booked rates until after Check-Out.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 14.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(24, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(241, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Edit Room Rate Tier";
            // 
            // EditRoomRateTierDialog
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 120, 215);
            ClientSize = new Size(500, 477);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.None;
            Name = "EditRoomRateTierDialog";
            Padding = new Padding(2);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit Room Rate Tier";
            Load += EditRoomRateTierDialog_Load;
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlPreview.ResumeLayout(false);
            pnlPreview.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblTier;
        private ComboBox cmbTier;
        private Label lblBaseRate;
        private TextBox txtBaseRate;
        private Panel pnlPreview;
        private Label lblPreview2Pax;
        private Label lblPreview4Pax;
        private Label lblPreview6Pax;
        private Label lblOverstayRate;
        private TextBox txtOverstayRate;
        private Button btnSave;
        private Button btnCancel;
    }
}

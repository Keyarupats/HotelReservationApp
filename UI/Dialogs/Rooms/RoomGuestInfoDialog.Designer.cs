namespace UI.Dialogs.Rooms
{
    partial class RoomGuestInfoDialog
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
            lblHeader = new Label();
            lblDateSub = new Label();
            lblResCodeTitle = new Label();
            lblResCodeVal = new Label();
            lblGuestNameTitle = new Label();
            lblGuestNameVal = new Label();
            lblContactTitle = new Label();
            lblContactVal = new Label();
            lblIdTitle = new Label();
            lblIdVal = new Label();
            lblStayDatesTitle = new Label();
            lblStayDatesVal = new Label();
            lblPartyTitle = new Label();
            lblPartyVal = new Label();
            lblRoomDetailTitle = new Label();
            lblRoomDetailVal = new Label();
            lblPaymentTitle = new Label();
            lblPaymentVal = new Label();
            btnClose = new Button();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(btnClose);
            pnlCard.Controls.Add(lblPaymentVal);
            pnlCard.Controls.Add(lblPaymentTitle);
            pnlCard.Controls.Add(lblRoomDetailVal);
            pnlCard.Controls.Add(lblRoomDetailTitle);
            pnlCard.Controls.Add(lblPartyVal);
            pnlCard.Controls.Add(lblPartyTitle);
            pnlCard.Controls.Add(lblStayDatesVal);
            pnlCard.Controls.Add(lblStayDatesTitle);
            pnlCard.Controls.Add(lblIdVal);
            pnlCard.Controls.Add(lblIdTitle);
            pnlCard.Controls.Add(lblContactVal);
            pnlCard.Controls.Add(lblContactTitle);
            pnlCard.Controls.Add(lblGuestNameVal);
            pnlCard.Controls.Add(lblGuestNameTitle);
            pnlCard.Controls.Add(lblResCodeVal);
            pnlCard.Controls.Add(lblResCodeTitle);
            pnlCard.Controls.Add(lblDateSub);
            pnlCard.Controls.Add(lblHeader);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(2, 2);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(636, 446);
            pnlCard.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI Semibold", 14.5F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(15, 23, 42);
            lblHeader.Location = new Point(22, 16);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(320, 33);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Room 101 — Occupied";
            // 
            // lblDateSub
            // 
            lblDateSub.AutoSize = true;
            lblDateSub.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblDateSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblDateSub.Location = new Point(22, 50);
            lblDateSub.Name = "lblDateSub";
            lblDateSub.Size = new Size(165, 21);
            lblDateSub.TabIndex = 1;
            lblDateSub.Text = "Viewing Date: Today";
            // 
            // lblResCodeTitle
            // 
            lblResCodeTitle.AutoSize = true;
            lblResCodeTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblResCodeTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblResCodeTitle.Location = new Point(22, 88);
            lblResCodeTitle.Name = "lblResCodeTitle";
            lblResCodeTitle.Size = new Size(134, 21);
            lblResCodeTitle.TabIndex = 2;
            lblResCodeTitle.Text = "Reservation No.:";
            // 
            // lblResCodeVal
            // 
            lblResCodeVal.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblResCodeVal.ForeColor = Color.FromArgb(0, 120, 215);
            lblResCodeVal.Location = new Point(165, 88);
            lblResCodeVal.Name = "lblResCodeVal";
            lblResCodeVal.Size = new Size(445, 22);
            lblResCodeVal.TabIndex = 3;
            lblResCodeVal.Text = "-";
            // 
            // lblGuestNameTitle
            // 
            lblGuestNameTitle.AutoSize = true;
            lblGuestNameTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblGuestNameTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblGuestNameTitle.Location = new Point(22, 122);
            lblGuestNameTitle.Name = "lblGuestNameTitle";
            lblGuestNameTitle.Size = new Size(105, 21);
            lblGuestNameTitle.TabIndex = 4;
            lblGuestNameTitle.Text = "Guest Name:";
            // 
            // lblGuestNameVal
            // 
            lblGuestNameVal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblGuestNameVal.Location = new Point(165, 121);
            lblGuestNameVal.Name = "lblGuestNameVal";
            lblGuestNameVal.Size = new Size(445, 24);
            lblGuestNameVal.TabIndex = 5;
            lblGuestNameVal.Text = "-";
            // 
            // lblContactTitle
            // 
            lblContactTitle.AutoSize = true;
            lblContactTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblContactTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblContactTitle.Location = new Point(22, 156);
            lblContactTitle.Name = "lblContactTitle";
            lblContactTitle.Size = new Size(118, 21);
            lblContactTitle.TabIndex = 6;
            lblContactTitle.Text = "Mobile / Email:";
            // 
            // lblContactVal
            // 
            lblContactVal.Font = new Font("Segoe UI", 9.5F);
            lblContactVal.Location = new Point(165, 156);
            lblContactVal.Name = "lblContactVal";
            lblContactVal.Size = new Size(445, 22);
            lblContactVal.TabIndex = 7;
            lblContactVal.Text = "-";
            // 
            // lblIdTitle
            // 
            lblIdTitle.AutoSize = true;
            lblIdTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblIdTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblIdTitle.Location = new Point(22, 190);
            lblIdTitle.Name = "lblIdTitle";
            lblIdTitle.Size = new Size(106, 21);
            lblIdTitle.TabIndex = 8;
            lblIdTitle.Text = "Presented ID:";
            // 
            // lblIdVal
            // 
            lblIdVal.Font = new Font("Segoe UI", 9.5F);
            lblIdVal.Location = new Point(165, 190);
            lblIdVal.Name = "lblIdVal";
            lblIdVal.Size = new Size(445, 22);
            lblIdVal.TabIndex = 9;
            lblIdVal.Text = "-";
            // 
            // lblStayDatesTitle
            // 
            lblStayDatesTitle.AutoSize = true;
            lblStayDatesTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblStayDatesTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblStayDatesTitle.Location = new Point(22, 224);
            lblStayDatesTitle.Name = "lblStayDatesTitle";
            lblStayDatesTitle.Size = new Size(92, 21);
            lblStayDatesTitle.TabIndex = 10;
            lblStayDatesTitle.Text = "Stay Dates:";
            // 
            // lblStayDatesVal
            // 
            lblStayDatesVal.Font = new Font("Segoe UI", 9.5F);
            lblStayDatesVal.Location = new Point(165, 224);
            lblStayDatesVal.Name = "lblStayDatesVal";
            lblStayDatesVal.Size = new Size(445, 22);
            lblStayDatesVal.TabIndex = 11;
            lblStayDatesVal.Text = "-";
            // 
            // lblPartyTitle
            // 
            lblPartyTitle.AutoSize = true;
            lblPartyTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPartyTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblPartyTitle.Location = new Point(22, 258);
            lblPartyTitle.Name = "lblPartyTitle";
            lblPartyTitle.Size = new Size(125, 21);
            lblPartyTitle.TabIndex = 12;
            lblPartyTitle.Text = "Guests / Extra:";
            // 
            // lblPartyVal
            // 
            lblPartyVal.Font = new Font("Segoe UI", 9.5F);
            lblPartyVal.Location = new Point(165, 258);
            lblPartyVal.Name = "lblPartyVal";
            lblPartyVal.Size = new Size(445, 22);
            lblPartyVal.TabIndex = 13;
            lblPartyVal.Text = "-";
            // 
            // lblRoomDetailTitle
            // 
            lblRoomDetailTitle.AutoSize = true;
            lblRoomDetailTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblRoomDetailTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblRoomDetailTitle.Location = new Point(22, 292);
            lblRoomDetailTitle.Name = "lblRoomDetailTitle";
            lblRoomDetailTitle.Size = new Size(110, 21);
            lblRoomDetailTitle.TabIndex = 14;
            lblRoomDetailTitle.Text = "Room & Rate:";
            // 
            // lblRoomDetailVal
            // 
            lblRoomDetailVal.Font = new Font("Segoe UI", 9.5F);
            lblRoomDetailVal.Location = new Point(165, 292);
            lblRoomDetailVal.Name = "lblRoomDetailVal";
            lblRoomDetailVal.Size = new Size(445, 22);
            lblRoomDetailVal.TabIndex = 15;
            lblRoomDetailVal.Text = "-";
            // 
            // lblPaymentTitle
            // 
            lblPaymentTitle.AutoSize = true;
            lblPaymentTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPaymentTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblPaymentTitle.Location = new Point(22, 326);
            lblPaymentTitle.Name = "lblPaymentTitle";
            lblPaymentTitle.Size = new Size(134, 21);
            lblPaymentTitle.TabIndex = 16;
            lblPaymentTitle.Text = "Billing Summary:";
            // 
            // lblPaymentVal
            // 
            lblPaymentVal.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPaymentVal.ForeColor = Color.FromArgb(40, 167, 69);
            lblPaymentVal.Location = new Point(165, 326);
            lblPaymentVal.Name = "lblPaymentVal";
            lblPaymentVal.Size = new Size(445, 24);
            lblPaymentVal.TabIndex = 17;
            lblPaymentVal.Text = "-";
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(0, 120, 215);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(430, 380);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(180, 44);
            btnClose.TabIndex = 18;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // RoomGuestInfoDialog
            // 
            AcceptButton = btnClose;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 120, 215);
            ClientSize = new Size(640, 450);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RoomGuestInfoDialog";
            Padding = new Padding(2);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Room Guest Info";
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Label lblHeader;
        private Label lblDateSub;
        private Label lblResCodeTitle;
        private Label lblResCodeVal;
        private Label lblGuestNameTitle;
        private Label lblGuestNameVal;
        private Label lblContactTitle;
        private Label lblContactVal;
        private Label lblIdTitle;
        private Label lblIdVal;
        private Label lblStayDatesTitle;
        private Label lblStayDatesVal;
        private Label lblPartyTitle;
        private Label lblPartyVal;
        private Label lblRoomDetailTitle;
        private Label lblRoomDetailVal;
        private Label lblPaymentTitle;
        private Label lblPaymentVal;
        private Button btnClose;
    }
}

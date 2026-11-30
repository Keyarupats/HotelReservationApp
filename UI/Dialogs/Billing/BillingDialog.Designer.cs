namespace UI.Dialogs.Billing
{
    partial class BillingDialog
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
            lblModeTitle = new Label();
            pnlContext = new Panel();
            lblGuestTitle = new Label();
            lblGuestVal = new Label();
            lblRoomsTitle = new Label();
            lblRoomsVal = new Label();
            lblPartyTitle = new Label();
            lblPartyVal = new Label();
            lblCheckInTitle = new Label();
            lblCheckInVal = new Label();
            lblCheckOutTitle = new Label();
            lblCheckOutVal = new Label();
            pnlRollawayEdit = new Panel();
            lblRollawayEditTitle = new Label();
            nudRollawayCheckIn = new NumericUpDown();
            pnlBreakdown = new Panel();
            lblRoomChargeTitle = new Label();
            lblRoomChargeVal = new Label();
            lblRollawayTitle = new Label();
            lblRollawayVal = new Label();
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
            lblAmountDueTitle = new Label();
            lblAmountDueVal = new Label();
            pnlPayment = new Panel();
            lblPayModeTitle = new Label();
            rdoCash = new RadioButton();
            rdoDigital = new RadioButton();
            lblTendered = new Label();
            txtAmountTendered = new TextBox();
            lblChange = new Label();
            txtChange = new TextBox();
            lblRefNo = new Label();
            txtReferenceNo = new TextBox();
            btnConfirmPayment = new Button();
            btnCancel = new Button();
            pnlContext.SuspendLayout();
            pnlRollawayEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRollawayCheckIn).BeginInit();
            pnlBreakdown.SuspendLayout();
            pnlPayment.SuspendLayout();
            SuspendLayout();
            // 
            // lblModeTitle
            // 
            lblModeTitle.AutoSize = true;
            lblModeTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblModeTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblModeTitle.Location = new Point(22, 16);
            lblModeTitle.Name = "lblModeTitle";
            lblModeTitle.Size = new Size(290, 35);
            lblModeTitle.TabIndex = 0;
            lblModeTitle.Text = "50% Down-Payment Billing";
            // 
            // pnlContext
            // 
            pnlContext.BackColor = Color.FromArgb(248, 250, 252);
            pnlContext.BorderStyle = BorderStyle.FixedSingle;
            pnlContext.Controls.Add(lblCheckOutVal);
            pnlContext.Controls.Add(lblCheckOutTitle);
            pnlContext.Controls.Add(lblCheckInVal);
            pnlContext.Controls.Add(lblCheckInTitle);
            pnlContext.Controls.Add(lblPartyVal);
            pnlContext.Controls.Add(lblPartyTitle);
            pnlContext.Controls.Add(lblRoomsVal);
            pnlContext.Controls.Add(lblRoomsTitle);
            pnlContext.Controls.Add(lblGuestVal);
            pnlContext.Controls.Add(lblGuestTitle);
            pnlContext.Location = new Point(22, 60);
            pnlContext.Name = "pnlContext";
            pnlContext.Size = new Size(576, 134);
            pnlContext.TabIndex = 1;
            // 
            // lblGuestTitle
            // 
            lblGuestTitle.AutoSize = true;
            lblGuestTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGuestTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblGuestTitle.Location = new Point(12, 10);
            lblGuestTitle.Name = "lblGuestTitle";
            lblGuestTitle.Size = new Size(58, 21);
            lblGuestTitle.TabIndex = 0;
            lblGuestTitle.Text = "Guest:";
            // 
            // lblGuestVal
            // 
            lblGuestVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGuestVal.Location = new Point(115, 10);
            lblGuestVal.Name = "lblGuestVal";
            lblGuestVal.Size = new Size(445, 21);
            lblGuestVal.TabIndex = 1;
            lblGuestVal.Text = "-";
            // 
            // lblRoomsTitle
            // 
            lblRoomsTitle.AutoSize = true;
            lblRoomsTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomsTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblRoomsTitle.Location = new Point(12, 34);
            lblRoomsTitle.Name = "lblRoomsTitle";
            lblRoomsTitle.Size = new Size(74, 21);
            lblRoomsTitle.TabIndex = 2;
            lblRoomsTitle.Text = "Room(s):";
            // 
            // lblRoomsVal
            // 
            lblRoomsVal.Font = new Font("Segoe UI", 9.5F);
            lblRoomsVal.Location = new Point(115, 34);
            lblRoomsVal.Name = "lblRoomsVal";
            lblRoomsVal.Size = new Size(445, 21);
            lblRoomsVal.TabIndex = 3;
            lblRoomsVal.Text = "-";
            // 
            // lblPartyTitle
            // 
            lblPartyTitle.AutoSize = true;
            lblPartyTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPartyTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblPartyTitle.Location = new Point(12, 58);
            lblPartyTitle.Name = "lblPartyTitle";
            lblPartyTitle.Size = new Size(66, 21);
            lblPartyTitle.TabIndex = 4;
            lblPartyTitle.Text = "Guests:";
            // 
            // lblPartyVal
            // 
            lblPartyVal.Font = new Font("Segoe UI", 9.5F);
            lblPartyVal.Location = new Point(115, 58);
            lblPartyVal.Name = "lblPartyVal";
            lblPartyVal.Size = new Size(445, 21);
            lblPartyVal.TabIndex = 5;
            lblPartyVal.Text = "-";
            lblPartyVal.UseMnemonic = false;
            // 
            // lblCheckInTitle
            // 
            lblCheckInTitle.AutoSize = true;
            lblCheckInTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckInTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblCheckInTitle.Location = new Point(12, 82);
            lblCheckInTitle.Name = "lblCheckInTitle";
            lblCheckInTitle.Size = new Size(80, 21);
            lblCheckInTitle.TabIndex = 6;
            lblCheckInTitle.Text = "Check-In:";
            // 
            // lblCheckInVal
            // 
            lblCheckInVal.Font = new Font("Segoe UI", 9.5F);
            lblCheckInVal.Location = new Point(115, 82);
            lblCheckInVal.Name = "lblCheckInVal";
            lblCheckInVal.Size = new Size(445, 21);
            lblCheckInVal.TabIndex = 7;
            lblCheckInVal.Text = "-";
            // 
            // lblCheckOutTitle
            // 
            lblCheckOutTitle.AutoSize = true;
            lblCheckOutTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckOutTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblCheckOutTitle.Location = new Point(12, 106);
            lblCheckOutTitle.Name = "lblCheckOutTitle";
            lblCheckOutTitle.Size = new Size(94, 21);
            lblCheckOutTitle.TabIndex = 8;
            lblCheckOutTitle.Text = "Check-Out:";
            // 
            // lblCheckOutVal
            // 
            lblCheckOutVal.Font = new Font("Segoe UI", 9.5F);
            lblCheckOutVal.Location = new Point(115, 106);
            lblCheckOutVal.Name = "lblCheckOutVal";
            lblCheckOutVal.Size = new Size(445, 21);
            lblCheckOutVal.TabIndex = 9;
            lblCheckOutVal.Text = "-";
            // 
            // pnlRollawayEdit
            // 
            pnlRollawayEdit.BackColor = Color.FromArgb(239, 246, 255);
            pnlRollawayEdit.BorderStyle = BorderStyle.FixedSingle;
            pnlRollawayEdit.Controls.Add(nudRollawayCheckIn);
            pnlRollawayEdit.Controls.Add(lblRollawayEditTitle);
            pnlRollawayEdit.Location = new Point(22, 202);
            pnlRollawayEdit.Name = "pnlRollawayEdit";
            pnlRollawayEdit.Size = new Size(576, 44);
            pnlRollawayEdit.TabIndex = 2;
            pnlRollawayEdit.Visible = false;
            // 
            // lblRollawayEditTitle
            // 
            lblRollawayEditTitle.AutoSize = true;
            lblRollawayEditTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRollawayEditTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblRollawayEditTitle.Location = new Point(12, 11);
            lblRollawayEditTitle.Name = "lblRollawayEditTitle";
            lblRollawayEditTitle.Size = new Size(340, 21);
            lblRollawayEditTitle.TabIndex = 0;
            lblRollawayEditTitle.Text = "Add Rollaway Bed(s) at Check-In (+₱800/night):";
            // 
            // nudRollawayCheckIn
            // 
            nudRollawayCheckIn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            nudRollawayCheckIn.Location = new Point(470, 6);
            nudRollawayCheckIn.Name = "nudRollawayCheckIn";
            nudRollawayCheckIn.Size = new Size(90, 30);
            nudRollawayCheckIn.TabIndex = 1;
            nudRollawayCheckIn.ValueChanged += nudRollawayCheckIn_ValueChanged;
            // 
            // pnlBreakdown
            // 
            pnlBreakdown.BackColor = Color.White;
            pnlBreakdown.BorderStyle = BorderStyle.FixedSingle;
            pnlBreakdown.Controls.Add(lblAmountDueVal);
            pnlBreakdown.Controls.Add(lblAmountDueTitle);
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
            pnlBreakdown.Controls.Add(lblRollawayVal);
            pnlBreakdown.Controls.Add(lblRollawayTitle);
            pnlBreakdown.Controls.Add(lblRoomChargeVal);
            pnlBreakdown.Controls.Add(lblRoomChargeTitle);
            pnlBreakdown.Location = new Point(22, 254);
            pnlBreakdown.Name = "pnlBreakdown";
            pnlBreakdown.Size = new Size(576, 210);
            pnlBreakdown.TabIndex = 3;
            // 
            // lblRoomChargeTitle
            // 
            lblRoomChargeTitle.AutoSize = true;
            lblRoomChargeTitle.Font = new Font("Segoe UI", 9.5F);
            lblRoomChargeTitle.Location = new Point(12, 10);
            lblRoomChargeTitle.Name = "lblRoomChargeTitle";
            lblRoomChargeTitle.Size = new Size(106, 21);
            lblRoomChargeTitle.TabIndex = 0;
            lblRoomChargeTitle.Text = "Room Charge:";
            // 
            // lblRoomChargeVal
            // 
            lblRoomChargeVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomChargeVal.Location = new Point(310, 10);
            lblRoomChargeVal.Name = "lblRoomChargeVal";
            lblRoomChargeVal.Size = new Size(250, 21);
            lblRoomChargeVal.TabIndex = 1;
            lblRoomChargeVal.Text = "₱0.00";
            lblRoomChargeVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRollawayTitle
            // 
            lblRollawayTitle.AutoSize = true;
            lblRollawayTitle.Font = new Font("Segoe UI", 9.5F);
            lblRollawayTitle.Location = new Point(12, 34);
            lblRollawayTitle.Name = "lblRollawayTitle";
            lblRollawayTitle.Size = new Size(116, 21);
            lblRollawayTitle.TabIndex = 2;
            lblRollawayTitle.Text = "Rollaway Beds:";
            // 
            // lblRollawayVal
            // 
            lblRollawayVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRollawayVal.Location = new Point(310, 34);
            lblRollawayVal.Name = "lblRollawayVal";
            lblRollawayVal.Size = new Size(250, 21);
            lblRollawayVal.TabIndex = 3;
            lblRollawayVal.Text = "₱0.00";
            lblRollawayVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSubtotalTitle
            // 
            lblSubtotalTitle.AutoSize = true;
            lblSubtotalTitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtotalTitle.Location = new Point(12, 58);
            lblSubtotalTitle.Name = "lblSubtotalTitle";
            lblSubtotalTitle.Size = new Size(73, 21);
            lblSubtotalTitle.TabIndex = 4;
            lblSubtotalTitle.Text = "Subtotal:";
            // 
            // lblSubtotalVal
            // 
            lblSubtotalVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSubtotalVal.Location = new Point(310, 58);
            lblSubtotalVal.Name = "lblSubtotalVal";
            lblSubtotalVal.Size = new Size(250, 21);
            lblSubtotalVal.TabIndex = 5;
            lblSubtotalVal.Text = "₱0.00";
            lblSubtotalVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDiscountTitle
            // 
            lblDiscountTitle.AutoSize = true;
            lblDiscountTitle.Font = new Font("Segoe UI", 9.5F);
            lblDiscountTitle.ForeColor = Color.FromArgb(22, 163, 74);
            lblDiscountTitle.Location = new Point(12, 82);
            lblDiscountTitle.Name = "lblDiscountTitle";
            lblDiscountTitle.Size = new Size(105, 21);
            lblDiscountTitle.TabIndex = 14;
            lblDiscountTitle.Text = "Discount (0%):";
            // 
            // lblDiscountVal
            // 
            lblDiscountVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDiscountVal.ForeColor = Color.FromArgb(22, 163, 74);
            lblDiscountVal.Location = new Point(310, 82);
            lblDiscountVal.Name = "lblDiscountVal";
            lblDiscountVal.Size = new Size(250, 21);
            lblDiscountVal.TabIndex = 15;
            lblDiscountVal.Text = "₱0.00";
            lblDiscountVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVatTitle
            // 
            lblVatTitle.AutoSize = true;
            lblVatTitle.Font = new Font("Segoe UI", 9.5F);
            lblVatTitle.Location = new Point(12, 106);
            lblVatTitle.Name = "lblVatTitle";
            lblVatTitle.Size = new Size(79, 21);
            lblVatTitle.TabIndex = 6;
            lblVatTitle.Text = "VAT (12%):";
            // 
            // lblVatVal
            // 
            lblVatVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblVatVal.Location = new Point(310, 106);
            lblVatVal.Name = "lblVatVal";
            lblVatVal.Size = new Size(250, 21);
            lblVatVal.TabIndex = 7;
            lblVatVal.Text = "₱0.00";
            lblVatVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGrossTitle
            // 
            lblGrossTitle.AutoSize = true;
            lblGrossTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGrossTitle.Location = new Point(12, 130);
            lblGrossTitle.Name = "lblGrossTitle";
            lblGrossTitle.Size = new Size(100, 23);
            lblGrossTitle.TabIndex = 8;
            lblGrossTitle.Text = "Gross Total:";
            // 
            // lblGrossVal
            // 
            lblGrossVal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGrossVal.Location = new Point(310, 130);
            lblGrossVal.Name = "lblGrossVal";
            lblGrossVal.Size = new Size(250, 23);
            lblGrossVal.TabIndex = 9;
            lblGrossVal.Text = "₱0.00";
            lblGrossVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPaidTitle
            // 
            lblPaidTitle.AutoSize = true;
            lblPaidTitle.Font = new Font("Segoe UI", 9.5F);
            lblPaidTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblPaidTitle.Location = new Point(12, 154);
            lblPaidTitle.Name = "lblPaidTitle";
            lblPaidTitle.Size = new Size(105, 21);
            lblPaidTitle.TabIndex = 10;
            lblPaidTitle.Text = "Already Paid:";
            // 
            // lblPaidVal
            // 
            lblPaidVal.Font = new Font("Segoe UI", 9.5F);
            lblPaidVal.ForeColor = Color.FromArgb(71, 85, 105);
            lblPaidVal.Location = new Point(310, 154);
            lblPaidVal.Name = "lblPaidVal";
            lblPaidVal.Size = new Size(250, 21);
            lblPaidVal.TabIndex = 11;
            lblPaidVal.Text = "₱0.00";
            lblPaidVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAmountDueTitle
            // 
            lblAmountDueTitle.AutoSize = true;
            lblAmountDueTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAmountDueTitle.ForeColor = Color.FromArgb(22, 163, 74);
            lblAmountDueTitle.Location = new Point(12, 176);
            lblAmountDueTitle.Name = "lblAmountDueTitle";
            lblAmountDueTitle.Size = new Size(134, 28);
            lblAmountDueTitle.TabIndex = 12;
            lblAmountDueTitle.Text = "Amount Due:";
            // 
            // lblAmountDueVal
            // 
            lblAmountDueVal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblAmountDueVal.ForeColor = Color.FromArgb(22, 163, 74);
            lblAmountDueVal.Location = new Point(310, 174);
            lblAmountDueVal.Name = "lblAmountDueVal";
            lblAmountDueVal.Size = new Size(250, 30);
            lblAmountDueVal.TabIndex = 13;
            lblAmountDueVal.Text = "₱0.00";
            lblAmountDueVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlPayment
            // 
            pnlPayment.BackColor = Color.FromArgb(248, 250, 252);
            pnlPayment.BorderStyle = BorderStyle.FixedSingle;
            pnlPayment.Controls.Add(txtReferenceNo);
            pnlPayment.Controls.Add(lblRefNo);
            pnlPayment.Controls.Add(txtChange);
            pnlPayment.Controls.Add(lblChange);
            pnlPayment.Controls.Add(txtAmountTendered);
            pnlPayment.Controls.Add(lblTendered);
            pnlPayment.Controls.Add(rdoDigital);
            pnlPayment.Controls.Add(rdoCash);
            pnlPayment.Controls.Add(lblPayModeTitle);
            pnlPayment.Location = new Point(22, 472);
            pnlPayment.Name = "pnlPayment";
            pnlPayment.Size = new Size(576, 128);
            pnlPayment.TabIndex = 4;
            // 
            // lblPayModeTitle
            // 
            lblPayModeTitle.AutoSize = true;
            lblPayModeTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPayModeTitle.Location = new Point(12, 12);
            lblPayModeTitle.Name = "lblPayModeTitle";
            lblPayModeTitle.Size = new Size(146, 21);
            lblPayModeTitle.TabIndex = 0;
            lblPayModeTitle.Text = "Mode of Payment:";
            // 
            // rdoCash
            // 
            rdoCash.AutoSize = true;
            rdoCash.Checked = true;
            rdoCash.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            rdoCash.Location = new Point(175, 10);
            rdoCash.Name = "rdoCash";
            rdoCash.Size = new Size(72, 27);
            rdoCash.TabIndex = 1;
            rdoCash.TabStop = true;
            rdoCash.Text = "Cash";
            rdoCash.UseVisualStyleBackColor = true;
            rdoCash.CheckedChanged += PaymentMode_Changed;
            // 
            // rdoDigital
            // 
            rdoDigital.AutoSize = true;
            rdoDigital.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            rdoDigital.Location = new Point(270, 10);
            rdoDigital.Name = "rdoDigital";
            rdoDigital.Size = new Size(216, 27);
            rdoDigital.TabIndex = 2;
            rdoDigital.Text = "Debit / Credit / E-Wallet";
            rdoDigital.UseVisualStyleBackColor = true;
            rdoDigital.CheckedChanged += PaymentMode_Changed;
            // 
            // lblTendered
            // 
            lblTendered.AutoSize = true;
            lblTendered.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTendered.Location = new Point(12, 52);
            lblTendered.Name = "lblTendered";
            lblTendered.Size = new Size(145, 21);
            lblTendered.TabIndex = 3;
            lblTendered.Text = "Amount Tendered:";
            // 
            // txtAmountTendered
            // 
            txtAmountTendered.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtAmountTendered.Location = new Point(12, 76);
            txtAmountTendered.Name = "txtAmountTendered";
            txtAmountTendered.Size = new Size(255, 32);
            txtAmountTendered.TabIndex = 4;
            txtAmountTendered.TextChanged += txtAmountTendered_TextChanged;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblChange.Location = new Point(295, 52);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(70, 21);
            lblChange.TabIndex = 5;
            lblChange.Text = "Change:";
            // 
            // txtChange
            // 
            txtChange.BackColor = Color.FromArgb(241, 245, 249);
            txtChange.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtChange.ForeColor = Color.FromArgb(22, 163, 74);
            txtChange.Location = new Point(295, 76);
            txtChange.Name = "txtChange";
            txtChange.ReadOnly = true;
            txtChange.Size = new Size(265, 32);
            txtChange.TabIndex = 6;
            txtChange.Text = "₱0.00";
            // 
            // lblRefNo
            // 
            lblRefNo.AutoSize = true;
            lblRefNo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRefNo.Location = new Point(12, 52);
            lblRefNo.Name = "lblRefNo";
            lblRefNo.Size = new Size(220, 21);
            lblRefNo.TabIndex = 7;
            lblRefNo.Text = "12-Digit Reference Number:";
            lblRefNo.Visible = false;
            // 
            // txtReferenceNo
            // 
            txtReferenceNo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtReferenceNo.Location = new Point(12, 76);
            txtReferenceNo.MaxLength = 12;
            txtReferenceNo.Name = "txtReferenceNo";
            txtReferenceNo.Size = new Size(548, 32);
            txtReferenceNo.TabIndex = 8;
            txtReferenceNo.Visible = false;
            txtReferenceNo.KeyPress += txtReferenceNo_KeyPress;
            // 
            // btnConfirmPayment
            // 
            btnConfirmPayment.BackColor = Color.FromArgb(22, 163, 74);
            btnConfirmPayment.Cursor = Cursors.Hand;
            btnConfirmPayment.FlatAppearance.BorderSize = 0;
            btnConfirmPayment.FlatStyle = FlatStyle.Flat;
            btnConfirmPayment.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnConfirmPayment.ForeColor = Color.White;
            btnConfirmPayment.Location = new Point(358, 616);
            btnConfirmPayment.Name = "btnConfirmPayment";
            btnConfirmPayment.Size = new Size(240, 48);
            btnConfirmPayment.TabIndex = 5;
            btnConfirmPayment.Text = "Confirm & Pay";
            btnConfirmPayment.UseMnemonic = false;
            btnConfirmPayment.UseVisualStyleBackColor = false;
            btnConfirmPayment.Click += btnConfirmPayment_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
            btnCancel.Location = new Point(198, 616);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(144, 48);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // BillingDialog
            // 
            AcceptButton = btnConfirmPayment;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(620, 682);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirmPayment);
            Controls.Add(pnlPayment);
            Controls.Add(pnlBreakdown);
            Controls.Add(pnlRollawayEdit);
            Controls.Add(pnlContext);
            Controls.Add(lblModeTitle);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BillingDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Billing & Payment";
            pnlContext.ResumeLayout(false);
            pnlContext.PerformLayout();
            pnlRollawayEdit.ResumeLayout(false);
            pnlRollawayEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRollawayCheckIn).EndInit();
            pnlBreakdown.ResumeLayout(false);
            pnlBreakdown.PerformLayout();
            pnlPayment.ResumeLayout(false);
            pnlPayment.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblModeTitle;
        private Panel pnlContext;
        private Label lblGuestTitle;
        private Label lblGuestVal;
        private Label lblRoomsTitle;
        private Label lblRoomsVal;
        private Label lblPartyTitle;
        private Label lblPartyVal;
        private Label lblCheckInTitle;
        private Label lblCheckInVal;
        private Label lblCheckOutTitle;
        private Label lblCheckOutVal;
        private Panel pnlRollawayEdit;
        private Label lblRollawayEditTitle;
        private NumericUpDown nudRollawayCheckIn;
        private Panel pnlBreakdown;
        private Label lblRoomChargeTitle;
        private Label lblRoomChargeVal;
        private Label lblRollawayTitle;
        private Label lblRollawayVal;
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
        private Label lblAmountDueTitle;
        private Label lblAmountDueVal;
        private Panel pnlPayment;
        private Label lblPayModeTitle;
        private RadioButton rdoCash;
        private RadioButton rdoDigital;
        private Label lblTendered;
        private TextBox txtAmountTendered;
        private Label lblChange;
        private TextBox txtChange;
        private Label lblRefNo;
        private TextBox txtReferenceNo;
        private Button btnConfirmPayment;
        private Button btnCancel;
    }
}

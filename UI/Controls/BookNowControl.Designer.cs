namespace UI.Controls
{
    partial class BookNowControl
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
            lblPageTitle = new Label();
            btnBack = new Button();
            pnlLeftGuests = new Panel();
            dgvGuests = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colMobile = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colIdType = new DataGridViewTextBoxColumn();
            colIdNo = new DataGridViewTextBoxColumn();
            colAge = new DataGridViewTextBoxColumn();
            btnAddGuest = new Button();
            txtGuestSearch = new TextBox();
            lblGuestPanelTitle = new Label();
            pnlRightSummary = new Panel();
            btnProceedPayment = new Button();
            pnlAmounts = new Panel();
            lblDownPaymentVal = new Label();
            lblDownPaymentTitle = new Label();
            lblGrossTotalVal = new Label();
            lblGrossTitle = new Label();
            lblVatVal = new Label();
            lblVatTitle = new Label();
            lblDiscountVal = new Label();
            lblDiscountTitle = new Label();
            lblSubtotalVal = new Label();
            lblSubtotalTitle = new Label();
            lblRollawayVal = new Label();
            lblRollawayFeeTitle = new Label();
            lblRoomChargeVal = new Label();
            lblRoomChargeTitle = new Label();
            cmbDiscountType = new ComboBox();
            lblDiscountTypeTitle = new Label();
            nudRollaway = new NumericUpDown();
            lblRollawayTitle = new Label();
            lblPartySummaryVal = new Label();
            lblPartySummaryTitle = new Label();
            lblDatesSummaryVal = new Label();
            lblDatesSummaryTitle = new Label();
            lblRoomsSummaryVal = new Label();
            lblRoomsSummaryTitle = new Label();
            lblSelectedGuestInfo = new Label();
            lblSelectedGuestTitle = new Label();
            lblSummaryHeader = new Label();
            pnlTopBar.SuspendLayout();
            pnlLeftGuests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGuests).BeginInit();
            pnlRightSummary.SuspendLayout();
            pnlAmounts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRollaway).BeginInit();
            SuspendLayout();
            // 
            // pnlTopBar
            // 
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.BorderStyle = BorderStyle.FixedSingle;
            pnlTopBar.Controls.Add(lblPageTitle);
            pnlTopBar.Controls.Add(btnBack);
            pnlTopBar.Location = new Point(20, 14);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(1880, 64);
            pnlTopBar.TabIndex = 0;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPageTitle.Location = new Point(225, 16);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(503, 32);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Complete Booking — Select Guest & Deposit";
            lblPageTitle.UseMnemonic = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(226, 232, 240);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(30, 41, 59);
            btnBack.Location = new Point(16, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(190, 40);
            btnBack.TabIndex = 0;
            btnBack.Text = "← Back to Rooms";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // pnlLeftGuests
            // 
            pnlLeftGuests.BackColor = Color.White;
            pnlLeftGuests.BorderStyle = BorderStyle.FixedSingle;
            pnlLeftGuests.Controls.Add(dgvGuests);
            pnlLeftGuests.Controls.Add(btnAddGuest);
            pnlLeftGuests.Controls.Add(txtGuestSearch);
            pnlLeftGuests.Controls.Add(lblGuestPanelTitle);
            pnlLeftGuests.Location = new Point(20, 83);
            pnlLeftGuests.Name = "pnlLeftGuests";
            pnlLeftGuests.Size = new Size(1180, 774);
            pnlLeftGuests.TabIndex = 1;
            // 
            // dgvGuests
            // 
            dgvGuests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGuests.ColumnHeadersHeight = 29;
            dgvGuests.Columns.AddRange(new DataGridViewColumn[] { colName, colMobile, colEmail, colIdType, colIdNo, colAge });
            dgvGuests.Location = new Point(18, 108);
            dgvGuests.Name = "dgvGuests";
            dgvGuests.RowHeadersWidth = 51;
            dgvGuests.Size = new Size(1142, 646);
            dgvGuests.TabIndex = 3;
            dgvGuests.SelectionChanged += dgvGuests_SelectionChanged;
            // 
            // colName
            // 
            colName.FillWeight = 145F;
            colName.HeaderText = "Full Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            // 
            // colMobile
            // 
            colMobile.HeaderText = "Mobile";
            colMobile.MinimumWidth = 6;
            colMobile.Name = "colMobile";
            // 
            // colEmail
            // 
            colEmail.FillWeight = 135F;
            colEmail.HeaderText = "Email";
            colEmail.MinimumWidth = 6;
            colEmail.Name = "colEmail";
            // 
            // colIdType
            // 
            colIdType.FillWeight = 95F;
            colIdType.HeaderText = "ID Type";
            colIdType.MinimumWidth = 6;
            colIdType.Name = "colIdType";
            // 
            // colIdNo
            // 
            colIdNo.FillWeight = 110F;
            colIdNo.HeaderText = "ID Number";
            colIdNo.MinimumWidth = 6;
            colIdNo.Name = "colIdNo";
            // 
            // colAge
            // 
            colAge.FillWeight = 55F;
            colAge.HeaderText = "Age";
            colAge.MinimumWidth = 6;
            colAge.Name = "colAge";
            // 
            // btnAddGuest
            // 
            btnAddGuest.BackColor = Color.FromArgb(0, 120, 215);
            btnAddGuest.Cursor = Cursors.Hand;
            btnAddGuest.FlatAppearance.BorderSize = 0;
            btnAddGuest.FlatStyle = FlatStyle.Flat;
            btnAddGuest.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnAddGuest.ForeColor = Color.White;
            btnAddGuest.Location = new Point(954, 52);
            btnAddGuest.Name = "btnAddGuest";
            btnAddGuest.Size = new Size(206, 40);
            btnAddGuest.TabIndex = 2;
            btnAddGuest.Text = "Add New Guest";
            btnAddGuest.UseVisualStyleBackColor = false;
            btnAddGuest.Click += btnAddGuest_Click;
            // 
            // txtGuestSearch
            // 
            txtGuestSearch.Font = new Font("Segoe UI", 11F);
            txtGuestSearch.Location = new Point(18, 56);
            txtGuestSearch.Name = "txtGuestSearch";
            txtGuestSearch.PlaceholderText = "Search by Name, Mobile, Email, or ID Number...";
            txtGuestSearch.Size = new Size(920, 32);
            txtGuestSearch.TabIndex = 1;
            txtGuestSearch.TextChanged += txtGuestSearch_TextChanged;
            // 
            // lblGuestPanelTitle
            // 
            lblGuestPanelTitle.AutoSize = true;
            lblGuestPanelTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            lblGuestPanelTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblGuestPanelTitle.Location = new Point(18, 16);
            lblGuestPanelTitle.Name = "lblGuestPanelTitle";
            lblGuestPanelTitle.Size = new Size(222, 30);
            lblGuestPanelTitle.TabIndex = 0;
            lblGuestPanelTitle.Text = "Find Registered Guest";
            // 
            // pnlRightSummary
            // 
            pnlRightSummary.BackColor = Color.FromArgb(241, 245, 249);
            pnlRightSummary.BorderStyle = BorderStyle.FixedSingle;
            pnlRightSummary.Controls.Add(btnProceedPayment);
            pnlRightSummary.Controls.Add(pnlAmounts);
            pnlRightSummary.Controls.Add(cmbDiscountType);
            pnlRightSummary.Controls.Add(lblDiscountTypeTitle);
            pnlRightSummary.Controls.Add(nudRollaway);
            pnlRightSummary.Controls.Add(lblRollawayTitle);
            pnlRightSummary.Controls.Add(lblPartySummaryVal);
            pnlRightSummary.Controls.Add(lblPartySummaryTitle);
            pnlRightSummary.Controls.Add(lblDatesSummaryVal);
            pnlRightSummary.Controls.Add(lblDatesSummaryTitle);
            pnlRightSummary.Controls.Add(lblRoomsSummaryVal);
            pnlRightSummary.Controls.Add(lblRoomsSummaryTitle);
            pnlRightSummary.Controls.Add(lblSelectedGuestInfo);
            pnlRightSummary.Controls.Add(lblSelectedGuestTitle);
            pnlRightSummary.Controls.Add(lblSummaryHeader);
            pnlRightSummary.Location = new Point(1218, 83);
            pnlRightSummary.Name = "pnlRightSummary";
            pnlRightSummary.Size = new Size(682, 774);
            pnlRightSummary.TabIndex = 2;
            // 
            // btnProceedPayment
            // 
            btnProceedPayment.BackColor = Color.FromArgb(148, 163, 184);
            btnProceedPayment.Cursor = Cursors.Hand;
            btnProceedPayment.Enabled = false;
            btnProceedPayment.FlatAppearance.BorderSize = 0;
            btnProceedPayment.FlatStyle = FlatStyle.Flat;
            btnProceedPayment.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnProceedPayment.ForeColor = Color.White;
            btnProceedPayment.Location = new Point(20, 699);
            btnProceedPayment.Name = "btnProceedPayment";
            btnProceedPayment.Size = new Size(640, 56);
            btnProceedPayment.TabIndex = 12;
            btnProceedPayment.Text = "Pay 50% Deposit & Confirm →";
            btnProceedPayment.UseMnemonic = false;
            btnProceedPayment.UseVisualStyleBackColor = false;
            btnProceedPayment.Click += btnProceedPayment_Click;
            // 
            // pnlAmounts
            // 
            pnlAmounts.BackColor = Color.FromArgb(248, 250, 252);
            pnlAmounts.BorderStyle = BorderStyle.FixedSingle;
            pnlAmounts.Controls.Add(lblDownPaymentVal);
            pnlAmounts.Controls.Add(lblDownPaymentTitle);
            pnlAmounts.Controls.Add(lblGrossTotalVal);
            pnlAmounts.Controls.Add(lblGrossTitle);
            pnlAmounts.Controls.Add(lblVatVal);
            pnlAmounts.Controls.Add(lblVatTitle);
            pnlAmounts.Controls.Add(lblDiscountVal);
            pnlAmounts.Controls.Add(lblDiscountTitle);
            pnlAmounts.Controls.Add(lblSubtotalVal);
            pnlAmounts.Controls.Add(lblSubtotalTitle);
            pnlAmounts.Controls.Add(lblRollawayVal);
            pnlAmounts.Controls.Add(lblRollawayFeeTitle);
            pnlAmounts.Controls.Add(lblRoomChargeVal);
            pnlAmounts.Controls.Add(lblRoomChargeTitle);
            pnlAmounts.Location = new Point(20, 397);
            pnlAmounts.Name = "pnlAmounts";
            pnlAmounts.Size = new Size(640, 296);
            pnlAmounts.TabIndex = 11;
            // 
            // lblDownPaymentVal
            // 
            lblDownPaymentVal.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblDownPaymentVal.ForeColor = Color.FromArgb(40, 167, 69);
            lblDownPaymentVal.Location = new Point(360, 228);
            lblDownPaymentVal.Name = "lblDownPaymentVal";
            lblDownPaymentVal.Size = new Size(260, 35);
            lblDownPaymentVal.TabIndex = 11;
            lblDownPaymentVal.Text = "₱0.00";
            lblDownPaymentVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDownPaymentTitle
            // 
            lblDownPaymentTitle.AutoSize = true;
            lblDownPaymentTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblDownPaymentTitle.ForeColor = Color.FromArgb(40, 167, 69);
            lblDownPaymentTitle.Location = new Point(16, 232);
            lblDownPaymentTitle.Name = "lblDownPaymentTitle";
            lblDownPaymentTitle.Size = new Size(267, 30);
            lblDownPaymentTitle.TabIndex = 10;
            lblDownPaymentTitle.Text = "50% Down-Payment Due:";
            // 
            // lblGrossTotalVal
            // 
            lblGrossTotalVal.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            lblGrossTotalVal.Location = new Point(360, 182);
            lblGrossTotalVal.Name = "lblGrossTotalVal";
            lblGrossTotalVal.Size = new Size(260, 26);
            lblGrossTotalVal.TabIndex = 9;
            lblGrossTotalVal.Text = "₱0.00";
            lblGrossTotalVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGrossTitle
            // 
            lblGrossTitle.AutoSize = true;
            lblGrossTitle.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            lblGrossTitle.Location = new Point(16, 182);
            lblGrossTitle.Name = "lblGrossTitle";
            lblGrossTitle.Size = new Size(117, 28);
            lblGrossTitle.TabIndex = 8;
            lblGrossTitle.Text = "Gross Total:";
            // 
            // lblVatVal
            // 
            lblVatVal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblVatVal.Location = new Point(360, 142);
            lblVatVal.Name = "lblVatVal";
            lblVatVal.Size = new Size(260, 25);
            lblVatVal.TabIndex = 7;
            lblVatVal.Text = "₱0.00";
            lblVatVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVatTitle
            // 
            lblVatTitle.AutoSize = true;
            lblVatTitle.Font = new Font("Segoe UI", 10.5F);
            lblVatTitle.Location = new Point(16, 142);
            lblVatTitle.Name = "lblVatTitle";
            lblVatTitle.Size = new Size(96, 25);
            lblVatTitle.TabIndex = 6;
            lblVatTitle.Text = "VAT (12%):";
            // 
            // lblDiscountVal
            // 
            lblDiscountVal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblDiscountVal.ForeColor = Color.FromArgb(22, 163, 74);
            lblDiscountVal.Location = new Point(360, 110);
            lblDiscountVal.Name = "lblDiscountVal";
            lblDiscountVal.Size = new Size(260, 25);
            lblDiscountVal.TabIndex = 13;
            lblDiscountVal.Text = "₱0.00";
            lblDiscountVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDiscountTitle
            // 
            lblDiscountTitle.AutoSize = true;
            lblDiscountTitle.Font = new Font("Segoe UI", 10.5F);
            lblDiscountTitle.ForeColor = Color.FromArgb(22, 163, 74);
            lblDiscountTitle.Location = new Point(16, 110);
            lblDiscountTitle.Name = "lblDiscountTitle";
            lblDiscountTitle.Size = new Size(126, 25);
            lblDiscountTitle.TabIndex = 12;
            lblDiscountTitle.Text = "Discount (0%):";
            // 
            // lblSubtotalVal
            // 
            lblSubtotalVal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblSubtotalVal.Location = new Point(360, 78);
            lblSubtotalVal.Name = "lblSubtotalVal";
            lblSubtotalVal.Size = new Size(260, 25);
            lblSubtotalVal.TabIndex = 5;
            lblSubtotalVal.Text = "₱0.00";
            lblSubtotalVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSubtotalTitle
            // 
            lblSubtotalTitle.AutoSize = true;
            lblSubtotalTitle.Font = new Font("Segoe UI", 10.5F);
            lblSubtotalTitle.Location = new Point(16, 78);
            lblSubtotalTitle.Name = "lblSubtotalTitle";
            lblSubtotalTitle.Size = new Size(83, 25);
            lblSubtotalTitle.TabIndex = 4;
            lblSubtotalTitle.Text = "Subtotal:";
            // 
            // lblRollawayVal
            // 
            lblRollawayVal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblRollawayVal.Location = new Point(360, 46);
            lblRollawayVal.Name = "lblRollawayVal";
            lblRollawayVal.Size = new Size(260, 25);
            lblRollawayVal.TabIndex = 3;
            lblRollawayVal.Text = "₱0.00";
            lblRollawayVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRollawayFeeTitle
            // 
            lblRollawayFeeTitle.AutoSize = true;
            lblRollawayFeeTitle.Font = new Font("Segoe UI", 10.5F);
            lblRollawayFeeTitle.Location = new Point(16, 46);
            lblRollawayFeeTitle.Name = "lblRollawayFeeTitle";
            lblRollawayFeeTitle.Size = new Size(128, 25);
            lblRollawayFeeTitle.TabIndex = 2;
            lblRollawayFeeTitle.Text = "Rollaway Beds:";
            // 
            // lblRoomChargeVal
            // 
            lblRoomChargeVal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblRoomChargeVal.Location = new Point(360, 14);
            lblRoomChargeVal.Name = "lblRoomChargeVal";
            lblRoomChargeVal.Size = new Size(260, 25);
            lblRoomChargeVal.TabIndex = 1;
            lblRoomChargeVal.Text = "₱0.00";
            lblRoomChargeVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRoomChargeTitle
            // 
            lblRoomChargeTitle.AutoSize = true;
            lblRoomChargeTitle.Font = new Font("Segoe UI", 10.5F);
            lblRoomChargeTitle.Location = new Point(16, 14);
            lblRoomChargeTitle.Name = "lblRoomChargeTitle";
            lblRoomChargeTitle.Size = new Size(125, 25);
            lblRoomChargeTitle.TabIndex = 0;
            lblRoomChargeTitle.Text = "Room Charge:";
            // 
            // cmbDiscountType
            // 
            cmbDiscountType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiscountType.Enabled = false;
            cmbDiscountType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            cmbDiscountType.FormattingEnabled = true;
            cmbDiscountType.Items.AddRange(new object[] { "Regular (0%)", "Senior Citizen / PWD (20% VAT-Exempt)" });
            cmbDiscountType.Location = new Point(350, 355);
            cmbDiscountType.Name = "cmbDiscountType";
            cmbDiscountType.Size = new Size(310, 31);
            cmbDiscountType.TabIndex = 14;
            cmbDiscountType.SelectedIndexChanged += cmbDiscountType_SelectedIndexChanged;
            // 
            // lblDiscountTypeTitle
            // 
            lblDiscountTypeTitle.AutoSize = true;
            lblDiscountTypeTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblDiscountTypeTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblDiscountTypeTitle.Location = new Point(20, 359);
            lblDiscountTypeTitle.Name = "lblDiscountTypeTitle";
            lblDiscountTypeTitle.Size = new Size(122, 23);
            lblDiscountTypeTitle.TabIndex = 13;
            lblDiscountTypeTitle.Text = "Discount Type:";
            // 
            // nudRollaway
            // 
            nudRollaway.Enabled = false;
            nudRollaway.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            nudRollaway.Location = new Point(550, 314);
            nudRollaway.Name = "nudRollaway";
            nudRollaway.Size = new Size(110, 32);
            nudRollaway.TabIndex = 10;
            nudRollaway.ValueChanged += nudRollaway_ValueChanged;
            // 
            // lblRollawayTitle
            // 
            lblRollawayTitle.AutoSize = true;
            lblRollawayTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblRollawayTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRollawayTitle.Location = new Point(20, 319);
            lblRollawayTitle.Name = "lblRollawayTitle";
            lblRollawayTitle.Size = new Size(342, 23);
            lblRollawayTitle.TabIndex = 9;
            lblRollawayTitle.Text = "Extra Rollaway Beds (₱800.00 / night each):";
            // 
            // lblPartySummaryVal
            // 
            lblPartySummaryVal.Font = new Font("Segoe UI", 10F);
            lblPartySummaryVal.Location = new Point(20, 275);
            lblPartySummaryVal.Name = "lblPartySummaryVal";
            lblPartySummaryVal.Size = new Size(640, 24);
            lblPartySummaryVal.TabIndex = 8;
            lblPartySummaryVal.Text = "-";
            lblPartySummaryVal.UseMnemonic = false;
            // 
            // lblPartySummaryTitle
            // 
            lblPartySummaryTitle.AutoSize = true;
            lblPartySummaryTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPartySummaryTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblPartySummaryTitle.Location = new Point(20, 251);
            lblPartySummaryTitle.Name = "lblPartySummaryTitle";
            lblPartySummaryTitle.Size = new Size(63, 21);
            lblPartySummaryTitle.TabIndex = 7;
            lblPartySummaryTitle.Text = "Guests:";
            // 
            // lblDatesSummaryVal
            // 
            lblDatesSummaryVal.Font = new Font("Segoe UI", 10F);
            lblDatesSummaryVal.Location = new Point(20, 217);
            lblDatesSummaryVal.Name = "lblDatesSummaryVal";
            lblDatesSummaryVal.Size = new Size(640, 24);
            lblDatesSummaryVal.TabIndex = 6;
            lblDatesSummaryVal.Text = "-";
            // 
            // lblDatesSummaryTitle
            // 
            lblDatesSummaryTitle.AutoSize = true;
            lblDatesSummaryTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDatesSummaryTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblDatesSummaryTitle.Location = new Point(20, 193);
            lblDatesSummaryTitle.Name = "lblDatesSummaryTitle";
            lblDatesSummaryTitle.Size = new Size(90, 21);
            lblDatesSummaryTitle.TabIndex = 5;
            lblDatesSummaryTitle.Text = "Stay Dates:";
            // 
            // lblRoomsSummaryVal
            // 
            lblRoomsSummaryVal.Font = new Font("Segoe UI", 10F);
            lblRoomsSummaryVal.Location = new Point(20, 147);
            lblRoomsSummaryVal.Name = "lblRoomsSummaryVal";
            lblRoomsSummaryVal.Size = new Size(640, 38);
            lblRoomsSummaryVal.TabIndex = 4;
            lblRoomsSummaryVal.Text = "-";
            // 
            // lblRoomsSummaryTitle
            // 
            lblRoomsSummaryTitle.AutoSize = true;
            lblRoomsSummaryTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblRoomsSummaryTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblRoomsSummaryTitle.Location = new Point(20, 123);
            lblRoomsSummaryTitle.Name = "lblRoomsSummaryTitle";
            lblRoomsSummaryTitle.Size = new Size(143, 21);
            lblRoomsSummaryTitle.TabIndex = 3;
            lblRoomsSummaryTitle.Text = "Selected Room(s):";
            // 
            // lblSelectedGuestInfo
            // 
            lblSelectedGuestInfo.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblSelectedGuestInfo.ForeColor = Color.FromArgb(100, 116, 139);
            lblSelectedGuestInfo.Location = new Point(20, 71);
            lblSelectedGuestInfo.Name = "lblSelectedGuestInfo";
            lblSelectedGuestInfo.Size = new Size(640, 42);
            lblSelectedGuestInfo.TabIndex = 2;
            lblSelectedGuestInfo.Text = "Select a guest on the left or register a new guest.";
            // 
            // lblSelectedGuestTitle
            // 
            lblSelectedGuestTitle.AutoSize = true;
            lblSelectedGuestTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblSelectedGuestTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblSelectedGuestTitle.Location = new Point(20, 47);
            lblSelectedGuestTitle.Name = "lblSelectedGuestTitle";
            lblSelectedGuestTitle.Size = new Size(124, 21);
            lblSelectedGuestTitle.TabIndex = 1;
            lblSelectedGuestTitle.Text = "Selected Guest:";
            // 
            // lblSummaryHeader
            // 
            lblSummaryHeader.BackColor = Color.FromArgb(248, 250, 252);
            lblSummaryHeader.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            lblSummaryHeader.ForeColor = Color.FromArgb(15, 23, 42);
            lblSummaryHeader.Location = new Point(0, 0);
            lblSummaryHeader.Name = "lblSummaryHeader";
            lblSummaryHeader.Padding = new Padding(16, 0, 0, 0);
            lblSummaryHeader.Size = new Size(680, 48);
            lblSummaryHeader.TabIndex = 0;
            lblSummaryHeader.Text = "Booking & Deposit Summary";
            lblSummaryHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblSummaryHeader.UseMnemonic = false;
            // 
            // BookNowControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(pnlRightSummary);
            Controls.Add(pnlLeftGuests);
            Controls.Add(pnlTopBar);
            Name = "BookNowControl";
            Size = new Size(1920, 881);
            Load += BookNowControl_Load;
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            pnlLeftGuests.ResumeLayout(false);
            pnlLeftGuests.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGuests).EndInit();
            pnlRightSummary.ResumeLayout(false);
            pnlRightSummary.PerformLayout();
            pnlAmounts.ResumeLayout(false);
            pnlAmounts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRollaway).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopBar;
        private Button btnBack;
        private Label lblPageTitle;
        private Panel pnlLeftGuests;
        private Label lblGuestPanelTitle;
        private TextBox txtGuestSearch;
        private Button btnAddGuest;
        private DataGridView dgvGuests;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colMobile;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colIdType;
        private DataGridViewTextBoxColumn colIdNo;
        private DataGridViewTextBoxColumn colAge;
        private Panel pnlRightSummary;
        private Label lblSummaryHeader;
        private Label lblSelectedGuestTitle;
        private Label lblSelectedGuestInfo;
        private Label lblRoomsSummaryTitle;
        private Label lblRoomsSummaryVal;
        private Label lblDatesSummaryTitle;
        private Label lblDatesSummaryVal;
        private Label lblPartySummaryTitle;
        private Label lblPartySummaryVal;
        private Label lblRollawayTitle;
        private NumericUpDown nudRollaway;
        private Label lblDiscountTypeTitle;
        private ComboBox cmbDiscountType;
        private Panel pnlAmounts;
        private Label lblRoomChargeTitle;
        private Label lblRoomChargeVal;
        private Label lblRollawayFeeTitle;
        private Label lblRollawayVal;
        private Label lblSubtotalTitle;
        private Label lblSubtotalVal;
        private Label lblDiscountTitle;
        private Label lblDiscountVal;
        private Label lblVatTitle;
        private Label lblVatVal;
        private Label lblGrossTitle;
        private Label lblGrossTotalVal;
        private Label lblDownPaymentTitle;
        private Label lblDownPaymentVal;
        private Button btnProceedPayment;
    }
}

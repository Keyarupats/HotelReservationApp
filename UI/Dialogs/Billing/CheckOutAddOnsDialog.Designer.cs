namespace UI.Dialogs.Billing
{
    partial class CheckOutAddOnsDialog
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
            lblTitle = new Label();
            pnlContext = new Panel();
            lblGuestTitle = new Label();
            lblGuestVal = new Label();
            lblRoomsTitle = new Label();
            lblRoomsVal = new Label();
            lblCheckInTitle = new Label();
            lblCheckInVal = new Label();
            lblCheckOutTitle = new Label();
            lblCheckOutVal = new Label();
            lblFoodHeader = new Label();
            cmbMenu = new ComboBox();
            nudFoodQty = new NumericUpDown();
            btnAddFood = new Button();
            btnRemoveFood = new Button();
            dgvFoodOrders = new DataGridView();
            colFoodItem = new DataGridViewTextBoxColumn();
            colFoodQty = new DataGridViewTextBoxColumn();
            colFoodPrice = new DataGridViewTextBoxColumn();
            colFoodTotal = new DataGridViewTextBoxColumn();
            lblTowelsTitle = new Label();
            nudTowels = new NumericUpDown();
            lblOverstayTitle = new Label();
            nudOverstay = new NumericUpDown();
            lblOverstayRateNote = new Label();
            lblDamageDescTitle = new Label();
            txtDamageDesc = new TextBox();
            lblDamageAmtTitle = new Label();
            txtDamageAmount = new TextBox();
            pnlTotals = new Panel();
            lblFoodTotalTitle = new Label();
            lblFoodTotalVal = new Label();
            lblTowelTotalTitle = new Label();
            lblTowelTotalVal = new Label();
            lblOverstayTotalTitle = new Label();
            lblOverstayTotalVal = new Label();
            lblDamageTotalTitle = new Label();
            lblDamageTotalVal = new Label();
            lblAddOnsTitle = new Label();
            lblAddOnsTotalVal = new Label();
            pnlPayment = new Panel();
            lblPayTitle = new Label();
            rdoCash = new RadioButton();
            rdoDigital = new RadioButton();
            lblTendered = new Label();
            txtAmountTendered = new TextBox();
            lblChange = new Label();
            txtChange = new TextBox();
            lblRefNo = new Label();
            txtReferenceNo = new TextBox();
            lblNoChargesNote = new Label();
            btnConfirmCheckOut = new Button();
            btnCancel = new Button();
            pnlCard.SuspendLayout();
            pnlContext.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudFoodQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvFoodOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTowels).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudOverstay).BeginInit();
            pnlTotals.SuspendLayout();
            pnlPayment.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(btnCancel);
            pnlCard.Controls.Add(btnConfirmCheckOut);
            pnlCard.Controls.Add(pnlPayment);
            pnlCard.Controls.Add(pnlTotals);
            pnlCard.Controls.Add(txtDamageAmount);
            pnlCard.Controls.Add(lblDamageAmtTitle);
            pnlCard.Controls.Add(txtDamageDesc);
            pnlCard.Controls.Add(lblDamageDescTitle);
            pnlCard.Controls.Add(lblOverstayRateNote);
            pnlCard.Controls.Add(nudOverstay);
            pnlCard.Controls.Add(lblOverstayTitle);
            pnlCard.Controls.Add(nudTowels);
            pnlCard.Controls.Add(lblTowelsTitle);
            pnlCard.Controls.Add(dgvFoodOrders);
            pnlCard.Controls.Add(btnRemoveFood);
            pnlCard.Controls.Add(btnAddFood);
            pnlCard.Controls.Add(nudFoodQty);
            pnlCard.Controls.Add(cmbMenu);
            pnlCard.Controls.Add(lblFoodHeader);
            pnlCard.Controls.Add(pnlContext);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(2, 2);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(916, 756);
            pnlCard.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(22, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(375, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Check-Out & Add-Ons (0% VAT)";
            lblTitle.UseMnemonic = false;
            // 
            // pnlContext
            // 
            pnlContext.BackColor = Color.FromArgb(248, 250, 252);
            pnlContext.BorderStyle = BorderStyle.FixedSingle;
            pnlContext.Controls.Add(lblCheckOutVal);
            pnlContext.Controls.Add(lblCheckOutTitle);
            pnlContext.Controls.Add(lblCheckInVal);
            pnlContext.Controls.Add(lblCheckInTitle);
            pnlContext.Controls.Add(lblRoomsVal);
            pnlContext.Controls.Add(lblRoomsTitle);
            pnlContext.Controls.Add(lblGuestVal);
            pnlContext.Controls.Add(lblGuestTitle);
            pnlContext.Location = new Point(22, 56);
            pnlContext.Name = "pnlContext";
            pnlContext.Size = new Size(872, 66);
            pnlContext.TabIndex = 1;
            // 
            // lblGuestTitle
            // 
            lblGuestTitle.AutoSize = true;
            lblGuestTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblGuestTitle.Location = new Point(12, 8);
            lblGuestTitle.Name = "lblGuestTitle";
            lblGuestTitle.Size = new Size(58, 21);
            lblGuestTitle.TabIndex = 0;
            lblGuestTitle.Text = "Guest:";
            // 
            // lblGuestVal
            // 
            lblGuestVal.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblGuestVal.Location = new Point(82, 8);
            lblGuestVal.Name = "lblGuestVal";
            lblGuestVal.Size = new Size(345, 21);
            lblGuestVal.TabIndex = 1;
            lblGuestVal.Text = "-";
            // 
            // lblRoomsTitle
            // 
            lblRoomsTitle.AutoSize = true;
            lblRoomsTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblRoomsTitle.Location = new Point(12, 34);
            lblRoomsTitle.Name = "lblRoomsTitle";
            lblRoomsTitle.Size = new Size(74, 21);
            lblRoomsTitle.TabIndex = 2;
            lblRoomsTitle.Text = "Room(s):";
            // 
            // lblRoomsVal
            // 
            lblRoomsVal.Font = new Font("Segoe UI", 9.5F);
            lblRoomsVal.Location = new Point(92, 34);
            lblRoomsVal.Name = "lblRoomsVal";
            lblRoomsVal.Size = new Size(335, 21);
            lblRoomsVal.TabIndex = 3;
            lblRoomsVal.Text = "-";
            // 
            // lblCheckInTitle
            // 
            lblCheckInTitle.AutoSize = true;
            lblCheckInTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblCheckInTitle.Location = new Point(450, 8);
            lblCheckInTitle.Name = "lblCheckInTitle";
            lblCheckInTitle.Size = new Size(80, 21);
            lblCheckInTitle.TabIndex = 4;
            lblCheckInTitle.Text = "Check-In:";
            // 
            // lblCheckInVal
            // 
            lblCheckInVal.Font = new Font("Segoe UI", 9.5F);
            lblCheckInVal.Location = new Point(545, 8);
            lblCheckInVal.Name = "lblCheckInVal";
            lblCheckInVal.Size = new Size(310, 21);
            lblCheckInVal.TabIndex = 5;
            lblCheckInVal.Text = "-";
            // 
            // lblCheckOutTitle
            // 
            lblCheckOutTitle.AutoSize = true;
            lblCheckOutTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblCheckOutTitle.Location = new Point(450, 34);
            lblCheckOutTitle.Name = "lblCheckOutTitle";
            lblCheckOutTitle.Size = new Size(94, 21);
            lblCheckOutTitle.TabIndex = 6;
            lblCheckOutTitle.Text = "Check-Out:";
            // 
            // lblCheckOutVal
            // 
            lblCheckOutVal.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblCheckOutVal.ForeColor = Color.FromArgb(0, 120, 215);
            lblCheckOutVal.Location = new Point(545, 34);
            lblCheckOutVal.Name = "lblCheckOutVal";
            lblCheckOutVal.Size = new Size(310, 21);
            lblCheckOutVal.TabIndex = 7;
            lblCheckOutVal.Text = "Today";
            // 
            // lblFoodHeader
            // 
            lblFoodHeader.AutoSize = true;
            lblFoodHeader.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblFoodHeader.Location = new Point(22, 134);
            lblFoodHeader.Name = "lblFoodHeader";
            lblFoodHeader.Size = new Size(125, 24);
            lblFoodHeader.TabIndex = 2;
            lblFoodHeader.Text = "Food Orders";
            // 
            // cmbMenu
            // 
            cmbMenu.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMenu.Font = new Font("Segoe UI", 10F);
            cmbMenu.FormattingEnabled = true;
            cmbMenu.Location = new Point(22, 162);
            cmbMenu.Name = "cmbMenu";
            cmbMenu.Size = new Size(245, 31);
            cmbMenu.TabIndex = 3;
            // 
            // nudFoodQty
            // 
            nudFoodQty.Font = new Font("Segoe UI", 10F);
            nudFoodQty.Location = new Point(276, 162);
            nudFoodQty.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudFoodQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudFoodQty.Name = "nudFoodQty";
            nudFoodQty.Size = new Size(64, 30);
            nudFoodQty.TabIndex = 4;
            nudFoodQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddFood
            // 
            btnAddFood.BackColor = Color.FromArgb(0, 120, 215);
            btnAddFood.Cursor = Cursors.Hand;
            btnAddFood.FlatAppearance.BorderSize = 0;
            btnAddFood.FlatStyle = FlatStyle.Flat;
            btnAddFood.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnAddFood.ForeColor = Color.White;
            btnAddFood.Location = new Point(348, 161);
            btnAddFood.Name = "btnAddFood";
            btnAddFood.Size = new Size(76, 32);
            btnAddFood.TabIndex = 5;
            btnAddFood.Text = "+ Add";
            btnAddFood.UseVisualStyleBackColor = false;
            btnAddFood.Click += btnAddFood_Click;
            // 
            // btnRemoveFood
            // 
            btnRemoveFood.BackColor = Color.FromArgb(220, 53, 69);
            btnRemoveFood.Cursor = Cursors.Hand;
            btnRemoveFood.FlatAppearance.BorderSize = 0;
            btnRemoveFood.FlatStyle = FlatStyle.Flat;
            btnRemoveFood.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnRemoveFood.ForeColor = Color.White;
            btnRemoveFood.Location = new Point(430, 161);
            btnRemoveFood.Name = "btnRemoveFood";
            btnRemoveFood.Size = new Size(80, 32);
            btnRemoveFood.TabIndex = 6;
            btnRemoveFood.Text = "Remove";
            btnRemoveFood.UseVisualStyleBackColor = false;
            btnRemoveFood.Click += btnRemoveFood_Click;
            // 
            // dgvFoodOrders
            // 
            dgvFoodOrders.AllowUserToAddRows = false;
            dgvFoodOrders.AllowUserToDeleteRows = false;
            dgvFoodOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFoodOrders.BackgroundColor = Color.FromArgb(248, 250, 252);
            dgvFoodOrders.ColumnHeadersHeight = 32;
            dgvFoodOrders.Columns.AddRange(new DataGridViewColumn[] { colFoodItem, colFoodQty, colFoodPrice, colFoodTotal });
            dgvFoodOrders.Location = new Point(22, 202);
            dgvFoodOrders.MultiSelect = false;
            dgvFoodOrders.Name = "dgvFoodOrders";
            dgvFoodOrders.ReadOnly = true;
            dgvFoodOrders.RowHeadersVisible = false;
            dgvFoodOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFoodOrders.Size = new Size(488, 178);
            dgvFoodOrders.TabIndex = 7;
            // 
            // colFoodItem
            // 
            colFoodItem.HeaderText = "Item";
            colFoodItem.Name = "colFoodItem";
            colFoodItem.FillWeight = 130F;
            // 
            // colFoodQty
            // 
            colFoodQty.HeaderText = "Qty";
            colFoodQty.Name = "colFoodQty";
            colFoodQty.FillWeight = 50F;
            // 
            // colFoodPrice
            // 
            colFoodPrice.HeaderText = "Price";
            colFoodPrice.Name = "colFoodPrice";
            colFoodPrice.FillWeight = 75F;
            // 
            // colFoodTotal
            // 
            colFoodTotal.HeaderText = "Total";
            colFoodTotal.Name = "colFoodTotal";
            colFoodTotal.FillWeight = 85F;
            // 
            // lblTowelsTitle
            // 
            lblTowelsTitle.AutoSize = true;
            lblTowelsTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTowelsTitle.Location = new Point(22, 396);
            lblTowelsTitle.Name = "lblTowelsTitle";
            lblTowelsTitle.Size = new Size(195, 21);
            lblTowelsTitle.TabIndex = 8;
            lblTowelsTitle.Text = "Extra Towel(s) (₱200.00/pc):";
            // 
            // nudTowels
            // 
            nudTowels.Font = new Font("Segoe UI", 10.5F);
            nudTowels.Location = new Point(22, 422);
            nudTowels.Name = "nudTowels";
            nudTowels.Size = new Size(140, 31);
            nudTowels.TabIndex = 9;
            nudTowels.ValueChanged += AddOnInput_Changed;
            // 
            // lblOverstayTitle
            // 
            lblOverstayTitle.AutoSize = true;
            lblOverstayTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblOverstayTitle.Location = new Point(225, 396);
            lblOverstayTitle.Name = "lblOverstayTitle";
            lblOverstayTitle.Size = new Size(185, 21);
            lblOverstayTitle.TabIndex = 10;
            lblOverstayTitle.Text = "Overstay (30-Min Intervals):";
            // 
            // nudOverstay
            // 
            nudOverstay.Font = new Font("Segoe UI", 10.5F);
            nudOverstay.Location = new Point(225, 422);
            nudOverstay.Name = "nudOverstay";
            nudOverstay.Size = new Size(110, 31);
            nudOverstay.TabIndex = 11;
            nudOverstay.ValueChanged += AddOnInput_Changed;
            // 
            // lblOverstayRateNote
            // 
            lblOverstayRateNote.AutoSize = true;
            lblOverstayRateNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblOverstayRateNote.ForeColor = Color.FromArgb(100, 116, 139);
            lblOverstayRateNote.Location = new Point(342, 428);
            lblOverstayRateNote.Name = "lblOverstayRateNote";
            lblOverstayRateNote.Size = new Size(145, 20);
            lblOverstayRateNote.TabIndex = 12;
            lblOverstayRateNote.Text = "(₱0.00 per 30 mins)";
            // 
            // lblDamageDescTitle
            // 
            lblDamageDescTitle.AutoSize = true;
            lblDamageDescTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDamageDescTitle.Location = new Point(22, 468);
            lblDamageDescTitle.Name = "lblDamageDescTitle";
            lblDamageDescTitle.Size = new Size(210, 21);
            lblDamageDescTitle.TabIndex = 13;
            lblDamageDescTitle.Text = "Item Damage Description:";
            // 
            // txtDamageDesc
            // 
            txtDamageDesc.Font = new Font("Segoe UI", 10F);
            txtDamageDesc.Location = new Point(22, 494);
            txtDamageDesc.Multiline = true;
            txtDamageDesc.Name = "txtDamageDesc";
            txtDamageDesc.Size = new Size(320, 62);
            txtDamageDesc.TabIndex = 14;
            // 
            // lblDamageAmtTitle
            // 
            lblDamageAmtTitle.AutoSize = true;
            lblDamageAmtTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDamageAmtTitle.Location = new Point(356, 468);
            lblDamageAmtTitle.Name = "lblDamageAmtTitle";
            lblDamageAmtTitle.Size = new Size(155, 21);
            lblDamageAmtTitle.TabIndex = 15;
            lblDamageAmtTitle.Text = "Estimated Cost (₱):";
            // 
            // txtDamageAmount
            // 
            txtDamageAmount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtDamageAmount.Location = new Point(356, 494);
            txtDamageAmount.Name = "txtDamageAmount";
            txtDamageAmount.Size = new Size(154, 32);
            txtDamageAmount.TabIndex = 16;
            txtDamageAmount.Text = "0";
            txtDamageAmount.KeyPress += txtDamageAmount_KeyPress;
            txtDamageAmount.TextChanged += AddOnInput_Changed;
            // 
            // pnlTotals
            // 
            pnlTotals.BackColor = Color.FromArgb(248, 250, 252);
            pnlTotals.BorderStyle = BorderStyle.FixedSingle;
            pnlTotals.Controls.Add(lblAddOnsTotalVal);
            pnlTotals.Controls.Add(lblAddOnsTitle);
            pnlTotals.Controls.Add(lblDamageTotalVal);
            pnlTotals.Controls.Add(lblDamageTotalTitle);
            pnlTotals.Controls.Add(lblOverstayTotalVal);
            pnlTotals.Controls.Add(lblOverstayTotalTitle);
            pnlTotals.Controls.Add(lblTowelTotalVal);
            pnlTotals.Controls.Add(lblTowelTotalTitle);
            pnlTotals.Controls.Add(lblFoodTotalVal);
            pnlTotals.Controls.Add(lblFoodTotalTitle);
            pnlTotals.Location = new Point(530, 134);
            pnlTotals.Name = "pnlTotals";
            pnlTotals.Size = new Size(364, 178);
            pnlTotals.TabIndex = 17;
            // 
            // lblFoodTotalTitle
            // 
            lblFoodTotalTitle.AutoSize = true;
            lblFoodTotalTitle.Font = new Font("Segoe UI", 9.5F);
            lblFoodTotalTitle.Location = new Point(12, 12);
            lblFoodTotalTitle.Name = "lblFoodTotalTitle";
            lblFoodTotalTitle.Size = new Size(96, 21);
            lblFoodTotalTitle.TabIndex = 0;
            lblFoodTotalTitle.Text = "Food Orders:";
            // 
            // lblFoodTotalVal
            // 
            lblFoodTotalVal.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblFoodTotalVal.Location = new Point(175, 12);
            lblFoodTotalVal.Name = "lblFoodTotalVal";
            lblFoodTotalVal.Size = new Size(172, 21);
            lblFoodTotalVal.TabIndex = 1;
            lblFoodTotalVal.Text = "₱0.00";
            lblFoodTotalVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTowelTotalTitle
            // 
            lblTowelTotalTitle.AutoSize = true;
            lblTowelTotalTitle.Font = new Font("Segoe UI", 9.5F);
            lblTowelTotalTitle.Location = new Point(12, 40);
            lblTowelTotalTitle.Name = "lblTowelTotalTitle";
            lblTowelTotalTitle.Size = new Size(105, 21);
            lblTowelTotalTitle.TabIndex = 2;
            lblTowelTotalTitle.Text = "Extra Towel(s):";
            // 
            // lblTowelTotalVal
            // 
            lblTowelTotalVal.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTowelTotalVal.Location = new Point(175, 40);
            lblTowelTotalVal.Name = "lblTowelTotalVal";
            lblTowelTotalVal.Size = new Size(172, 21);
            lblTowelTotalVal.TabIndex = 3;
            lblTowelTotalVal.Text = "₱0.00";
            lblTowelTotalVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblOverstayTotalTitle
            // 
            lblOverstayTotalTitle.AutoSize = true;
            lblOverstayTotalTitle.Font = new Font("Segoe UI", 9.5F);
            lblOverstayTotalTitle.Location = new Point(12, 68);
            lblOverstayTotalTitle.Name = "lblOverstayTotalTitle";
            lblOverstayTotalTitle.Size = new Size(74, 21);
            lblOverstayTotalTitle.TabIndex = 4;
            lblOverstayTotalTitle.Text = "Overstay:";
            // 
            // lblOverstayTotalVal
            // 
            lblOverstayTotalVal.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblOverstayTotalVal.Location = new Point(175, 68);
            lblOverstayTotalVal.Name = "lblOverstayTotalVal";
            lblOverstayTotalVal.Size = new Size(172, 21);
            lblOverstayTotalVal.TabIndex = 5;
            lblOverstayTotalVal.Text = "₱0.00";
            lblOverstayTotalVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDamageTotalTitle
            // 
            lblDamageTotalTitle.AutoSize = true;
            lblDamageTotalTitle.Font = new Font("Segoe UI", 9.5F);
            lblDamageTotalTitle.Location = new Point(12, 96);
            lblDamageTotalTitle.Name = "lblDamageTotalTitle";
            lblDamageTotalTitle.Size = new Size(106, 21);
            lblDamageTotalTitle.TabIndex = 6;
            lblDamageTotalTitle.Text = "Item Damage:";
            // 
            // lblDamageTotalVal
            // 
            lblDamageTotalVal.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDamageTotalVal.Location = new Point(175, 96);
            lblDamageTotalVal.Name = "lblDamageTotalVal";
            lblDamageTotalVal.Size = new Size(172, 21);
            lblDamageTotalVal.TabIndex = 7;
            lblDamageTotalVal.Text = "₱0.00";
            lblDamageTotalVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAddOnsTitle
            // 
            lblAddOnsTitle.AutoSize = true;
            lblAddOnsTitle.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            lblAddOnsTitle.ForeColor = Color.FromArgb(40, 167, 69);
            lblAddOnsTitle.Location = new Point(12, 134);
            lblAddOnsTitle.Name = "lblAddOnsTitle";
            lblAddOnsTitle.Size = new Size(140, 26);
            lblAddOnsTitle.TabIndex = 8;
            lblAddOnsTitle.Text = "Add-Ons Due:";
            // 
            // lblAddOnsTotalVal
            // 
            lblAddOnsTotalVal.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
            lblAddOnsTotalVal.ForeColor = Color.FromArgb(40, 167, 69);
            lblAddOnsTotalVal.Location = new Point(160, 130);
            lblAddOnsTotalVal.Name = "lblAddOnsTotalVal";
            lblAddOnsTotalVal.Size = new Size(187, 32);
            lblAddOnsTotalVal.TabIndex = 9;
            lblAddOnsTotalVal.Text = "₱0.00";
            lblAddOnsTotalVal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlPayment
            // 
            pnlPayment.BackColor = Color.FromArgb(248, 250, 252);
            pnlPayment.BorderStyle = BorderStyle.FixedSingle;
            pnlPayment.Controls.Add(lblNoChargesNote);
            pnlPayment.Controls.Add(txtReferenceNo);
            pnlPayment.Controls.Add(lblRefNo);
            pnlPayment.Controls.Add(txtChange);
            pnlPayment.Controls.Add(lblChange);
            pnlPayment.Controls.Add(txtAmountTendered);
            pnlPayment.Controls.Add(lblTendered);
            pnlPayment.Controls.Add(rdoDigital);
            pnlPayment.Controls.Add(rdoCash);
            pnlPayment.Controls.Add(lblPayTitle);
            pnlPayment.Location = new Point(530, 326);
            pnlPayment.Name = "pnlPayment";
            pnlPayment.Size = new Size(364, 230);
            pnlPayment.TabIndex = 18;
            // 
            // lblPayTitle
            // 
            lblPayTitle.AutoSize = true;
            lblPayTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPayTitle.Location = new Point(12, 12);
            lblPayTitle.Name = "lblPayTitle";
            lblPayTitle.Size = new Size(146, 21);
            lblPayTitle.TabIndex = 0;
            lblPayTitle.Text = "Mode of Payment:";
            // 
            // rdoCash
            // 
            rdoCash.AutoSize = true;
            rdoCash.Checked = true;
            rdoCash.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            rdoCash.Location = new Point(12, 40);
            rdoCash.Name = "rdoCash";
            rdoCash.Size = new Size(68, 25);
            rdoCash.TabIndex = 1;
            rdoCash.TabStop = true;
            rdoCash.Text = "Cash";
            rdoCash.UseVisualStyleBackColor = true;
            rdoCash.CheckedChanged += PaymentMode_Changed;
            // 
            // rdoDigital
            // 
            rdoDigital.AutoSize = true;
            rdoDigital.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            rdoDigital.Location = new Point(105, 40);
            rdoDigital.Name = "rdoDigital";
            rdoDigital.Size = new Size(205, 25);
            rdoDigital.TabIndex = 2;
            rdoDigital.Text = "Debit / Credit / E-Wallet";
            rdoDigital.UseVisualStyleBackColor = true;
            rdoDigital.CheckedChanged += PaymentMode_Changed;
            // 
            // lblTendered
            // 
            lblTendered.AutoSize = true;
            lblTendered.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTendered.Location = new Point(12, 82);
            lblTendered.Name = "lblTendered";
            lblTendered.Size = new Size(145, 21);
            lblTendered.TabIndex = 3;
            lblTendered.Text = "Amount Tendered:";
            // 
            // txtAmountTendered
            // 
            txtAmountTendered.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtAmountTendered.Location = new Point(12, 108);
            txtAmountTendered.Name = "txtAmountTendered";
            txtAmountTendered.Size = new Size(336, 32);
            txtAmountTendered.TabIndex = 4;
            txtAmountTendered.TextChanged += txtAmountTendered_TextChanged;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblChange.Location = new Point(12, 150);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(70, 21);
            lblChange.TabIndex = 5;
            lblChange.Text = "Change:";
            // 
            // txtChange
            // 
            txtChange.BackColor = Color.FromArgb(241, 245, 249);
            txtChange.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtChange.ForeColor = Color.FromArgb(40, 167, 69);
            txtChange.Location = new Point(12, 176);
            txtChange.Name = "txtChange";
            txtChange.ReadOnly = true;
            txtChange.Size = new Size(336, 32);
            txtChange.TabIndex = 6;
            txtChange.Text = "₱0.00";
            // 
            // lblRefNo
            // 
            lblRefNo.AutoSize = true;
            lblRefNo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblRefNo.Location = new Point(12, 82);
            lblRefNo.Name = "lblRefNo";
            lblRefNo.Size = new Size(220, 21);
            lblRefNo.TabIndex = 7;
            lblRefNo.Text = "12-Digit Reference Number:";
            lblRefNo.Visible = false;
            // 
            // txtReferenceNo
            // 
            txtReferenceNo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtReferenceNo.Location = new Point(12, 108);
            txtReferenceNo.MaxLength = 12;
            txtReferenceNo.Name = "txtReferenceNo";
            txtReferenceNo.Size = new Size(336, 32);
            txtReferenceNo.TabIndex = 8;
            txtReferenceNo.Visible = false;
            txtReferenceNo.KeyPress += txtReferenceNo_KeyPress;
            // 
            // lblNoChargesNote
            // 
            lblNoChargesNote.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblNoChargesNote.ForeColor = Color.FromArgb(40, 167, 69);
            lblNoChargesNote.Location = new Point(12, 100);
            lblNoChargesNote.Name = "lblNoChargesNote";
            lblNoChargesNote.Size = new Size(336, 56);
            lblNoChargesNote.TabIndex = 9;
            lblNoChargesNote.Text = "No add-on charges (₱0.00). Ready to finalize check-out.";
            lblNoChargesNote.Visible = true;
            // 
            // btnConfirmCheckOut
            // 
            btnConfirmCheckOut.BackColor = Color.FromArgb(40, 167, 69);
            btnConfirmCheckOut.Cursor = Cursors.Hand;
            btnConfirmCheckOut.FlatAppearance.BorderSize = 0;
            btnConfirmCheckOut.FlatStyle = FlatStyle.Flat;
            btnConfirmCheckOut.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnConfirmCheckOut.ForeColor = Color.White;
            btnConfirmCheckOut.Location = new Point(594, 678);
            btnConfirmCheckOut.Name = "btnConfirmCheckOut";
            btnConfirmCheckOut.Size = new Size(300, 52);
            btnConfirmCheckOut.TabIndex = 19;
            btnConfirmCheckOut.Text = "Finalize Check-Out & Save PDF";
            btnConfirmCheckOut.UseMnemonic = false;
            btnConfirmCheckOut.UseVisualStyleBackColor = false;
            btnConfirmCheckOut.Click += btnConfirmCheckOut_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
            btnCancel.Location = new Point(414, 678);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(164, 52);
            btnCancel.TabIndex = 20;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // CheckOutAddOnsDialog
            // 
            AcceptButton = btnConfirmCheckOut;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 120, 215);
            ClientSize = new Size(920, 760);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CheckOutAddOnsDialog";
            Padding = new Padding(2);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Check-Out Settlement";
            Load += CheckOutAddOnsDialog_Load;
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlContext.ResumeLayout(false);
            pnlContext.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudFoodQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvFoodOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTowels).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudOverstay).EndInit();
            pnlTotals.ResumeLayout(false);
            pnlTotals.PerformLayout();
            pnlPayment.ResumeLayout(false);
            pnlPayment.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Label lblTitle;
        private Panel pnlContext;
        private Label lblGuestTitle;
        private Label lblGuestVal;
        private Label lblRoomsTitle;
        private Label lblRoomsVal;
        private Label lblCheckInTitle;
        private Label lblCheckInVal;
        private Label lblCheckOutTitle;
        private Label lblCheckOutVal;
        private Label lblFoodHeader;
        private ComboBox cmbMenu;
        private NumericUpDown nudFoodQty;
        private Button btnAddFood;
        private Button btnRemoveFood;
        private DataGridView dgvFoodOrders;
        private DataGridViewTextBoxColumn colFoodItem;
        private DataGridViewTextBoxColumn colFoodQty;
        private DataGridViewTextBoxColumn colFoodPrice;
        private DataGridViewTextBoxColumn colFoodTotal;
        private Label lblTowelsTitle;
        private NumericUpDown nudTowels;
        private Label lblOverstayTitle;
        private NumericUpDown nudOverstay;
        private Label lblOverstayRateNote;
        private Label lblDamageDescTitle;
        private TextBox txtDamageDesc;
        private Label lblDamageAmtTitle;
        private TextBox txtDamageAmount;
        private Panel pnlTotals;
        private Label lblFoodTotalTitle;
        private Label lblFoodTotalVal;
        private Label lblTowelTotalTitle;
        private Label lblTowelTotalVal;
        private Label lblOverstayTotalTitle;
        private Label lblOverstayTotalVal;
        private Label lblDamageTotalTitle;
        private Label lblDamageTotalVal;
        private Label lblAddOnsTitle;
        private Label lblAddOnsTotalVal;
        private Panel pnlPayment;
        private Label lblPayTitle;
        private RadioButton rdoCash;
        private RadioButton rdoDigital;
        private Label lblTendered;
        private TextBox txtAmountTendered;
        private Label lblChange;
        private TextBox txtChange;
        private Label lblRefNo;
        private TextBox txtReferenceNo;
        private Label lblNoChargesNote;
        private Button btnConfirmCheckOut;
        private Button btnCancel;
    }
}

namespace UI.Dialogs.Guests
{
    partial class AddGuestDialog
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
            lblTitle = new Label();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblMI = new Label();
            txtMI = new TextBox();
            lblMobile = new Label();
            txtMobile = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblIdType = new Label();
            cmbIdType = new ComboBox();
            lblIdNumber = new Label();
            txtIdNumber = new TextBox();
            lblDob = new Label();
            cmbMonth = new ComboBox();
            nudDay = new NumericUpDown();
            nudYear = new NumericUpDown();
            lblAge = new Label();
            txtAge = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudYear).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(22, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(218, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Register New Guest";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFirstName.Location = new Point(22, 66);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(100, 21);
            lblFirstName.TabIndex = 1;
            lblFirstName.Text = "First Name *";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 10.5F);
            txtFirstName.Location = new Point(22, 90);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(215, 31);
            txtFirstName.TabIndex = 2;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLastName.Location = new Point(252, 66);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(98, 21);
            lblLastName.TabIndex = 3;
            lblLastName.Text = "Last Name *";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 10.5F);
            txtLastName.Location = new Point(252, 90);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(215, 31);
            txtLastName.TabIndex = 4;
            // 
            // lblMI
            // 
            lblMI.AutoSize = true;
            lblMI.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblMI.Location = new Point(482, 66);
            lblMI.Name = "lblMI";
            lblMI.Size = new Size(34, 21);
            lblMI.TabIndex = 5;
            lblMI.Text = "M.I.";
            // 
            // txtMI
            // 
            txtMI.Font = new Font("Segoe UI", 10.5F);
            txtMI.Location = new Point(482, 90);
            txtMI.MaxLength = 5;
            txtMI.Name = "txtMI";
            txtMI.Size = new Size(76, 31);
            txtMI.TabIndex = 6;
            // 
            // lblMobile
            // 
            lblMobile.AutoSize = true;
            lblMobile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblMobile.Location = new Point(22, 134);
            lblMobile.Name = "lblMobile";
            lblMobile.Size = new Size(134, 21);
            lblMobile.TabIndex = 7;
            lblMobile.Text = "Mobile Number *";
            // 
            // txtMobile
            // 
            txtMobile.Font = new Font("Segoe UI", 10.5F);
            txtMobile.Location = new Point(22, 158);
            txtMobile.Name = "txtMobile";
            txtMobile.Size = new Size(255, 31);
            txtMobile.TabIndex = 8;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEmail.Location = new Point(295, 134);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(124, 21);
            lblEmail.TabIndex = 9;
            lblEmail.Text = "Email Address *";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10.5F);
            txtEmail.Location = new Point(295, 158);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(263, 31);
            txtEmail.TabIndex = 10;
            // 
            // lblIdType
            // 
            lblIdType.AutoSize = true;
            lblIdType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblIdType.Location = new Point(22, 202);
            lblIdType.Name = "lblIdType";
            lblIdType.Size = new Size(76, 21);
            lblIdType.TabIndex = 11;
            lblIdType.Text = "ID Type *";
            // 
            // cmbIdType
            // 
            cmbIdType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIdType.Font = new Font("Segoe UI", 10.5F);
            cmbIdType.FormattingEnabled = true;
            cmbIdType.Location = new Point(22, 226);
            cmbIdType.Name = "cmbIdType";
            cmbIdType.Size = new Size(255, 32);
            cmbIdType.TabIndex = 12;
            // 
            // lblIdNumber
            // 
            lblIdNumber.AutoSize = true;
            lblIdNumber.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblIdNumber.Location = new Point(295, 202);
            lblIdNumber.Name = "lblIdNumber";
            lblIdNumber.Size = new Size(99, 21);
            lblIdNumber.TabIndex = 13;
            lblIdNumber.Text = "ID Number *";
            // 
            // txtIdNumber
            // 
            txtIdNumber.Font = new Font("Segoe UI", 10.5F);
            txtIdNumber.Location = new Point(295, 226);
            txtIdNumber.Name = "txtIdNumber";
            txtIdNumber.Size = new Size(263, 31);
            txtIdNumber.TabIndex = 14;
            // 
            // lblDob
            // 
            lblDob.AutoSize = true;
            lblDob.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDob.Location = new Point(22, 272);
            lblDob.Name = "lblDob";
            lblDob.Size = new Size(235, 21);
            lblDob.TabIndex = 15;
            lblDob.Text = "Date of Birth (Month / Day / Year) *";
            // 
            // cmbMonth
            // 
            cmbMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMonth.Font = new Font("Segoe UI", 10.5F);
            cmbMonth.FormattingEnabled = true;
            cmbMonth.Location = new Point(22, 296);
            cmbMonth.Name = "cmbMonth";
            cmbMonth.Size = new Size(160, 32);
            cmbMonth.TabIndex = 16;
            cmbMonth.SelectedIndexChanged += DobPart_Changed;
            // 
            // nudDay
            // 
            nudDay.Font = new Font("Segoe UI", 10.5F);
            nudDay.Location = new Point(192, 296);
            nudDay.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            nudDay.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDay.Name = "nudDay";
            nudDay.Size = new Size(70, 31);
            nudDay.TabIndex = 17;
            nudDay.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudDay.ValueChanged += DobPart_Changed;
            // 
            // nudYear
            // 
            nudYear.Font = new Font("Segoe UI", 10.5F);
            nudYear.Location = new Point(272, 296);
            nudYear.Maximum = new decimal(new int[] { 2010, 0, 0, 0 });
            nudYear.Minimum = new decimal(new int[] { 1946, 0, 0, 0 });
            nudYear.Name = "nudYear";
            nudYear.Size = new Size(92, 31);
            nudYear.TabIndex = 18;
            nudYear.Value = new decimal(new int[] { 1995, 0, 0, 0 });
            nudYear.ValueChanged += DobPart_Changed;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAge.Location = new Point(378, 272);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(125, 21);
            lblAge.TabIndex = 19;
            lblAge.Text = "Age (>= 19 yrs)";
            // 
            // txtAge
            // 
            txtAge.BackColor = Color.FromArgb(241, 245, 249);
            txtAge.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtAge.Location = new Point(378, 296);
            txtAge.Name = "txtAge";
            txtAge.ReadOnly = true;
            txtAge.Size = new Size(180, 30);
            txtAge.TabIndex = 20;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAddress.Location = new Point(22, 342);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(135, 21);
            lblAddress.TabIndex = 21;
            lblAddress.Text = "Address (Optional)";
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI", 10.5F);
            txtAddress.Location = new Point(22, 366);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(536, 31);
            txtAddress.TabIndex = 22;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(22, 163, 74);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(348, 420);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(210, 44);
            btnSave.TabIndex = 23;
            btnSave.Text = "Save Guest Profile";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
            btnCancel.Location = new Point(198, 420);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(136, 44);
            btnCancel.TabIndex = 24;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // AddGuestDialog
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(582, 486);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtAge);
            Controls.Add(lblAge);
            Controls.Add(nudYear);
            Controls.Add(nudDay);
            Controls.Add(cmbMonth);
            Controls.Add(lblDob);
            Controls.Add(txtIdNumber);
            Controls.Add(lblIdNumber);
            Controls.Add(cmbIdType);
            Controls.Add(lblIdType);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtMobile);
            Controls.Add(lblMobile);
            Controls.Add(txtMI);
            Controls.Add(lblMI);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddGuestDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Guest";
            Load += AddGuestDialog_Load;
            ((System.ComponentModel.ISupportInitialize)nudDay).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudYear).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblMI;
        private TextBox txtMI;
        private Label lblMobile;
        private TextBox txtMobile;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblIdType;
        private ComboBox cmbIdType;
        private Label lblIdNumber;
        private TextBox txtIdNumber;
        private Label lblDob;
        private ComboBox cmbMonth;
        private NumericUpDown nudDay;
        private NumericUpDown nudYear;
        private Label lblAge;
        private TextBox txtAge;
        private Label lblAddress;
        private TextBox txtAddress;
        private Button btnSave;
        private Button btnCancel;
    }
}

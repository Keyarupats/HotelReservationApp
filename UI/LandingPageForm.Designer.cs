namespace UI
{
    partial class LandingPageForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LandingPageForm));
            btnLogout = new Button();
            panel1 = new Panel();
            label2 = new Label();
            lblRoleName = new Label();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel2 = new Panel();
            flpNav = new FlowLayoutPanel();
            lblHome = new Label();
            lblRoom = new Label();
            lblGuests = new Label();
            lblReservation = new Label();
            lblCheckIn = new Label();
            lblBilling = new Label();
            lblReceipt = new Label();
            pnlContent = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            flpNav.SuspendLayout();
            SuspendLayout();
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.CornflowerBlue;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI Semibold", 13.7454548F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = SystemColors.ButtonHighlight;
            btnLogout.Location = new Point(1750, 33);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(137, 47);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkBlue;
            panel1.Controls.Add(lblRoleName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnLogout);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1920, 118);
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.BackColor = Color.DarkBlue;
            label2.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(1380, 33);
            label2.Name = "label2";
            label2.Size = new Size(184, 47);
            label2.TabIndex = 3;
            label2.Text = "ROLE:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRoleName
            // 
            lblRoleName.BackColor = Color.DarkBlue;
            lblRoleName.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoleName.ForeColor = Color.Cyan;
            lblRoleName.Location = new Point(1556, 33);
            lblRoleName.Name = "lblRoleName";
            lblRoleName.Size = new Size(160, 47);
            lblRoleName.TabIndex = 2;
            lblRoleName.Text = "FRONTDESK";
            lblRoleName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(8, 7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.DarkBlue;
            label1.Font = new Font("Segoe UI", 22.2545452F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(124, 33);
            label1.Name = "label1";
            label1.Size = new Size(436, 51);
            label1.TabIndex = 0;
            label1.Text = "BIRINGAN LOST HOTEL";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(flpNav);
            panel2.Location = new Point(0, 123);
            panel2.Name = "panel2";
            panel2.Size = new Size(1920, 88);
            panel2.TabIndex = 2;
            // 
            // flpNav
            // 
            flpNav.BackColor = Color.Transparent;
            flpNav.Controls.Add(lblHome);
            flpNav.Controls.Add(lblRoom);
            flpNav.Controls.Add(lblGuests);
            flpNav.Controls.Add(lblReservation);
            flpNav.Controls.Add(lblCheckIn);
            flpNav.Controls.Add(lblBilling);
            flpNav.Controls.Add(lblReceipt);
            flpNav.Dock = DockStyle.Fill;
            flpNav.Location = new Point(0, 0);
            flpNav.Name = "flpNav";
            flpNav.Padding = new Padding(36, 18, 20, 0);
            flpNav.Size = new Size(1918, 86);
            flpNav.TabIndex = 0;
            flpNav.WrapContents = false;
            // 
            // lblHome
            // 
            lblHome.AutoSize = true;
            lblHome.Font = new Font("Segoe UI Semibold", 13.7454548F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHome.Location = new Point(48, 26);
            lblHome.Margin = new Padding(12, 8, 18, 0);
            lblHome.Name = "lblHome";
            lblHome.Padding = new Padding(12, 6, 12, 6);
            lblHome.Size = new Size(101, 43);
            lblHome.TabIndex = 0;
            lblHome.Text = "Home";
            lblHome.Click += lblHome_Click;
            // 
            // lblRoom
            // 
            lblRoom.AutoSize = true;
            lblRoom.Font = new Font("Segoe UI Semibold", 13.7454548F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoom.Location = new Point(179, 26);
            lblRoom.Margin = new Padding(12, 8, 18, 0);
            lblRoom.Name = "lblRoom";
            lblRoom.Padding = new Padding(12, 6, 12, 6);
            lblRoom.Size = new Size(109, 43);
            lblRoom.TabIndex = 1;
            lblRoom.Text = "Rooms";
            lblRoom.Click += lblRoom_Click;
            // 
            // lblGuests
            // 
            lblGuests.AutoSize = true;
            lblGuests.Font = new Font("Segoe UI Semibold", 13.7454548F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGuests.Location = new Point(318, 26);
            lblGuests.Margin = new Padding(12, 8, 18, 0);
            lblGuests.Name = "lblGuests";
            lblGuests.Padding = new Padding(12, 6, 12, 6);
            lblGuests.Size = new Size(107, 43);
            lblGuests.TabIndex = 2;
            lblGuests.Text = "Guests";
            lblGuests.Click += lblGuests_Click;
            // 
            // lblReservation
            // 
            lblReservation.AutoSize = true;
            lblReservation.Font = new Font("Segoe UI Semibold", 13.7454548F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReservation.Location = new Point(455, 26);
            lblReservation.Margin = new Padding(12, 8, 18, 0);
            lblReservation.Name = "lblReservation";
            lblReservation.Padding = new Padding(12, 6, 12, 6);
            lblReservation.Size = new Size(160, 43);
            lblReservation.TabIndex = 3;
            lblReservation.Text = "Reservation";
            lblReservation.Click += lblReservation_Click;
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Font = new Font("Segoe UI Semibold", 13.7454548F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCheckIn.Location = new Point(645, 26);
            lblCheckIn.Margin = new Padding(12, 8, 18, 0);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Padding = new Padding(12, 6, 12, 6);
            lblCheckIn.Size = new Size(128, 43);
            lblCheckIn.TabIndex = 4;
            lblCheckIn.Text = "Check-In";
            lblCheckIn.Click += lblCheckIn_Click;
            // 
            // lblBilling
            // 
            lblBilling.AutoSize = true;
            lblBilling.Font = new Font("Segoe UI Semibold", 13.7454548F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBilling.Location = new Point(803, 26);
            lblBilling.Margin = new Padding(12, 8, 18, 0);
            lblBilling.Name = "lblBilling";
            lblBilling.Padding = new Padding(12, 6, 12, 6);
            lblBilling.Size = new Size(262, 43);
            lblBilling.TabIndex = 5;
            lblBilling.Text = "Check-Out and Billing";
            lblBilling.Click += lblBilling_Click;
            // 
            // lblReceipt
            // 
            lblReceipt.AutoSize = true;
            lblReceipt.Font = new Font("Segoe UI Semibold", 13.7454548F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReceipt.Location = new Point(1095, 26);
            lblReceipt.Margin = new Padding(12, 8, 18, 0);
            lblReceipt.Name = "lblReceipt";
            lblReceipt.Padding = new Padding(12, 6, 12, 6);
            lblReceipt.Size = new Size(114, 43);
            lblReceipt.TabIndex = 6;
            lblReceipt.Text = "Receipt";
            lblReceipt.Click += lblReceipt_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.Silver;
            pnlContent.Location = new Point(0, 218);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1920, 881);
            pnlContent.TabIndex = 3;
            // 
            // LandingPageForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1920, 1102);
            Controls.Add(pnlContent);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "LandingPageForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LandingPageForm";
            Load += LandingPageForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            flpNav.ResumeLayout(false);
            flpNav.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLogout;
        private Panel panel1;
        private Label lblRoleName;
        private Label label1;
        private Panel panel2;
        private FlowLayoutPanel flpNav;
        private Label lblReceipt;
        private Label lblBilling;
        private Label lblReservation;
        private Label lblCheckIn;
        private Label lblGuests;
        private Label lblRoom;
        private Panel pnlContent;
        private Label lblHome;
        private PictureBox pictureBox1;
        private Label label2;
    }
}
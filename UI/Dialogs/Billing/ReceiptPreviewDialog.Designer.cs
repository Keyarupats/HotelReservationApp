namespace UI.Dialogs
{
    partial class ReceiptPreviewDialog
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
            pnlFrame = new Panel();
            panelTop = new Panel();
            lblTitle = new Label();
            lblPdfBadge = new Label();
            pnlPaperViewport = new Panel();
            pnlPaperSheet = new Panel();
            txtReceiptOutput = new RichTextBox();
            pnlFooter = new Panel();
            btnClose = new Button();
            btnPrint = new Button();
            btnDownloadPdf = new Button();
            pnlFrame.SuspendLayout();
            panelTop.SuspendLayout();
            pnlPaperViewport.SuspendLayout();
            pnlPaperSheet.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFrame
            // 
            pnlFrame.BackColor = Color.FromArgb(241, 245, 249);
            pnlFrame.BorderStyle = BorderStyle.FixedSingle;
            pnlFrame.Controls.Add(pnlPaperViewport);
            pnlFrame.Controls.Add(pnlFooter);
            pnlFrame.Controls.Add(panelTop);
            pnlFrame.Dock = DockStyle.Fill;
            pnlFrame.Location = new Point(2, 2);
            pnlFrame.Name = "pnlFrame";
            pnlFrame.Size = new Size(716, 756);
            pnlFrame.TabIndex = 0;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(30, 41, 59);
            panelTop.Controls.Add(lblPdfBadge);
            panelTop.Controls.Add(lblTitle);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(714, 56);
            panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(210, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "PDF Receipt Preview";
            // 
            // lblPdfBadge
            // 
            lblPdfBadge.BackColor = Color.FromArgb(220, 53, 69);
            lblPdfBadge.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblPdfBadge.ForeColor = Color.White;
            lblPdfBadge.Location = new Point(628, 14);
            lblPdfBadge.Name = "lblPdfBadge";
            lblPdfBadge.Size = new Size(64, 28);
            lblPdfBadge.TabIndex = 1;
            lblPdfBadge.Text = "PDF";
            lblPdfBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPaperViewport
            // 
            pnlPaperViewport.BackColor = Color.FromArgb(203, 213, 225);
            pnlPaperViewport.Controls.Add(pnlPaperSheet);
            pnlPaperViewport.Dock = DockStyle.Fill;
            pnlPaperViewport.Location = new Point(0, 56);
            pnlPaperViewport.Name = "pnlPaperViewport";
            pnlPaperViewport.Padding = new Padding(26, 20, 26, 20);
            pnlPaperViewport.Size = new Size(714, 626);
            pnlPaperViewport.TabIndex = 1;
            // 
            // pnlPaperSheet
            // 
            pnlPaperSheet.BackColor = Color.White;
            pnlPaperSheet.BorderStyle = BorderStyle.FixedSingle;
            pnlPaperSheet.Controls.Add(txtReceiptOutput);
            pnlPaperSheet.Dock = DockStyle.Fill;
            pnlPaperSheet.Location = new Point(26, 20);
            pnlPaperSheet.Name = "pnlPaperSheet";
            pnlPaperSheet.Padding = new Padding(24, 18, 24, 18);
            pnlPaperSheet.Size = new Size(662, 586);
            pnlPaperSheet.TabIndex = 0;
            // 
            // txtReceiptOutput
            // 
            txtReceiptOutput.BackColor = Color.White;
            txtReceiptOutput.BorderStyle = BorderStyle.None;
            txtReceiptOutput.Dock = DockStyle.Fill;
            txtReceiptOutput.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtReceiptOutput.Location = new Point(24, 18);
            txtReceiptOutput.Name = "txtReceiptOutput";
            txtReceiptOutput.ReadOnly = true;
            txtReceiptOutput.Size = new Size(612, 548);
            txtReceiptOutput.TabIndex = 0;
            txtReceiptOutput.Text = "";
            txtReceiptOutput.WordWrap = false;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(btnClose);
            pnlFooter.Controls.Add(btnPrint);
            pnlFooter.Controls.Add(btnDownloadPdf);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 682);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(714, 72);
            pnlFooter.TabIndex = 2;
            // 
            // btnDownloadPdf
            // 
            btnDownloadPdf.BackColor = Color.FromArgb(40, 167, 69);
            btnDownloadPdf.Cursor = Cursors.Hand;
            btnDownloadPdf.FlatAppearance.BorderSize = 0;
            btnDownloadPdf.FlatStyle = FlatStyle.Flat;
            btnDownloadPdf.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnDownloadPdf.ForeColor = Color.White;
            btnDownloadPdf.Location = new Point(22, 14);
            btnDownloadPdf.Name = "btnDownloadPdf";
            btnDownloadPdf.Size = new Size(210, 44);
            btnDownloadPdf.TabIndex = 0;
            btnDownloadPdf.Text = "Download PDF";
            btnDownloadPdf.UseMnemonic = false;
            btnDownloadPdf.UseVisualStyleBackColor = false;
            btnDownloadPdf.Click += btnDownloadPdf_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(0, 120, 215);
            btnPrint.Cursor = Cursors.Hand;
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(246, 14);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(190, 44);
            btnPrint.TabIndex = 1;
            btnPrint.Text = "Open PDF Viewer";
            btnPrint.UseMnemonic = false;
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(100, 116, 139);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(552, 14);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(140, 44);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // ReceiptPreviewDialog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 41, 59);
            ClientSize = new Size(720, 760);
            Controls.Add(pnlFrame);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ReceiptPreviewDialog";
            Padding = new Padding(2);
            StartPosition = FormStartPosition.CenterParent;
            Text = "PDF Receipt Preview";
            pnlFrame.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            pnlPaperViewport.ResumeLayout(false);
            pnlPaperSheet.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFrame;
        private Panel panelTop;
        private Label lblTitle;
        private Label lblPdfBadge;
        private Panel pnlPaperViewport;
        private Panel pnlPaperSheet;
        private RichTextBox txtReceiptOutput;
        private Panel pnlFooter;
        private Button btnDownloadPdf;
        private Button btnPrint;
        private Button btnClose;
    }
}

using HotelReservation.BusinessLogic.Controller;
using Model;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using UI.Helpers;

namespace UI.Dialogs
{
    public partial class ReceiptPreviewDialog : Form
    {
        private readonly BillingController billingController;
        private readonly int reservationId;

        public ReceiptPreviewDialog()
        {
            InitializeComponent();
            ModernUiHelper.ApplyDialogBorder(this);
            billingController = new BillingController();
        }

        public ReceiptPreviewDialog(int reservationId, string title, string receiptText) : this()
        {
            this.reservationId = reservationId;
            lblTitle.Text = string.IsNullOrWhiteSpace(title) ? "PDF Receipt Preview" : title;
            txtReceiptOutput.Text = (receiptText ?? string.Empty).Replace("•", "-");
        }

        public static void ShowForReservation(IWin32Window owner, int reservationId, string title = "PDF Receipt Preview")
        {
            BillingController controller = new BillingController();
            ReceiptDetailModel? detail = controller.GetReceiptDetail(reservationId);
            if (detail == null) return;

            string text = controller.BuildReceiptText(detail);
            using (ReceiptPreviewDialog dlg = new ReceiptPreviewDialog(reservationId, title, text))
            {
                dlg.ShowDialog(owner);
            }
        }

        private void btnDownloadPdf_Click(object sender, EventArgs e)
        {
            if (reservationId <= 0) return;

            try
            {
                ReceiptDetailModel? detail = billingController.GetReceiptDetail(reservationId);
                string defaultName = detail != null
                    ? $"{(detail.ActualCheckOutDateTime ?? detail.CheckInDate):MM-dd-yyyy}-{detail.GuestFullName.Replace(" ", "")}.pdf"
                    : $"Receipt-{reservationId}.pdf";

                string downloadsDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "Downloads");

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "PDF Files (*.pdf)|*.pdf";
                    sfd.FileName = defaultName;
                    sfd.InitialDirectory = Directory.Exists(downloadsDir)
                        ? downloadsDir
                        : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                    if (sfd.ShowDialog(this) != DialogResult.OK) return;

                    string savedPath = billingController.SaveReceiptPdfFile(reservationId, sfd.FileName);
                    MessageBox.Show($"PDF Receipt saved to:\n{savedPath}", "PDF Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Process.Start(new ProcessStartInfo(savedPath) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save PDF receipt: " + ex.Message, "PDF Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (reservationId <= 0) return;

            try
            {
                string filePath = billingController.SaveReceiptPdfFile(reservationId);
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open PDF receipt: " + ex.Message, "PDF Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

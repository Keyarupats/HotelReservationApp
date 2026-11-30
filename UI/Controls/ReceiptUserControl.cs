using HotelReservation.BusinessLogic.Controller;
using Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using UI.Dialogs;
using UI.Helpers;

namespace UI.Controls
{
    public partial class ReceiptUserControl : UserControl
    {
        private readonly BillingController billingController;
        private List<ReceiptHistoryRowModel> historyRows = new List<ReceiptHistoryRowModel>();
        private ReceiptDetailModel? selectedDetail = null;

        public ReceiptUserControl()
        {
            InitializeComponent();
            billingController = new BillingController();
            ModernUiHelper.StyleDataGridView(dgvHistory);
        }

        private void ReceiptUserControl_Load(object sender, EventArgs e)
        {
            LoadReceiptHistory();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadReceiptHistory();
        }

        private void LoadReceiptHistory()
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                historyRows = billingController.GetReceiptHistory(keyword);

                dgvHistory.Rows.Clear();
                foreach (ReceiptHistoryRowModel row in historyRows)
                {
                    int idx = dgvHistory.Rows.Add(
                        row.GuestName,
                        row.ModeOfPayment,
                        row.RoomsBooked,
                        row.CheckIn.ToString("MM/dd/yyyy"),
                        row.CheckOut.HasValue ? row.CheckOut.Value.ToString("MM/dd/yyyy") : "-",
                        $"₱{row.TotalAmountPaid:#,##0.00}");

                    dgvHistory.Rows[idx].Tag = row;
                }

                if (dgvHistory.Rows.Count > 0)
                {
                    dgvHistory.Rows[0].Selected = true;
                    LoadSelectedReceiptDetails();
                }
                else
                {
                    ClearRightPanel();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading receipt history: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvHistory_SelectionChanged(object sender, EventArgs e)
        {
            LoadSelectedReceiptDetails();
        }

        private void LoadSelectedReceiptDetails()
        {
            if (dgvHistory.SelectedRows.Count == 0 ||
                !(dgvHistory.SelectedRows[0].Tag is ReceiptHistoryRowModel row))
            {
                ClearRightPanel();
                return;
            }

            selectedDetail = billingController.GetReceiptDetail(row.ReservationId);
            if (selectedDetail == null)
            {
                ClearRightPanel();
                return;
            }

            btnReprint.Enabled = true;
            btnPreview.Enabled = true;

            lblResCodeVal.Text = $"{selectedDetail.ReservationCode} ({selectedDetail.Status})";
            lblGuestVal.Text = selectedDetail.GuestFullName;
            lblContactVal.Text = $"{selectedDetail.ContactNo}  •  {selectedDetail.Email}";
            lblIdVal.Text = $"{selectedDetail.IDType} - {selectedDetail.IDNum}";
            lblRoomsVal.Text = selectedDetail.RoomList;
            lblDatesVal.Text = $"{selectedDetail.CheckInDate:MM/dd/yyyy} (2:00 PM) → {selectedDetail.CheckOutDate:MM/dd/yyyy} (10:00 AM)";
            lblPartyVal.Text = $"{selectedDetail.Adults} {(selectedDetail.Adults == 1 ? "Adult" : "Adults")}, {selectedDetail.Children} {(selectedDetail.Children == 1 ? "Kid" : "Kids")} (4 & Under Free) • {selectedDetail.RollawayCount} Rollaway Bed(s)";
            lblSubtotalVal.Text = $"₱{selectedDetail.Subtotal:#,##0.00}";
            if (selectedDetail.DiscountAmount > 0)
            {
                lblDiscountTitle.Text = $"Discount ({selectedDetail.DiscountType}, {selectedDetail.DiscountRate * 100:0}%):";
                lblDiscountVal.Text = $"-₱{selectedDetail.DiscountAmount:#,##0.00}";
                lblVatTitle.Text = "VAT (Exempt):";
            }
            else
            {
                lblDiscountTitle.Text = "Discount (0%):";
                lblDiscountVal.Text = "₱0.00";
                lblVatTitle.Text = "VAT (12%):";
            }
            lblVatVal.Text = $"₱{selectedDetail.VatAmount:#,##0.00}";
            lblGrossVal.Text = $"₱{selectedDetail.GrossTotal:#,##0.00}";
            lblPaidVal.Text = $"₱{(selectedDetail.DownPaymentPaid + selectedDetail.CheckInAmountPaid):#,##0.00}";
            lblAddOnsVal.Text = $"₱{selectedDetail.AddOnsTotal:#,##0.00} (Food ₱{selectedDetail.FoodTotal:#,##0.00} • Towels ₱{selectedDetail.TowelTotal:#,##0.00} • Overstay ₱{selectedDetail.OverstayTotal:#,##0.00} • Damage ₱{selectedDetail.DamageTotal:#,##0.00})";
            lblGrandTotalVal.Text = $"₱{selectedDetail.GrandTotal:#,##0.00}";
            lblPayStatusVal.Text = selectedDetail.PaymentStatus;
        }

        private void ClearRightPanel()
        {
            selectedDetail = null;
            btnReprint.Enabled = false;
            btnPreview.Enabled = false;

            lblResCodeVal.Text = "-";
            lblGuestVal.Text = "Select a transaction from the list";
            lblContactVal.Text = "-";
            lblIdVal.Text = "-";
            lblRoomsVal.Text = "-";
            lblDatesVal.Text = "-";
            lblPartyVal.Text = "-";
            lblSubtotalVal.Text = "₱0.00";
            lblDiscountTitle.Text = "Discount (0%):";
            lblDiscountVal.Text = "₱0.00";
            lblVatTitle.Text = "VAT (12%):";
            lblVatVal.Text = "₱0.00";
            lblGrossVal.Text = "₱0.00";
            lblPaidVal.Text = "₱0.00";
            lblAddOnsVal.Text = "₱0.00";
            lblGrandTotalVal.Text = "₱0.00";
            lblPayStatusVal.Text = "-";
        }

        private void btnReprint_Click(object sender, EventArgs e)
        {
            if (selectedDetail == null) return;

            try
            {
                DateTime fileDate = selectedDetail.ActualCheckOutDateTime ?? selectedDetail.CheckInDate;
                string defaultName = $"{fileDate:MM-dd-yyyy}-{selectedDetail.GuestFullName.Replace(" ", "")}.pdf";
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

                    string filePath = billingController.SaveReceiptPdfFile(selectedDetail.ReservationId, sfd.FileName);
                    MessageBox.Show($"PDF Receipt saved to:\n{filePath}", "PDF Downloaded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error downloading PDF receipt: " + ex.Message, "PDF Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (selectedDetail == null) return;

            string text = billingController.BuildReceiptText(selectedDetail);
            using (ReceiptPreviewDialog dlg = new ReceiptPreviewDialog(
                selectedDetail.ReservationId,
                $"Receipt Preview — {selectedDetail.ReservationCode}",
                text))
            {
                dlg.ShowDialog(this);
            }
        }
    }
}

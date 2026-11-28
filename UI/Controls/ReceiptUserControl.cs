using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HotelReservation.BusinessLogic.Repository;

namespace UI.Controls
{
    public partial class ReceiptUserControl : UserControl
    {
        private const int ReceiptWidth = 44;
        private const string HotelName = "GRAND HOTEL & SUITES INC.";
        private const string HotelAddress = "123 Hospitality Ave., Calamba, Laguna";

        private readonly BillingRepository billingRepo = new BillingRepository();
        private readonly PrintDocument printDocument = new PrintDocument();
        private List<ReceiptData> allReceipts = new List<ReceiptData>();
        private List<ReceiptData> filteredReceipts = new List<ReceiptData>();
        private bool suppressEvents;

        private class ReceiptLine
        {
            public string Description;
            public int Quantity;
            public decimal Amount;
        }

        private class ReceiptData
        {
            public string ReceiptNo;
            public DateTime PaidAt;
            public string GuestName;
            public string Room;
            public DateTime CheckIn;
            public DateTime CheckOut;
            public List<ReceiptLine> Lines = new List<ReceiptLine>();
            public decimal SubTotal;
            public decimal VatAmount;
            public decimal Total;
            public string PaymentMethod;
            public decimal Tendered;
            public decimal Change;
            public string ReferenceNumber;
        }

        public ReceiptUserControl()
        {
            InitializeComponent();
            lblSelectPayment.Text = "Payment Mode";
            StyleGrid(dgvPayments);
            printDocument.PrintPage += PrintDocument_PrintPage;
        }

        private void ReceiptUserControl_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            InitializePaymentModeCombo();
            LoadReceipts();
        }

        private void InitializePaymentModeCombo()
        {
            suppressEvents = true;
            cmbPayment.DataSource = null;
            cmbPayment.Items.Clear();
            cmbPayment.Items.Add("");
            cmbPayment.Items.Add("Cash");
            cmbPayment.Items.Add("Card/e-Wallet (QR)");
            cmbPayment.SelectedIndex = 0;
            suppressEvents = false;
        }

        public void LoadReceipts()
        {
            try
            {
                DataTable dt = billingRepo.GetCompletedTransactionsRaw();
                allReceipts = new List<ReceiptData>();

                // Group simultaneous checkouts by GuestId and checkout minute (handles 2-room bookings)
                var groups = dt.AsEnumerable().GroupBy(row => new
                {
                    GuestId = Convert.ToInt32(row["GuestId"]),
                    CheckOutKey = row["ActualCheckOutDateTime"] != DBNull.Value
                        ? Convert.ToDateTime(row["ActualCheckOutDateTime"]).ToString("yyyy-MM-dd HH:mm")
                        : row["ReservationId"].ToString()
                });

                foreach (var grp in groups)
                {
                    var first = grp.First();
                    ReceiptData r = new ReceiptData
                    {
                        PaidAt = first["ActualCheckOutDateTime"] != DBNull.Value
                            ? Convert.ToDateTime(first["ActualCheckOutDateTime"])
                            : DateTime.Now,
                        GuestName = first["GuestName"].ToString(),
                        CheckIn = Convert.ToDateTime(first["CheckInDateTime"]),
                        PaymentMethod = first["PaymentMethod"].ToString()
                    };
                    r.CheckOut = r.PaidAt;

                    var receiptCodes = new List<string>();
                    var roomNumbers = new List<string>();
                    decimal totalRoomCharge = 0m;
                    decimal totalFoodCharge = 0m;
                    decimal maxAmountPaid = 0m;
                    decimal maxChangeDue = 0m;
                    string referenceNo = "";

                    foreach (DataRow row in grp)
                    {
                        int resId = Convert.ToInt32(row["ReservationId"]);
                        string roomId = row["RoomId"].ToString();
                        string typeName = dt.Columns.Contains("TypeName") ? row["TypeName"].ToString() : "";
                        decimal rowRoomCharge = Convert.ToDecimal(row["RoomCharge"]);
                        decimal rowFoodCharge = Convert.ToDecimal(row["FoodCharge"]);
                        decimal rowPaid = row["AmountPaid"] != DBNull.Value ? Convert.ToDecimal(row["AmountPaid"]) : 0m;
                        decimal rowChange = row["ChangeDue"] != DBNull.Value ? Convert.ToDecimal(row["ChangeDue"]) : 0m;

                        receiptCodes.Add("RES-" + resId.ToString("D4"));
                        roomNumbers.Add(roomId);
                        totalRoomCharge += rowRoomCharge;
                        totalFoodCharge += rowFoodCharge;

                        if (rowPaid > maxAmountPaid)
                        {
                            maxAmountPaid = rowPaid;
                            maxChangeDue = rowChange;
                        }

                        if (string.IsNullOrWhiteSpace(referenceNo) && row["PaymentReference"] != DBNull.Value)
                        {
                            referenceNo = row["PaymentReference"].ToString();
                        }

                        string roomLabel = string.IsNullOrWhiteSpace(typeName)
                            ? $"Room {roomId}"
                            : $"Room {roomId} ({typeName})";

                        if (rowRoomCharge > 0)
                        {
                            r.Lines.Add(new ReceiptLine
                            {
                                Description = roomLabel,
                                Quantity = 1,
                                Amount = rowRoomCharge
                            });
                        }
                    }

                    r.ReceiptNo = string.Join(" / ", receiptCodes);
                    r.Room = string.Join(" & ", roomNumbers);

                    // Reconstruct overstay if settled grand total exceeded room + food + 12% VAT
                    decimal settledNet = maxAmountPaid > 0 ? (maxAmountPaid - maxChangeDue) : 0m;
                    decimal expectedBase = totalRoomCharge + totalFoodCharge;
                    decimal expectedWithVat = Math.Round(expectedBase * 1.12m, 2);
                    decimal overstayCharge = 0m;

                    if (settledNet > expectedWithVat + 0.05m)
                    {
                        overstayCharge = Math.Round((settledNet / 1.12m) - expectedBase, 2);
                    }

                    if (overstayCharge > 0)
                    {
                        r.Lines.Add(new ReceiptLine
                        {
                            Description = "Overstay Fee",
                            Quantity = 1,
                            Amount = overstayCharge
                        });
                    }

                    if (totalFoodCharge > 0)
                    {
                        r.Lines.Add(new ReceiptLine
                        {
                            Description = "Food & Service Add-ons",
                            Quantity = 1,
                            Amount = totalFoodCharge
                        });
                    }

                    r.SubTotal = totalRoomCharge + overstayCharge + totalFoodCharge;
                    r.VatAmount = Math.Round(r.SubTotal * 0.12m, 2);
                    r.Total = settledNet > 0 ? settledNet : (r.SubTotal + r.VatAmount);
                    r.Tendered = maxAmountPaid > 0 ? maxAmountPaid : r.Total;
                    r.Change = maxChangeDue;
                    r.ReferenceNumber = referenceNo;

                    allReceipts.Add(r);
                }

                ApplyPaymentModeFilter();
            }
            catch (Exception ex)
            {
                lblErrorMessage.Text = "Error loading history: " + ex.Message;
            }
        }

        private void ApplyPaymentModeFilter()
        {
            lblErrorMessage.Text = "";
            string selectedMode = cmbPayment.SelectedItem?.ToString() ?? "";

            DataTable table = new DataTable();
            table.Columns.Add("Guests", typeof(string));
            table.Columns.Add("Rooms", typeof(string));
            table.Columns.Add("Total", typeof(string));

            if (string.IsNullOrWhiteSpace(selectedMode))
            {
                filteredReceipts.Clear();
                dgvPayments.DataSource = table;
                txtReceiptPreview.Clear();
                return;
            }

            filteredReceipts = allReceipts
                .Where(r => string.Equals(r.PaymentMethod.Trim(), selectedMode.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (ReceiptData r in filteredReceipts)
            {
                table.Rows.Add(r.GuestName, r.Room, "₱" + r.Total.ToString("N2"));
            }

            dgvPayments.DataSource = table;

            if (filteredReceipts.Count > 0)
            {
                ShowReceipt(0);
            }
            else
            {
                txtReceiptPreview.Text = $"No completed transactions found for {selectedMode}.";
            }
        }

        private void cmbPayment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressEvents) return;
            ApplyPaymentModeFilter();
        }

        private void dgvPayments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (suppressEvents || e.RowIndex < 0) return;
            ShowReceipt(e.RowIndex);
        }

        private void ShowReceipt(int index)
        {
            if (index < 0 || index >= filteredReceipts.Count) return;

            if (dgvPayments.Rows.Count > index)
            {
                dgvPayments.ClearSelection();
                dgvPayments.Rows[index].Selected = true;
            }

            lblErrorMessage.Text = "";
            txtReceiptPreview.Clear();
            BuildRichReceipt(filteredReceipts[index]);
        }

        private void BuildRichReceipt(ReceiptData r)
        {
            txtReceiptPreview.Font = new Font("Consolas", 10.5F, FontStyle.Regular);
            string equals = new string('=', ReceiptWidth);
            string dashes = new string('-', ReceiptWidth);

            AppendCentered("\n" + equals + "\n");
            AppendCentered(HotelName + "\n");
            AppendCentered(HotelAddress + "\n");
            AppendCentered(equals + "\n\n");

            AppendLeft("VAT REG TIN  : 211-298-185-0000\n");
            AppendLeft("Terminal S/N : HOTEL-POS22-0925221805\n");
            AppendLeft("Terminal SPM : SP062021-048-0092\n");
            AppendLeft("AR No.       : " + r.ReceiptNo.Replace("RES-", "AR-2026-") + "\n");
            AppendLeft("Date & Time  : " + r.PaidAt.ToString("yyyy-MM-dd HH:mm:ss") + "\n\n");

            AppendCentered(dashes + "\n");
            AppendCentered("*** ACKNOWLEDGMENT RECEIPT ***\n");
            AppendCentered(dashes + "\n\n");

            AppendLeft("Guest Name   : " + r.GuestName + "\n");
            AppendLeft("Room Assigned: " + r.Room + "\n");
            AppendLeft("Check-In     : " + r.CheckIn.ToString("yyyy-MM-dd HH:mm") + "\n");
            AppendLeft("Check-Out    : " + r.CheckOut.ToString("yyyy-MM-dd HH:mm") + "\n\n");

            AppendCentered(dashes + "\n");
            AppendLeft("DESCRIPTION".PadRight(26) + "QTY".PadLeft(5) + "AMOUNT".PadLeft(13) + "\n");
            AppendCentered(dashes + "\n");

            foreach (ReceiptLine line in r.Lines)
            {
                string desc = line.Description.Length > 26 ? line.Description.Substring(0, 26) : line.Description;
                AppendLeft(desc.PadRight(26) + line.Quantity.ToString().PadLeft(5) + line.Amount.ToString("N2").PadLeft(13) + "\n");
            }

            AppendCentered("\n" + dashes + "\n");
            AppendLeft(TwoColumn("SUBTOTAL (VAT-Excl.)", "PHP " + r.SubTotal.ToString("N2")) + "\n");
            AppendLeft(TwoColumn("VATable Sales", "PHP " + r.SubTotal.ToString("N2")) + "\n");
            AppendLeft(TwoColumn("VAT Amount (12%)", "PHP " + r.VatAmount.ToString("N2")) + "\n");
            AppendLeft(TwoColumn("VAT-Exempt / Zero", "PHP 0.00") + "\n");
            AppendCentered(dashes + "\n\n");

            AppendLeft(TwoColumn("GRAND TOTAL", "PHP " + r.Total.ToString("N2")) + "\n\n");
            AppendLeft(TwoColumn("PAYMENT METHOD", r.PaymentMethod) + "\n");

            if (r.PaymentMethod == "Cash")
            {
                AppendLeft(TwoColumn("CASH TENDERED", "PHP " + r.Tendered.ToString("N2")) + "\n");
                AppendLeft(TwoColumn("CHANGE DUE", "PHP " + r.Change.ToString("N2")) + "\n");
            }
            else
            {
                AppendLeft(TwoColumn("REFERENCE NO", r.ReferenceNumber ?? "") + "\n");
            }

            AppendCentered("\n" + dashes + "\n\n");
            AppendCentered("*** THIS DOCUMENT IS NOT VALID FOR CLAIM OF INPUT TAX ***\n\n");
            AppendCentered("[ PAID IN FULL ]\n");
            AppendCentered("Thank you for staying with us!\n\n");
            AppendCentered(equals + "\n\n");
        }

        private void AppendCentered(string text)
        {
            int start = txtReceiptPreview.TextLength;
            txtReceiptPreview.AppendText(text);
            txtReceiptPreview.Select(start, text.Length);
            txtReceiptPreview.SelectionIndent = 0;
            txtReceiptPreview.SelectionAlignment = HorizontalAlignment.Center;
            txtReceiptPreview.DeselectAll();
        }

        private void AppendLeft(string text)
        {
            int start = txtReceiptPreview.TextLength;
            txtReceiptPreview.AppendText(text);
            txtReceiptPreview.Select(start, text.Length);
            txtReceiptPreview.SelectionIndent = 85;
            txtReceiptPreview.SelectionAlignment = HorizontalAlignment.Left;
            txtReceiptPreview.DeselectAll();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            lblErrorMessage.Text = "";

            if (string.IsNullOrWhiteSpace(txtReceiptPreview.Text) || filteredReceipts.Count == 0)
            {
                lblErrorMessage.Text = "Select a completed transaction first.";
                return;
            }

            using (PrintDialog dialog = new PrintDialog())
            {
                dialog.Document = printDocument;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                }
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            using (Font printFont = new Font("Consolas", 10F))
            {
                e.Graphics.DrawString(txtReceiptPreview.Text, printFont, Brushes.Black, e.MarginBounds.Left, e.MarginBounds.Top);
            }
            e.HasMorePages = false;
        }

        private static string TwoColumn(string left, string right)
        {
            int space = ReceiptWidth - left.Length - right.Length;
            if (space < 1) space = 1;
            return left + new string(' ', space) + right;
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 36;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 234, 248);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.RowTemplate.Height = 34;
        }
    }
}
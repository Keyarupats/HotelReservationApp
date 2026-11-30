using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using HotelReservation.BusinessLogic.Repository;
using Model;

namespace HotelReservation.BusinessLogic.Controller
{
    public class BillingController
    {
        public const decimal ExtraTowelRate = 200.00m;

        private readonly BillingRepository billingRepository;

        public BillingController()
        {
            billingRepository = new BillingRepository();
        }

        public List<MenuItemModel> GetMenuItems()
        {
            return billingRepository.GetMenuItems();
        }

        public List<TodayCheckOutRowModel> GetTodayCheckOuts(string keyword = "")
        {
            return billingRepository.GetTodayCheckOuts((keyword ?? string.Empty).Trim());
        }

        public (decimal FoodTotal, decimal TowelTotal, decimal OverstayTotal, decimal DamageTotal, decimal AddOnsTotal) CalculateCheckOutAddOns(
            IEnumerable<FoodOrderItemModel> foodOrders,
            int towelQty,
            int overstayIntervals,
            decimal overstayRatePer30Min,
            decimal damageAmount)
        {
            decimal foodTotal = foodOrders?.Sum(f => f.LineTotal) ?? 0.00m;
            decimal towelTotal = Math.Max(0, towelQty) * ExtraTowelRate;
            decimal overstayTotal = Math.Max(0, overstayIntervals) * Math.Max(0.00m, overstayRatePer30Min);
            decimal safeDamage = Math.Max(0.00m, damageAmount);
            decimal addOnsTotal = foodTotal + towelTotal + overstayTotal + safeDamage;

            return (foodTotal, towelTotal, overstayTotal, safeDamage, addOnsTotal);
        }

        public bool ProcessCheckOut(CheckOutRequestModel request, decimal overstayRatePer30Min, out string receiptPath, out string message)
        {
            receiptPath = string.Empty;

            if (request == null || request.ReservationId <= 0)
            {
                message = "Please select a departing guest.";
                return false;
            }

            if (request.TowelQty < 0 || request.OverstayIntervals < 0 || request.DamageAmount < 0)
            {
                message = "Quantities and Item Damage estimated amount must be non-negative.";
                return false;
            }

            var totals = CalculateCheckOutAddOns(
                request.FoodOrders,
                request.TowelQty,
                request.OverstayIntervals,
                overstayRatePer30Min,
                request.DamageAmount);

            if (totals.AddOnsTotal > 0)
            {
                PaymentInputModel payment = new PaymentInputModel
                {
                    PaymentMode = request.PaymentMode ?? string.Empty,
                    AmountDue = totals.AddOnsTotal,
                    AmountPaid = request.AmountPaid,
                    ReferenceNo = request.ReferenceNo
                };

                if (!ReservationController.ValidatePayment(payment, totals.AddOnsTotal, out message))
                {
                    return false;
                }

                request.PaymentMode = payment.PaymentMode;
                request.AmountPaid = payment.AmountPaid;
                request.ReferenceNo = payment.ReferenceNo;
            }
            else
            {
                request.PaymentMode = null;
                request.AmountPaid = 0.00m;
                request.ReferenceNo = null;
            }

            billingRepository.ProcessCheckOut(request);
            receiptPath = SaveReceiptFile(request.ReservationId);
            message = "Check-out completed and room moved to Cleaning.";
            return true;
        }

        public List<ReceiptHistoryRowModel> GetReceiptHistory(string keyword = "")
        {
            return billingRepository.GetReceiptHistory((keyword ?? string.Empty).Trim());
        }

        public ReceiptDetailModel? GetReceiptDetail(int reservationId)
        {
            return billingRepository.GetReceiptDetail(reservationId);
        }

        public string BuildReceiptText(ReceiptDetailModel d)
        {
            string activeMode = !string.IsNullOrWhiteSpace(d.CheckInPaymentMode)
                ? d.CheckInPaymentMode
                : (!string.IsNullOrWhiteSpace(d.DownPaymentMode) ? d.DownPaymentMode : "N/A");

            decimal activePaid = !string.IsNullOrWhiteSpace(d.CheckInPaymentMode)
                ? d.CheckInAmountPaid
                : d.DownPaymentTendered;

            decimal activeChange = !string.IsNullOrWhiteSpace(d.CheckInPaymentMode)
                ? d.CheckInChange
                : d.DownPaymentChange;

            string activeRef = !string.IsNullOrWhiteSpace(d.CheckInPaymentMode)
                ? (string.IsNullOrWhiteSpace(d.CheckInReferenceNo) ? "N/A" : d.CheckInReferenceNo)
                : (string.IsNullOrWhiteSpace(d.DownPaymentReferenceNo) ? "N/A" : d.DownPaymentReferenceNo);

            string damageDesc = string.IsNullOrWhiteSpace(d.DamageDescription) ? "None" : d.DamageDescription;
            string checkInActual = d.ActualCheckInDateTime.HasValue
                ? d.ActualCheckInDateTime.Value.ToString("MM/dd/yyyy hh:mm tt")
                : "Pending Check-In";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("============================================================");
            sb.AppendLine("          HOTEL RESERVATION & BILLING RECEIPT");
            sb.AppendLine("============================================================");
            sb.AppendLine($"Reservation No : {d.ReservationCode}");
            sb.AppendLine($"Date Issued    : {d.DateIssued:MM/dd/yyyy hh:mm tt}");
            sb.AppendLine("--- SECTION 1: GUEST & BOOKING DETAILS (Module 3 / 4) -----");
            sb.AppendLine($"Guest Name     : {d.GuestFullName}");
            sb.AppendLine($"Mobile / Email : {d.ContactNo} / {d.Email}");
            sb.AppendLine($"ID Presented   : {d.IDType} - {d.IDNum}");
            sb.AppendLine($"Room(s)        : {d.RoomList}");
            sb.AppendLine($"Check-In       : {d.CheckInDate:MM/dd/yyyy} at 2:00 PM");
            sb.AppendLine($"Check-Out      : {d.CheckOutDate:MM/dd/yyyy} at 10:00 AM");
            sb.AppendLine($"Occupancy      : {d.Adults} Adult(s), {d.Children} Child(ren) (≤4 y.o. Free)");
            sb.AppendLine($"Rollaway Bed   : {d.RollawayCount} bed(s) — ₱{d.RollawayFee:#,##0.00}");
            sb.AppendLine($"Subtotal       : ₱{d.Subtotal:#,##0.00}");
            string vatLabel = string.Equals(d.DiscountType, ReservationController.DiscountSeniorPwd, StringComparison.OrdinalIgnoreCase)
                ? "VAT (Exempt)   "
                : "VAT (12%)      ";
            if (d.DiscountAmount > 0)
            {
                sb.AppendLine($"Discount ({d.DiscountType}, {d.DiscountRate * 100:0}%): -₱{d.DiscountAmount:#,##0.00}");
            }
            else
            {
                sb.AppendLine($"Discount       : {d.DiscountType} (₱0.00)");
            }
            sb.AppendLine($"{vatLabel}: ₱{d.VatAmount:#,##0.00}");
            sb.AppendLine($"Gross Total    : ₱{d.GrossTotal:#,##0.00}");
            sb.AppendLine($"Down Payment   : ₱{d.DownPaymentPaid:#,##0.00}");
            sb.AppendLine($"Balance Due    : ₱{d.BalanceDue:#,##0.00}");
            sb.AppendLine("--- SECTION 2: CHECK-IN & PAYMENT DETAILS -----------------");
            sb.AppendLine($"Check-In Time  : {checkInActual}");
            sb.AppendLine($"Payment Mode   : {activeMode}");
            sb.AppendLine($"Amount Paid    : ₱{activePaid:#,##0.00}");
            sb.AppendLine($"Change         : ₱{activeChange:#,##0.00}");
            sb.AppendLine($"Reference No.  : {activeRef}");

            if (string.Equals(d.Status, "CheckedOut", StringComparison.OrdinalIgnoreCase))
            {
                sb.AppendLine("--- SECTION 3: ADD-ONS SUMMARY (Module 7 Check-Out) -------");
                sb.AppendLine($"Food Orders    : ₱{d.FoodTotal:#,##0.00}");
                sb.AppendLine($"Extra Towel(s) : ₱{d.TowelTotal:#,##0.00}");
                sb.AppendLine($"Overstay       : {d.OverstayIntervals} x 30 mins  ₱{d.OverstayTotal:#,##0.00}");
                sb.AppendLine($"Item Damage    : ₱{d.DamageTotal:#,##0.00} ({damageDesc})");
                sb.AppendLine($"Add-Ons Total  : ₱{d.AddOnsTotal:#,##0.00}");
                if (!string.IsNullOrWhiteSpace(d.CheckOutPaymentMode))
                {
                    string coRef = string.IsNullOrWhiteSpace(d.CheckOutReferenceNo) ? "N/A" : d.CheckOutReferenceNo;
                    sb.AppendLine($"Add-On Payment : {d.CheckOutPaymentMode} | Paid ₱{d.CheckOutAmountPaid:#,##0.00} | Change ₱{d.CheckOutChange:#,##0.00} | Ref {coRef}");
                }
            }

            sb.AppendLine("------------------------------------------------------------");
            sb.AppendLine($"GRAND TOTAL    : ₱{d.GrandTotal:#,##0.00}");
            sb.AppendLine($"STATUS         : {d.PaymentStatus}");
            sb.AppendLine("============================================================");
            return sb.ToString();
        }

        public string SaveReceiptFile(int reservationId)
        {
            return SaveReceiptPdfFile(reservationId);
        }

        public string SaveReceiptPdfFile(int reservationId, string? targetFilePath = null)
        {
            ReceiptDetailModel? detail = billingRepository.GetReceiptDetail(reservationId);
            if (detail == null)
            {
                return string.Empty;
            }

            string fullPath;
            if (!string.IsNullOrWhiteSpace(targetFilePath))
            {
                string? dir = Path.GetDirectoryName(targetFilePath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                fullPath = targetFilePath;
            }
            else
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Receipts");
                Directory.CreateDirectory(folder);
                DateTime fileDate = detail.ActualCheckOutDateTime ?? detail.CheckInDate;
                string safeName = SanitizeFileName(detail.GuestFullName.Replace(" ", ""));
                string fileName = $"{fileDate:MM-dd-yyyy}-{safeName}.pdf";
                fullPath = Path.Combine(folder, fileName);
            }

            string text = BuildReceiptText(detail).Replace("₱", "PHP ").Replace("≤", "<=").Replace("•", "-").Replace("→", "->").Replace("—", "-");
            byte[] pdfBytes = BuildSimplePdf(text);
            File.WriteAllBytes(fullPath, pdfBytes);
            return fullPath;
        }

        private static byte[] BuildSimplePdf(string content)
        {
            string[] lines = content.Replace("\r\n", "\n").Split('\n');
            StringBuilder stream = new StringBuilder();
            stream.AppendLine("BT");
            stream.AppendLine("/F1 10 Tf");
            stream.AppendLine("14 TL");
            stream.AppendLine("42 755 Td");
            foreach (string rawLine in lines)
            {
                string escaped = rawLine
                    .Replace("\\", "\\\\")
                    .Replace("(", "\\(")
                    .Replace(")", "\\)");
                StringBuilder ascii = new StringBuilder();
                foreach (char ch in escaped)
                {
                    ascii.Append(ch >= 32 && ch <= 126 ? ch : ' ');
                }
                stream.AppendLine($"({ascii}) Tj T*");
            }
            stream.AppendLine("ET");

            string streamStr = stream.ToString();
            int streamLen = Encoding.ASCII.GetByteCount(streamStr);

            List<string> objects = new List<string>
            {
                "1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n",
                "2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n",
                "3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >>\nendobj\n",
                $"4 0 obj\n<< /Length {streamLen} >>\nstream\n{streamStr}endstream\nendobj\n",
                "5 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Courier >>\nendobj\n"
            };

            StringBuilder pdf = new StringBuilder();
            pdf.Append("%PDF-1.4\n");
            List<int> offsets = new List<int> { 0 };
            foreach (string obj in objects)
            {
                offsets.Add(Encoding.ASCII.GetByteCount(pdf.ToString()));
                pdf.Append(obj);
            }

            int xrefPos = Encoding.ASCII.GetByteCount(pdf.ToString());
            pdf.Append($"xref\n0 {objects.Count + 1}\n");
            pdf.Append("0000000000 65535 f \n");
            for (int i = 1; i < offsets.Count; i++)
            {
                pdf.Append($"{offsets[i]:0000000000} 00000 n \n");
            }
            pdf.Append($"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xrefPos}\n%%EOF\n");

            return Encoding.ASCII.GetBytes(pdf.ToString());
        }

        private static string SanitizeFileName(string name)
        {
            char[] invalid = Path.GetInvalidFileNameChars();
            StringBuilder sb = new StringBuilder();
            foreach (char c in name)
            {
                if (!invalid.Contains(c))
                {
                    sb.Append(c);
                }
            }
            return sb.Length > 0 ? sb.ToString() : "Guest";
        }
    }
}

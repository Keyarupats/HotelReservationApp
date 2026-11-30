using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using HotelReservation.BusinessLogic.Repository;
using Model;

namespace HotelReservation.BusinessLogic.Controller
{
    public class ReservationController
    {
        public const decimal RollawayFeePerNight = 800.00m;
        public const decimal VatRate = 0.12m;
        public const decimal DownPaymentRate = 0.50m;
        public const int MaxRoomsPerBooking = 4;
        public const string DiscountRegular = "Regular";
        public const string DiscountSeniorPwd = "Senior Citizen / PWD";
        public const decimal SeniorPwdDiscountRate = 0.20m;

        private readonly ReservationRepository reservationRepository;
        private readonly BillingController billingController;

        public ReservationController()
        {
            reservationRepository = new ReservationRepository();
            billingController = new BillingController();
        }

        public static string NormalizeDiscountType(string? discountType)
        {
            return string.Equals(discountType?.Trim(), DiscountSeniorPwd, StringComparison.OrdinalIgnoreCase)
                ? DiscountSeniorPwd
                : DiscountRegular;
        }

        public BookingQuoteModel CalculateQuote(IEnumerable<SelectedRoomItem> selectedRooms, DateTime checkInDate, DateTime checkOutDate, int rollawayCount, string? discountType = DiscountRegular)
        {
            int nights = Math.Max(0, (checkOutDate.Date - checkInDate.Date).Days);
            decimal nightlyTotal = selectedRooms?.Sum(r => r.RatePerNight) ?? 0.00m;
            decimal roomCharge = nightlyTotal * nights;
            decimal rollawayFee = Math.Max(0, rollawayCount) * RollawayFeePerNight * nights;
            decimal subtotal = roomCharge + rollawayFee;

            string normalizedType = NormalizeDiscountType(discountType);
            bool isSeniorPwd = normalizedType == DiscountSeniorPwd;
            decimal discountRate = isSeniorPwd ? SeniorPwdDiscountRate : 0.00m;
            decimal discountAmount = Math.Round(subtotal * discountRate, 2, MidpointRounding.AwayFromZero);
            decimal vat = isSeniorPwd ? 0.00m : Math.Round(subtotal * VatRate, 2, MidpointRounding.AwayFromZero);
            decimal gross = (subtotal - discountAmount) + vat;
            decimal downPayment = Math.Round(gross * DownPaymentRate, 2, MidpointRounding.AwayFromZero);

            return new BookingQuoteModel
            {
                Nights = nights,
                RoomCharge = roomCharge,
                RollawayFee = rollawayFee,
                Subtotal = subtotal,
                DiscountType = normalizedType,
                DiscountRate = discountRate,
                DiscountAmount = discountAmount,
                VatAmount = vat,
                GrossTotal = gross,
                DownPayment = downPayment
            };
        }

        public static bool ValidatePayment(PaymentInputModel payment, decimal amountDue, out string errorMessage)
        {
            if (amountDue <= 0)
            {
                errorMessage = string.Empty;
                return true;
            }

            if (payment == null)
            {
                errorMessage = "Payment details are required.";
                return false;
            }

            if (string.Equals(payment.PaymentMode, "Cash", StringComparison.OrdinalIgnoreCase))
            {
                if (payment.AmountPaid < amountDue)
                {
                    errorMessage = $"Cash tendered must be at least ₱{amountDue:#,##0.00}.";
                    return false;
                }

                payment.PaymentMode = "Cash";
                payment.AmountDue = amountDue;
                payment.ChangeAmount = payment.AmountPaid - amountDue;
                payment.ReferenceNo = null;
                errorMessage = string.Empty;
                return true;
            }

            if (string.Equals(payment.PaymentMode, "Debit/Credit/E-Wallet", StringComparison.OrdinalIgnoreCase))
            {
                string refNo = (payment.ReferenceNo ?? string.Empty).Trim();
                if (!Regex.IsMatch(refNo, @"^\d{12}$"))
                {
                    errorMessage = "Debit / Credit / E-Wallet requires an exact 12-digit numeric reference number.";
                    return false;
                }

                payment.PaymentMode = "Debit/Credit/E-Wallet";
                payment.AmountDue = amountDue;
                payment.AmountPaid = amountDue;
                payment.ChangeAmount = 0.00m;
                payment.ReferenceNo = refNo;
                errorMessage = string.Empty;
                return true;
            }

            errorMessage = "Please select a valid Mode of Payment.";
            return false;
        }

        public bool CreateBooking(BookingRequestModel request, out BookingResultModel? result, out string message)
        {
            result = null;

            if (request == null || request.GuestId <= 0)
            {
                message = "Please select or register a guest first.";
                return false;
            }

            if (request.SelectedRooms == null || request.SelectedRooms.Count == 0 || request.SelectedRooms.Count > MaxRoomsPerBooking)
            {
                message = "Please select between 1 and 4 rooms.";
                return false;
            }

            if (request.CheckInDate.Date < DateTime.Today)
            {
                message = "Check-In Date must be today or later.";
                return false;
            }

            if (request.CheckOutDate.Date <= request.CheckInDate.Date)
            {
                message = "Check-Out Date must be at least 1 night after Check-In Date.";
                return false;
            }

            request.DiscountType = NormalizeDiscountType(request.DiscountType);
            BookingQuoteModel quote = CalculateQuote(request.SelectedRooms, request.CheckInDate, request.CheckOutDate, request.RollawayCount, request.DiscountType);
            PaymentInputModel payment = new PaymentInputModel
            {
                PaymentMode = request.PaymentMode,
                AmountDue = quote.DownPayment,
                AmountPaid = request.AmountPaid,
                ReferenceNo = request.ReferenceNo
            };

            if (!ValidatePayment(payment, quote.DownPayment, out message))
            {
                return false;
            }

            request.PaymentMode = payment.PaymentMode;
            request.AmountPaid = payment.AmountPaid;
            request.ReferenceNo = payment.ReferenceNo;

            result = reservationRepository.CreateBooking(request);
            result.ReceiptFilePath = billingController.SaveReceiptFile(result.ReservationId);
            message = $"Reservation {result.ReservationCode} confirmed.";
            return true;
        }

        public bool CreateWalkIn(BookingRequestModel request, out BookingResultModel? result, out string message)
        {
            result = null;

            if (request == null || request.GuestId <= 0)
            {
                message = "Please select or register a guest first.";
                return false;
            }

            if (request.SelectedRooms == null || request.SelectedRooms.Count == 0 || request.SelectedRooms.Count > MaxRoomsPerBooking)
            {
                message = "Please select between 1 and 4 rooms.";
                return false;
            }

            request.CheckInDate = DateTime.Today;
            if (request.CheckOutDate.Date <= DateTime.Today)
            {
                message = "Check-Out Date must be at least 1 night after today.";
                return false;
            }

            request.DiscountType = NormalizeDiscountType(request.DiscountType);
            BookingQuoteModel quote = CalculateQuote(request.SelectedRooms, DateTime.Today, request.CheckOutDate, request.RollawayCount, request.DiscountType);
            PaymentInputModel payment = new PaymentInputModel
            {
                PaymentMode = request.PaymentMode,
                AmountDue = quote.GrossTotal,
                AmountPaid = request.AmountPaid,
                ReferenceNo = request.ReferenceNo
            };

            if (!ValidatePayment(payment, quote.GrossTotal, out message))
            {
                return false;
            }

            request.PaymentMode = payment.PaymentMode;
            request.AmountPaid = payment.AmountPaid;
            request.ReferenceNo = payment.ReferenceNo;

            result = reservationRepository.CreateWalkIn(request);
            result.ReceiptFilePath = billingController.SaveReceiptFile(result.ReservationId);
            message = $"Walk-In Check-In {result.ReservationCode} completed.";
            return true;
        }

        public List<ArrivingGuestRowModel> GetArrivingGuests(string dateFilter, string keyword = "")
        {
            return reservationRepository.GetArrivingGuests(dateFilter, (keyword ?? string.Empty).Trim());
        }

        public bool CheckInArrivingGuest(int reservationId, int? rollawayCount, decimal balanceDue, PaymentInputModel payment, out string receiptPath, out string message)
        {
            receiptPath = string.Empty;

            if (reservationId <= 0)
            {
                message = "Please select an arriving reservation.";
                return false;
            }

            if (!ValidatePayment(payment, balanceDue, out message))
            {
                return false;
            }

            bool ok = reservationRepository.CheckInGuest(reservationId, rollawayCount, payment);
            if (!ok)
            {
                message = "Failed to check in guest.";
                return false;
            }

            receiptPath = billingController.SaveReceiptFile(reservationId);
            message = "Guest checked in successfully.";
            return true;
        }

        public bool CancelReservation(int reservationId, out string message)
        {
            if (reservationId <= 0)
            {
                message = "Please select a confirmed reservation to cancel.";
                return false;
            }

            bool ok = reservationRepository.CancelReservation(reservationId);
            message = ok ? "Reservation cancelled and reserved room(s) released." : "Failed to cancel reservation.";
            return ok;
        }
    }
}

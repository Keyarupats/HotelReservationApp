using System;
using System.Collections.Generic;

namespace Model
{
    public enum BillingDialogMode
    {
        DownPayment,
        CheckIn,
        FullPay,
        CheckOut
    }

    public class MenuItemModel
    {
        public int MenuItemId { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }

        public override string ToString() => $"{ItemName} - ₱{UnitPrice:#,##0.00}";
    }

    public class FoodOrderItemModel
    {
        public int MenuItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;
    }

    public class PaymentInputModel
    {
        public string PaymentMode { get; set; } = "Cash";
        public decimal AmountDue { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal ChangeAmount { get; set; }
        public string? ReferenceNo { get; set; }
    }

    public class TodayCheckOutRowModel
    {
        public int ReservationId { get; set; }
        public string ReservationCode { get; set; } = string.Empty;
        public string GuestFullName { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public string Rooms { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public DateTime ExpectedCheckOutDateTime { get; set; }
        public decimal OverstayRatePer30Min { get; set; }
        public decimal FoodTotal { get; set; }
        public decimal GrossTotal { get; set; }
    }

    public class CheckOutRequestModel
    {
        public int ReservationId { get; set; }
        public List<FoodOrderItemModel> FoodOrders { get; set; } = new List<FoodOrderItemModel>();
        public int TowelQty { get; set; }
        public int OverstayIntervals { get; set; }
        public string? DamageDescription { get; set; }
        public decimal DamageAmount { get; set; }
        public string? PaymentMode { get; set; }
        public decimal AmountPaid { get; set; }
        public string? ReferenceNo { get; set; }
    }

    public class ReceiptHistoryRowModel
    {
        public int ReservationId { get; set; }
        public string ReservationCode { get; set; } = string.Empty;
        public string GuestName { get; set; } = string.Empty;
        public string ModeOfPayment { get; set; } = string.Empty;
        public string RoomsBooked { get; set; } = string.Empty;
        public DateTime CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public decimal TotalAmountPaid { get; set; }
    }

    public class ReceiptDetailModel
    {
        public int ReservationId { get; set; }
        public string ReservationCode { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime DateIssued { get; set; }
        public string GuestFullName { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string IDType { get; set; } = string.Empty;
        public string IDNum { get; set; } = string.Empty;
        public string RoomList { get; set; } = string.Empty;
        public int PaxCount { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int RollawayCount { get; set; }
        public decimal RollawayFee { get; set; }
        public decimal Subtotal { get; set; }
        public string DiscountType { get; set; } = "Regular";
        public decimal DiscountRate { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal VatAmount { get; set; }
        public decimal GrossTotal { get; set; }
        public decimal DownPaymentPaid { get; set; }
        public decimal BalanceDue { get; set; }
        public DateTime? ActualCheckInDateTime { get; set; }
        public DateTime? ActualCheckOutDateTime { get; set; }
        public string CheckInPaymentMode { get; set; } = string.Empty;
        public decimal CheckInAmountPaid { get; set; }
        public decimal CheckInChange { get; set; }
        public string CheckInReferenceNo { get; set; } = string.Empty;
        public string DownPaymentMode { get; set; } = string.Empty;
        public decimal DownPaymentTendered { get; set; }
        public decimal DownPaymentChange { get; set; }
        public string DownPaymentReferenceNo { get; set; } = string.Empty;
        public string CheckOutPaymentMode { get; set; } = string.Empty;
        public decimal CheckOutAmountPaid { get; set; }
        public decimal CheckOutChange { get; set; }
        public string CheckOutReferenceNo { get; set; } = string.Empty;
        public decimal FoodTotal { get; set; }
        public int TowelQty { get; set; }
        public decimal TowelTotal { get; set; }
        public int OverstayIntervals { get; set; }
        public decimal OverstayTotal { get; set; }
        public decimal DamageTotal { get; set; }
        public string DamageDescription { get; set; } = string.Empty;
        public decimal AddOnsTotal { get; set; }
        public decimal GrandTotal { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
    }
}

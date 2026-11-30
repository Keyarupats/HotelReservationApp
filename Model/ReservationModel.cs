using System;
using System.Collections.Generic;

namespace Model
{
    public class SelectedRoomItem
    {
        public int RoomId { get; set; }
        public int RoomTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public int BedCount { get; set; }
        public int PaxCount { get; set; } = 2;
        public decimal RatePerNight { get; set; }
        public decimal OverstayRatePer30Min { get; set; }
    }

    public class BookingQuoteModel
    {
        public int Nights { get; set; }
        public decimal RoomCharge { get; set; }
        public decimal RollawayFee { get; set; }
        public decimal Subtotal { get; set; }
        public string DiscountType { get; set; } = "Regular";
        public decimal DiscountRate { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal VatAmount { get; set; }
        public decimal GrossTotal { get; set; }
        public decimal DownPayment { get; set; }
        public decimal BalanceDue => GrossTotal - DownPayment;
    }

    public class BookingRequestModel
    {
        public int GuestId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int Adults { get; set; } = 2;
        public int Children { get; set; }
        public int RollawayCount { get; set; }
        public string DiscountType { get; set; } = "Regular";
        public List<SelectedRoomItem> SelectedRooms { get; set; } = new List<SelectedRoomItem>();
        public string PaymentMode { get; set; } = "Cash";
        public decimal AmountPaid { get; set; }
        public string? ReferenceNo { get; set; }
    }

    public class BookingResultModel
    {
        public int ReservationId { get; set; }
        public string ReservationCode { get; set; } = string.Empty;
        public decimal GrossTotal { get; set; }
        public decimal DownPayment { get; set; }
        public string ReceiptFilePath { get; set; } = string.Empty;
    }

    public class ArrivingGuestRowModel
    {
        public int ReservationId { get; set; }
        public string ReservationCode { get; set; } = string.Empty;
        public string GuestFullName { get; set; } = string.Empty;
        public string Rooms { get; set; } = string.Empty;
        public int RoomCount { get; set; }
        public DateTime BookedDate { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int Nights { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public int RollawayCount { get; set; }
        public decimal RoomCharge { get; set; }
        public string DiscountType { get; set; } = "Regular";
        public decimal DiscountRate { get; set; }
        public decimal DiscountAmount { get; set; }
        public string IDType { get; set; } = string.Empty;
        public string IDNum { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal GrossTotal { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal BalanceDue { get; set; }
    }

    public class RoomGuestInfoModel
    {
        public int ReservationId { get; set; }
        public string ReservationCode { get; set; } = string.Empty;
        public string GuestFullName { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string IDType { get; set; } = string.Empty;
        public string IDNum { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int Nights { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public int RoomId { get; set; }
        public int PaxCount { get; set; }
        public decimal RatePerNight { get; set; }
        public string RoomsBooked { get; set; } = string.Empty;
        public int RollawayCount { get; set; }
        public decimal GrossTotal { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal BalanceDue { get; set; }
        public DateTime? ActualCheckInDateTime { get; set; }
    }
}

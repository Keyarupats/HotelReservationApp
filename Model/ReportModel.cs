using System;
using System.Collections.Generic;

namespace Model
{
    public class RevenueReportRow
    {
        public int ReservationId { get; set; }
        public string ReservationCode { get; set; } = string.Empty;
        public int GuestId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public string Rooms { get; set; } = string.Empty;
        public string Tiers { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal Revenue { get; set; }
    }

    public class RevenueReportSummary
    {
        public decimal TotalRevenue { get; set; }
        public int TotalGuestCount { get; set; }
        public List<RevenueReportRow> Rows { get; set; } = new List<RevenueReportRow>();
    }

    public class OccupancyReportRow
    {
        public int RoomId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public int BedCount { get; set; }
        public int OccupiedNights { get; set; }
        public int AvailableNights { get; set; }
        public decimal OccupancyRate { get; set; }
    }

    public class GuestReportRow
    {
        public int GuestId { get; set; }
        public string GuestCode { get; set; } = string.Empty;
        public string GuestName { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public string IDType { get; set; } = string.Empty;
        public string IDNum { get; set; } = string.Empty;
        public int TotalBookings { get; set; }
        public int TotalRoomsBooked { get; set; }
        public decimal TotalBilled { get; set; }
        public DateTime LastStay { get; set; }
    }

    public class ReservationReportRow
    {
        public int ReservationId { get; set; }
        public string ReservationCode { get; set; } = string.Empty;
        public string GuestName { get; set; } = string.Empty;
        public string Rooms { get; set; } = string.Empty;
        public string Tiers { get; set; } = string.Empty;
        public DateTime BookedDate { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int Nights { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal GrossTotal { get; set; }
        public decimal DownPayment { get; set; }
    }
}

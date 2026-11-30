using System;

namespace Model
{
    public class RoomModel
    {
        public int RoomId { get; set; }
        public int RoomTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public int BedCount { get; set; }
        public decimal Rate2Pax { get; set; }
        public decimal Rate4Pax { get; set; }
        public decimal Rate6Pax { get; set; }
        public decimal OverstayRatePer30Min { get; set; }
        public string Status { get; set; } = "Available";
        public int? ReservationId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;

        public string RoomNumber => RoomId.ToString();
        public string BedLabel => BedCount == 1 ? "1 Bed" : $"{BedCount} Beds";
        public bool IsAvailable => string.Equals(Status?.Trim(), "Available", StringComparison.OrdinalIgnoreCase);

        public decimal GetRateForPax(int paxCount)
        {
            return paxCount switch
            {
                2 => Rate2Pax,
                4 => Rate4Pax,
                6 => Rate6Pax,
                _ => Rate2Pax
            };
        }
    }
}

namespace Model
{
    public class RoomTypeModel
    {
        public int RoomTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public decimal Rate2Pax { get; set; }
        public decimal Rate4Pax { get; set; }
        public decimal Rate6Pax { get; set; }
        public decimal OverstayRatePer30Min { get; set; }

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

    public class TierAvailabilityModel : RoomTypeModel
    {
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public bool IsFullyBooked => AvailableRooms <= 0;
    }
}

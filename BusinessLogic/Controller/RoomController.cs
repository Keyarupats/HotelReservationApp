using System;
using System.Collections.Generic;
using HotelReservation.BusinessLogic.Repository;
using Model;

namespace HotelReservation.BusinessLogic.Controller
{
    public class RoomController
    {
        private readonly RoomRepository roomRepository;

        public RoomController()
        {
            roomRepository = new RoomRepository();
        }

        public List<RoomTypeModel> GetRoomTypes()
        {
            return roomRepository.GetRoomTypes();
        }

        public List<AmenityModel> GetAmenitiesByTier(int? tierId = null)
        {
            return roomRepository.GetAmenitiesByTier(tierId);
        }

        public List<TierAvailabilityModel> GetTierAvailability(DateTime checkInDate, DateTime checkOutDate)
        {
            if (checkInDate.Date < DateTime.Today)
            {
                throw new ArgumentException("Check-In Date must be today or later.");
            }

            if (checkOutDate.Date <= checkInDate.Date)
            {
                throw new ArgumentException("Check-Out Date must be at least 1 night after Check-In Date.");
            }

            return roomRepository.GetTierAvailability(checkInDate.Date, checkOutDate.Date);
        }

        public List<RoomModel> GetAvailableRoomsByTier(int roomTypeId, DateTime checkInDate, DateTime checkOutDate)
        {
            if (checkInDate.Date < DateTime.Today)
            {
                throw new ArgumentException("Check-In Date must be today or later.");
            }

            if (checkOutDate.Date <= checkInDate.Date)
            {
                throw new ArgumentException("Check-Out Date must be at least 1 night after Check-In Date.");
            }

            return roomRepository.GetAvailableRoomsByTier(roomTypeId, checkInDate.Date, checkOutDate.Date);
        }

        public List<RoomModel> GetWalkInRooms(DateTime? checkOutDate = null)
        {
            return roomRepository.GetWalkInRooms(checkOutDate);
        }

        public List<RoomModel> GetAllRooms(string tierFilter = "ALL")
        {
            return roomRepository.GetAllRooms(tierFilter);
        }

        public List<RoomModel> GetRoomStatusByDate(DateTime statusDate, string tierFilter = "ALL", string statusFilter = "ALL")
        {
            return roomRepository.GetRoomStatusByDate(statusDate.Date, tierFilter, statusFilter);
        }

        public RoomGuestInfoModel? GetRoomGuestInfo(int roomId, DateTime statusDate)
        {
            return roomRepository.GetRoomGuestInfo(roomId, statusDate.Date);
        }

        public bool ToggleOperationalStatus(int roomId, string currentStatus, out string targetStatus, out string message)
        {
            targetStatus = string.Empty;

            if (!string.Equals(UserSession.CurrentRole, "Front Desk Staff", StringComparison.OrdinalIgnoreCase))
            {
                message = "Only Front Desk Staff can change room housekeeping or maintenance status.";
                return false;
            }

            if (string.Equals(currentStatus, "Available", StringComparison.OrdinalIgnoreCase))
            {
                targetStatus = "Maintenance";
            }
            else if (string.Equals(currentStatus, "Cleaning", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(currentStatus, "Maintenance", StringComparison.OrdinalIgnoreCase))
            {
                targetStatus = "Available";
            }
            else
            {
                message = "Reserved and Occupied rooms cannot be manually toggled.";
                return false;
            }

            bool ok = roomRepository.UpdateRoomStatus(roomId, targetStatus);
            message = ok ? $"Room {roomId} updated to {targetStatus}." : "Failed to update room status.";
            return ok;
        }

        public bool UpdateTierRates(RoomTypeModel tier, out string message)
        {
            if (!string.Equals(UserSession.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                message = "Only Admin users can edit room tier rates.";
                return false;
            }

            if (tier == null || tier.RoomTypeId <= 0)
            {
                message = "Please select a valid room tier.";
                return false;
            }

            if (tier.Rate2Pax < 0 || tier.Rate4Pax < 0 || tier.Rate6Pax < 0 || tier.OverstayRatePer30Min < 0)
            {
                message = "Rates cannot be negative.";
                return false;
            }

            bool ok = roomRepository.UpdateTierRates(tier);
            message = ok
                ? $"{tier.TypeName} tier rates updated. Existing reserved and occupied rooms retain their booked rates."
                : "Failed to update room tier rates.";
            return ok;
        }
    }
}

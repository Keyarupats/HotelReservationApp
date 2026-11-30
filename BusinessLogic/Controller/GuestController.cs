using System;
using System.Collections.Generic;
using System.Globalization;
using HotelReservation.BusinessLogic.Repository;
using Model;

namespace HotelReservation.BusinessLogic.Controller
{
    public class GuestController
    {
        private readonly GuestRepository guestRepository;

        public GuestController()
        {
            guestRepository = new GuestRepository();
        }

        public static bool TryParseDateOfBirth(string dobText, out DateTime dateOfBirth)
        {
            return DateTime.TryParseExact(
                (dobText ?? string.Empty).Trim(),
                "MM/dd/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dateOfBirth);
        }

        public static bool ValidateGuest(GuestModel guest, out string errorMessage)
        {
            if (guest == null)
            {
                errorMessage = "Guest information is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(guest.FirstName) || string.IsNullOrWhiteSpace(guest.LastName))
            {
                errorMessage = "First Name and Last Name are required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(guest.ContactNo))
            {
                errorMessage = "Mobile Number is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(guest.Email))
            {
                errorMessage = "Email Address is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(guest.IDType) || string.IsNullOrWhiteSpace(guest.IDNum))
            {
                errorMessage = "ID Type and ID Number are required.";
                return false;
            }

            if (guest.DateOfBirth == default || guest.DateOfBirth.Date > DateTime.Today)
            {
                errorMessage = "Please enter a valid Date of Birth (MM/dd/yyyy).";
                return false;
            }

            int age = GuestModel.ComputeAge(guest.DateOfBirth);
            if (age < 19)
            {
                errorMessage = "Primary booking guest must be at least 19 years old.";
                return false;
            }

            guest.Age = age;
            errorMessage = string.Empty;
            return true;
        }

        public List<GuestModel> GetGuests(bool includeInactive = false, string statusFilter = "ALL")
        {
            return guestRepository.GetGuests(includeInactive, statusFilter);
        }

        public List<GuestModel> SearchGuests(string keyword, bool includeInactive = false, bool excludeActiveBookings = false, string statusFilter = "ALL")
        {
            return guestRepository.SearchGuests((keyword ?? string.Empty).Trim(), includeInactive, excludeActiveBookings, statusFilter);
        }

        public bool AddGuest(GuestModel guest, out int newGuestId, out string message)
        {
            newGuestId = 0;
            if (!ValidateGuest(guest, out message))
            {
                return false;
            }

            guest.FirstName = guest.FirstName.Trim();
            guest.LastName = guest.LastName.Trim();
            guest.ContactNo = guest.ContactNo.Trim();
            guest.Email = guest.Email.Trim();
            guest.IDType = guest.IDType.Trim();
            guest.IDNum = guest.IDNum.Trim();

            int result = guestRepository.AddGuest(guest);
            if (result == -2)
            {
                message = "Primary booking guest must be at least 19 years old.";
                return false;
            }

            if (result == -1)
            {
                message = "A guest with this Mobile Number already exists.";
                return false;
            }

            if (result <= 0)
            {
                message = "Failed to register guest.";
                return false;
            }

            newGuestId = result;
            guest.GuestId = result;
            message = "Guest profile registered successfully.";
            return true;
        }

        public bool UpdateGuest(GuestModel guest, out string message)
        {
            if (guest == null || guest.GuestId <= 0)
            {
                message = "Please select a guest to update.";
                return false;
            }

            if (!ValidateGuest(guest, out message))
            {
                return false;
            }

            guest.FirstName = guest.FirstName.Trim();
            guest.LastName = guest.LastName.Trim();
            guest.ContactNo = guest.ContactNo.Trim();
            guest.Email = guest.Email.Trim();
            guest.IDType = guest.IDType.Trim();
            guest.IDNum = guest.IDNum.Trim();

            int result = guestRepository.UpdateGuest(guest);
            if (result == -2)
            {
                message = "Primary booking guest must be at least 19 years old.";
                return false;
            }

            if (result == -1)
            {
                message = "Another guest already uses this Mobile Number.";
                return false;
            }

            if (result <= 0)
            {
                message = "Failed to update guest profile.";
                return false;
            }

            message = "Guest profile updated successfully.";
            return true;
        }

        public bool ArchiveGuest(int guestId, out string message)
        {
            if (guestId <= 0)
            {
                message = "Please select a guest to archive.";
                return false;
            }

            int result = guestRepository.ArchiveGuest(guestId);
            if (result == -1)
            {
                message = "Cannot archive a guest who currently has an active reservation or stay.";
                return false;
            }

            if (result <= 0)
            {
                message = "Failed to archive guest profile.";
                return false;
            }

            message = "Guest profile archived successfully.";
            return true;
        }

        public bool RestoreGuest(int guestId, out string message)
        {
            if (!string.Equals(UserSession.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                message = "Only Admin users can restore archived guests.";
                return false;
            }

            if (guestId <= 0)
            {
                message = "Please select an archived guest to restore.";
                return false;
            }

            bool ok = guestRepository.RestoreGuest(guestId);
            message = ok ? "Guest restored to Active successfully." : "Failed to restore guest.";
            return ok;
        }

        public static DateTime ComputeDobFromAge(int age)
        {
            return DateTime.Today.AddYears(-age);
        }
    }
}

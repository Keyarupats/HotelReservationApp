using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Model;

namespace HotelReservation.BusinessLogic.Repository
{
    public class GuestRepository
    {
        private readonly string connectionString;

        public GuestRepository()
        {
            connectionString = DatabaseConfig.ConnectionString;
        }

        public List<GuestModel> GetGuests(bool includeInactive = false, string statusFilter = "ALL")
        {
            List<GuestModel> list = new List<GuestModel>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetGuests", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IncludeInactive", includeInactive);
            cmd.Parameters.AddWithValue("@StatusFilter", string.IsNullOrWhiteSpace(statusFilter) ? "ALL" : statusFilter);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapGuest(reader));
            }

            return list;
        }

        public List<GuestModel> SearchGuests(string searchText, bool includeInactive = false, bool excludeActiveBookings = false, string statusFilter = "ALL")
        {
            List<GuestModel> list = new List<GuestModel>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spSearchGuests", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchText", searchText ?? string.Empty);
            cmd.Parameters.AddWithValue("@IncludeInactive", includeInactive);
            cmd.Parameters.AddWithValue("@ExcludeActiveBookings", excludeActiveBookings);
            cmd.Parameters.AddWithValue("@StatusFilter", string.IsNullOrWhiteSpace(statusFilter) ? "ALL" : statusFilter);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapGuest(reader));
            }

            return list;
        }

        public int AddGuest(GuestModel guest)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spAddGuests", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ContactNo", guest.ContactNo);
            cmd.Parameters.AddWithValue("@FirstName", guest.FirstName);
            cmd.Parameters.AddWithValue("@LastName", guest.LastName);
            cmd.Parameters.AddWithValue("@MI", string.IsNullOrWhiteSpace(guest.MI) ? DBNull.Value : guest.MI.Trim());
            cmd.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = guest.DateOfBirth.Date;
            cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(guest.Address) ? DBNull.Value : guest.Address.Trim());
            cmd.Parameters.AddWithValue("@Email", guest.Email);
            cmd.Parameters.AddWithValue("@IDType", guest.IDType);
            cmd.Parameters.AddWithValue("@IDNum", guest.IDNum);

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        public int UpdateGuest(GuestModel guest)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spUpdateGuest", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@GuestId", guest.GuestId);
            cmd.Parameters.AddWithValue("@ContactNo", guest.ContactNo);
            cmd.Parameters.AddWithValue("@FirstName", guest.FirstName);
            cmd.Parameters.AddWithValue("@LastName", guest.LastName);
            cmd.Parameters.AddWithValue("@MI", string.IsNullOrWhiteSpace(guest.MI) ? DBNull.Value : guest.MI.Trim());
            cmd.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = guest.DateOfBirth.Date;
            cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(guest.Address) ? DBNull.Value : guest.Address.Trim());
            cmd.Parameters.AddWithValue("@Email", guest.Email);
            cmd.Parameters.AddWithValue("@IDType", guest.IDType);
            cmd.Parameters.AddWithValue("@IDNum", guest.IDNum);

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        public int ArchiveGuest(int guestId)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spDeleteGuest", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@GuestId", guestId);

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        public bool RestoreGuest(int guestId)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spRestoreGuest", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@GuestId", guestId);

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
        }

        private static GuestModel MapGuest(SqlDataReader reader)
        {
            return new GuestModel
            {
                GuestId = Convert.ToInt32(reader["GuestId"]),
                GuestCode = reader["GuestCode"].ToString() ?? string.Empty,
                ContactNo = reader["ContactNo"].ToString() ?? string.Empty,
                FirstName = reader["FirstName"].ToString() ?? string.Empty,
                LastName = reader["LastName"].ToString() ?? string.Empty,
                MI = reader["MI"] == DBNull.Value ? null : reader["MI"].ToString(),
                FullName = reader["FullName"].ToString() ?? string.Empty,
                DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                Age = Convert.ToInt32(reader["Age"]),
                Address = reader["Address"] == DBNull.Value ? null : reader["Address"].ToString(),
                Email = reader["Email"].ToString() ?? string.Empty,
                IDType = reader["IDType"].ToString() ?? string.Empty,
                IDNum = reader["IDNum"].ToString() ?? string.Empty,
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                GuestStatus = reader["GuestStatus"].ToString() ?? "Active",
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };
        }
    }
}

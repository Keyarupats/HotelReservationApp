using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Model;

namespace HotelReservation.BusinessLogic.Repository
{
    public class ReportRepository
    {
        private readonly string connectionString;

        public ReportRepository()
        {
            connectionString = DatabaseConfig.ConnectionString;
        }

        public List<RevenueReportRow> GetRevenueReport(int year, int? month, string tier = "ALL")
        {
            List<RevenueReportRow> list = new List<RevenueReportRow>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetRevenueReport", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Year", year);
            cmd.Parameters.AddWithValue("@Month", month.HasValue ? month.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Tier", string.IsNullOrWhiteSpace(tier) ? "ALL" : tier);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new RevenueReportRow
                {
                    ReservationId = Convert.ToInt32(reader["ReservationId"]),
                    ReservationCode = reader["ReservationCode"].ToString() ?? string.Empty,
                    GuestId = Convert.ToInt32(reader["GuestId"]),
                    GuestName = reader["GuestName"].ToString() ?? string.Empty,
                    Rooms = reader["Rooms"] == DBNull.Value ? string.Empty : reader["Rooms"].ToString() ?? string.Empty,
                    Tiers = reader["Tiers"] == DBNull.Value ? string.Empty : reader["Tiers"].ToString() ?? string.Empty,
                    CheckInDate = Convert.ToDateTime(reader["CheckInDate"]),
                    CheckOutDate = Convert.ToDateTime(reader["CheckOutDate"]),
                    Revenue = Convert.ToDecimal(reader["Revenue"])
                });
            }

            return list;
        }

        public List<OccupancyReportRow> GetOccupancyReport(int year, int? month, string tier = "ALL")
        {
            List<OccupancyReportRow> list = new List<OccupancyReportRow>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetOccupancyReport", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Year", year);
            cmd.Parameters.AddWithValue("@Month", month.HasValue ? month.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Tier", string.IsNullOrWhiteSpace(tier) ? "ALL" : tier);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new OccupancyReportRow
                {
                    RoomId = Convert.ToInt32(reader["RoomId"]),
                    TypeName = reader["TypeName"].ToString() ?? string.Empty,
                    BedCount = Convert.ToInt32(reader["BedCount"]),
                    OccupiedNights = Convert.ToInt32(reader["OccupiedNights"]),
                    AvailableNights = Convert.ToInt32(reader["AvailableNights"]),
                    OccupancyRate = Convert.ToDecimal(reader["OccupancyRate"])
                });
            }

            return list;
        }

        public List<GuestReportRow> GetGuestReport(int year, int? month, string tier = "ALL")
        {
            List<GuestReportRow> list = new List<GuestReportRow>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetGuestReport", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Year", year);
            cmd.Parameters.AddWithValue("@Month", month.HasValue ? month.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Tier", string.IsNullOrWhiteSpace(tier) ? "ALL" : tier);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new GuestReportRow
                {
                    GuestId = Convert.ToInt32(reader["GuestId"]),
                    GuestCode = reader["GuestCode"].ToString() ?? string.Empty,
                    GuestName = reader["GuestName"].ToString() ?? string.Empty,
                    ContactNo = reader["ContactNo"].ToString() ?? string.Empty,
                    IDType = reader["IDType"].ToString() ?? string.Empty,
                    IDNum = reader["IDNum"].ToString() ?? string.Empty,
                    TotalBookings = Convert.ToInt32(reader["TotalBookings"]),
                    TotalRoomsBooked = Convert.ToInt32(reader["TotalRoomsBooked"]),
                    TotalBilled = Convert.ToDecimal(reader["TotalBilled"]),
                    LastStay = Convert.ToDateTime(reader["LastStay"])
                });
            }

            return list;
        }

        public List<ReservationReportRow> GetReservationReport(int year, int? month, string tier = "ALL")
        {
            List<ReservationReportRow> list = new List<ReservationReportRow>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetReservationReport", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Year", year);
            cmd.Parameters.AddWithValue("@Month", month.HasValue ? month.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Tier", string.IsNullOrWhiteSpace(tier) ? "ALL" : tier);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ReservationReportRow
                {
                    ReservationId = Convert.ToInt32(reader["ReservationId"]),
                    ReservationCode = reader["ReservationCode"].ToString() ?? string.Empty,
                    GuestName = reader["GuestName"].ToString() ?? string.Empty,
                    Rooms = reader["Rooms"] == DBNull.Value ? string.Empty : reader["Rooms"].ToString() ?? string.Empty,
                    Tiers = reader["Tiers"] == DBNull.Value ? string.Empty : reader["Tiers"].ToString() ?? string.Empty,
                    BookedDate = Convert.ToDateTime(reader["BookedDate"]),
                    CheckInDate = Convert.ToDateTime(reader["CheckInDate"]),
                    CheckOutDate = Convert.ToDateTime(reader["CheckOutDate"]),
                    Nights = Convert.ToInt32(reader["Nights"]),
                    Status = reader["Status"].ToString() ?? string.Empty,
                    GrossTotal = Convert.ToDecimal(reader["GrossTotal"]),
                    DownPayment = Convert.ToDecimal(reader["DownPayment"])
                });
            }

            return list;
        }
    }
}

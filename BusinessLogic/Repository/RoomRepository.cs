using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Model;

namespace HotelReservation.BusinessLogic.Repository
{
    public class RoomRepository
    {
        private readonly string connectionString;

        public RoomRepository()
        {
            connectionString = DatabaseConfig.ConnectionString;
        }

        public List<RoomTypeModel> GetRoomTypes()
        {
            List<RoomTypeModel> list = new List<RoomTypeModel>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetRoomTypes", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new RoomTypeModel
                {
                    RoomTypeId = Convert.ToInt32(reader["RoomTypeId"]),
                    TypeName = reader["TypeName"].ToString() ?? string.Empty,
                    Rate2Pax = Convert.ToDecimal(reader["Rate2Pax"]),
                    Rate4Pax = Convert.ToDecimal(reader["Rate4Pax"]),
                    Rate6Pax = Convert.ToDecimal(reader["Rate6Pax"]),
                    OverstayRatePer30Min = Convert.ToDecimal(reader["OverstayRatePer30Min"])
                });
            }

            return list;
        }

        public bool UpdateTierRates(RoomTypeModel tier)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spUpdateTierRates", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RoomTypeId", tier.RoomTypeId);
            cmd.Parameters.AddWithValue("@Rate2Pax", tier.Rate2Pax);
            cmd.Parameters.AddWithValue("@Rate4Pax", tier.Rate4Pax);
            cmd.Parameters.AddWithValue("@Rate6Pax", tier.Rate6Pax);
            cmd.Parameters.AddWithValue("@OverstayRatePer30Min", tier.OverstayRatePer30Min);

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result != null && Convert.ToInt32(result) > 0;
        }

        public List<AmenityModel> GetAmenitiesByTier(int? tierId = null)
        {
            List<AmenityModel> list = new List<AmenityModel>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetAllAmenities", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TierId", tierId.HasValue ? tierId.Value : DBNull.Value);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new AmenityModel
                {
                    AmenityId = Convert.ToInt32(reader["AmenityId"]),
                    Name = reader["Name"].ToString() ?? string.Empty,
                    TierId = Convert.ToInt32(reader["TierId"])
                });
            }

            return list;
        }

        public List<TierAvailabilityModel> GetTierAvailability(DateTime checkInDate, DateTime checkOutDate)
        {
            List<TierAvailabilityModel> list = new List<TierAvailabilityModel>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetTierAvailability", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CheckInDate", SqlDbType.Date).Value = checkInDate.Date;
            cmd.Parameters.Add("@CheckOutDate", SqlDbType.Date).Value = checkOutDate.Date;

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new TierAvailabilityModel
                {
                    RoomTypeId = Convert.ToInt32(reader["RoomTypeId"]),
                    TypeName = reader["TypeName"].ToString() ?? string.Empty,
                    Rate2Pax = Convert.ToDecimal(reader["Rate2Pax"]),
                    Rate4Pax = Convert.ToDecimal(reader["Rate4Pax"]),
                    Rate6Pax = Convert.ToDecimal(reader["Rate6Pax"]),
                    OverstayRatePer30Min = Convert.ToDecimal(reader["OverstayRatePer30Min"]),
                    TotalRooms = Convert.ToInt32(reader["TotalRooms"]),
                    AvailableRooms = Convert.ToInt32(reader["AvailableRooms"])
                });
            }

            return list;
        }

        public List<RoomModel> GetAvailableRoomsByTier(int roomTypeId, DateTime checkInDate, DateTime checkOutDate)
        {
            List<RoomModel> list = new List<RoomModel>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetAvailableRoomsByTier", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RoomTypeId", roomTypeId);
            cmd.Parameters.Add("@CheckInDate", SqlDbType.Date).Value = checkInDate.Date;
            cmd.Parameters.Add("@CheckOutDate", SqlDbType.Date).Value = checkOutDate.Date;

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new RoomModel
                {
                    RoomId = Convert.ToInt32(reader["RoomId"]),
                    RoomTypeId = Convert.ToInt32(reader["RoomTypeId"]),
                    TypeName = reader["TypeName"].ToString() ?? string.Empty,
                    BedCount = Convert.ToInt32(reader["BedCount"]),
                    Rate2Pax = Convert.ToDecimal(reader["Rate2Pax"]),
                    Rate4Pax = Convert.ToDecimal(reader["Rate4Pax"]),
                    Rate6Pax = Convert.ToDecimal(reader["Rate6Pax"]),
                    OverstayRatePer30Min = Convert.ToDecimal(reader["OverstayRatePer30Min"]),
                    Status = "Available"
                });
            }

            return list;
        }

        public List<RoomModel> GetWalkInRooms(DateTime? checkOutDate = null)
        {
            List<RoomModel> list = new List<RoomModel>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetWalkInRooms", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@CheckOutDate", SqlDbType.Date).Value = checkOutDate.HasValue ? checkOutDate.Value.Date : DBNull.Value;

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new RoomModel
                {
                    RoomId = Convert.ToInt32(reader["RoomId"]),
                    RoomTypeId = Convert.ToInt32(reader["RoomTypeId"]),
                    TypeName = reader["TypeName"].ToString() ?? string.Empty,
                    BedCount = Convert.ToInt32(reader["BedCount"]),
                    Rate2Pax = Convert.ToDecimal(reader["Rate2Pax"]),
                    Rate4Pax = Convert.ToDecimal(reader["Rate4Pax"]),
                    Rate6Pax = Convert.ToDecimal(reader["Rate6Pax"]),
                    OverstayRatePer30Min = Convert.ToDecimal(reader["OverstayRatePer30Min"]),
                    Status = "Available"
                });
            }

            return list;
        }

        public List<RoomModel> GetAllRooms(string typeNameFilter = "ALL")
        {
            List<RoomModel> list = new List<RoomModel>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetAllRooms", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TypeNameFilter", string.IsNullOrWhiteSpace(typeNameFilter) ? "ALL" : typeNameFilter);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new RoomModel
                {
                    RoomId = Convert.ToInt32(reader["RoomId"]),
                    RoomTypeId = Convert.ToInt32(reader["RoomTypeId"]),
                    TypeName = reader["TypeName"].ToString() ?? string.Empty,
                    BedCount = Convert.ToInt32(reader["BedCount"]),
                    Rate2Pax = Convert.ToDecimal(reader["Rate2Pax"]),
                    Rate4Pax = Convert.ToDecimal(reader["Rate4Pax"]),
                    Rate6Pax = Convert.ToDecimal(reader["Rate6Pax"]),
                    OverstayRatePer30Min = Convert.ToDecimal(reader["OverstayRatePer30Min"]),
                    Status = reader["Status"].ToString() ?? "Available"
                });
            }

            return list;
        }

        public List<RoomModel> GetRoomStatusByDate(DateTime statusDate, string typeNameFilter = "ALL", string statusFilter = "ALL")
        {
            List<RoomModel> list = new List<RoomModel>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetRoomStatusByDate", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@StatusDate", SqlDbType.Date).Value = statusDate.Date;
            cmd.Parameters.AddWithValue("@TypeNameFilter", string.IsNullOrWhiteSpace(typeNameFilter) ? "ALL" : typeNameFilter);
            cmd.Parameters.AddWithValue("@StatusFilter", string.IsNullOrWhiteSpace(statusFilter) ? "ALL" : statusFilter);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new RoomModel
                {
                    RoomId = Convert.ToInt32(reader["RoomId"]),
                    RoomTypeId = Convert.ToInt32(reader["RoomTypeId"]),
                    TypeName = reader["TypeName"].ToString() ?? string.Empty,
                    BedCount = Convert.ToInt32(reader["BedCount"]),
                    Rate2Pax = Convert.ToDecimal(reader["Rate2Pax"]),
                    Rate4Pax = Convert.ToDecimal(reader["Rate4Pax"]),
                    Rate6Pax = Convert.ToDecimal(reader["Rate6Pax"]),
                    OverstayRatePer30Min = Convert.ToDecimal(reader["OverstayRatePer30Min"]),
                    ReservationId = reader["ReservationId"] == DBNull.Value ? null : Convert.ToInt32(reader["ReservationId"]),
                    GuestName = reader["GuestName"] == DBNull.Value ? string.Empty : reader["GuestName"].ToString() ?? string.Empty,
                    Status = reader["EffectiveStatus"].ToString() ?? "Available"
                });
            }

            return list;
        }

        public RoomGuestInfoModel? GetRoomGuestInfo(int roomId, DateTime statusDate)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetRoomGuestInfo", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RoomId", roomId);
            cmd.Parameters.Add("@StatusDate", SqlDbType.Date).Value = statusDate.Date;

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new RoomGuestInfoModel
                {
                    ReservationId = Convert.ToInt32(reader["ReservationId"]),
                    ReservationCode = reader["ReservationCode"].ToString() ?? string.Empty,
                    GuestFullName = reader["GuestFullName"].ToString() ?? string.Empty,
                    ContactNo = reader["ContactNo"].ToString() ?? string.Empty,
                    Email = reader["Email"].ToString() ?? string.Empty,
                    IDType = reader["IDType"].ToString() ?? string.Empty,
                    IDNum = reader["IDNum"].ToString() ?? string.Empty,
                    Status = reader["Status"].ToString() ?? string.Empty,
                    CheckInDate = Convert.ToDateTime(reader["CheckInDate"]),
                    CheckOutDate = Convert.ToDateTime(reader["CheckOutDate"]),
                    Nights = Convert.ToInt32(reader["Nights"]),
                    Adults = Convert.ToInt32(reader["Adults"]),
                    Children = Convert.ToInt32(reader["Children"]),
                    RoomId = Convert.ToInt32(reader["RoomId"]),
                    PaxCount = Convert.ToInt32(reader["PaxCount"]),
                    RatePerNight = Convert.ToDecimal(reader["RatePerNight"]),
                    RoomsBooked = reader["RoomsBooked"].ToString() ?? string.Empty,
                    RollawayCount = Convert.ToInt32(reader["RollawayCount"]),
                    GrossTotal = Convert.ToDecimal(reader["GrossTotal"]),
                    TotalPaid = Convert.ToDecimal(reader["TotalPaid"]),
                    BalanceDue = Convert.ToDecimal(reader["BalanceDue"]),
                    ActualCheckInDateTime = reader["ActualCheckInDateTime"] == DBNull.Value ? null : Convert.ToDateTime(reader["ActualCheckInDateTime"])
                };
            }

            return null;
        }

        public bool UpdateRoomStatus(int roomId, string newStatus)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spUpdateRoomStatus", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RoomId", roomId);
            cmd.Parameters.AddWithValue("@Status", newStatus);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}

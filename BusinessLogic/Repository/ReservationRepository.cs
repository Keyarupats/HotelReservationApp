using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using Model;

namespace HotelReservation.BusinessLogic.Repository
{
    public class ReservationRepository
    {
        private readonly string connectionString;

        public ReservationRepository()
        {
            connectionString = DatabaseConfig.ConnectionString;
        }

        public BookingResultModel CreateBooking(BookingRequestModel request)
        {
            string roomsCsv = string.Join(",", request.SelectedRooms.Select(r => $"{r.RoomId}:{r.PaxCount}"));

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spCreateBooking", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@GuestId", request.GuestId);
            cmd.Parameters.Add("@CheckInDate", SqlDbType.Date).Value = request.CheckInDate.Date;
            cmd.Parameters.Add("@CheckOutDate", SqlDbType.Date).Value = request.CheckOutDate.Date;
            cmd.Parameters.AddWithValue("@Adults", request.Adults);
            cmd.Parameters.AddWithValue("@Children", request.Children);
            cmd.Parameters.AddWithValue("@RollawayCount", request.RollawayCount);
            cmd.Parameters.AddWithValue("@RoomsCsv", roomsCsv);
            cmd.Parameters.AddWithValue("@PaymentMode", request.PaymentMode);
            cmd.Parameters.AddWithValue("@AmountPaid", request.AmountPaid);
            cmd.Parameters.AddWithValue("@ReferenceNo", string.IsNullOrWhiteSpace(request.ReferenceNo) ? DBNull.Value : request.ReferenceNo.Trim());
            cmd.Parameters.AddWithValue("@DiscountType", string.IsNullOrWhiteSpace(request.DiscountType) ? "Regular" : request.DiscountType);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new BookingResultModel
                {
                    ReservationId = Convert.ToInt32(reader["ReservationId"]),
                    ReservationCode = reader["ReservationCode"].ToString() ?? string.Empty,
                    GrossTotal = Convert.ToDecimal(reader["GrossTotal"]),
                    DownPayment = Convert.ToDecimal(reader["DownPayment"])
                };
            }

            throw new InvalidOperationException("Failed to create booking.");
        }

        public BookingResultModel CreateWalkIn(BookingRequestModel request)
        {
            string roomsCsv = string.Join(",", request.SelectedRooms.Select(r => $"{r.RoomId}:{r.PaxCount}"));

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spCreateWalkIn", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@GuestId", request.GuestId);
            cmd.Parameters.Add("@CheckOutDate", SqlDbType.Date).Value = request.CheckOutDate.Date;
            cmd.Parameters.AddWithValue("@Adults", request.Adults);
            cmd.Parameters.AddWithValue("@Children", request.Children);
            cmd.Parameters.AddWithValue("@RollawayCount", request.RollawayCount);
            cmd.Parameters.AddWithValue("@RoomsCsv", roomsCsv);
            cmd.Parameters.AddWithValue("@PaymentMode", request.PaymentMode);
            cmd.Parameters.AddWithValue("@AmountPaid", request.AmountPaid);
            cmd.Parameters.AddWithValue("@ReferenceNo", string.IsNullOrWhiteSpace(request.ReferenceNo) ? DBNull.Value : request.ReferenceNo.Trim());
            cmd.Parameters.AddWithValue("@DiscountType", string.IsNullOrWhiteSpace(request.DiscountType) ? "Regular" : request.DiscountType);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new BookingResultModel
                {
                    ReservationId = Convert.ToInt32(reader["ReservationId"]),
                    ReservationCode = reader["ReservationCode"].ToString() ?? string.Empty,
                    GrossTotal = Convert.ToDecimal(reader["GrossTotal"]),
                    DownPayment = 0.00m
                };
            }

            throw new InvalidOperationException("Failed to create walk-in booking.");
        }

        public List<ArrivingGuestRowModel> GetArrivingGuests(string dateFilter, string keyword = "")
        {
            List<ArrivingGuestRowModel> list = new List<ArrivingGuestRowModel>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetArrivingGuests", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DateFilter", string.IsNullOrWhiteSpace(dateFilter) ? "Today" : dateFilter);
            cmd.Parameters.AddWithValue("@Keyword", keyword ?? string.Empty);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ArrivingGuestRowModel
                {
                    ReservationId = Convert.ToInt32(reader["ReservationId"]),
                    ReservationCode = reader["ReservationCode"].ToString() ?? string.Empty,
                    GuestFullName = reader["GuestFullName"].ToString() ?? string.Empty,
                    Rooms = reader["Rooms"] == DBNull.Value ? string.Empty : reader["Rooms"].ToString() ?? string.Empty,
                    RoomCount = Convert.ToInt32(reader["RoomCount"]),
                    BookedDate = Convert.ToDateTime(reader["BookedDate"]),
                    CheckInDate = Convert.ToDateTime(reader["CheckInDate"]),
                    CheckOutDate = Convert.ToDateTime(reader["CheckOutDate"]),
                    Nights = Convert.ToInt32(reader["Nights"]),
                    Adults = Convert.ToInt32(reader["Adults"]),
                    Children = Convert.ToInt32(reader["Children"]),
                    RollawayCount = Convert.ToInt32(reader["RollawayCount"]),
                    RoomCharge = Convert.ToDecimal(reader["RoomCharge"]),
                    DiscountType = reader["DiscountType"] == DBNull.Value ? "Regular" : reader["DiscountType"].ToString() ?? "Regular",
                    DiscountRate = reader["DiscountRate"] == DBNull.Value ? 0.00m : Convert.ToDecimal(reader["DiscountRate"]),
                    DiscountAmount = reader["DiscountAmount"] == DBNull.Value ? 0.00m : Convert.ToDecimal(reader["DiscountAmount"]),
                    IDType = reader["IDType"].ToString() ?? string.Empty,
                    IDNum = reader["IDNum"].ToString() ?? string.Empty,
                    Status = reader["Status"].ToString() ?? string.Empty,
                    GrossTotal = Convert.ToDecimal(reader["GrossTotal"]),
                    TotalPaid = Convert.ToDecimal(reader["TotalPaid"]),
                    BalanceDue = Convert.ToDecimal(reader["BalanceDue"])
                });
            }

            return list;
        }

        public bool CheckInGuest(int reservationId, int? rollawayCount, PaymentInputModel payment)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spCheckInGuest", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReservationId", reservationId);
            cmd.Parameters.AddWithValue("@RollawayCount", rollawayCount.HasValue ? rollawayCount.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@PaymentMode", string.IsNullOrWhiteSpace(payment.PaymentMode) ? DBNull.Value : payment.PaymentMode);
            cmd.Parameters.AddWithValue("@AmountPaid", payment.AmountPaid);
            cmd.Parameters.AddWithValue("@ReferenceNo", string.IsNullOrWhiteSpace(payment.ReferenceNo) ? DBNull.Value : payment.ReferenceNo.Trim());

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result != null && Convert.ToInt32(result) == 1;
        }

        public bool CancelReservation(int reservationId)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spCancelReservation", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReservationId", reservationId);

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result != null && Convert.ToInt32(result) == 1;
        }
    }
}

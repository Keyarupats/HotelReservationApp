using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using Model;

namespace HotelReservation.BusinessLogic.Repository
{
    public class BillingRepository
    {
        private readonly string connectionString;

        public BillingRepository()
        {
            connectionString = DatabaseConfig.ConnectionString;
        }

        public List<MenuItemModel> GetMenuItems()
        {
            List<MenuItemModel> list = new List<MenuItemModel>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetMenuItems", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new MenuItemModel
                {
                    MenuItemId = Convert.ToInt32(reader["MenuItemId"]),
                    ItemCode = reader["ItemCode"].ToString() ?? string.Empty,
                    ItemName = reader["ItemName"].ToString() ?? string.Empty,
                    Category = reader["Category"].ToString() ?? string.Empty,
                    UnitPrice = Convert.ToDecimal(reader["UnitPrice"])
                });
            }

            return list;
        }

        public List<TodayCheckOutRowModel> GetTodayCheckOuts(string keyword = "")
        {
            List<TodayCheckOutRowModel> list = new List<TodayCheckOutRowModel>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetTodayCheckOuts", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Keyword", keyword ?? string.Empty);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new TodayCheckOutRowModel
                {
                    ReservationId = Convert.ToInt32(reader["ReservationId"]),
                    ReservationCode = reader["ReservationCode"].ToString() ?? string.Empty,
                    GuestFullName = reader["GuestFullName"].ToString() ?? string.Empty,
                    ContactNo = reader["ContactNo"].ToString() ?? string.Empty,
                    Rooms = reader["Rooms"] == DBNull.Value ? string.Empty : reader["Rooms"].ToString() ?? string.Empty,
                    CheckInDate = Convert.ToDateTime(reader["CheckInDate"]),
                    CheckOutDate = Convert.ToDateTime(reader["CheckOutDate"]),
                    ExpectedCheckOutDateTime = Convert.ToDateTime(reader["ExpectedCheckOutDateTime"]),
                    OverstayRatePer30Min = reader["OverstayRatePer30Min"] == DBNull.Value ? 0.00m : Convert.ToDecimal(reader["OverstayRatePer30Min"]),
                    FoodTotal = Convert.ToDecimal(reader["FoodTotal"]),
                    GrossTotal = Convert.ToDecimal(reader["GrossTotal"])
                });
            }

            return list;
        }

        public decimal ProcessCheckOut(CheckOutRequestModel request)
        {
            string? foodCsv = request.FoodOrders != null && request.FoodOrders.Count > 0
                ? string.Join(",", request.FoodOrders.Select(f => $"{f.MenuItemId}:{f.Quantity}"))
                : null;

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spCheckOut", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReservationId", request.ReservationId);
            cmd.Parameters.AddWithValue("@FoodItemsCsv", string.IsNullOrWhiteSpace(foodCsv) ? DBNull.Value : foodCsv);
            cmd.Parameters.AddWithValue("@TowelQty", request.TowelQty);
            cmd.Parameters.AddWithValue("@OverstayIntervals", request.OverstayIntervals);
            cmd.Parameters.AddWithValue("@DamageDescription", string.IsNullOrWhiteSpace(request.DamageDescription) ? DBNull.Value : request.DamageDescription.Trim());
            cmd.Parameters.AddWithValue("@DamageAmount", request.DamageAmount);
            cmd.Parameters.AddWithValue("@PaymentMode", string.IsNullOrWhiteSpace(request.PaymentMode) ? DBNull.Value : request.PaymentMode);
            cmd.Parameters.AddWithValue("@AmountPaid", request.AmountPaid);
            cmd.Parameters.AddWithValue("@ReferenceNo", string.IsNullOrWhiteSpace(request.ReferenceNo) ? DBNull.Value : request.ReferenceNo.Trim());

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0.00m;
        }

        public List<ReceiptHistoryRowModel> GetReceiptHistory(string keyword = "")
        {
            List<ReceiptHistoryRowModel> list = new List<ReceiptHistoryRowModel>();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetReceiptHistory", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Keyword", keyword ?? string.Empty);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ReceiptHistoryRowModel
                {
                    ReservationId = Convert.ToInt32(reader["ReservationId"]),
                    ReservationCode = reader["ReservationCode"].ToString() ?? string.Empty,
                    GuestName = reader["GuestName"].ToString() ?? string.Empty,
                    ModeOfPayment = reader["ModeOfPayment"] == DBNull.Value ? "N/A" : reader["ModeOfPayment"].ToString() ?? "N/A",
                    RoomsBooked = reader["RoomsBooked"] == DBNull.Value ? string.Empty : reader["RoomsBooked"].ToString() ?? string.Empty,
                    CheckIn = Convert.ToDateTime(reader["CheckIn"]),
                    CheckOut = reader["CheckOut"] == DBNull.Value ? null : Convert.ToDateTime(reader["CheckOut"]),
                    TotalAmountPaid = Convert.ToDecimal(reader["TotalAmountPaid"])
                });
            }

            return list;
        }

        public ReceiptDetailModel? GetReceiptDetail(int reservationId)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spGetReceiptDetail", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReservationId", reservationId);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new ReceiptDetailModel
                {
                    ReservationId = Convert.ToInt32(reader["ReservationId"]),
                    ReservationCode = reader["ReservationCode"].ToString() ?? string.Empty,
                    Status = reader["Status"].ToString() ?? string.Empty,
                    DateIssued = Convert.ToDateTime(reader["DateIssued"]),
                    GuestFullName = reader["GuestFullName"].ToString() ?? string.Empty,
                    ContactNo = reader["ContactNo"].ToString() ?? string.Empty,
                    Email = reader["Email"].ToString() ?? string.Empty,
                    IDType = reader["IDType"].ToString() ?? string.Empty,
                    IDNum = reader["IDNum"].ToString() ?? string.Empty,
                    RoomList = reader["RoomList"] == DBNull.Value ? string.Empty : reader["RoomList"].ToString() ?? string.Empty,
                    PaxCount = reader["PaxCount"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PaxCount"]),
                    Adults = Convert.ToInt32(reader["Adults"]),
                    Children = Convert.ToInt32(reader["Children"]),
                    CheckInDate = Convert.ToDateTime(reader["CheckInDate"]),
                    CheckOutDate = Convert.ToDateTime(reader["CheckOutDate"]),
                    RollawayCount = Convert.ToInt32(reader["RollawayCount"]),
                    RollawayFee = Convert.ToDecimal(reader["RollawayFee"]),
                    Subtotal = Convert.ToDecimal(reader["Subtotal"]),
                    DiscountType = reader["DiscountType"] == DBNull.Value ? "Regular" : reader["DiscountType"].ToString() ?? "Regular",
                    DiscountRate = reader["DiscountRate"] == DBNull.Value ? 0.00m : Convert.ToDecimal(reader["DiscountRate"]),
                    DiscountAmount = reader["DiscountAmount"] == DBNull.Value ? 0.00m : Convert.ToDecimal(reader["DiscountAmount"]),
                    VatAmount = Convert.ToDecimal(reader["VatAmount"]),
                    GrossTotal = Convert.ToDecimal(reader["GrossTotal"]),
                    DownPaymentPaid = Convert.ToDecimal(reader["DownPaymentPaid"]),
                    BalanceDue = Convert.ToDecimal(reader["BalanceDue"]),
                    ActualCheckInDateTime = reader["ActualCheckInDateTime"] == DBNull.Value ? null : Convert.ToDateTime(reader["ActualCheckInDateTime"]),
                    ActualCheckOutDateTime = reader["ActualCheckOutDateTime"] == DBNull.Value ? null : Convert.ToDateTime(reader["ActualCheckOutDateTime"]),
                    CheckInPaymentMode = reader["CheckInPaymentMode"] == DBNull.Value ? string.Empty : reader["CheckInPaymentMode"].ToString() ?? string.Empty,
                    CheckInAmountPaid = Convert.ToDecimal(reader["CheckInAmountPaid"]),
                    CheckInChange = Convert.ToDecimal(reader["CheckInChange"]),
                    CheckInReferenceNo = reader["CheckInReferenceNo"] == DBNull.Value ? string.Empty : reader["CheckInReferenceNo"].ToString() ?? string.Empty,
                    DownPaymentMode = reader["DownPaymentMode"] == DBNull.Value ? string.Empty : reader["DownPaymentMode"].ToString() ?? string.Empty,
                    DownPaymentTendered = Convert.ToDecimal(reader["DownPaymentTendered"]),
                    DownPaymentChange = Convert.ToDecimal(reader["DownPaymentChange"]),
                    DownPaymentReferenceNo = reader["DownPaymentReferenceNo"] == DBNull.Value ? string.Empty : reader["DownPaymentReferenceNo"].ToString() ?? string.Empty,
                    CheckOutPaymentMode = reader["CheckOutPaymentMode"] == DBNull.Value ? string.Empty : reader["CheckOutPaymentMode"].ToString() ?? string.Empty,
                    CheckOutAmountPaid = Convert.ToDecimal(reader["CheckOutAmountPaid"]),
                    CheckOutChange = Convert.ToDecimal(reader["CheckOutChange"]),
                    CheckOutReferenceNo = reader["CheckOutReferenceNo"] == DBNull.Value ? string.Empty : reader["CheckOutReferenceNo"].ToString() ?? string.Empty,
                    FoodTotal = Convert.ToDecimal(reader["FoodTotal"]),
                    TowelQty = Convert.ToInt32(reader["TowelQty"]),
                    TowelTotal = Convert.ToDecimal(reader["TowelTotal"]),
                    OverstayIntervals = Convert.ToInt32(reader["OverstayIntervals"]),
                    OverstayTotal = Convert.ToDecimal(reader["OverstayTotal"]),
                    DamageTotal = Convert.ToDecimal(reader["DamageTotal"]),
                    DamageDescription = reader["DamageDescription"] == DBNull.Value ? string.Empty : reader["DamageDescription"].ToString() ?? string.Empty,
                    AddOnsTotal = Convert.ToDecimal(reader["AddOnsTotal"]),
                    GrandTotal = Convert.ToDecimal(reader["GrandTotal"]),
                    PaymentStatus = reader["PaymentStatus"].ToString() ?? string.Empty
                };
            }

            return null;
        }
    }
}

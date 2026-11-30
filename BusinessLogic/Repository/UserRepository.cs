using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Model;

namespace HotelReservation.BusinessLogic.Repository
{
    public class UserRepository
    {
        private readonly string connectionString;

        public UserRepository()
        {
            connectionString = DatabaseConfig.ConnectionString;
        }

        public UserModel? AuthenticateUser(string username, string password)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("spValidateUserCredentials", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new UserModel
                {
                    Id = Convert.ToInt32(reader["UserId"]),
                    UserId = reader["UserCode"].ToString() ?? string.Empty,
                    Username = reader["Username"].ToString() ?? string.Empty,
                    Role = reader["Role"].ToString() ?? string.Empty,
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }

            return null;
        }
    }
}

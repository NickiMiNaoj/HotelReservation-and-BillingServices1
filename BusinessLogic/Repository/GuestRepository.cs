using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class GuestRepository
    {
        public List<Guest> GetAll(bool includeDeleted, string? searchQuery = null)
        {
            var list = new List<Guest>();
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_Guest_GetAll", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IncludeDeleted", includeDeleted);
            cmd.Parameters.AddWithValue("@SearchQuery", string.IsNullOrWhiteSpace(searchQuery) ? DBNull.Value : searchQuery.Trim());

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Guest
                {
                    GuestID = Convert.ToInt32(reader["GuestID"]),
                    FirstName = reader["FirstName"].ToString() ?? string.Empty,
                    LastName = reader["LastName"].ToString() ?? string.Empty,
                    DateOfBirth = reader["DateOfBirth"] == DBNull.Value ? null : Convert.ToDateTime(reader["DateOfBirth"]),
                    ContactNumber = reader["ContactNumber"].ToString() ?? string.Empty,
                    EmailAddress = reader["EmailAddress"].ToString() ?? string.Empty,
                    Nationality = reader["Nationality"].ToString() ?? "Filipino",
                    IDType = reader["IDType"].ToString() ?? "National ID",
                    IDNumber = reader["IDNumber"].ToString() ?? string.Empty,
                    Address = reader["Address"].ToString() ?? string.Empty,
                    GuestPreferences = reader["GuestPreferences"].ToString() ?? string.Empty,
                    IsDeleted = Convert.ToBoolean(reader["IsDeleted"]),
                    DeletedAt = reader["DeletedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["DeletedAt"]),
                    DeletedBy = reader["DeletedBy"] == DBNull.Value ? string.Empty : reader["DeletedBy"].ToString() ?? string.Empty,
                    ReservationsSummary = reader["ReservationsSummary"].ToString() ?? "No stays yet"
                });
            }
            return list;
        }

        public int Insert(Guest guest)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_Guest_Insert", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FirstName", guest.FirstName.Trim());
            cmd.Parameters.AddWithValue("@LastName", guest.LastName.Trim());
            cmd.Parameters.AddWithValue("@DateOfBirth", guest.DateOfBirth!.Value.Date);
            cmd.Parameters.AddWithValue("@ContactNumber", guest.ContactNumber.Trim());
            cmd.Parameters.AddWithValue("@EmailAddress", guest.EmailAddress.Trim());
            cmd.Parameters.AddWithValue("@IDType", guest.IDType.Trim());
            cmd.Parameters.AddWithValue("@IDNumber", guest.IDNumber.Trim());
            cmd.Parameters.AddWithValue("@Address", guest.Address.Trim());

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Update(Guest guest)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_Guest_Update", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@GuestID", guest.GuestID);
            cmd.Parameters.AddWithValue("@FirstName", guest.FirstName.Trim());
            cmd.Parameters.AddWithValue("@LastName", guest.LastName.Trim());
            cmd.Parameters.AddWithValue("@DateOfBirth", guest.DateOfBirth!.Value.Date);
            cmd.Parameters.AddWithValue("@ContactNumber", guest.ContactNumber.Trim());
            cmd.Parameters.AddWithValue("@EmailAddress", guest.EmailAddress.Trim());
            cmd.Parameters.AddWithValue("@IDType", guest.IDType.Trim());
            cmd.Parameters.AddWithValue("@IDNumber", guest.IDNumber.Trim());
            cmd.Parameters.AddWithValue("@Address", guest.Address.Trim());

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void SoftDelete(int guestId, string deletedBy)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_Guest_SoftDelete", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@GuestID", guestId);
            cmd.Parameters.AddWithValue("@DeletedBy", deletedBy);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}

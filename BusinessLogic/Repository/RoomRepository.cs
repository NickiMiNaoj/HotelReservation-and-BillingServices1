using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class RoomRepository
    {
        // Inserts a new room and returns the new auto-generated RoomID
        public int Insert(Room room)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_Room_Insert", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                AddRoomParameters(cmd, room);

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void Update(Room room)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_Room_Update", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RoomID", room.RoomID);
                AddRoomParameters(cmd, room);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int roomId)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_Room_Delete", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RoomID", roomId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Safely updates room status (Available, Needs Housekeeping, Under Maintenance)
        public void UpdateStatus(int roomId, string newStatus, DateTime checkIn, DateTime checkOut)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_Room_UpdateStatus", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@RoomID", SqlDbType.Int).Value = roomId;
                cmd.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 30).Value = newStatus;
                cmd.Parameters.Add("@CheckIn", SqlDbType.Date).Value = checkIn.Date;
                cmd.Parameters.Add("@CheckOut", SqlDbType.Date).Value = checkOut.Date;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Returns who currently occupies or booked/reserved the room for the selected dates
        public RoomBookingInfo? GetBookingDetails(int roomId, DateTime checkIn, DateTime checkOut)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_Room_GetBookingDetails", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@RoomID", SqlDbType.Int).Value = roomId;
                cmd.Parameters.Add("@CheckIn", SqlDbType.Date).Value = checkIn.Date;
                cmd.Parameters.Add("@CheckOut", SqlDbType.Date).Value = checkOut.Date;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new RoomBookingInfo
                        {
                            ReservationID = Convert.ToInt32(reader["ReservationID"]),
                            GuestID = Convert.ToInt32(reader["GuestID"]),
                            GuestName = reader["GuestName"]?.ToString() ?? string.Empty,
                            Phone = reader["Phone"]?.ToString() ?? string.Empty,
                            Email = reader["Email"]?.ToString() ?? string.Empty,
                            CheckInDate = Convert.ToDateTime(reader["CheckInDate"]),
                            CheckOutDate = Convert.ToDateTime(reader["CheckOutDate"]),
                            NumAdults = Convert.ToInt32(reader["NumAdults"]),
                            NumChildren = Convert.ToInt32(reader["NumChildren"]),
                            OccupancyState = reader["OccupancyState"]?.ToString() ?? string.Empty,
                            ReservationStatus = reader["ReservationStatus"]?.ToString() ?? string.Empty,
                            SpecialRequests = reader["SpecialRequests"]?.ToString() ?? string.Empty
                        };
                    }
                }
            }

            return null;
        }

        // Room list for the grid. A keyword (optional) filters the list.
        public List<Room> GetAll(string? keyword = null)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_Room_GetAll", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (string.IsNullOrWhiteSpace(keyword))
                    cmd.Parameters.AddWithValue("@Keyword", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@Keyword", keyword.Trim());

                conn.Open();
                return ReadRooms(cmd);
            }
        }

        // Rooms for the floor grid. A null/empty roomType means all types.
        public List<Room> GetRoomGrid(DateTime date, string? roomType = null)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_Room_GetGrid", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Date", date.Date);
                if (string.IsNullOrWhiteSpace(roomType))
                    cmd.Parameters.AddWithValue("@RoomType", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@RoomType", roomType);

                conn.Open();
                return ReadRooms(cmd);
            }
        }

        // ---------- helpers ----------
        private static void AddRoomParameters(SqlCommand cmd, Room room)
        {
            cmd.Parameters.AddWithValue("@RoomNumber", room.RoomNumber);
            cmd.Parameters.AddWithValue("@Floor", room.Floor);
            cmd.Parameters.AddWithValue("@RoomType", room.RoomType);
            cmd.Parameters.AddWithValue("@NightlyRate", room.NightlyRate);
            cmd.Parameters.AddWithValue("@MaxCapacity", room.MaxCapacity);
            cmd.Parameters.AddWithValue("@BedType", room.BedType);
            cmd.Parameters.AddWithValue("@Status", room.Status);
            cmd.Parameters.AddWithValue("@Description",
                string.IsNullOrWhiteSpace(room.Description) ? (object)DBNull.Value : room.Description);
            cmd.Parameters.AddWithValue("@Amenities",
                string.IsNullOrWhiteSpace(room.Amenities) ? (object)DBNull.Value : room.Amenities);
        }

        private static List<Room> ReadRooms(SqlCommand cmd)
        {
            List<Room> rooms = new List<Room>();

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    rooms.Add(new Room
                    {
                        RoomID = Convert.ToInt32(reader["RoomID"]),
                        RoomNumber = reader["RoomNumber"].ToString() ?? string.Empty,
                        Floor = Convert.ToInt32(reader["Floor"]),
                        RoomType = reader["RoomType"].ToString() ?? string.Empty,
                        NightlyRate = Convert.ToDecimal(reader["NightlyRate"]),
                        MaxCapacity = Convert.ToInt32(reader["MaxCapacity"]),
                        BedType = reader["BedType"].ToString() ?? "1 Bed",
                        Status = reader["Status"].ToString() ?? "Available",
                        Description = reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString() ?? string.Empty,
                        Amenities = reader["Amenities"] == DBNull.Value ? string.Empty : reader["Amenities"].ToString() ?? string.Empty
                    });
                }
            }
            return rooms;
        }
    }
}
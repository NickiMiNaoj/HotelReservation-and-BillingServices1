using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class HotelOperationsRepository
    {
        public DashboardSummary GetDashboardSummary()
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_Dashboard_GetSummary", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using SqlDataReader r = cmd.ExecuteReader();
            if (r.Read())
            {
                return new DashboardSummary
                {
                    TotalRooms = Convert.ToInt32(r["TotalRooms"]),
                    OccupiedRooms = Convert.ToInt32(r["OccupiedRooms"]),
                    AvailableRooms = Convert.ToInt32(r["AvailableRooms"]),
                    OtherStatusRooms = Convert.ToInt32(r["OtherStatusRooms"]),
                    ReservedBookings = Convert.ToInt32(r["ReservedBookings"]),
                    ReservedRooms = Convert.ToInt32(r["ReservedRooms"]),
                    RevenueToday = Convert.ToDecimal(r["RevenueToday"]),
                    ActiveGuests = Convert.ToInt32(r["ActiveGuests"]),
                    TodaysCheckIns = Convert.ToInt32(r["TodaysCheckIns"]),
                    TodaysCheckOuts = Convert.ToInt32(r["TodaysCheckOuts"])
                };
            }
            return new DashboardSummary();
        }

        public List<Room> GetRoomsForAvailability(DateTime checkIn, DateTime checkOut, string? roomType)
        {
            var rooms = new List<Room>();
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_Room_GetAvailability", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CheckInDate", checkIn.Date);
            cmd.Parameters.AddWithValue("@CheckOutDate", checkOut.Date);
            cmd.Parameters.AddWithValue("@RoomType", string.IsNullOrWhiteSpace(roomType) || roomType == "All Types" ? DBNull.Value : roomType);

            conn.Open();
            using SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                rooms.Add(new Room
                {
                    RoomID = Convert.ToInt32(r["RoomID"]),
                    RoomNumber = r["RoomNumber"].ToString() ?? string.Empty,
                    Floor = Convert.ToInt32(r["Floor"]),
                    RoomType = r["RoomType"].ToString() ?? string.Empty,
                    NightlyRate = Convert.ToDecimal(r["NightlyRate"]),
                    MaxCapacity = Convert.ToInt32(r["MaxCapacity"]),
                    BedType = r["BedType"].ToString() ?? "1 Bed",
                    Status = r["BaseStatus"].ToString() ?? "Available",
                    LiveStatus = r["LiveStatus"].ToString() ?? "Available",
                    Description = r["Description"].ToString() ?? string.Empty,
                    Amenities = r["Amenities"].ToString() ?? string.Empty
                });
            }
            return rooms;
        }

        public RoomBookingInfo? GetRoomBookingDetails(int roomId, DateTime checkIn, DateTime checkOut)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            const string sql = @"
                SELECT TOP 1
                    res.[ReservationID],
                    res.[GuestID],
                    g.[FirstName] + N' ' + g.[LastName] AS [GuestName],
                    g.[ContactNumber],
                    ISNULL(g.[EmailAddress], N'') AS [EmailAddress],
                    res.[CheckInDate],
                    res.[CheckOutDate],
                    res.[MaxPaxCount],
                    res.[Status],
                    CASE WHEN res.[Status] IN (N'Checked-In', N'CheckedIn') THEN N'Occupied' ELSE N'Booked / Reserved' END AS [OccupancyState]
                FROM [dbo].[tblReservations] res
                INNER JOIN [dbo].[tblGuests] g ON g.[GuestID] = res.[GuestID]
                LEFT JOIN [dbo].[tblReservationRooms] rr ON rr.[ReservationID] = res.[ReservationID]
                WHERE res.[IsDeleted] = 0
                  AND (rr.[RoomID] = @RoomID OR res.[RoomID] = @RoomID)
                  AND (
                      res.[Status] IN (N'Checked-In', N'CheckedIn')
                      OR (res.[Status] IN (N'Reserved', N'Pending', N'Confirmed') AND @CheckInDate < res.[CheckOutDate] AND @CheckOutDate > res.[CheckInDate])
                  )
                ORDER BY CASE WHEN res.[Status] IN (N'Checked-In', N'CheckedIn') THEN 0 ELSE 1 END, res.[CheckInDate] ASC;";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@RoomID", roomId);
            cmd.Parameters.AddWithValue("@CheckInDate", checkIn.Date);
            cmd.Parameters.AddWithValue("@CheckOutDate", checkOut.Date);

            conn.Open();
            using SqlDataReader r = cmd.ExecuteReader();
            if (r.Read())
            {
                return new RoomBookingInfo
                {
                    ReservationID = Convert.ToInt32(r["ReservationID"]),
                    GuestID = Convert.ToInt32(r["GuestID"]),
                    GuestName = r["GuestName"].ToString() ?? string.Empty,
                    Phone = r["ContactNumber"].ToString() ?? string.Empty,
                    Email = r["EmailAddress"].ToString() ?? string.Empty,
                    CheckInDate = Convert.ToDateTime(r["CheckInDate"]),
                    CheckOutDate = Convert.ToDateTime(r["CheckOutDate"]),
                    NumAdults = Convert.ToInt32(r["MaxPaxCount"]),
                    OccupancyState = r["OccupancyState"].ToString() ?? string.Empty,
                    ReservationStatus = r["Status"].ToString() ?? string.Empty
                };
            }
            return null;
        }

        public string GetNextRoomNumberForFloor(int floor)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            const string sql = @"SELECT MAX(TRY_CAST([RoomNumber] AS INT)) FROM [dbo].[tblRooms] WHERE [Floor] = @Floor;";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Floor", floor);
            conn.Open();
            object? val = cmd.ExecuteScalar();
            if (val == null || val == DBNull.Value)
                return $"{floor}01";
            return (Convert.ToInt32(val) + 1).ToString();
        }

        public void SaveRoom(Room room, bool isEdit)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            if (isEdit)
            {
                const string updateSql = @"
                    UPDATE [dbo].[tblRooms]
                    SET [RoomType] = @RoomType,
                        [NightlyRate] = @NightlyRate,
                        [MaxCapacity] = @MaxCapacity,
                        [BedType] = @BedType,
                        [Amenities] = @Amenities,
                        [Description] = @Description
                    WHERE [RoomID] = @RoomID;";
                using SqlCommand cmd = new SqlCommand(updateSql, conn);
                cmd.Parameters.AddWithValue("@RoomID", room.RoomID);
                cmd.Parameters.AddWithValue("@RoomType", room.RoomType);
                cmd.Parameters.AddWithValue("@NightlyRate", room.NightlyRate);
                cmd.Parameters.AddWithValue("@MaxCapacity", room.MaxCapacity);
                cmd.Parameters.AddWithValue("@BedType", room.BedType);
                cmd.Parameters.AddWithValue("@Amenities", room.Amenities);
                cmd.Parameters.AddWithValue("@Description", room.Description);
                cmd.ExecuteNonQuery();
            }
            else
            {
                const string insertSql = @"
                    INSERT INTO [dbo].[tblRooms]
                        ([RoomNumber], [Floor], [RoomType], [NightlyRate], [MaxCapacity], [BedType], [Status], [Description], [Amenities])
                    VALUES
                        (@RoomNumber, @Floor, @RoomType, @NightlyRate, @MaxCapacity, @BedType, N'Available', @Description, @Amenities);";
                using SqlCommand cmd = new SqlCommand(insertSql, conn);
                cmd.Parameters.AddWithValue("@RoomNumber", room.RoomNumber);
                cmd.Parameters.AddWithValue("@Floor", room.Floor);
                cmd.Parameters.AddWithValue("@RoomType", room.RoomType);
                cmd.Parameters.AddWithValue("@NightlyRate", room.NightlyRate);
                cmd.Parameters.AddWithValue("@MaxCapacity", room.MaxCapacity);
                cmd.Parameters.AddWithValue("@BedType", room.BedType);
                cmd.Parameters.AddWithValue("@Description", room.Description);
                cmd.Parameters.AddWithValue("@Amenities", room.Amenities);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateRoomStatus(int roomId, string newStatus)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            const string sql = @"UPDATE [dbo].[tblRooms] SET [Status] = @Status WHERE [RoomID] = @RoomID;";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@RoomID", roomId);
            cmd.Parameters.AddWithValue("@Status", newStatus);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Reservation> GetReservations(string? statusFilter = null, string? searchQuery = null)
        {
            var list = new List<Reservation>();
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            const string sql = @"
                SELECT
                    res.[ReservationID],
                    res.[GuestID],
                    g.[FirstName] + N' ' + g.[LastName] AS [GuestName],
                    res.[RoomID],
                    ISNULL(
                        STUFF((
                            SELECT N', ' + rm2.[RoomNumber]
                            FROM [dbo].[tblReservationRooms] rr2
                            INNER JOIN [dbo].[tblRooms] rm2 ON rm2.[RoomID] = rr2.[RoomID]
                            WHERE rr2.[ReservationID] = res.[ReservationID]
                            ORDER BY rm2.[RoomNumber]
                            FOR XML PATH(''), TYPE
                        ).value('.', 'NVARCHAR(MAX)'), 1, 2, N''),
                        rm.[RoomNumber]
                    ) AS [RoomNumbersDisplay],
                    res.[CheckInDate],
                    res.[CheckOutDate],
                    res.[TotalNights],
                    res.[MaxPaxCount],
                    res.[RoomRate],
                    CASE WHEN res.[RoomSubtotal] > 0 THEN res.[RoomSubtotal] ELSE res.[TotalNights] * res.[RoomRate] END AS [RoomSubtotal],
                    res.[AdditionalCharges],
                    res.[DiscountRate],
                    ISNULL(res.[DiscountLabel], N'Regular / No Discount') AS [DiscountLabel],
                    res.[Discount],
                    res.[Status],
                    ISNULL(res.[KeyCardNo], N'') AS [KeyCardNo],
                    res.[AddOnsReviewed],
                    res.[BillingVerified],
                    res.[ActualCheckIn],
                    res.[ActualCheckOut],
                    ISNULL((
                        SELECT SUM(p.[AmountApplied])
                        FROM [dbo].[tblInvoices] i
                        INNER JOIN [dbo].[tblPayments] p ON p.[InvoiceID] = i.[InvoiceID]
                        WHERE i.[ReservationID] = res.[ReservationID]
                    ), 0) AS [AmountPaid]
                FROM [dbo].[tblReservations] res
                INNER JOIN [dbo].[tblGuests] g ON g.[GuestID] = res.[GuestID]
                INNER JOIN [dbo].[tblRooms] rm ON rm.[RoomID] = res.[RoomID]
                WHERE res.[IsDeleted] = 0
                  AND (@StatusFilter IS NULL OR @StatusFilter = N'All' OR res.[Status] = @StatusFilter)
                  AND (
                      @Q IS NULL
                      OR CAST(res.[ReservationID] AS NVARCHAR(20)) LIKE N'%' + @Q + N'%'
                      OR (N'#' + CAST(res.[ReservationID] AS NVARCHAR(20))) LIKE N'%' + @Q + N'%'
                      OR (g.[FirstName] + N' ' + g.[LastName]) LIKE N'%' + @Q + N'%'
                      OR rm.[RoomNumber] LIKE N'%' + @Q + N'%'
                  )
                ORDER BY res.[ReservationID] DESC;";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@StatusFilter", string.IsNullOrWhiteSpace(statusFilter) ? "All" : statusFilter);
            cmd.Parameters.AddWithValue("@Q", string.IsNullOrWhiteSpace(searchQuery) ? DBNull.Value : searchQuery.Trim());

            conn.Open();
            using SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Reservation
                {
                    ReservationID = Convert.ToInt32(r["ReservationID"]),
                    GuestID = Convert.ToInt32(r["GuestID"]),
                    GuestName = r["GuestName"].ToString() ?? string.Empty,
                    RoomID = Convert.ToInt32(r["RoomID"]),
                    RoomNumber = r["RoomNumbersDisplay"].ToString() ?? string.Empty,
                    RoomNumbersDisplay = r["RoomNumbersDisplay"].ToString() ?? string.Empty,
                    CheckInDate = Convert.ToDateTime(r["CheckInDate"]),
                    CheckOutDate = Convert.ToDateTime(r["CheckOutDate"]),
                    TotalNights = Convert.ToInt32(r["TotalNights"]),
                    MaxPaxCount = Convert.ToInt32(r["MaxPaxCount"]),
                    RoomRate = Convert.ToDecimal(r["RoomRate"]),
                    RoomSubtotal = Convert.ToDecimal(r["RoomSubtotal"]),
                    AdditionalCharges = Convert.ToDecimal(r["AdditionalCharges"]),
                    DiscountRate = Convert.ToInt32(r["DiscountRate"]),
                    DiscountLabel = r["DiscountLabel"].ToString() ?? "Regular / No Discount",
                    Discount = Convert.ToDecimal(r["Discount"]),
                    Status = r["Status"].ToString() ?? "Reserved",
                    KeyCardNo = r["KeyCardNo"].ToString() ?? string.Empty,
                    AddOnsReviewed = Convert.ToBoolean(r["AddOnsReviewed"]),
                    BillingVerified = Convert.ToBoolean(r["BillingVerified"]),
                    ActualCheckIn = r["ActualCheckIn"] == DBNull.Value ? null : Convert.ToDateTime(r["ActualCheckIn"]),
                    ActualCheckOut = r["ActualCheckOut"] == DBNull.Value ? null : Convert.ToDateTime(r["ActualCheckOut"]),
                    AmountPaid = Convert.ToDecimal(r["AmountPaid"])
                });
            }
            return list;
        }

        public int CreateReservationWithDeposit(
            int guestId,
            IEnumerable<int> roomIds,
            DateTime checkInDate,
            DateTime checkOutDate,
            int maxPaxCount,
            int discountRate,
            string discountLabel,
            string paymentMethod,
            string? referenceNumber,
            decimal amountApplied,
            decimal amountTendered,
            int processedBy)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_Reservation_CreateWithDeposit", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@GuestID", guestId);
            cmd.Parameters.AddWithValue("@RoomIdsCsv", string.Join(",", roomIds));
            cmd.Parameters.AddWithValue("@CheckInDate", checkInDate.Date);
            cmd.Parameters.AddWithValue("@CheckOutDate", checkOutDate.Date);
            cmd.Parameters.AddWithValue("@MaxPaxCount", maxPaxCount);
            cmd.Parameters.AddWithValue("@DiscountRate", discountRate);
            cmd.Parameters.AddWithValue("@DiscountLabel", discountLabel);
            cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
            cmd.Parameters.AddWithValue("@ReferenceNumber", string.IsNullOrWhiteSpace(referenceNumber) ? DBNull.Value : referenceNumber.Trim());
            cmd.Parameters.AddWithValue("@AmountApplied", amountApplied);
            cmd.Parameters.AddWithValue("@AmountTendered", amountTendered);
            cmd.Parameters.AddWithValue("@ProcessedBy", processedBy);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void CancelReservation(int reservationId)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_Reservation_Cancel", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReservationID", reservationId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void CompleteCheckIn(
            int reservationId,
            string keyCardNo,
            string? paymentMethod,
            string? referenceNumber,
            decimal amountApplied,
            decimal amountTendered,
            int processedBy)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_CheckIn_Complete", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReservationID", reservationId);
            cmd.Parameters.AddWithValue("@KeyCardNo", keyCardNo.Trim());
            cmd.Parameters.AddWithValue("@PaymentMethod", string.IsNullOrWhiteSpace(paymentMethod) ? DBNull.Value : paymentMethod);
            cmd.Parameters.AddWithValue("@ReferenceNumber", string.IsNullOrWhiteSpace(referenceNumber) ? DBNull.Value : referenceNumber.Trim());
            cmd.Parameters.AddWithValue("@AmountApplied", amountApplied);
            cmd.Parameters.AddWithValue("@AmountTendered", amountTendered);
            cmd.Parameters.AddWithValue("@ProcessedBy", processedBy);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public List<ReservationAddOn> GetAddOns(int reservationId)
        {
            var list = new List<ReservationAddOn>();
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_AddOn_GetByReservation", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReservationID", reservationId);
            conn.Open();
            using SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ReservationAddOn
                {
                    AddOnID = Convert.ToInt32(r["AddOnID"]),
                    ReservationID = Convert.ToInt32(r["ReservationID"]),
                    ItemName = r["ItemName"].ToString() ?? string.Empty,
                    Category = r["Category"].ToString() ?? "Preset",
                    Quantity = Convert.ToInt32(r["Quantity"]),
                    UnitPrice = Convert.ToDecimal(r["UnitPrice"]),
                    CreatedAt = Convert.ToDateTime(r["CreatedAt"])
                });
            }
            return list;
        }

        public void AddStayAddOn(int reservationId, string itemName, string category, int quantity, decimal unitPrice)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_AddOn_Add", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReservationID", reservationId);
            cmd.Parameters.AddWithValue("@ItemName", itemName.Trim());
            cmd.Parameters.AddWithValue("@Category", category);
            cmd.Parameters.AddWithValue("@Quantity", quantity);
            cmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void RemoveStayAddOn(int addOnId, int reservationId)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_AddOn_Remove", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AddOnID", addOnId);
            cmd.Parameters.AddWithValue("@ReservationID", reservationId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void ConfirmAddOnsReviewed(int reservationId)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_AddOn_ConfirmReviewed", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReservationID", reservationId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void SettleAndCheckOut(
            int reservationId,
            string? paymentMethod,
            string? referenceNumber,
            decimal amountApplied,
            decimal amountTendered,
            int processedBy,
            bool completeStay)
        {
            using SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString);
            using SqlCommand cmd = new SqlCommand("usp_CheckOut_SettleAndComplete", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReservationID", reservationId);
            cmd.Parameters.AddWithValue("@PaymentMethod", string.IsNullOrWhiteSpace(paymentMethod) ? DBNull.Value : paymentMethod);
            cmd.Parameters.AddWithValue("@ReferenceNumber", string.IsNullOrWhiteSpace(referenceNumber) ? DBNull.Value : referenceNumber.Trim());
            cmd.Parameters.AddWithValue("@AmountApplied", amountApplied);
            cmd.Parameters.AddWithValue("@AmountTendered", amountTendered);
            cmd.Parameters.AddWithValue("@ProcessedBy", processedBy);
            cmd.Parameters.AddWithValue("@CompleteStay", completeStay);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}

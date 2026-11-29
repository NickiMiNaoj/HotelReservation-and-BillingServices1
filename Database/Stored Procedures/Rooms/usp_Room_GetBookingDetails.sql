CREATE PROCEDURE [dbo].[usp_Room_GetBookingDetails]
    @RoomID INT,
    @CheckIn DATE,
    @CheckOut DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1
        r.[ReservationID],
        r.[GuestID],
        LTRIM(RTRIM(ISNULL(g.[FirstName], '') + ' ' + ISNULL(g.[LastName], ''))) AS [GuestName],
        ISNULL(g.[ContactNumber], '') AS [Phone],
        ISNULL(g.[EmailAddress], '') AS [Email],
        r.[CheckInDate],
        r.[CheckOutDate],
        r.[NumAdults],
        r.[NumChildren],
        CASE
            WHEN r.[Status] IN ('CheckedIn', 'Checked-In') OR (r.[ActualCheckIn] IS NOT NULL AND r.[ActualCheckOut] IS NULL)
                THEN 'Occupied'
            ELSE 'Booked / Reserved'
        END AS [OccupancyState],
        r.[Status] AS [ReservationStatus],
        ISNULL(r.[SpecialRequests], '') AS [SpecialRequests]
    FROM [dbo].[tblReservations] r
    INNER JOIN [dbo].[tblGuests] g ON r.[GuestID] = g.[GuestID]
    WHERE r.[RoomID] = @RoomID
      AND (r.[IsDeleted] = 0 OR r.[IsDeleted] IS NULL)
      AND r.[Status] NOT IN ('Cancelled', 'CheckedOut', 'Checked-Out', 'No-Show')
      AND (
            r.[Status] IN ('CheckedIn', 'Checked-In')
            OR (r.[ActualCheckIn] IS NOT NULL AND r.[ActualCheckOut] IS NULL)
            OR (@CheckIn < r.[CheckOutDate] AND @CheckOut > r.[CheckInDate])
          )
    ORDER BY
        CASE
            WHEN r.[Status] IN ('CheckedIn', 'Checked-In') OR (r.[ActualCheckIn] IS NOT NULL AND r.[ActualCheckOut] IS NULL)
                THEN 0
            ELSE 1
        END,
        r.[CheckInDate] ASC;
END
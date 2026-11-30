CREATE PROCEDURE [dbo].[usp_Room_GetAvailability]
    @CheckInDate  DATE,
    @CheckOutDate DATE,
    @RoomType     NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        rm.[RoomID],
        rm.[RoomNumber],
        rm.[Floor],
        rm.[RoomType],
        rm.[NightlyRate],
        rm.[MaxCapacity],
        rm.[BedType],
        rm.[Status] AS [BaseStatus],
        CASE
            WHEN EXISTS (
                SELECT 1
                FROM [dbo].[tblReservations] res
                LEFT JOIN [dbo].[tblReservationRooms] rr ON rr.[ReservationID] = res.[ReservationID]
                WHERE res.[IsDeleted] = 0
                  AND res.[Status] IN (N'Checked-In', N'CheckedIn')
                  AND (rr.[RoomID] = rm.[RoomID] OR res.[RoomID] = rm.[RoomID])
            ) THEN N'Occupied'
            WHEN EXISTS (
                SELECT 1
                FROM [dbo].[tblReservations] res
                LEFT JOIN [dbo].[tblReservationRooms] rr ON rr.[ReservationID] = res.[ReservationID]
                WHERE res.[IsDeleted] = 0
                  AND res.[Status] IN (N'Reserved', N'Pending', N'Confirmed')
                  AND (rr.[RoomID] = rm.[RoomID] OR res.[RoomID] = rm.[RoomID])
                  AND @CheckInDate < res.[CheckOutDate]
                  AND @CheckOutDate > res.[CheckInDate]
            ) THEN N'Booked'
            ELSE rm.[Status]
        END AS [LiveStatus],
        rm.[Description],
        rm.[Amenities]
    FROM [dbo].[tblRooms] rm
    WHERE (@RoomType IS NULL OR @RoomType = N'All Types' OR rm.[RoomType] = @RoomType)
    ORDER BY rm.[Floor] ASC, rm.[RoomNumber] ASC;
END
GO

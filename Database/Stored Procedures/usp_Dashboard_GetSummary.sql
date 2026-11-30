CREATE PROCEDURE [dbo].[usp_Dashboard_GetSummary]
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Today DATE = CAST(GETDATE() AS DATE);

    DECLARE @TotalRooms INT = (SELECT COUNT(*) FROM [dbo].[tblRooms]);
    DECLARE @OccupiedRooms INT = (
        SELECT COUNT(DISTINCT rm.[RoomID])
        FROM [dbo].[tblRooms] rm
        WHERE EXISTS (
            SELECT 1 FROM [dbo].[tblReservations] res
            LEFT JOIN [dbo].[tblReservationRooms] rr ON rr.[ReservationID] = res.[ReservationID]
            WHERE res.[IsDeleted] = 0
              AND res.[Status] IN (N'Checked-In', N'CheckedIn')
              AND (rr.[RoomID] = rm.[RoomID] OR res.[RoomID] = rm.[RoomID])
        )
    );
    DECLARE @AvailableRooms INT = (
        SELECT COUNT(*)
        FROM [dbo].[tblRooms] rm
        WHERE rm.[Status] = N'Available'
          AND NOT EXISTS (
              SELECT 1 FROM [dbo].[tblReservations] res
              LEFT JOIN [dbo].[tblReservationRooms] rr ON rr.[ReservationID] = res.[ReservationID]
              WHERE res.[IsDeleted] = 0
                AND (
                    res.[Status] IN (N'Checked-In', N'CheckedIn')
                    OR (res.[Status] IN (N'Reserved', N'Pending', N'Confirmed') AND @Today < res.[CheckOutDate] AND DATEADD(DAY, 1, @Today) > res.[CheckInDate])
                )
                AND (rr.[RoomID] = rm.[RoomID] OR res.[RoomID] = rm.[RoomID])
          )
    );
    DECLARE @ReservedBookings INT = (
        SELECT COUNT(*) FROM [dbo].[tblReservations]
        WHERE [IsDeleted] = 0 AND [Status] IN (N'Reserved', N'Pending', N'Confirmed')
    );
    DECLARE @ReservedRooms INT = (
        SELECT COUNT(DISTINCT ISNULL(rr.[RoomID], res.[RoomID]))
        FROM [dbo].[tblReservations] res
        LEFT JOIN [dbo].[tblReservationRooms] rr ON rr.[ReservationID] = res.[ReservationID]
        WHERE res.[IsDeleted] = 0 AND res.[Status] IN (N'Reserved', N'Pending', N'Confirmed')
    );
    DECLARE @RevenueToday DECIMAL(12, 2) = ISNULL((
        SELECT SUM([AmountApplied])
        FROM [dbo].[tblPayments]
        WHERE CAST([PaidAt] AS DATE) = @Today
    ), 0);
    DECLARE @ActiveGuests INT = (SELECT COUNT(*) FROM [dbo].[tblGuests] WHERE [IsDeleted] = 0);
    DECLARE @TodaysCheckIns INT = (
        SELECT COUNT(*) FROM [dbo].[tblReservations]
        WHERE [IsDeleted] = 0 AND [CheckInDate] = @Today AND [Status] IN (N'Reserved', N'Checked-In', N'CheckedIn', N'Pending', N'Confirmed')
    );
    DECLARE @TodaysCheckOuts INT = (
        SELECT COUNT(*) FROM [dbo].[tblReservations]
        WHERE [IsDeleted] = 0 AND [CheckOutDate] = @Today AND [Status] IN (N'Checked-In', N'CheckedIn')
    );

    SELECT
        @TotalRooms AS [TotalRooms],
        @OccupiedRooms AS [OccupiedRooms],
        @AvailableRooms AS [AvailableRooms],
        (@TotalRooms - @OccupiedRooms - @AvailableRooms) AS [OtherStatusRooms],
        @ReservedBookings AS [ReservedBookings],
        @ReservedRooms AS [ReservedRooms],
        @RevenueToday AS [RevenueToday],
        @ActiveGuests AS [ActiveGuests],
        @TodaysCheckIns AS [TodaysCheckIns],
        @TodaysCheckOuts AS [TodaysCheckOuts];
END
GO

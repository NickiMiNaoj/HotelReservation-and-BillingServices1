CREATE PROCEDURE [dbo].[usp_Room_UpdateStatus]
    @RoomID INT,
    @NewStatus NVARCHAR(30),
    @CheckIn DATE = NULL,
    @CheckOut DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @NewStatus NOT IN ('Available', 'Needs Housekeeping', 'Under Maintenance')
    BEGIN
        RAISERROR('Invalid status. Allowed values: Available, Needs Housekeeping, Under Maintenance.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM [dbo].[tblRooms] WHERE [RoomID] = @RoomID)
    BEGIN
        RAISERROR('Room not found.', 16, 1);
        RETURN;
    END

    DECLARE @StartDate DATE = ISNULL(@CheckIn, CAST(GETDATE() AS DATE));
    DECLARE @EndDate DATE = ISNULL(@CheckOut, DATEADD(DAY, 1, @StartDate));

    -- Block if a guest is currently checked in
    IF EXISTS (
        SELECT 1
        FROM [dbo].[tblReservations] r
        WHERE r.[RoomID] = @RoomID
          AND (r.[IsDeleted] = 0 OR r.[IsDeleted] IS NULL)
          AND r.[Status] NOT IN ('Cancelled', 'CheckedOut', 'Checked-Out', 'No-Show')
          AND (r.[Status] IN ('CheckedIn', 'Checked-In') OR (r.[ActualCheckIn] IS NOT NULL AND r.[ActualCheckOut] IS NULL))
    )
    BEGIN
        RAISERROR('Cannot change status while the room is Occupied by a checked-in guest.', 16, 1);
        RETURN;
    END

    -- Block if the room is booked/reserved for the selected dates
    IF EXISTS (
        SELECT 1
        FROM [dbo].[tblReservations] r
        WHERE r.[RoomID] = @RoomID
          AND (r.[IsDeleted] = 0 OR r.[IsDeleted] IS NULL)
          AND r.[Status] NOT IN ('Cancelled', 'CheckedOut', 'Checked-Out', 'No-Show')
          AND @StartDate < r.[CheckOutDate]
          AND @EndDate > r.[CheckInDate]
    )
    BEGIN
        RAISERROR('Cannot change status while the room is Booked or Reserved.', 16, 1);
        RETURN;
    END

    UPDATE [dbo].[tblRooms]
    SET [Status] = @NewStatus
    WHERE [RoomID] = @RoomID;
END
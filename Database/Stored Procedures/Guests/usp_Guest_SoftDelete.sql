CREATE PROCEDURE [dbo].[usp_Guest_SoftDelete]
    @GuestID   INT,
    @DeletedBy NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM [dbo].[tblReservations]
        WHERE [GuestID] = @GuestID
          AND [IsDeleted] = 0
          AND [Status] IN (N'Reserved', N'Checked-In', N'CheckedIn', N'Pending', N'Confirmed')
    )
    BEGIN
        RAISERROR(N'Cannot soft-delete a guest who currently has an active Reserved or Checked-In booking.', 16, 1);
        RETURN;
    END

    UPDATE [dbo].[tblGuests]
    SET
        [IsDeleted] = 1,
        [DeletedAt] = SYSDATETIME(),
        [DeletedBy] = @DeletedBy
    WHERE [GuestID] = @GuestID
      AND [IsDeleted] = 0;
END
GO

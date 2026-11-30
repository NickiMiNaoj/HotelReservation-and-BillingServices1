CREATE PROCEDURE [dbo].[usp_Reservation_Cancel]
    @ReservationID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM [dbo].[tblReservations]
        WHERE [ReservationID] = @ReservationID AND [IsDeleted] = 0 AND [Status] = N'Reserved'
    )
    BEGIN
        RAISERROR(N'Only active Reserved bookings can be cancelled.', 16, 1);
        RETURN;
    END

    -- Forfeit deposit: payments already recorded in tblPayments remain counted in revenue;
    -- status becomes Cancelled so rooms are immediately released for overlapping dates.
    UPDATE [dbo].[tblReservations]
    SET [Status] = N'Cancelled'
    WHERE [ReservationID] = @ReservationID;
END
GO

CREATE PROCEDURE [dbo].[usp_CheckOut_SettleAndComplete]
    @ReservationID   INT,
    @PaymentMethod   NVARCHAR(30) = NULL,
    @ReferenceNumber NVARCHAR(16) = NULL,
    @AmountApplied   DECIMAL(10, 2) = 0,
    @AmountTendered  DECIMAL(10, 2) = 0,
    @ProcessedBy     INT = 1,
    @CompleteStay    BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (
        SELECT 1 FROM [dbo].[tblReservations]
        WHERE [ReservationID] = @ReservationID AND [IsDeleted] = 0 AND [Status] IN (N'Checked-In', N'CheckedIn')
    )
    BEGIN
        RAISERROR(N'Reservation is not an active Checked-In stay.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        IF @AmountApplied > 0
        BEGIN
            DECLARE @InvoiceID INT = (SELECT TOP 1 [InvoiceID] FROM [dbo].[tblInvoices] WHERE [ReservationID] = @ReservationID);
            IF @InvoiceID IS NOT NULL
            BEGIN
                INSERT INTO [dbo].[tblPayments]
                    ([InvoiceID], [PaymentMethod], [ReferenceNumber], [AmountTendered], [AmountApplied], [ProcessedBy])
                VALUES
                    (@InvoiceID, ISNULL(@PaymentMethod, N'Cash'), NULLIF(LTRIM(RTRIM(@ReferenceNumber)), N''), @AmountTendered, @AmountApplied, @ProcessedBy);
            END
        END

        UPDATE [dbo].[tblReservations]
        SET
            [BillingVerified] = 1,
            [Status] = CASE WHEN @CompleteStay = 1 THEN N'Checked-Out' ELSE [Status] END,
            [ActualCheckOut] = CASE WHEN @CompleteStay = 1 THEN SYSDATETIME() ELSE [ActualCheckOut] END
        WHERE [ReservationID] = @ReservationID;

        IF @CompleteStay = 1
        BEGIN
            UPDATE rm
            SET rm.[Status] = N'Needs Housekeeping'
            FROM [dbo].[tblRooms] rm
            WHERE rm.[RoomID] IN (
                SELECT [RoomID] FROM [dbo].[tblReservationRooms] WHERE [ReservationID] = @ReservationID
                UNION
                SELECT [RoomID] FROM [dbo].[tblReservations] WHERE [ReservationID] = @ReservationID
            );
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

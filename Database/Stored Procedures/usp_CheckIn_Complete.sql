CREATE PROCEDURE [dbo].[usp_CheckIn_Complete]
    @ReservationID   INT,
    @KeyCardNo       NVARCHAR(30),
    @PaymentMethod   NVARCHAR(30) = NULL,
    @ReferenceNumber NVARCHAR(16) = NULL,
    @AmountApplied   DECIMAL(10, 2) = 0,
    @AmountTendered  DECIMAL(10, 2) = 0,
    @ProcessedBy     INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CheckInDate DATE;
    DECLARE @Status NVARCHAR(20);

    SELECT @CheckInDate = [CheckInDate], @Status = [Status]
    FROM [dbo].[tblReservations]
    WHERE [ReservationID] = @ReservationID AND [IsDeleted] = 0;

    IF @Status IS NULL OR @Status <> N'Reserved'
    BEGIN
        RAISERROR(N'Reservation is not in Reserved status.', 16, 1);
        RETURN;
    END

    IF @CheckInDate > CAST(GETDATE() AS DATE)
    BEGIN
        RAISERROR(N'Cannot check in a future reservation before its scheduled check-in date.', 16, 1);
        RETURN;
    END

    IF NULLIF(LTRIM(RTRIM(@KeyCardNo)), N'') IS NULL
    BEGIN
        RAISERROR(N'Key Card Number is required.', 16, 1);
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
            [Status] = N'Checked-In',
            [KeyCardNo] = @KeyCardNo,
            [ActualCheckIn] = SYSDATETIME()
        WHERE [ReservationID] = @ReservationID;

        UPDATE rm
        SET rm.[Status] = N'Occupied'
        FROM [dbo].[tblRooms] rm
        WHERE rm.[RoomID] IN (
            SELECT [RoomID] FROM [dbo].[tblReservationRooms] WHERE [ReservationID] = @ReservationID
            UNION
            SELECT [RoomID] FROM [dbo].[tblReservations] WHERE [ReservationID] = @ReservationID
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE [dbo].[usp_Reservation_CreateWithDeposit]
    @GuestID         INT,
    @RoomIdsCsv      NVARCHAR(MAX),
    @CheckInDate     DATE,
    @CheckOutDate    DATE,
    @MaxPaxCount     INT,
    @DiscountRate    INT,
    @DiscountLabel   NVARCHAR(50),
    @PaymentMethod   NVARCHAR(30),
    @ReferenceNumber NVARCHAR(16) = NULL,
    @AmountApplied   DECIMAL(10, 2),
    @AmountTendered  DECIMAL(10, 2),
    @ProcessedBy     INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @CheckInDate < CAST(GETDATE() AS DATE)
    BEGIN
        RAISERROR(N'Check-in date cannot be earlier than today.', 16, 1);
        RETURN;
    END

    IF @CheckOutDate <= @CheckInDate
    BEGIN
        RAISERROR(N'Check-out date must be at least 1 day after check-in date.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM [dbo].[tblGuests] WHERE [GuestID] = @GuestID AND [IsDeleted] = 1)
    BEGIN
        RAISERROR(N'Selected guest is soft-deleted and cannot book.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        DECLARE @SelectedRooms TABLE ([RoomID] INT PRIMARY KEY, [NightlyRate] DECIMAL(10, 2));

        INSERT INTO @SelectedRooms ([RoomID], [NightlyRate])
        SELECT DISTINCT rm.[RoomID], rm.[NightlyRate]
        FROM STRING_SPLIT(@RoomIdsCsv, N',') s
        INNER JOIN [dbo].[tblRooms] rm ON rm.[RoomID] = TRY_CAST(LTRIM(RTRIM(s.[value])) AS INT);

        IF NOT EXISTS (SELECT 1 FROM @SelectedRooms)
        BEGIN
            RAISERROR(N'At least one valid room must be selected.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Re-check overlap inside transaction
        IF EXISTS (
            SELECT 1
            FROM @SelectedRooms sr
            INNER JOIN [dbo].[tblRooms] rm ON rm.[RoomID] = sr.[RoomID]
            WHERE rm.[Status] IN (N'Under Maintenance', N'Needs Housekeeping')
               OR EXISTS (
                   SELECT 1
                   FROM [dbo].[tblReservations] res
                   LEFT JOIN [dbo].[tblReservationRooms] rr ON rr.[ReservationID] = res.[ReservationID]
                   WHERE res.[IsDeleted] = 0
                     AND res.[Status] IN (N'Checked-In', N'CheckedIn', N'Reserved', N'Pending', N'Confirmed')
                     AND (rr.[RoomID] = sr.[RoomID] OR res.[RoomID] = sr.[RoomID])
                     AND @CheckInDate < res.[CheckOutDate]
                     AND @CheckOutDate > res.[CheckInDate]
               )
        )
        BEGIN
            RAISERROR(N'One or more selected rooms are no longer available for these dates.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        DECLARE @Nights INT = DATEDIFF(DAY, @CheckInDate, @CheckOutDate);
        DECLARE @SumNightly DECIMAL(10, 2) = (SELECT SUM([NightlyRate]) FROM @SelectedRooms);
        DECLARE @RoomSubtotal DECIMAL(10, 2) = @SumNightly * @Nights;
        DECLARE @DiscountAmount DECIMAL(10, 2) = ROUND((@RoomSubtotal * @DiscountRate) / 100.0, 0);
        DECLARE @NetTotal DECIMAL(10, 2) = CASE WHEN @RoomSubtotal - @DiscountAmount > 0 THEN @RoomSubtotal - @DiscountAmount ELSE 0 END;
        DECLARE @MinDeposit DECIMAL(10, 2) = CEILING(@NetTotal * 0.5);

        IF @AmountApplied < @MinDeposit OR @AmountApplied > @NetTotal
        BEGIN
            RAISERROR(N'Deposit must be between 50%% of net total and the full net total.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        DECLARE @PrimaryRoomID INT = (SELECT TOP 1 [RoomID] FROM @SelectedRooms ORDER BY [RoomID]);

        INSERT INTO [dbo].[tblReservations]
            ([GuestID], [RoomID], [CheckInDate], [CheckOutDate], [NumAdults], [NumChildren], [MaxPaxCount],
             [RoomRate], [RoomSubtotal], [AdditionalCharges], [DiscountRate], [DiscountLabel], [Discount], [Status])
        VALUES
            (@GuestID, @PrimaryRoomID, @CheckInDate, @CheckOutDate, @MaxPaxCount, 0, @MaxPaxCount,
             @SumNightly, @RoomSubtotal, 0, @DiscountRate, @DiscountLabel, @DiscountAmount, N'Reserved');

        DECLARE @NewReservationID INT = SCOPE_IDENTITY();

        INSERT INTO [dbo].[tblReservationRooms] ([ReservationID], [RoomID], [NightlyRate])
        SELECT @NewReservationID, [RoomID], [NightlyRate]
        FROM @SelectedRooms;

        INSERT INTO [dbo].[tblInvoices]
            ([ReservationID], [RoomCharges], [FoodBeverageCharges], [OtherServiceCharges], [Discount], [TaxRate])
        VALUES
            (@NewReservationID, @RoomSubtotal, 0, 0, @DiscountAmount, 0.12);

        DECLARE @NewInvoiceID INT = SCOPE_IDENTITY();

        INSERT INTO [dbo].[tblPayments]
            ([InvoiceID], [PaymentMethod], [ReferenceNumber], [AmountTendered], [AmountApplied], [ProcessedBy])
        VALUES
            (@NewInvoiceID, @PaymentMethod, NULLIF(LTRIM(RTRIM(@ReferenceNumber)), N''), @AmountTendered, @AmountApplied, @ProcessedBy);

        COMMIT TRANSACTION;
        SELECT @NewReservationID AS [ReservationID];
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

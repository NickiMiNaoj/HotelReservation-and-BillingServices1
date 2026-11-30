CREATE PROCEDURE [dbo].[usp_AddOn_GetByReservation]
    @ReservationID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [AddOnID], [ReservationID], [ItemName], [Category], [Quantity], [UnitPrice], [TotalAmount], [CreatedAt]
    FROM [dbo].[tblReservationAddOns]
    WHERE [ReservationID] = @ReservationID
    ORDER BY [AddOnID] ASC;
END
GO

CREATE PROCEDURE [dbo].[usp_AddOn_Add]
    @ReservationID INT,
    @ItemName      NVARCHAR(100),
    @Category      NVARCHAR(20),
    @Quantity      INT,
    @UnitPrice     DECIMAL(10, 2)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM [dbo].[tblReservations]
        WHERE [ReservationID] = @ReservationID AND [IsDeleted] = 0 AND [Status] IN (N'Checked-In', N'CheckedIn')
    )
    BEGIN
        RAISERROR(N'Add-ons can only be added to active Checked-In stays.', 16, 1);
        RETURN;
    END

    IF @Quantity < 1
    BEGIN
        RAISERROR(N'Quantity must be at least 1.', 16, 1);
        RETURN;
    END

    IF @Category = N'Preset' AND EXISTS (
        SELECT 1 FROM [dbo].[tblReservationAddOns]
        WHERE [ReservationID] = @ReservationID AND [ItemName] = @ItemName AND [Category] = N'Preset'
    )
    BEGIN
        UPDATE [dbo].[tblReservationAddOns]
        SET [Quantity] = [Quantity] + @Quantity
        WHERE [ReservationID] = @ReservationID AND [ItemName] = @ItemName AND [Category] = N'Preset';
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[tblReservationAddOns] ([ReservationID], [ItemName], [Category], [Quantity], [UnitPrice])
        VALUES (@ReservationID, @ItemName, @Category, @Quantity, @UnitPrice);
    END

    DECLARE @SumAddOns DECIMAL(10, 2) = ISNULL((SELECT SUM([TotalAmount]) FROM [dbo].[tblReservationAddOns] WHERE [ReservationID] = @ReservationID), 0);

    UPDATE [dbo].[tblReservations]
    SET [AdditionalCharges] = @SumAddOns, [BillingVerified] = 0
    WHERE [ReservationID] = @ReservationID;

    UPDATE [dbo].[tblInvoices]
    SET [OtherServiceCharges] = @SumAddOns
    WHERE [ReservationID] = @ReservationID;
END
GO

CREATE PROCEDURE [dbo].[usp_AddOn_Remove]
    @AddOnID       INT,
    @ReservationID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM [dbo].[tblReservationAddOns]
    WHERE [AddOnID] = @AddOnID AND [ReservationID] = @ReservationID;

    DECLARE @SumAddOns DECIMAL(10, 2) = ISNULL((SELECT SUM([TotalAmount]) FROM [dbo].[tblReservationAddOns] WHERE [ReservationID] = @ReservationID), 0);

    UPDATE [dbo].[tblReservations]
    SET [AdditionalCharges] = @SumAddOns, [BillingVerified] = 0
    WHERE [ReservationID] = @ReservationID;

    UPDATE [dbo].[tblInvoices]
    SET [OtherServiceCharges] = @SumAddOns
    WHERE [ReservationID] = @ReservationID;
END
GO

CREATE PROCEDURE [dbo].[usp_AddOn_ConfirmReviewed]
    @ReservationID INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[tblReservations]
    SET [AddOnsReviewed] = 1
    WHERE [ReservationID] = @ReservationID;
END
GO

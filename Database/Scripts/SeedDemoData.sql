IF NOT EXISTS (SELECT 1 FROM [dbo].[tblGuests])
BEGIN
    INSERT INTO [dbo].[tblGuests]
        ([FirstName], [LastName], [DateOfBirth], [ContactNumber], [EmailAddress], [Nationality], [IDType], [IDNumber], [Address], [IsDeleted], [DeletedAt], [DeletedBy])
    VALUES
        (N'Carlos', N'Mendoza',    '1990-04-12', N'09175550101', N'carlos.mendoza@email.com', N'Filipino', N'Passport',       N'P4829103A',      N'Makati City, Metro Manila', 0, NULL, NULL),
        (N'Angela', N'Reyes',      '1994-08-21', N'09185550244', N'angela.reyes@email.com',   N'Filipino', N'Driver License', N'N02-19-448210',  N'Balayan, Batangas',         0, NULL, NULL),
        (N'Daniel', N'Villanueva', '1988-11-05', N'09275550899', N'd.villanueva@email.com',   N'Filipino', N'National ID',    N'4812-9012-3310', N'Tagaytay City, Cavite',     0, NULL, NULL),
        (N'Sophia', N'Cruz',       '1996-02-18', N'09985550732', N'sophia.cruz@email.com',    N'Filipino', N'Passport',       N'P9910421B',      N'Quezon City, Metro Manila', 0, NULL, NULL),
        (N'Ramon',  N'Bautista',   '1985-07-30', N'09155550912', N'ramon.b@email.com',        N'Filipino', N'National ID',    N'7712-3044-1190', N'Calaca, Batangas',          1, SYSDATETIME(), N'Front Desk');
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tblReservations])
BEGIN
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);
    DECLARE @Plus1 DATE = DATEADD(DAY, 1, @Today);
    DECLARE @Plus2 DATE = DATEADD(DAY, 2, @Today);
    DECLARE @Plus3 DATE = DATEADD(DAY, 3, @Today);

    DECLARE @Guest1 INT = (SELECT TOP 1 [GuestID] FROM [dbo].[tblGuests] WHERE [ContactNumber] = N'09175550101');
    DECLARE @Guest2 INT = (SELECT TOP 1 [GuestID] FROM [dbo].[tblGuests] WHERE [ContactNumber] = N'09185550244');
    DECLARE @Guest3 INT = (SELECT TOP 1 [GuestID] FROM [dbo].[tblGuests] WHERE [ContactNumber] = N'09275550899');

    DECLARE @Room103 INT = (SELECT TOP 1 [RoomID] FROM [dbo].[tblRooms] WHERE [RoomNumber] = N'103');
    DECLARE @Room204 INT = (SELECT TOP 1 [RoomID] FROM [dbo].[tblRooms] WHERE [RoomNumber] = N'204');
    DECLARE @Room301 INT = (SELECT TOP 1 [RoomID] FROM [dbo].[tblRooms] WHERE [RoomNumber] = N'301');

    DECLARE @EmpFD INT = ISNULL((SELECT TOP 1 [EmployeeID] FROM [dbo].[tblEmployees] WHERE [Username] = N'frontdesk'), 1);

    IF @Guest1 IS NOT NULL AND @Room103 IS NOT NULL
    BEGIN
        INSERT INTO [dbo].[tblReservations] ([GuestID], [RoomID], [CheckInDate], [CheckOutDate], [NumAdults], [NumChildren], [MaxPaxCount], [RoomRate], [RoomSubtotal], [AdditionalCharges], [DiscountRate], [DiscountLabel], [Discount], [Status], [KeyCardNo], [ActualCheckIn])
        VALUES (@Guest1, @Room103, @Today, @Plus2, 2, 0, 2, 2500.00, 5000.00, 350.00, 0, N'Regular / No Discount', 0.00, N'Checked-In', N'KC-103', SYSDATETIME());
        DECLARE @Res1 INT = SCOPE_IDENTITY();
        INSERT INTO [dbo].[tblReservationRooms] ([ReservationID], [RoomID], [NightlyRate]) VALUES (@Res1, @Room103, 2500.00);
        INSERT INTO [dbo].[tblReservationAddOns] ([ReservationID], [ItemName], [Category], [Quantity], [UnitPrice]) VALUES (@Res1, N'Food / Meal Set', N'Preset', 1, 350.00);
        INSERT INTO [dbo].[tblInvoices] ([ReservationID], [RoomCharges], [FoodBeverageCharges], [OtherServiceCharges], [Discount], [TaxRate]) VALUES (@Res1, 5000.00, 350.00, 0.00, 0.00, 0.12);
        DECLARE @Inv1 INT = SCOPE_IDENTITY();
        INSERT INTO [dbo].[tblPayments] ([InvoiceID], [PaymentMethod], [ReferenceNumber], [AmountTendered], [AmountApplied], [ProcessedBy]) VALUES (@Inv1, N'Cash', NULL, 5000.00, 5000.00, @EmpFD);
    END

    IF @Guest2 IS NOT NULL AND @Room204 IS NOT NULL
    BEGIN
        INSERT INTO [dbo].[tblReservations] ([GuestID], [RoomID], [CheckInDate], [CheckOutDate], [NumAdults], [NumChildren], [MaxPaxCount], [RoomRate], [RoomSubtotal], [AdditionalCharges], [DiscountRate], [DiscountLabel], [Discount], [Status])
        VALUES (@Guest2, @Room204, @Today, @Plus1, 2, 0, 4, 3500.00, 3500.00, 0.00, 0, N'Regular / No Discount', 0.00, N'Reserved');
        DECLARE @Res2 INT = SCOPE_IDENTITY();
        INSERT INTO [dbo].[tblReservationRooms] ([ReservationID], [RoomID], [NightlyRate]) VALUES (@Res2, @Room204, 3500.00);
        INSERT INTO [dbo].[tblInvoices] ([ReservationID], [RoomCharges], [FoodBeverageCharges], [OtherServiceCharges], [Discount], [TaxRate]) VALUES (@Res2, 3500.00, 0.00, 0.00, 0.00, 0.12);
        DECLARE @Inv2 INT = SCOPE_IDENTITY();
        INSERT INTO [dbo].[tblPayments] ([InvoiceID], [PaymentMethod], [ReferenceNumber], [AmountTendered], [AmountApplied], [ProcessedBy]) VALUES (@Inv2, N'Cash', NULL, 3500.00, 3500.00, @EmpFD);
    END

    IF @Guest3 IS NOT NULL AND @Room301 IS NOT NULL
    BEGIN
        INSERT INTO [dbo].[tblReservations] ([GuestID], [RoomID], [CheckInDate], [CheckOutDate], [NumAdults], [NumChildren], [MaxPaxCount], [RoomRate], [RoomSubtotal], [AdditionalCharges], [DiscountRate], [DiscountLabel], [Discount], [Status])
        VALUES (@Guest3, @Room301, @Plus1, @Plus3, 2, 0, 2, 2500.00, 5000.00, 0.00, 20, N'Senior Citizen / PWD', 1000.00, N'Reserved');
        DECLARE @Res3 INT = SCOPE_IDENTITY();
        INSERT INTO [dbo].[tblReservationRooms] ([ReservationID], [RoomID], [NightlyRate]) VALUES (@Res3, @Room301, 2500.00);
        INSERT INTO [dbo].[tblInvoices] ([ReservationID], [RoomCharges], [FoodBeverageCharges], [OtherServiceCharges], [Discount], [TaxRate]) VALUES (@Res3, 5000.00, 0.00, 0.00, 1000.00, 0.12);
        DECLARE @Inv3 INT = SCOPE_IDENTITY();
        INSERT INTO [dbo].[tblPayments] ([InvoiceID], [PaymentMethod], [ReferenceNumber], [AmountTendered], [AmountApplied], [ProcessedBy]) VALUES (@Inv3, N'GCash / E-Wallet', N'1234567890123456', 2000.00, 2000.00, @EmpFD);
    END
END
GO

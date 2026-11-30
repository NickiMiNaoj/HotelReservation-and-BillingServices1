CREATE TABLE [dbo].[tblReservationAddOns]
(
    [AddOnID]       INT             IDENTITY (1, 1) NOT NULL,
    [ReservationID] INT             NOT NULL,
    [ItemName]      NVARCHAR (100)  NOT NULL,
    [Category]      NVARCHAR (20)   NOT NULL CONSTRAINT [DF_tblReservationAddOns_Category] DEFAULT ('Preset'),
    [Quantity]      INT             NOT NULL CONSTRAINT [DF_tblReservationAddOns_Quantity] DEFAULT (1),
    [UnitPrice]     DECIMAL (10, 2) NOT NULL,
    [TotalAmount]   AS ([Quantity] * [UnitPrice]) PERSISTED,
    [CreatedAt]     DATETIME2 (0)   NOT NULL CONSTRAINT [DF_tblReservationAddOns_CreatedAt] DEFAULT (SYSDATETIME()),

    CONSTRAINT [PK_tblReservationAddOns] PRIMARY KEY CLUSTERED ([AddOnID] ASC),
    CONSTRAINT [FK_tblReservationAddOns_tblReservations] FOREIGN KEY ([ReservationID]) REFERENCES [dbo].[tblReservations] ([ReservationID]),
    CONSTRAINT [CK_tblReservationAddOns_Category] CHECK ([Category] IN ('Preset', 'Overstay', 'Damage')),
    CONSTRAINT [CK_tblReservationAddOns_Qty] CHECK ([Quantity] >= 1),
    CONSTRAINT [CK_tblReservationAddOns_Price] CHECK ([UnitPrice] >= 0)
);
GO

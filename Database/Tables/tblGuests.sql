CREATE TABLE [dbo].[tblGuests]
(
    [GuestID]          INT            IDENTITY (1, 1) NOT NULL,
    [FirstName]        NVARCHAR (50)  NOT NULL,
    [LastName]         NVARCHAR (50)  NOT NULL,
    [DateOfBirth]      DATE           NULL,
    [ContactNumber]    NVARCHAR (20)  NOT NULL,
    [EmailAddress]     NVARCHAR (100) NULL,
    [Nationality]      NVARCHAR (50)  NULL,
    [IDType]           NVARCHAR (30)  NULL,
    [IDNumber]         NVARCHAR (50)  NULL,
    [Address]          NVARCHAR (200) NULL,
    [GuestPreferences] NVARCHAR (500) NULL,
    [IsDeleted]        BIT            NOT NULL CONSTRAINT [DF_tblGuests_IsDeleted] DEFAULT (0),
    [DeletedAt]        DATETIME2 (0)  NULL,
    [DeletedBy]        NVARCHAR (50)  NULL,

    CONSTRAINT [PK_tblGuests] PRIMARY KEY CLUSTERED ([GuestID] ASC),
    CONSTRAINT [CK_tblGuests_IDType] CHECK ([IDType] IS NULL OR [IDType] IN ('Passport', 'National ID', 'Driver License', 'Driver''s License'))
);
GO

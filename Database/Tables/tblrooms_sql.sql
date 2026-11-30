CREATE TABLE [dbo].[tblRooms]
(
    [RoomID]      INT             IDENTITY (1, 1) NOT NULL,
    [RoomNumber]  NVARCHAR (10)   NOT NULL,
    [Floor]       INT             NOT NULL,
    [RoomType]    NVARCHAR (30)   NOT NULL,
    [NightlyRate] DECIMAL (10, 2) NOT NULL,
    [MaxCapacity] INT             NOT NULL,
    [BedType]     NVARCHAR (20)   NOT NULL,
    [Status]      NVARCHAR (30)   NOT NULL CONSTRAINT [DF_tblRooms_Status] DEFAULT (N'Available'),
    [Description] NVARCHAR (500)  NULL,
    [Amenities]   NVARCHAR (500)  NULL,

    CONSTRAINT [PK_tblRooms] PRIMARY KEY CLUSTERED ([RoomID] ASC),
    CONSTRAINT [UQ_tblRooms_RoomNumber] UNIQUE ([RoomNumber]),
    CONSTRAINT [CK_tblRooms_Floor] CHECK ([Floor] > 0),
    CONSTRAINT [CK_tblRooms_NightlyRate] CHECK ([NightlyRate] >= 0),
    CONSTRAINT [CK_tblRooms_MaxCapacity] CHECK ([MaxCapacity] BETWEEN 1 AND 10),
    CONSTRAINT [CK_tblRooms_BedType] CHECK ([BedType] IN (N'1 Queen Bed', N'2 Queen Beds', N'3 Queen Beds')),
    CONSTRAINT [CK_tblRooms_Status] CHECK ([Status] IN (N'Available', N'Occupied', N'Needs Housekeeping', N'Under Maintenance'))
);
CREATE TABLE [dbo].[tblReservationRooms]
(
    [ReservationRoomID] INT             IDENTITY (1, 1) NOT NULL,
    [ReservationID]     INT             NOT NULL,
    [RoomID]            INT             NOT NULL,
    [NightlyRate]       DECIMAL (10, 2) NOT NULL,

    CONSTRAINT [PK_tblReservationRooms] PRIMARY KEY CLUSTERED ([ReservationRoomID] ASC),
    CONSTRAINT [UQ_tblReservationRooms_ResRoom] UNIQUE ([ReservationID], [RoomID]),
    CONSTRAINT [FK_tblReservationRooms_tblReservations] FOREIGN KEY ([ReservationID]) REFERENCES [dbo].[tblReservations] ([ReservationID]),
    CONSTRAINT [FK_tblReservationRooms_tblRooms] FOREIGN KEY ([RoomID]) REFERENCES [dbo].[tblRooms] ([RoomID])
);
GO

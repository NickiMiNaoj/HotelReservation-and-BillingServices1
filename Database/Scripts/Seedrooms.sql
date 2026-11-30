MERGE [dbo].[tblRooms] AS target
USING (VALUES
    (N'101', 1, N'Standard',           1500.00, 2, N'1 Bed',  N'Available',          N'Standard Queen room, city view.',             N'Wi-Fi, Air Conditioning, Television'),
    (N'102', 1, N'Standard',           1500.00, 4, N'2 Beds', N'Available',          N'Standard double-Queen room.',                 N'Wi-Fi, Air Conditioning, Television'),
    (N'103', 1, N'Deluxe',             2500.00, 2, N'1 Bed',  N'Occupied',           N'Deluxe Queen room with sitting area.',        N'Wi-Fi, Air Conditioning, Television, Mini Bar'),
    (N'104', 1, N'Deluxe',             2500.00, 4, N'2 Beds', N'Needs Housekeeping', N'Deluxe double-Queen room.',                   N'Wi-Fi, Air Conditioning, Television, Mini Bar'),
    (N'105', 1, N'Junior Suite',       3500.00, 2, N'1 Bed',  N'Available',          N'Junior suite with balcony.',                  N'Wi-Fi, Air Conditioning, Television, Mini Bar, Balcony'),
    (N'201', 2, N'Standard',           1500.00, 2, N'1 Bed',  N'Available',          N'Standard Queen room, garden view.',           N'Wi-Fi, Air Conditioning, Television'),
    (N'202', 2, N'Standard',           1500.00, 2, N'1 Bed',  N'Under Maintenance',  N'Standard Queen room (AC servicing).',         N'Wi-Fi, Air Conditioning, Television'),
    (N'203', 2, N'Deluxe',             2500.00, 4, N'2 Beds', N'Available',          N'Deluxe double-Queen room.',                   N'Wi-Fi, Air Conditioning, Television, Mini Bar'),
    (N'204', 2, N'Junior Suite',       3500.00, 4, N'2 Beds', N'Available',          N'Junior suite with 2 Queen beds.',             N'Wi-Fi, Air Conditioning, Television, Mini Bar, Balcony'),
    (N'205', 2, N'Executive Suite',    5000.00, 4, N'2 Beds', N'Available',          N'Executive suite with lounge.',                N'Wi-Fi, Air Conditioning, Television, Mini Bar, Safe, Balcony, Coffee Maker'),
    (N'301', 3, N'Deluxe',             2500.00, 2, N'1 Bed',  N'Available',          N'Deluxe Queen room, high floor.',              N'Wi-Fi, Air Conditioning, Television, Mini Bar'),
    (N'302', 3, N'Junior Suite',       3500.00, 4, N'2 Beds', N'Available',          N'Junior suite, high floor.',                   N'Wi-Fi, Air Conditioning, Television, Mini Bar, Balcony'),
    (N'303', 3, N'Executive Suite',    5000.00, 4, N'2 Beds', N'Available',          N'Executive suite.',                            N'Wi-Fi, Air Conditioning, Television, Mini Bar, Safe, Bathtub, Coffee Maker'),
    (N'304', 3, N'Executive Suite',    5000.00, 6, N'3 Beds', N'Available',          N'Executive family suite, 3 Queen beds.',       N'Wi-Fi, Air Conditioning, Television, Mini Bar, Safe, Bathtub, Coffee Maker'),
    (N'305', 3, N'Presidential Suite', 8000.00, 6, N'3 Beds', N'Available',          N'Top-floor presidential suite, 3 Queen beds.', N'Wi-Fi, Air Conditioning, Television, Mini Bar, Safe, Balcony, Bathtub, Coffee Maker')
) AS source ([RoomNumber], [Floor], [RoomType], [NightlyRate], [MaxCapacity], [BedType], [Status], [Description], [Amenities])
ON target.[RoomNumber] = source.[RoomNumber]
WHEN MATCHED THEN
    UPDATE SET
        [Floor] = source.[Floor],
        [RoomType] = source.[RoomType],
        [NightlyRate] = source.[NightlyRate],
        [MaxCapacity] = source.[MaxCapacity],
        [BedType] = source.[BedType],
        [Description] = source.[Description],
        [Amenities] = source.[Amenities]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([RoomNumber], [Floor], [RoomType], [NightlyRate], [MaxCapacity], [BedType], [Status], [Description], [Amenities])
    VALUES (source.[RoomNumber], source.[Floor], source.[RoomType], source.[NightlyRate], source.[MaxCapacity], source.[BedType], source.[Status], source.[Description], source.[Amenities]);
GO

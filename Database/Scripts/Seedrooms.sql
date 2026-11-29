MERGE [dbo].[tblRooms] AS target
USING (VALUES
    (N'101', 1, N'Standard', 1500.00, 2, N'1 Bed', N'Available', N'Standard room, city view.', N'Wi-Fi, Air Conditioning, Television'),
    -- ... keep your remaining 14 room rows ...
    (N'305', 3, N'Presidential Suite', 8000.00, 6, N'3 Beds', N'Available', N'Top-floor presidential suite.', N'Wi-Fi, Air Conditioning, Television, Mini Bar, Safe, Balcony, Bathtub, Coffee Maker')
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

-- Normalize any extra custom rooms that still have old BedType strings
UPDATE [dbo].[tblRooms]
SET [BedType] = CASE
    WHEN [BedType] IN (N'1 Bed', N'2 Beds', N'3 Beds') THEN [BedType]
    WHEN [BedType] LIKE N'%3%' OR [BedType] LIKE N'%Triple%' THEN N'3 Beds'
    WHEN [BedType] LIKE N'%2%' OR [BedType] LIKE N'%Double%' OR [BedType] LIKE N'%Twin%' THEN N'2 Beds'
    ELSE N'1 Bed'
END
WHERE [BedType] NOT IN (N'1 Bed', N'2 Beds', N'3 Beds');
GO
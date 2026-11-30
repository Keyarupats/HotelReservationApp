IF NOT EXISTS (SELECT 1 FROM tblAmenities)
BEGIN
    DECLARE @Amenities TABLE (Name NVARCHAR(50), MinTier INT);

    INSERT INTO @Amenities (Name, MinTier) VALUES
    ('Free WiFi', 1),
    ('Air Conditioning', 1),
    ('Private Bathroom', 1),
    ('Hot & Cold Shower', 1),
    ('Towels & Linens', 1),
    ('Toiletries (Soap, Shampoo)', 1),
    ('Wardrobe / Closet', 1),
    ('Electric Fan', 1),
    ('Smoke Detector', 1),
    ('Fire Extinguisher', 1),
    ('Flat-Screen TV', 2),
    ('Cable / Streaming Channels', 2),
    ('Mini Refrigerator', 2),
    ('Electric Kettle', 2),
    ('Coffee & Tea Set', 2),
    ('Hair Dryer', 2),
    ('Work Desk & Chair', 2),
    ('Bedside Lamp', 2),
    ('In-Room Safe', 2),
    ('Daily Housekeeping', 2),
    ('Bathtub', 3),
    ('Jacuzzi', 3),
    ('Living Room Area', 3),
    ('Dining Area (In-Room)', 3),
    ('Kitchenette', 3),
    ('Premium Toiletries', 3),
    ('Bathrobes & Slippers', 3),
    ('Welcome Fruit Basket', 3),
    ('Concierge Service', 3),
    ('Private Balcony', 3),
    ('Smart TV', 3),
    ('Bluetooth Speaker', 3);

    DECLARE @Tiers TABLE (TypeName NVARCHAR(30), TierLevel INT);

    INSERT INTO @Tiers (TypeName, TierLevel) VALUES
    ('Economy', 1),
    ('Deluxe', 2),
    ('Suite', 3);

    INSERT INTO tblAmenities (Name, TierId)
    SELECT a.Name, rt.RoomTypeId
    FROM @Amenities a
    INNER JOIN @Tiers t ON t.TierLevel >= a.MinTier
    INNER JOIN tblRoomTypes rt ON rt.TypeName = t.TypeName
    ORDER BY t.TierLevel, a.MinTier;
END
GO
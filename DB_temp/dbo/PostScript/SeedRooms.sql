IF NOT EXISTS (SELECT 1 FROM tblRoomTypes WHERE TypeName = 'Economy')
    INSERT INTO tblRoomTypes (TypeName, Rate2Pax, Rate4Pax, Rate6Pax, OverstayRatePer30Min) VALUES ('Economy', 1600.00, 3200.00, 4800.00, 200.00);

IF NOT EXISTS (SELECT 1 FROM tblRoomTypes WHERE TypeName = 'Deluxe')
    INSERT INTO tblRoomTypes (TypeName, Rate2Pax, Rate4Pax, Rate6Pax, OverstayRatePer30Min) VALUES ('Deluxe', 2400.00, 4800.00, 7200.00, 400.00);

IF NOT EXISTS (SELECT 1 FROM tblRoomTypes WHERE TypeName = 'Suite')
    INSERT INTO tblRoomTypes (TypeName, Rate2Pax, Rate4Pax, Rate6Pax, OverstayRatePer30Min) VALUES ('Suite', 2800.00, 5600.00, 8400.00, 600.00);
GO

DECLARE @EconomyTypeId INT = (SELECT RoomTypeId FROM tblRoomTypes WHERE TypeName = 'Economy');
DECLARE @DeluxeTypeId INT = (SELECT RoomTypeId FROM tblRoomTypes WHERE TypeName = 'Deluxe');
DECLARE @SuiteTypeId INT = (SELECT RoomTypeId FROM tblRoomTypes WHERE TypeName = 'Suite');

IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 1001) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (1001, @EconomyTypeId, 1, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 1002) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (1002, @EconomyTypeId, 1, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 1003) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (1003, @EconomyTypeId, 1, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 1004) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (1004, @EconomyTypeId, 1, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 1005) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (1005, @EconomyTypeId, 2, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 1006) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (1006, @EconomyTypeId, 2, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 1007) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (1007, @EconomyTypeId, 2, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 1008) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (1008, @EconomyTypeId, 3, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 1009) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (1009, @EconomyTypeId, 3, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 1010) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (1010, @EconomyTypeId, 3, 'Available');

IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 2001) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (2001, @DeluxeTypeId, 1, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 2002) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (2002, @DeluxeTypeId, 1, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 2003) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (2003, @DeluxeTypeId, 1, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 2004) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (2004, @DeluxeTypeId, 2, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 2005) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (2005, @DeluxeTypeId, 2, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 2006) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (2006, @DeluxeTypeId, 2, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 2007) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (2007, @DeluxeTypeId, 2, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 2008) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (2008, @DeluxeTypeId, 3, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 2009) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (2009, @DeluxeTypeId, 3, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 2010) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (2010, @DeluxeTypeId, 3, 'Available');

IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 3001) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (3001, @SuiteTypeId, 1, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 3002) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (3002, @SuiteTypeId, 1, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 3003) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (3003, @SuiteTypeId, 1, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 3004) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (3004, @SuiteTypeId, 2, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 3005) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (3005, @SuiteTypeId, 2, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 3006) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (3006, @SuiteTypeId, 2, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 3007) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (3007, @SuiteTypeId, 3, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 3008) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (3008, @SuiteTypeId, 3, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 3009) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (3009, @SuiteTypeId, 3, 'Available');
IF NOT EXISTS (SELECT 1 FROM tblRooms WHERE RoomId = 3010) INSERT INTO tblRooms (RoomId, RoomTypeId, BedCount, Status) VALUES (3010, @SuiteTypeId, 3, 'Available');
GO
CREATE TABLE tblRooms (
    RoomId INT PRIMARY KEY NOT NULL,
    RoomTypeId INT FOREIGN KEY REFERENCES tblRoomTypes(RoomTypeId) NOT NULL,
    BedCount INT NOT NULL CHECK (BedCount BETWEEN 1 AND 3),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Available' CHECK (Status IN ('Available', 'Reserved', 'Occupied', 'Cleaning', 'Maintenance'))
);
GO
CREATE TABLE dbo.tblAmenities (
    AmenityId INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    Name NVARCHAR(50) NOT NULL,
    TierId INT NOT NULL,
    CONSTRAINT FK_Amenity_Tier FOREIGN KEY (TierId) REFERENCES dbo.tblRoomTypes(RoomTypeId)
);
GO
CREATE PROCEDURE spGetRoomTypes
AS
BEGIN
    SET NOCOUNT ON;
    SELECT RoomTypeId, TypeName, Rate2Pax, Rate4Pax, Rate6Pax, OverstayRatePer30Min
    FROM tblRoomTypes
    ORDER BY RoomTypeId ASC;
END
GO
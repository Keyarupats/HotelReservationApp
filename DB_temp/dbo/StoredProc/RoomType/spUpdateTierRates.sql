CREATE PROCEDURE spUpdateTierRates
    @RoomTypeId INT,
    @Rate2Pax DECIMAL(10,2),
    @Rate4Pax DECIMAL(10,2),
    @Rate6Pax DECIMAL(10,2),
    @OverstayRatePer30Min DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE tblRoomTypes
    SET Rate2Pax = @Rate2Pax,
        Rate4Pax = @Rate4Pax,
        Rate6Pax = @Rate6Pax,
        OverstayRatePer30Min = @OverstayRatePer30Min
    WHERE RoomTypeId = @RoomTypeId;

    SELECT @@ROWCOUNT AS Result;
END
GO
CREATE PROCEDURE spGetAvailableRoomsByTier
    @RoomTypeId INT,
    @CheckInDate DATE,
    @CheckOutDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);

    SELECT
        r.RoomId,
        rt.RoomTypeId,
        rt.TypeName,
        r.BedCount,
        rt.Rate2Pax,
        rt.Rate4Pax,
        rt.Rate6Pax,
        rt.OverstayRatePer30Min
    FROM tblRooms r
    INNER JOIN tblRoomTypes rt ON rt.RoomTypeId = r.RoomTypeId
    WHERE r.RoomTypeId = @RoomTypeId
      AND r.Status <> 'Maintenance'
      AND NOT EXISTS (
          SELECT 1
          FROM tblReservations res
          INNER JOIN tblReservationRooms rr ON rr.ReservationId = res.ReservationId
          WHERE rr.RoomId = r.RoomId
            AND (
                  (res.Status IN ('Confirmed', 'CheckedIn') AND res.CheckInDate < @CheckOutDate AND res.CheckOutDate > @CheckInDate)
               OR (res.Status = 'CheckedIn' AND @CheckInDate <= @Today)
            )
      )
    ORDER BY r.RoomId ASC;
END
GO
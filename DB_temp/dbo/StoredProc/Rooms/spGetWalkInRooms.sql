CREATE PROCEDURE spGetWalkInRooms
    @CheckOutDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);
    IF @CheckOutDate IS NULL OR @CheckOutDate <= @Today
        SET @CheckOutDate = DATEADD(DAY, 1, @Today);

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
    WHERE r.Status = 'Available'
      AND NOT EXISTS (
          SELECT 1
          FROM tblReservations res
          INNER JOIN tblReservationRooms rr ON rr.ReservationId = res.ReservationId
          WHERE rr.RoomId = r.RoomId
            AND (
                  (res.Status IN ('Confirmed', 'CheckedIn') AND res.CheckInDate < @CheckOutDate AND res.CheckOutDate > @Today)
               OR (res.Status = 'CheckedIn')
            )
      )
    ORDER BY r.RoomId ASC;
END
GO
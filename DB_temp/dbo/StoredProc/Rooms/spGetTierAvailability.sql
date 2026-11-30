CREATE PROCEDURE spGetTierAvailability
    @CheckInDate DATE,
    @CheckOutDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);

    ;WITH RoomAvail AS (
        SELECT
            rt.RoomTypeId,
            rt.TypeName,
            rt.Rate2Pax,
            rt.Rate4Pax,
            rt.Rate6Pax,
            rt.OverstayRatePer30Min,
            r.RoomId,
            CASE
                WHEN r.RoomId IS NULL THEN 0
                WHEN r.Status = 'Maintenance' THEN 0
                WHEN EXISTS (
                    SELECT 1
                    FROM tblReservations res
                    INNER JOIN tblReservationRooms rr ON rr.ReservationId = res.ReservationId
                    WHERE rr.RoomId = r.RoomId
                      AND (
                            (res.Status IN ('Confirmed', 'CheckedIn') AND res.CheckInDate < @CheckOutDate AND res.CheckOutDate > @CheckInDate)
                         OR (res.Status = 'CheckedIn' AND @CheckInDate <= @Today)
                      )
                ) THEN 0
                ELSE 1
            END AS IsAvailable
        FROM tblRoomTypes rt
        LEFT JOIN tblRooms r ON r.RoomTypeId = rt.RoomTypeId
    )
    SELECT
        RoomTypeId,
        TypeName,
        Rate2Pax,
        Rate4Pax,
        Rate6Pax,
        OverstayRatePer30Min,
        COUNT(RoomId) AS TotalRooms,
        SUM(IsAvailable) AS AvailableRooms
    FROM RoomAvail
    GROUP BY RoomTypeId, TypeName, Rate2Pax, Rate4Pax, Rate6Pax, OverstayRatePer30Min
    ORDER BY RoomTypeId ASC;
END
GO
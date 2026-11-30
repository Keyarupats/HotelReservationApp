CREATE PROCEDURE spGetRoomStatusByDate
    @StatusDate DATE = NULL,
    @TypeNameFilter NVARCHAR(30) = 'ALL',
    @StatusFilter NVARCHAR(20) = 'ALL'
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);
    IF @StatusDate IS NULL SET @StatusDate = @Today;

    ;WITH RoomState AS (
        SELECT
            r.RoomId,
            rt.RoomTypeId,
            rt.TypeName,
            r.BedCount,
            rt.Rate2Pax,
            rt.Rate4Pax,
            rt.Rate6Pax,
            rt.OverstayRatePer30Min,
            cur.ReservationId,
            cur.GuestName,
            CASE
                WHEN @StatusDate = @Today AND r.Status IN ('Maintenance', 'Cleaning') THEN r.Status
                WHEN @StatusDate > @Today AND r.Status = 'Maintenance' THEN 'Maintenance'
                WHEN cur.ReservationStatus IN ('CheckedIn', 'CheckedOut') THEN 'Occupied'
                WHEN cur.ReservationStatus = 'Confirmed' THEN 'Reserved'
                ELSE 'Available'
            END AS EffectiveStatus
        FROM tblRooms r
        INNER JOIN tblRoomTypes rt ON rt.RoomTypeId = r.RoomTypeId
        OUTER APPLY (
            SELECT TOP 1
                res.ReservationId,
                res.Status AS ReservationStatus,
                (g.FirstName + ' ' + g.LastName) AS GuestName
            FROM tblReservations res
            INNER JOIN tblReservationRooms rr ON rr.ReservationId = res.ReservationId
            INNER JOIN tblGuests g ON g.GuestId = res.GuestId
            WHERE rr.RoomId = r.RoomId
              AND res.CheckInDate <= @StatusDate
              AND (
                    (res.Status = 'Confirmed' AND res.CheckOutDate > @StatusDate)
                 OR (res.Status = 'CheckedIn' AND (res.CheckOutDate > @StatusDate OR @StatusDate = @Today))
                 OR (res.Status = 'CheckedOut' AND @StatusDate < @Today AND res.CheckOutDate > @StatusDate)
              )
            ORDER BY res.ReservationId DESC
        ) cur
        WHERE (@TypeNameFilter = 'ALL' OR rt.TypeName = @TypeNameFilter)
    )
    SELECT RoomId, RoomTypeId, TypeName, BedCount, Rate2Pax, Rate4Pax, Rate6Pax, OverstayRatePer30Min, ReservationId, GuestName, EffectiveStatus
    FROM RoomState
    WHERE (@StatusFilter = 'ALL' OR EffectiveStatus = @StatusFilter)
    ORDER BY RoomId ASC;
END
GO
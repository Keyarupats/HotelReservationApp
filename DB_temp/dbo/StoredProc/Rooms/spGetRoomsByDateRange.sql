CREATE PROCEDURE dbo.spGetRoomsByDateRange
    @EndDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RangeStart DATETIME = CAST(GETDATE() AS DATE);
    DECLARE @RangeEnd   DATETIME = DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(@EndDate AS DATETIME)));

    SELECT 
        r.RoomId,
        r.RoomTypeId,
        rt.TypeName,
        rt.RatePerAdult,
        rt.OverstayRatePerHour,
        rt.StayHours,
        r.BedCount,
        r.MaxAdults,
        r.MaxChildren,
        CASE 
            WHEN r.Status IN ('Maintenance', 'Cleaning') THEN r.Status 
            WHEN r.Status = 'Occupied' OR EXISTS (
                SELECT 1
                FROM dbo.tblReservations res
                WHERE res.RoomId = r.RoomId
                  AND res.Status = 'Occupied'
                  AND res.CheckInDateTime <= @RangeEnd
                  AND ISNULL(res.ActualCheckOutDateTime, res.ExpectedCheckOutDateTime) >= @RangeStart
            ) THEN 'Occupied' 
            WHEN EXISTS (
                SELECT 1
                FROM dbo.tblReservations res
                WHERE res.RoomId = r.RoomId
                  AND res.Status IN ('Confirmed', 'Pending')
                  AND res.CheckInDateTime <= @RangeEnd
                  AND res.ExpectedCheckOutDateTime >= @RangeStart
            ) THEN 'Reserved' 
            ELSE 'Available'
        END AS EffectiveStatus
    FROM dbo.tblRooms r
    INNER JOIN dbo.tblRoomTypes rt ON r.RoomTypeId = rt.RoomTypeId
    ORDER BY r.RoomId ASC;
END;
GO
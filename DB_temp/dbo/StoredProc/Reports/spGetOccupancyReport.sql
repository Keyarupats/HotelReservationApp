CREATE PROCEDURE spGetOccupancyReport
    @Year INT,
    @Month INT = NULL,
    @Tier NVARCHAR(30) = 'ALL'
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @PeriodStart DATE = DATEFROMPARTS(@Year, ISNULL(@Month, 1), 1);
    DECLARE @PeriodEnd DATE = CASE WHEN @Month IS NULL THEN DATEFROMPARTS(@Year + 1, 1, 1) ELSE DATEADD(MONTH, 1, @PeriodStart) END;
    DECLARE @DaysInPeriod INT = DATEDIFF(DAY, @PeriodStart, @PeriodEnd);

    SELECT
        r.RoomId,
        rt.TypeName,
        r.BedCount,
        occ.OccupiedNights,
        @DaysInPeriod AS AvailableNights,
        CAST(occ.OccupiedNights * 100.0 / @DaysInPeriod AS DECIMAL(5,2)) AS OccupancyRate
    FROM tblRooms r
    INNER JOIN tblRoomTypes rt ON rt.RoomTypeId = r.RoomTypeId
    OUTER APPLY (
        SELECT ISNULL(SUM(CASE WHEN x.Overlap > 0 THEN x.Overlap ELSE 0 END), 0) AS OccupiedNights
        FROM (
            SELECT DATEDIFF(
                DAY,
                CASE WHEN res.CheckInDate > @PeriodStart THEN res.CheckInDate ELSE @PeriodStart END,
                CASE WHEN res.CheckOutDate < @PeriodEnd THEN res.CheckOutDate ELSE @PeriodEnd END
            ) AS Overlap
            FROM tblReservations res
            INNER JOIN tblReservationRooms rr ON rr.ReservationId = res.ReservationId
            WHERE rr.RoomId = r.RoomId
              AND res.Status IN ('CheckedIn', 'CheckedOut')
        ) x
    ) occ
    WHERE (@Tier = 'ALL' OR rt.TypeName = @Tier)
    ORDER BY r.RoomId ASC;
END
GO
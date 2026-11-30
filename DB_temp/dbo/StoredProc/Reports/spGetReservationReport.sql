CREATE PROCEDURE spGetReservationReport
    @Year INT,
    @Month INT = NULL,
    @Tier NVARCHAR(30) = 'ALL'
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        res.ReservationId,
        res.ReservationCode,
        (g.FirstName + ' ' + g.LastName) AS GuestName,
        rm.Rooms,
        tr.Tiers,
        CAST(res.CreatedAt AS DATE) AS BookedDate,
        res.CheckInDate,
        res.CheckOutDate,
        res.Nights,
        res.Status,
        res.GrossTotal,
        res.DownPayment
    FROM tblReservations res
    INNER JOIN tblGuests g ON g.GuestId = res.GuestId
    OUTER APPLY (
        SELECT STRING_AGG(CAST(x.RoomId AS NVARCHAR(10)), ', ') AS Rooms
        FROM tblReservationRooms x
        WHERE x.ReservationId = res.ReservationId
    ) rm
    OUTER APPLY (
        SELECT STRING_AGG(t.TypeName, ', ') AS Tiers
        FROM (
            SELECT DISTINCT rt.TypeName
            FROM tblReservationRooms rr
            INNER JOIN tblRooms r ON r.RoomId = rr.RoomId
            INNER JOIN tblRoomTypes rt ON rt.RoomTypeId = r.RoomTypeId
            WHERE rr.ReservationId = res.ReservationId
        ) t
    ) tr
    WHERE YEAR(res.CheckInDate) = @Year
      AND (@Month IS NULL OR MONTH(res.CheckInDate) = @Month)
      AND (
            @Tier = 'ALL' OR EXISTS (
                SELECT 1
                FROM tblReservationRooms rr
                INNER JOIN tblRooms r ON r.RoomId = rr.RoomId
                INNER JOIN tblRoomTypes rt ON rt.RoomTypeId = r.RoomTypeId
                WHERE rr.ReservationId = res.ReservationId AND rt.TypeName = @Tier
            )
      )
    ORDER BY res.CheckInDate DESC, res.ReservationId DESC;
END
GO
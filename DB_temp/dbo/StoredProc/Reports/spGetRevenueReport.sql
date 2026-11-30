CREATE PROCEDURE spGetRevenueReport
    @Year INT,
    @Month INT = NULL,
    @Tier NVARCHAR(30) = 'ALL'
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        res.ReservationId,
        res.ReservationCode,
        res.GuestId,
        (g.FirstName + ' ' + g.LastName) AS GuestName,
        rm.Rooms,
        tr.Tiers,
        res.CheckInDate,
        CAST(res.ActualCheckOutDateTime AS DATE) AS CheckOutDate,
        ISNULL(pay.Revenue, 0.00) AS Revenue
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
    OUTER APPLY (
        SELECT SUM(p.AmountPaid - p.ChangeAmount) AS Revenue
        FROM tblPayments p
        WHERE p.ReservationId = res.ReservationId
    ) pay
    WHERE res.Status = 'CheckedOut'
      AND YEAR(res.ActualCheckOutDateTime) = @Year
      AND (@Month IS NULL OR MONTH(res.ActualCheckOutDateTime) = @Month)
      AND (
            @Tier = 'ALL' OR EXISTS (
                SELECT 1
                FROM tblReservationRooms rr
                INNER JOIN tblRooms r ON r.RoomId = rr.RoomId
                INNER JOIN tblRoomTypes rt ON rt.RoomTypeId = r.RoomTypeId
                WHERE rr.ReservationId = res.ReservationId AND rt.TypeName = @Tier
            )
      )
    ORDER BY res.ActualCheckOutDateTime DESC, res.ReservationId DESC;
END
GO
CREATE PROCEDURE spGetGuestReport
    @Year INT,
    @Month INT = NULL,
    @Tier NVARCHAR(30) = 'ALL'
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        g.GuestId,
        g.GuestCode,
        (g.FirstName + ' ' + ISNULL(g.MI + '. ', '') + g.LastName) AS GuestName,
        g.ContactNo,
        g.IDType,
        g.IDNum,
        COUNT(res.ReservationId) AS TotalBookings,
        SUM(ISNULL(rc.RoomCount, 0)) AS TotalRoomsBooked,
        SUM(res.GrossTotal) AS TotalBilled,
        MAX(res.CheckInDate) AS LastStay
    FROM tblReservations res
    INNER JOIN tblGuests g ON g.GuestId = res.GuestId
    OUTER APPLY (
        SELECT COUNT(*) AS RoomCount
        FROM tblReservationRooms x
        WHERE x.ReservationId = res.ReservationId
    ) rc
    WHERE res.Status IN ('Confirmed', 'CheckedIn', 'CheckedOut')
      AND YEAR(res.CheckInDate) = @Year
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
    GROUP BY g.GuestId, g.GuestCode, g.FirstName, g.MI, g.LastName, g.ContactNo, g.IDType, g.IDNum
    ORDER BY LastStay DESC, g.GuestId DESC;
END
GO
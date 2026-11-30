CREATE PROCEDURE spGetTodayCheckOuts
    @Keyword NVARCHAR(100) = ''
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        res.ReservationId,
        res.ReservationCode,
        (g.FirstName + ' ' + ISNULL(g.MI + '. ', '') + g.LastName) AS GuestFullName,
        g.ContactNo,
        (SELECT STRING_AGG(CAST(x.RoomId AS NVARCHAR(10)), ', ') FROM tblReservationRooms x WHERE x.ReservationId = res.ReservationId) AS Rooms,
        res.CheckInDate,
        res.CheckOutDate,
        DATEADD(HOUR, 10, CAST(res.CheckOutDate AS DATETIME)) AS ExpectedCheckOutDateTime,
        (SELECT SUM(x.OverstayRatePer30Min) FROM tblReservationRooms x WHERE x.ReservationId = res.ReservationId) AS OverstayRatePer30Min,
        ISNULL((SELECT SUM(a.SubTotal) FROM tblReservationAddOns a WHERE a.ReservationId = res.ReservationId), 0.00) AS FoodTotal,
        res.GrossTotal
    FROM tblReservations res
    INNER JOIN tblGuests g ON g.GuestId = res.GuestId
    WHERE res.Status = 'CheckedIn'
      AND (
            @Keyword = ''
         OR g.FirstName LIKE '%' + @Keyword + '%'
         OR g.LastName LIKE '%' + @Keyword + '%'
         OR (g.FirstName + ' ' + g.LastName) LIKE '%' + @Keyword + '%'
         OR g.ContactNo LIKE '%' + @Keyword + '%'
         OR res.ReservationCode LIKE '%' + @Keyword + '%'
         OR EXISTS (SELECT 1 FROM tblReservationRooms x WHERE x.ReservationId = res.ReservationId AND CAST(x.RoomId AS NVARCHAR(10)) LIKE '%' + @Keyword + '%')
      )
    ORDER BY res.CheckOutDate ASC, res.ReservationId ASC;
END
GO
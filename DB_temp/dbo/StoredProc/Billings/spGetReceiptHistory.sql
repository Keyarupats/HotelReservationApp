CREATE PROCEDURE spGetReceiptHistory
    @Keyword NVARCHAR(100) = ''
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        res.ReservationId,
        res.ReservationCode,
        (g.FirstName + ' ' + ISNULL(g.MI + '. ', '') + g.LastName) AS GuestName,
        (SELECT TOP 1 p.PaymentMode FROM tblPayments p WHERE p.ReservationId = res.ReservationId ORDER BY p.PaymentId DESC) AS ModeOfPayment,
        (SELECT STRING_AGG(CAST(x.RoomId AS NVARCHAR(10)), ', ') FROM tblReservationRooms x WHERE x.ReservationId = res.ReservationId) AS RoomsBooked,
        ISNULL(res.ActualCheckInDateTime, CAST(res.CheckInDate AS DATETIME)) AS CheckIn,
        res.ActualCheckOutDateTime AS CheckOut,
        ISNULL((SELECT SUM(p.AmountPaid - p.ChangeAmount) FROM tblPayments p WHERE p.ReservationId = res.ReservationId), 0.00) AS TotalAmountPaid
    FROM tblReservations res
    INNER JOIN tblGuests g ON g.GuestId = res.GuestId
    WHERE res.Status = 'CheckedOut'
      AND (
            @Keyword = ''
         OR g.FirstName LIKE '%' + @Keyword + '%'
         OR g.LastName LIKE '%' + @Keyword + '%'
         OR (g.FirstName + ' ' + g.LastName) LIKE '%' + @Keyword + '%'
         OR res.ReservationCode LIKE '%' + @Keyword + '%'
      )
    ORDER BY res.ActualCheckOutDateTime DESC, res.ReservationId DESC;
END
GO
CREATE PROCEDURE spGetRoomGuestInfo
    @RoomId INT,
    @StatusDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);
    IF @StatusDate IS NULL SET @StatusDate = @Today;

    SELECT TOP 1
        res.ReservationId,
        res.ReservationCode,
        (g.FirstName + ' ' + ISNULL(g.MI + '. ', '') + g.LastName) AS GuestFullName,
        g.ContactNo,
        g.Email,
        g.IDType,
        g.IDNum,
        res.Status,
        res.CheckInDate,
        res.CheckOutDate,
        res.Nights,
        res.Adults,
        res.Children,
        rr.RoomId,
        rr.PaxCount,
        rr.RatePerNight,
        (SELECT STRING_AGG(CAST(x.RoomId AS NVARCHAR(10)), ', ') FROM tblReservationRooms x WHERE x.ReservationId = res.ReservationId) AS RoomsBooked,
        res.RollawayCount,
        res.GrossTotal,
        ISNULL((SELECT SUM(p.AmountPaid - p.ChangeAmount) FROM tblPayments p WHERE p.ReservationId = res.ReservationId AND p.PaymentType IN ('DownPayment', 'CheckIn', 'FullPay')), 0.00) AS TotalPaid,
        res.GrossTotal - ISNULL((SELECT SUM(p.AmountPaid - p.ChangeAmount) FROM tblPayments p WHERE p.ReservationId = res.ReservationId AND p.PaymentType IN ('DownPayment', 'CheckIn', 'FullPay')), 0.00) AS BalanceDue,
        res.ActualCheckInDateTime
    FROM tblReservations res
    INNER JOIN tblReservationRooms rr ON rr.ReservationId = res.ReservationId
    INNER JOIN tblGuests g ON g.GuestId = res.GuestId
    WHERE rr.RoomId = @RoomId
      AND res.CheckInDate <= @StatusDate
      AND (
            (res.Status = 'Confirmed' AND res.CheckOutDate > @StatusDate)
         OR (res.Status = 'CheckedIn' AND (res.CheckOutDate > @StatusDate OR @StatusDate = @Today))
         OR (res.Status = 'CheckedOut' AND @StatusDate < @Today AND res.CheckOutDate > @StatusDate)
      )
    ORDER BY res.ReservationId DESC;
END
GO
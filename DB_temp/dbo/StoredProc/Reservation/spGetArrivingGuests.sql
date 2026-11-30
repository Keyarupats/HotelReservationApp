CREATE PROCEDURE spGetArrivingGuests
    @DateFilter NVARCHAR(10) = 'Today',
    @Keyword NVARCHAR(100) = ''
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);

    SELECT
        res.ReservationId,
        res.ReservationCode,
        (g.FirstName + ' ' + ISNULL(g.MI + '. ', '') + g.LastName) AS GuestFullName,
        (SELECT STRING_AGG(CAST(x.RoomId AS NVARCHAR(10)), ', ') FROM tblReservationRooms x WHERE x.ReservationId = res.ReservationId) AS Rooms,
        (SELECT COUNT(*) FROM tblReservationRooms x WHERE x.ReservationId = res.ReservationId) AS RoomCount,
        CAST(res.CreatedAt AS DATE) AS BookedDate,
        res.CheckInDate,
        res.CheckOutDate,
        res.Nights,
        res.Adults,
        res.Children,
        res.RollawayCount,
        res.RoomCharge,
        res.DiscountType,
        res.DiscountRate,
        res.DiscountAmount,
        g.IDType,
        g.IDNum,
        res.Status,
        res.GrossTotal,
        ISNULL((SELECT SUM(p.AmountPaid - p.ChangeAmount) FROM tblPayments p WHERE p.ReservationId = res.ReservationId AND p.PaymentType IN ('DownPayment', 'CheckIn', 'FullPay')), 0.00) AS TotalPaid,
        CASE
            WHEN res.Status = 'Cancelled' THEN 0.00
            ELSE res.GrossTotal - ISNULL((SELECT SUM(p.AmountPaid - p.ChangeAmount) FROM tblPayments p WHERE p.ReservationId = res.ReservationId AND p.PaymentType IN ('DownPayment', 'CheckIn', 'FullPay')), 0.00)
        END AS BalanceDue
    FROM tblReservations res
    INNER JOIN tblGuests g ON g.GuestId = res.GuestId
    WHERE (
            (@DateFilter = 'All')
         OR (@DateFilter = 'Today' AND res.CheckInDate = @Today)
         OR (@DateFilter = 'Past' AND res.CheckInDate < @Today)
         OR (@DateFilter = 'Future' AND res.CheckInDate > @Today)
      )
      AND (
            @Keyword = ''
         OR g.FirstName LIKE '%' + @Keyword + '%'
         OR g.LastName LIKE '%' + @Keyword + '%'
         OR (g.FirstName + ' ' + g.LastName) LIKE '%' + @Keyword + '%'
         OR g.ContactNo LIKE '%' + @Keyword + '%'
         OR g.IDNum LIKE '%' + @Keyword + '%'
         OR res.ReservationCode LIKE '%' + @Keyword + '%'
         OR res.Status LIKE '%' + @Keyword + '%'
      )
    ORDER BY res.CheckInDate ASC, res.ReservationId ASC;
END
GO
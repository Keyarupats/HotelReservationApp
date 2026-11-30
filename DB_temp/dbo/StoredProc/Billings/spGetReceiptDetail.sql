CREATE PROCEDURE spGetReceiptDetail
    @ReservationId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        res.ReservationId,
        res.ReservationCode,
        res.Status,
        GETDATE() AS DateIssued,
        (g.FirstName + ' ' + ISNULL(g.MI + '. ', '') + g.LastName) AS GuestFullName,
        g.ContactNo,
        g.Email,
        g.IDType,
        g.IDNum,
        (SELECT STRING_AGG(CAST(x.RoomId AS NVARCHAR(10)), ', ') FROM tblReservationRooms x WHERE x.ReservationId = res.ReservationId) AS RoomList,
        (SELECT SUM(x.PaxCount) FROM tblReservationRooms x WHERE x.ReservationId = res.ReservationId) AS PaxCount,
        res.Adults,
        res.Children,
        res.CheckInDate,
        res.CheckOutDate,
        res.RollawayCount,
        res.RollawayFee,
        res.Subtotal,
        res.DiscountType,
        res.DiscountRate,
        res.DiscountAmount,
        res.VatAmount,
        res.GrossTotal,
        ISNULL((SELECT SUM(p.AmountPaid - p.ChangeAmount) FROM tblPayments p WHERE p.ReservationId = res.ReservationId AND p.PaymentType = 'DownPayment'), 0.00) AS DownPaymentPaid,
        res.GrossTotal - ISNULL((SELECT SUM(p.AmountPaid - p.ChangeAmount) FROM tblPayments p WHERE p.ReservationId = res.ReservationId AND p.PaymentType IN ('DownPayment', 'CheckIn', 'FullPay')), 0.00) AS BalanceDue,
        res.ActualCheckInDateTime,
        res.ActualCheckOutDateTime,
        cp.PaymentMode AS CheckInPaymentMode,
        ISNULL(cp.AmountPaid, 0.00) AS CheckInAmountPaid,
        ISNULL(cp.ChangeAmount, 0.00) AS CheckInChange,
        cp.ReferenceNo AS CheckInReferenceNo,
        dp.PaymentMode AS DownPaymentMode,
        ISNULL(dp.AmountPaid, 0.00) AS DownPaymentTendered,
        ISNULL(dp.ChangeAmount, 0.00) AS DownPaymentChange,
        dp.ReferenceNo AS DownPaymentReferenceNo,
        co.PaymentMode AS CheckOutPaymentMode,
        ISNULL(co.AmountPaid, 0.00) AS CheckOutAmountPaid,
        ISNULL(co.ChangeAmount, 0.00) AS CheckOutChange,
        co.ReferenceNo AS CheckOutReferenceNo,
        ISNULL(ch.FoodTotal, 0.00) AS FoodTotal,
        ISNULL(ch.TowelQty, 0) AS TowelQty,
        ISNULL(ch.TowelTotal, 0.00) AS TowelTotal,
        ISNULL(ch.OverstayIntervals, 0) AS OverstayIntervals,
        ISNULL(ch.OverstayTotal, 0.00) AS OverstayTotal,
        ISNULL(ch.DamageAmount, 0.00) AS DamageTotal,
        ISNULL(ch.DamageDescription, '') AS DamageDescription,
        ISNULL(ch.AddOnsTotal, 0.00) AS AddOnsTotal,
        res.GrossTotal + ISNULL(ch.AddOnsTotal, 0.00) AS GrandTotal,
        CASE
            WHEN res.Status = 'CheckedOut' THEN 'PAID IN FULL'
            WHEN res.Status = 'CheckedIn' THEN 'PAID IN FULL - IN HOUSE'
            WHEN res.Status = 'Cancelled' THEN 'CANCELLED'
            ELSE 'DOWN PAYMENT RECEIVED'
        END AS PaymentStatus
    FROM tblReservations res
    INNER JOIN tblGuests g ON g.GuestId = res.GuestId
    LEFT JOIN tblCheckOutCharges ch ON ch.ReservationId = res.ReservationId
    OUTER APPLY (
        SELECT TOP 1 p.PaymentMode, p.AmountPaid, p.ChangeAmount, p.ReferenceNo
        FROM tblPayments p
        WHERE p.ReservationId = res.ReservationId
          AND p.PaymentType IN ('CheckIn', 'FullPay')
        ORDER BY p.PaymentId DESC
    ) cp
    OUTER APPLY (
        SELECT TOP 1 p.PaymentMode, p.AmountPaid, p.ChangeAmount, p.ReferenceNo
        FROM tblPayments p
        WHERE p.ReservationId = res.ReservationId
          AND p.PaymentType = 'DownPayment'
        ORDER BY p.PaymentId DESC
    ) dp
    OUTER APPLY (
        SELECT TOP 1 p.PaymentMode, p.AmountPaid, p.ChangeAmount, p.ReferenceNo
        FROM tblPayments p
        WHERE p.ReservationId = res.ReservationId
          AND p.PaymentType = 'CheckOut'
        ORDER BY p.PaymentId DESC
    ) co
    WHERE res.ReservationId = @ReservationId;
END
GO
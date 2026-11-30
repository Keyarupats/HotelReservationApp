CREATE PROCEDURE spCreateBooking
    @GuestId INT,
    @CheckInDate DATE,
    @CheckOutDate DATE,
    @Adults INT = 2,
    @Children INT = 0,
    @RollawayCount INT = 0,
    @RoomsCsv NVARCHAR(100),
    @PaymentMode NVARCHAR(30),
    @AmountPaid DECIMAL(10,2),
    @ReferenceNo NVARCHAR(12) = NULL,
    @DiscountType NVARCHAR(40) = 'Regular'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Today DATE = CAST(GETDATE() AS DATE);
        DECLARE @Nights INT = DATEDIFF(DAY, @CheckInDate, @CheckOutDate);
        DECLARE @Rooms TABLE (RoomId INT PRIMARY KEY, PaxCount INT NOT NULL);

        INSERT INTO @Rooms (RoomId, PaxCount)
        SELECT
            CAST(LEFT(LTRIM(RTRIM(s.value)), CHARINDEX(':', LTRIM(RTRIM(s.value))) - 1) AS INT),
            CAST(SUBSTRING(LTRIM(RTRIM(s.value)), CHARINDEX(':', LTRIM(RTRIM(s.value))) + 1, 5) AS INT)
        FROM STRING_SPLIT(@RoomsCsv, ',') s
        WHERE LTRIM(RTRIM(s.value)) <> '';

        DECLARE @RoomCount INT = (SELECT COUNT(*) FROM @Rooms);

        IF @CheckInDate < @Today
            THROW 50001, 'Check-In Date must be today or later.', 1;
        IF @Nights < 1
            THROW 50002, 'Check-Out Date must be at least 1 night after Check-In Date.', 1;
        IF @RoomCount NOT BETWEEN 1 AND 4
            THROW 50003, 'A booking must contain between 1 and 4 rooms.', 1;
        IF @Adults NOT BETWEEN 1 AND 6
            THROW 50014, 'Adults must be between 1 and 6.', 1;
        IF @Children < 0 OR @Children > CASE WHEN @Adults + 1 > 4 THEN 4 ELSE @Adults + 1 END
            THROW 50015, 'Children count exceeds the allowed limit for the selected adults.', 1;
        IF @RollawayCount < 0 OR @RollawayCount > @RoomCount
            THROW 50016, 'Rollaway bed count cannot exceed the number of booked rooms.', 1;
        IF EXISTS (SELECT 1 FROM @Rooms WHERE PaxCount NOT IN (2, 4, 6))
            THROW 50004, 'Pax count must be 2, 4 or 6.', 1;
        IF (SELECT COUNT(*) FROM @Rooms x INNER JOIN tblRooms r ON r.RoomId = x.RoomId) <> @RoomCount
            THROW 50005, 'One or more selected rooms do not exist.', 1;

        DECLARE @Dob DATE;
        SELECT @Dob = DateOfBirth FROM tblGuests WHERE GuestId = @GuestId AND IsActive = 1;
        IF @Dob IS NULL
            THROW 50006, 'Guest was not found or is offline.', 1;

        DECLARE @Age INT = DATEDIFF(YEAR, @Dob, GETDATE())
            - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, @Dob, GETDATE()), @Dob) > @Today THEN 1 ELSE 0 END;
        IF @Age < 19
            THROW 50007, 'Primary booking guest must be at least 19 years old.', 1;

        IF EXISTS (SELECT 1 FROM tblReservations WHERE GuestId = @GuestId AND Status IN ('Confirmed', 'CheckedIn'))
            THROW 50008, 'Guest already has an active reservation.', 1;

        IF EXISTS (
            SELECT 1
            FROM @Rooms x
            INNER JOIN tblRooms r ON r.RoomId = x.RoomId
            WHERE r.Status = 'Maintenance'
               OR EXISTS (
                    SELECT 1
                    FROM tblReservations res
                    INNER JOIN tblReservationRooms rr ON rr.ReservationId = res.ReservationId
                    WHERE rr.RoomId = r.RoomId
                      AND (
                            (res.Status IN ('Confirmed', 'CheckedIn') AND res.CheckInDate < @CheckOutDate AND res.CheckOutDate > @CheckInDate)
                         OR (res.Status = 'CheckedIn' AND @CheckInDate <= @Today)
                      )
               )
        )
            THROW 50009, 'One or more selected rooms are not available for the chosen dates.', 1;

        DECLARE @NightlyTotal DECIMAL(10,2);
        SELECT @NightlyTotal = SUM(CASE x.PaxCount WHEN 2 THEN rt.Rate2Pax WHEN 4 THEN rt.Rate4Pax ELSE rt.Rate6Pax END)
        FROM @Rooms x
        INNER JOIN tblRooms r ON r.RoomId = x.RoomId
        INNER JOIN tblRoomTypes rt ON rt.RoomTypeId = r.RoomTypeId;

        IF @DiscountType IS NULL OR @DiscountType NOT IN ('Regular', 'Senior Citizen / PWD')
            THROW 50017, 'Invalid discount type.', 1;

        DECLARE @RoomCharge DECIMAL(10,2) = @NightlyTotal * @Nights;
        DECLARE @RollawayFee DECIMAL(10,2) = @RollawayCount * 800.00 * @Nights;
        DECLARE @Subtotal DECIMAL(10,2) = @RoomCharge + @RollawayFee;
        DECLARE @DiscountRate DECIMAL(5,4) = CASE WHEN @DiscountType = 'Senior Citizen / PWD' THEN 0.2000 ELSE 0.0000 END;
        DECLARE @DiscountAmount DECIMAL(10,2) = ROUND(@Subtotal * @DiscountRate, 2);
        DECLARE @Vat DECIMAL(10,2) = CASE WHEN @DiscountType = 'Senior Citizen / PWD' THEN 0.00 ELSE ROUND(@Subtotal * 0.12, 2) END;
        DECLARE @Gross DECIMAL(10,2) = (@Subtotal - @DiscountAmount) + @Vat;
        DECLARE @DownPayment DECIMAL(10,2) = ROUND(@Gross * 0.50, 2);
        DECLARE @Change DECIMAL(10,2) = 0.00;

        IF @PaymentMode = 'Cash'
        BEGIN
            IF @AmountPaid < @DownPayment
                THROW 50010, 'Cash tendered must be at least the 50% down payment.', 1;
            SET @Change = @AmountPaid - @DownPayment;
            SET @ReferenceNo = NULL;
        END
        ELSE IF @PaymentMode = 'Debit/Credit/E-Wallet'
        BEGIN
            IF @ReferenceNo IS NULL OR LEN(@ReferenceNo) <> 12 OR @ReferenceNo LIKE '%[^0-9]%'
                THROW 50011, 'Reference number must be exactly 12 digits.', 1;
            SET @AmountPaid = @DownPayment;
        END
        ELSE
            THROW 50012, 'Invalid payment mode.', 1;

        INSERT INTO tblReservations (GuestId, CheckInDate, CheckOutDate, Adults, Children, RollawayCount, RoomCharge, RollawayFee, Subtotal, DiscountType, DiscountRate, DiscountAmount, VatAmount, GrossTotal, DownPayment, Status)
        VALUES (@GuestId, @CheckInDate, @CheckOutDate, @Adults, @Children, @RollawayCount, @RoomCharge, @RollawayFee, @Subtotal, @DiscountType, @DiscountRate, @DiscountAmount, @Vat, @Gross, @DownPayment, 'Confirmed');

        DECLARE @ReservationId INT = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO tblReservationRooms (ReservationId, RoomId, PaxCount, RatePerNight, OverstayRatePer30Min)
        SELECT @ReservationId, x.RoomId, x.PaxCount,
               CASE x.PaxCount WHEN 2 THEN rt.Rate2Pax WHEN 4 THEN rt.Rate4Pax ELSE rt.Rate6Pax END,
               rt.OverstayRatePer30Min
        FROM @Rooms x
        INNER JOIN tblRooms r ON r.RoomId = x.RoomId
        INNER JOIN tblRoomTypes rt ON rt.RoomTypeId = r.RoomTypeId;

        INSERT INTO tblPayments (ReservationId, PaymentType, PaymentMode, AmountDue, AmountPaid, ChangeAmount, ReferenceNo)
        VALUES (@ReservationId, 'DownPayment', @PaymentMode, @DownPayment, @AmountPaid, @Change, @ReferenceNo);

        IF @CheckInDate = @Today
        BEGIN
            UPDATE r
            SET r.Status = 'Reserved'
            FROM tblRooms r
            INNER JOIN @Rooms x ON x.RoomId = r.RoomId
            WHERE r.Status = 'Available';
        END

        COMMIT TRANSACTION;

        SELECT ReservationId, ReservationCode, GrossTotal, DownPayment
        FROM tblReservations
        WHERE ReservationId = @ReservationId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
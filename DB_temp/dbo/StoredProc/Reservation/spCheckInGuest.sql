CREATE PROCEDURE spCheckInGuest
    @ReservationId INT,
    @RollawayCount INT = NULL,
    @PaymentMode NVARCHAR(30) = NULL,
    @AmountPaid DECIMAL(10,2) = 0.00,
    @ReferenceNo NVARCHAR(12) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Today DATE = CAST(GETDATE() AS DATE);
        DECLARE @Status NVARCHAR(20);
        DECLARE @CheckInDate DATE;
        DECLARE @Nights INT;
        DECLARE @RoomCharge DECIMAL(10,2);
        DECLARE @ExistingRollaway INT;
        DECLARE @DiscountType NVARCHAR(40);
        DECLARE @DiscountRate DECIMAL(5,4);
        DECLARE @RoomCount INT = (SELECT COUNT(*) FROM tblReservationRooms WHERE ReservationId = @ReservationId);

        SELECT @Status = Status,
               @CheckInDate = CheckInDate,
               @Nights = Nights,
               @RoomCharge = RoomCharge,
               @ExistingRollaway = RollawayCount,
               @DiscountType = DiscountType,
               @DiscountRate = DiscountRate
        FROM tblReservations
        WHERE ReservationId = @ReservationId;

        IF @Status IS NULL
            THROW 50020, 'Reservation was not found.', 1;
        IF @Status <> 'Confirmed'
            THROW 50021, 'Only confirmed reservations can be checked in.', 1;
        IF @CheckInDate <> @Today
            THROW 50022, 'Only reservations arriving today can be checked in.', 1;

        DECLARE @FinalRollaway INT = ISNULL(@RollawayCount, @ExistingRollaway);
        IF @FinalRollaway < @ExistingRollaway OR @FinalRollaway > @RoomCount
            THROW 50016, 'Invalid rollaway bed count for this reservation.', 1;

        DECLARE @RollawayFee DECIMAL(10,2) = @FinalRollaway * 800.00 * @Nights;
        DECLARE @Subtotal DECIMAL(10,2) = @RoomCharge + @RollawayFee;
        DECLARE @DiscountAmount DECIMAL(10,2) = ROUND(@Subtotal * ISNULL(@DiscountRate, 0.0000), 2);
        DECLARE @Vat DECIMAL(10,2) = CASE WHEN @DiscountType = 'Senior Citizen / PWD' THEN 0.00 ELSE ROUND(@Subtotal * 0.12, 2) END;
        DECLARE @Gross DECIMAL(10,2) = (@Subtotal - @DiscountAmount) + @Vat;

        DECLARE @Paid DECIMAL(10,2) = ISNULL((SELECT SUM(AmountPaid - ChangeAmount) FROM tblPayments WHERE ReservationId = @ReservationId), 0.00);
        DECLARE @Balance DECIMAL(10,2) = @Gross - @Paid;
        DECLARE @Change DECIMAL(10,2) = 0.00;

        IF @Balance > 0
        BEGIN
            IF @PaymentMode = 'Cash'
            BEGIN
                IF @AmountPaid < @Balance
                    THROW 50010, 'Cash tendered must be at least the remaining balance.', 1;
                SET @Change = @AmountPaid - @Balance;
                SET @ReferenceNo = NULL;
            END
            ELSE IF @PaymentMode = 'Debit/Credit/E-Wallet'
            BEGIN
                IF @ReferenceNo IS NULL OR LEN(@ReferenceNo) <> 12 OR @ReferenceNo LIKE '%[^0-9]%'
                    THROW 50011, 'Reference number must be exactly 12 digits.', 1;
                SET @AmountPaid = @Balance;
            END
            ELSE
                THROW 50012, 'Invalid payment mode.', 1;

            INSERT INTO tblPayments (ReservationId, PaymentType, PaymentMode, AmountDue, AmountPaid, ChangeAmount, ReferenceNo)
            VALUES (@ReservationId, 'CheckIn', @PaymentMode, @Balance, @AmountPaid, @Change, @ReferenceNo);
        END

        UPDATE tblReservations
        SET RollawayCount = @FinalRollaway,
            RollawayFee = @RollawayFee,
            Subtotal = @Subtotal,
            DiscountAmount = @DiscountAmount,
            VatAmount = @Vat,
            GrossTotal = @Gross,
            Status = 'CheckedIn',
            ActualCheckInDateTime = GETDATE()
        WHERE ReservationId = @ReservationId;

        UPDATE r
        SET r.Status = 'Occupied'
        FROM tblRooms r
        INNER JOIN tblReservationRooms rr ON rr.RoomId = r.RoomId
        WHERE rr.ReservationId = @ReservationId;

        COMMIT TRANSACTION;
        SELECT 1 AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
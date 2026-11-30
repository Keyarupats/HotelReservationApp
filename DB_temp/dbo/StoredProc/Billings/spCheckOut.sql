CREATE PROCEDURE spCheckOut
    @ReservationId INT,
    @FoodItemsCsv NVARCHAR(500) = NULL,
    @TowelQty INT = 0,
    @OverstayIntervals INT = 0,
    @DamageDescription NVARCHAR(255) = NULL,
    @DamageAmount DECIMAL(10,2) = 0.00,
    @PaymentMode NVARCHAR(30) = NULL,
    @AmountPaid DECIMAL(10,2) = 0.00,
    @ReferenceNo NVARCHAR(12) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Status NVARCHAR(20);
        SELECT @Status = Status FROM tblReservations WHERE ReservationId = @ReservationId;

        IF @Status IS NULL
            THROW 50030, 'Reservation was not found.', 1;
        IF @Status <> 'CheckedIn'
            THROW 50031, 'Only checked-in reservations can be checked out.', 1;
        IF @TowelQty < 0 OR @OverstayIntervals < 0 OR @DamageAmount < 0
            THROW 50032, 'Add-on quantities and amounts cannot be negative.', 1;

        IF @FoodItemsCsv IS NOT NULL AND LTRIM(RTRIM(@FoodItemsCsv)) <> ''
        BEGIN
            DECLARE @Food TABLE (MenuItemId INT NOT NULL, Quantity INT NOT NULL);

            INSERT INTO @Food (MenuItemId, Quantity)
            SELECT
                CAST(LEFT(LTRIM(RTRIM(s.value)), CHARINDEX(':', LTRIM(RTRIM(s.value))) - 1) AS INT),
                CAST(SUBSTRING(LTRIM(RTRIM(s.value)), CHARINDEX(':', LTRIM(RTRIM(s.value))) + 1, 10) AS INT)
            FROM STRING_SPLIT(@FoodItemsCsv, ',') s
            WHERE LTRIM(RTRIM(s.value)) <> '';

            IF EXISTS (SELECT 1 FROM @Food WHERE Quantity < 1)
                THROW 50033, 'Food item quantity must be at least 1.', 1;

            INSERT INTO tblReservationAddOns (ReservationId, MenuItemId, Quantity, UnitPrice)
            SELECT @ReservationId, f.MenuItemId, f.Quantity, m.UnitPrice
            FROM @Food f
            INNER JOIN tblMenuItems m ON m.MenuItemId = f.MenuItemId;
        END

        DECLARE @FoodTotal DECIMAL(10,2) = ISNULL((SELECT SUM(SubTotal) FROM tblReservationAddOns WHERE ReservationId = @ReservationId), 0.00);
        DECLARE @TowelTotal DECIMAL(10,2) = @TowelQty * 200.00;
        DECLARE @OverstayRate DECIMAL(10,2) = ISNULL((SELECT SUM(OverstayRatePer30Min) FROM tblReservationRooms WHERE ReservationId = @ReservationId), 0.00);
        DECLARE @OverstayTotal DECIMAL(10,2) = @OverstayIntervals * @OverstayRate;
        DECLARE @AddOnsTotal DECIMAL(10,2) = @FoodTotal + @TowelTotal + @OverstayTotal + @DamageAmount;
        DECLARE @Change DECIMAL(10,2) = 0.00;

        IF @AddOnsTotal > 0
        BEGIN
            IF @PaymentMode = 'Cash'
            BEGIN
                IF @AmountPaid < @AddOnsTotal
                    THROW 50010, 'Cash tendered must be at least the add-ons total.', 1;
                SET @Change = @AmountPaid - @AddOnsTotal;
                SET @ReferenceNo = NULL;
            END
            ELSE IF @PaymentMode = 'Debit/Credit/E-Wallet'
            BEGIN
                IF @ReferenceNo IS NULL OR LEN(@ReferenceNo) <> 12 OR @ReferenceNo LIKE '%[^0-9]%'
                    THROW 50011, 'Reference number must be exactly 12 digits.', 1;
                SET @AmountPaid = @AddOnsTotal;
            END
            ELSE
                THROW 50012, 'Invalid payment mode.', 1;

            INSERT INTO tblPayments (ReservationId, PaymentType, PaymentMode, AmountDue, AmountPaid, ChangeAmount, ReferenceNo)
            VALUES (@ReservationId, 'CheckOut', @PaymentMode, @AddOnsTotal, @AmountPaid, @Change, @ReferenceNo);
        END

        INSERT INTO tblCheckOutCharges (ReservationId, FoodTotal, TowelQty, TowelTotal, OverstayIntervals, OverstayTotal, DamageDescription, DamageAmount, AddOnsTotal)
        VALUES (@ReservationId, @FoodTotal, @TowelQty, @TowelTotal, @OverstayIntervals, @OverstayTotal, @DamageDescription, @DamageAmount, @AddOnsTotal);

        UPDATE tblReservations
        SET Status = 'CheckedOut',
            ActualCheckOutDateTime = GETDATE()
        WHERE ReservationId = @ReservationId;

        UPDATE r
        SET r.Status = 'Cleaning'
        FROM tblRooms r
        INNER JOIN tblReservationRooms rr ON rr.RoomId = r.RoomId
        WHERE rr.ReservationId = @ReservationId;

        COMMIT TRANSACTION;
        SELECT @AddOnsTotal AS AddOnsTotal;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
CREATE PROCEDURE spCancelReservation
    @ReservationId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Status NVARCHAR(20);
        SELECT @Status = Status FROM tblReservations WHERE ReservationId = @ReservationId;

        IF @Status IS NULL
            THROW 50020, 'Reservation was not found.', 1;
        IF @Status <> 'Confirmed'
            THROW 50023, 'Only confirmed reservations can be cancelled.', 1;

        UPDATE tblReservations
        SET Status = 'Cancelled'
        WHERE ReservationId = @ReservationId;

        UPDATE r
        SET r.Status = 'Available'
        FROM tblRooms r
        INNER JOIN tblReservationRooms rr ON rr.RoomId = r.RoomId
        WHERE rr.ReservationId = @ReservationId
          AND r.Status = 'Reserved';

        COMMIT TRANSACTION;
        SELECT 1 AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
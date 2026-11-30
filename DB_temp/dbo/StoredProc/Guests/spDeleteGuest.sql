CREATE PROCEDURE spDeleteGuest
    @GuestId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM tblReservations
        WHERE GuestId = @GuestId
          AND Status IN ('Confirmed', 'CheckedIn')
    )
    BEGIN
        SELECT -1 AS Result;
        RETURN;
    END

    UPDATE tblGuests
    SET IsActive = 0
    WHERE GuestId = @GuestId;

    SELECT @@ROWCOUNT AS Result;
END
GO
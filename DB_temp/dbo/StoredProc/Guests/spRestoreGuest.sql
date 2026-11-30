CREATE PROCEDURE spRestoreGuest
    @GuestId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE tblGuests
    SET IsActive = 1
    WHERE GuestId = @GuestId;

    SELECT @@ROWCOUNT AS Result;
END
GO
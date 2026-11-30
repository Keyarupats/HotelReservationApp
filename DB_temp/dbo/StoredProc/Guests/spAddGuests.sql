CREATE PROCEDURE spAddGuests
    @ContactNo NVARCHAR(20),
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @MI NVARCHAR(5) = NULL,
    @DateOfBirth DATE,
    @Address NVARCHAR(255) = NULL,
    @Email NVARCHAR(100),
    @IDType NVARCHAR(50),
    @IDNum NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Age INT = DATEDIFF(YEAR, @DateOfBirth, GETDATE())
        - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, @DateOfBirth, GETDATE()), @DateOfBirth) > CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END;

    IF @Age < 19
    BEGIN
        SELECT -2 AS NewGuestId;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM tblGuests WHERE ContactNo = @ContactNo)
    BEGIN
        SELECT -1 AS NewGuestId;
        RETURN;
    END

    INSERT INTO tblGuests (ContactNo, FirstName, LastName, MI, DateOfBirth, Address, Email, IDType, IDNum)
    VALUES (@ContactNo, @FirstName, @LastName, @MI, @DateOfBirth, @Address, @Email, @IDType, @IDNum);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewGuestId;
END
GO
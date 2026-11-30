CREATE PROCEDURE spGetGuests
    @IncludeInactive BIT = 0,
    @StatusFilter NVARCHAR(20) = 'ALL'
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH GuestView AS (
        SELECT
            g.GuestId,
            g.GuestCode,
            g.ContactNo,
            g.FirstName,
            g.LastName,
            g.MI,
            (g.FirstName + ' ' + ISNULL(g.MI + '. ', '') + g.LastName) AS FullName,
            g.DateOfBirth,
            DATEDIFF(YEAR, g.DateOfBirth, GETDATE())
                - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, g.DateOfBirth, GETDATE()), g.DateOfBirth) > CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END AS Age,
            g.Address,
            g.Email,
            g.IDType,
            g.IDNum,
            g.IsActive,
            CASE
                WHEN g.IsActive = 0 THEN 'Offline'
                WHEN EXISTS (SELECT 1 FROM tblReservations res WHERE res.GuestId = g.GuestId AND res.Status = 'CheckedIn') THEN 'Checked-In'
                WHEN EXISTS (SELECT 1 FROM tblReservations res WHERE res.GuestId = g.GuestId AND res.Status = 'Confirmed') THEN 'Booked'
                ELSE 'Active'
            END AS GuestStatus,
            g.CreatedAt
        FROM tblGuests g
        WHERE (@IncludeInactive = 1 OR g.IsActive = 1)
    )
    SELECT *
    FROM GuestView
    WHERE (@StatusFilter = 'ALL' OR GuestStatus = @StatusFilter)
    ORDER BY GuestId DESC;
END
GO
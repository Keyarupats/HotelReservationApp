CREATE PROCEDURE spValidateUserCredentials
    @Username NVARCHAR(50),
    @Password NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        UserId,
        UserCode,
        Username,
        Role,
        IsActive
    FROM tblUsers
    WHERE Username = @Username
      AND Password COLLATE Latin1_General_CS_AS = @Password
      AND IsActive = 1;
END
GO
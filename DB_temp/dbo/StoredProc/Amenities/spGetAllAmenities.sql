CREATE PROCEDURE spGetAllAmenities
    @TierId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT AmenityId, Name, TierId
    FROM dbo.tblAmenities
    WHERE @TierId IS NULL OR TierId = @TierId
    ORDER BY AmenityId;
END
GO
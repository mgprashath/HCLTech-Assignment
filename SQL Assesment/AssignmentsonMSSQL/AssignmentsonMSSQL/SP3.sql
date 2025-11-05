USE BookStore;
GO

CREATE OR ALTER FUNCTION dbo.GetBookAge
(
    @PublishDate DATE
)
RETURNS INT
AS
BEGIN
    DECLARE @Years INT;

    SET @Years = DATEDIFF(YEAR, @PublishDate, GETDATE());

    RETURN @Years;
END;
GO
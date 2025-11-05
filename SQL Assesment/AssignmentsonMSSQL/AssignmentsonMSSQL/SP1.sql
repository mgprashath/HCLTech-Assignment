USE BookStore;
GO

CREATE OR ALTER PROCEDURE dbo.GetBooksByAuthor
    @AuthorName VARCHAR(100)  
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NamePattern VARCHAR(102) = '%' + LTRIM(RTRIM(@AuthorName)) + '%';

    SELECT
        b.BookId,
        b.ISBN,
        b.Title,
        b.PublicationYear,
        b.Price,
        b.StockQuantity,
        p.PublisherID,
        p.Name AS PublisherName,
        a.AuthorID,
        a.FirstName,
        a.LastName
    FROM dbo.Books     AS b
    INNER JOIN dbo.Authors   AS a ON b.AuthorID   = a.AuthorID
    LEFT  JOIN dbo.Publisher  AS p ON b.PublisherID = p.PublisherID
    WHERE
        CONCAT(a.FirstName, ' ', a.LastName) LIKE @NamePattern
        OR a.FirstName LIKE @NamePattern
        OR a.LastName  LIKE @NamePattern
    ORDER BY a.LastName, a.FirstName, b.Title;
END
GO
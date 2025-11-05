USE BookStore;
GO

CREATE OR ALTER PROCEDURE dbo.GetPublisherReport
    @PublisherName VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        p.PublisherID,
        p.Name AS PublisherName,
        p.City,
        p.Country
    FROM dbo.Publisher AS p
    WHERE p.Name = @PublisherName;

    SELECT 
        p.Name AS PublisherName,
        COUNT(b.BookID) AS NumberOfBooksPublished
    FROM dbo.Publisher AS p
    LEFT JOIN dbo.Books AS b 
        ON p.PublisherID = b.PublisherID
    WHERE p.Name = @PublisherName
    GROUP BY p.Name;

    SELECT 
        p.Name AS PublisherName,
        SUM(o.Quantity * b.Price) AS TotalRevenue
    FROM dbo.Publisher AS p
    INNER JOIN dbo.Books AS b 
        ON p.PublisherID = b.PublisherID
    INNER JOIN dbo.Orders AS o 
        ON b.BookID = o.BookID
    WHERE p.Name = @PublisherName
    GROUP BY p.Name;
END;
GO

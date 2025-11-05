USE BookStore;
GO

CREATE OR ALTER FUNCTION dbo.GetTopSellingBooks
(
    @StartDate DATE,
    @EndDate   DATE
)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        b.Title AS BookName,
        SUM(o.Quantity * b.Price) AS TotalSales,
        RANK() OVER (ORDER BY SUM(o.Quantity * b.Price) DESC) AS SalesRank
    FROM dbo.Orders AS o
    INNER JOIN dbo.Books AS b 
        ON o.BookID = b.BookID
    WHERE o.OrderDate BETWEEN @StartDate AND @EndDate
    GROUP BY b.Title
);
GO
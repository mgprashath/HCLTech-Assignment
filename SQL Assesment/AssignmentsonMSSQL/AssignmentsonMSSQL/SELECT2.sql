SELECT TOP 5
    b.Title AS BookTitle,
    a.FirstName + ' ' + a.LastName AS AuthorName,
    SUM(o.Quantity * b.Price) AS TotalSalesAmount
FROM dbo.Orders AS o
INNER JOIN dbo.Books AS b 
    ON o.BookID = b.BookID
INNER JOIN dbo.Authors AS a 
    ON b.AuthorID = a.AuthorID
GROUP BY b.Title, a.FirstName, a.LastName
ORDER BY SUM(o.Quantity * b.Price) DESC;
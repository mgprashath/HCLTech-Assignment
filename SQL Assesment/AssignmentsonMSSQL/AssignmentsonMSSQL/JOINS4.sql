SELECT 
    c.CustomerID,
    c.CustomerName,
    COUNT(DISTINCT b.PublisherID) AS DistinctPublisherCount
FROM dbo.Orders     AS o
JOIN dbo.Customers  AS c ON c.CustomerID  = o.CustomerID
JOIN dbo.Books      AS b ON b.BookID      = o.BookID
JOIN dbo.Publisher  AS p ON p.PublisherID = b.PublisherID
GROUP BY c.CustomerID, c.CustomerName
HAVING COUNT(DISTINCT b.PublisherID) > 1
ORDER BY DistinctPublisherCount DESC, c.CustomerName;
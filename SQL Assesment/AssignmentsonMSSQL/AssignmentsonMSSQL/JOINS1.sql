SELECT 
    o.OrderID,
    c.CustomerName,
    b.Title AS BookTitle,
    o.OrderDate,
    o.Quantity,
    o.TotalAmount
FROM dbo.Orders AS o
INNER JOIN dbo.Customers AS c 
    ON o.CustomerID = c.CustomerID
INNER JOIN dbo.Books AS b 
    ON o.BookID = b.BookID
ORDER BY o.OrderDate DESC;
SELECT 
    c.CustomerName,
    c.Email,
    ISNULL(
        CONVERT(VARCHAR(20), MAX(o.OrderDate), 120),
        'No Purchase Yet'
    ) AS LastPurchaseDate
FROM dbo.Customers AS c
LEFT JOIN dbo.Orders AS o 
    ON c.CustomerID = o.CustomerID
GROUP BY c.CustomerName, c.Email
ORDER BY c.CustomerName;
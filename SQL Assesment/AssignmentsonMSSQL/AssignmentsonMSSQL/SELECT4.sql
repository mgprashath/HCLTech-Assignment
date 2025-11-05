SELECT 
    p.Name AS PublisherName,
    COUNT(b.BookID) AS NumberOfBooksPublished,
    AVG(b.Price) AS AverageBookPrice
FROM dbo.Publisher AS p
LEFT JOIN dbo.Books AS b 
    ON p.PublisherID = b.PublisherID
GROUP BY p.Name
ORDER BY p.Name;
SELECT 
    b.Title AS BookTitle,
    p.Name AS PublisherName,
    b.Price,
    b.PublicationYear
FROM dbo.Books AS b
LEFT JOIN dbo.Publisher AS p 
    ON b.PublisherID = p.PublisherID
ORDER BY p.Name, b.Title;
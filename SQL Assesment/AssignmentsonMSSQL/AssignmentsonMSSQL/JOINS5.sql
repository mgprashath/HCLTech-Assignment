SELECT 
    a.FirstName + ' ' + a.LastName AS AuthorName,
    p.Name AS PublisherName,
    p.City AS City
FROM dbo.Authors AS a
FULL OUTER JOIN dbo.Publisher AS p
    ON 1 = 0;  
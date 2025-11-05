SELECT 
    a.AuthorID,
    a.FirstName + ' ' + a.LastName AS AuthorName,
    ISNULL(b.Title, 'No Books Found') AS BookTitle
FROM dbo.Authors AS a
LEFT JOIN dbo.Books AS b 
    ON a.AuthorID = b.AuthorID
ORDER BY a.LastName, a.FirstName;
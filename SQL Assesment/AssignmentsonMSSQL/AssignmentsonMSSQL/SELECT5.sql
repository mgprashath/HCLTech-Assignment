SELECT 
    a.AuthorID,
    a.FirstName,
    a.LastName,
    a.BirthYear
FROM dbo.Authors AS a
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Books AS b
    WHERE b.AuthorID = a.AuthorID
      AND b.PublicationYear >= YEAR(GETDATE()) - 1
);
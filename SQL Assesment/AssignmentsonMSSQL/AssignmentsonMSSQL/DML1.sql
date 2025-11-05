INSERT INTO Publisher (Name, City, Country)
VALUES
('Pearson Education', 'Boston', 'USA'), -- Row 1
('No Starch Press', 'San Francisco', 'USA'); -- Row 2
GO

INSERT INTO Authors (FirstName, LastName, BirthYear)
VALUES
('Bjarne', 'Stroustrup', 1950), -- Row 1
('Eric', 'Matthes', 1980); -- Row 2
GO

INSERT INTO Books (
    ISBN, 
    Title, 
    PublicationYear, 
    Price, 
    StockQuantity, 
    PublisherID, 
    AuthorID
)
VALUES
(
    '978-0321765723', -- Row 1
    'The C++ Programming Language',
    2013,
    59.99,
    15,
    1, 
    1  
),
(
    '978-1593275846', -- Row 2
    'Python Crash Course',
    2019,
    29.95,
    45,
    2, 
    2  
),
(
    '978-0735666359', -- Row 3
    'Code Complete: Second Edition',
    2004,
    45.50,
    10,
    1, 
    2  
);
GO
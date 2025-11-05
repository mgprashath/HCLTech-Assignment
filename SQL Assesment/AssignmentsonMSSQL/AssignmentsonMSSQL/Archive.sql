-- Archive to a table (ArchivedBooks)
SELECT * INTO ArchivedBooks FROM Books
WHERE StockQuantity = 0;

-- Delete all with quantity 0
DELETE FROM Books
WHERE StockQuantity = 0;
GO
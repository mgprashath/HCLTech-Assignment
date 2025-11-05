EXEC sp_rename 'Books.BookTitle', 'Title', 'COLUMN';

ALTER TABLE Books
ALTER COLUMN Price DECIMAL(8, 2) NOT NULL;
GO
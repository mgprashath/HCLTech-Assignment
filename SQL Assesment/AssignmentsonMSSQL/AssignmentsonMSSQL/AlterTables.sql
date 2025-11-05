USE BookStore
--Ensures data integrity, Helps to eliminate necessity for the application layer to 
--explicitly provide a value
ALTER TABLE Books
ADD StockQuantity INT NOT NULL
CONSTRAINT DF_Books_StockQuantity DEFAULT 0
GO



ALTER TABLE Books
ALTER COLUMN ISBN VARCHAR(17) NOT NULL;
GO
-- Annual Price Revision for Gunasena (PublisherID = 1)
UPDATE Books
SET Price = Price * 1.10 
WHERE PublisherID = 1;
GO
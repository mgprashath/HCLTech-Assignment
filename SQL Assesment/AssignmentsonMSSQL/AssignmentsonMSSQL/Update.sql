-- Annual Price Revision for Gunasena (PublisherID = 1)
UPDATE Books
SET Price = Price * 1.10 
WHERE PublisherID = 1;
GO

-- update on Customer data to assign a LoyaltyLevel based on total purchases

UPDATE Customers
SET LoyaltyLevel = 
    CASE 
        WHEN TotalPurchases >= 10000 THEN 'Platinum'
        WHEN TotalPurchases >= 5000  THEN 'Gold'
        WHEN TotalPurchases >= 1000  THEN 'Silver'
        ELSE 'Bronze'
    END;
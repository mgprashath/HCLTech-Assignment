
ALTER TABLE dbo.Customers ADD Email VARCHAR(100) NULL;
ALTER TABLE dbo.Orders ADD Quantity INT NOT NULL DEFAULT(1),
                        TotalAmount DECIMAL(12,2) NOT NULL DEFAULT(0);

INSERT INTO [BookStore].[dbo].[Customers] 
    ([CustomerID], [CustomerName], [TotalPurchases], [LoyaltyLevel], [Email])
VALUES
    (1, 'Alice',   12000.00, 'Platinum', 'alice@example.com'),
    (2, 'Bob',      7500.00, 'Gold',     'bob@example.com'),
    (3, 'Charlie',  2500.00, 'Silver',   'charlie@example.com'),
    (4, 'David',     500.00, 'Bronze',   'david@example.com');

INSERT INTO dbo.Orders (CustomerID, BookID, Quantity, TotalAmount, OrderDate)
VALUES
(1, 3, 3, 45.00, DATEADD(DAY, -25, GETDATE())),  
(1, 4, 2, 30.00, DATEADD(DAY, -10, GETDATE())),  
(1, 5, 4, 80.00, DATEADD(DAY, -3,  GETDATE())),  

(2, 4, 2, 40.00, DATEADD(DAY, -15, GETDATE())),  
(2, 3, 1, 20.00, DATEADD(DAY, -5,  GETDATE())),  

(3, 5, 3, 60.00, DATEADD(DAY, -20, GETDATE())),  
(3, 4, 3, 75.00, DATEADD(DAY, -8,  GETDATE())),  

(4, 3, 1, 15.00, DATEADD(DAY, -22, GETDATE())),  
(4, 5, 1, 12.00, DATEADD(DAY, -2,  GETDATE()));  


SELECT
    c.CustomerName AS Name,
    c.Email,
    SUM(o.TotalAmount) AS TotalAmountSpent,
    SUM(o.Quantity)   AS TotalBooksPurchased
FROM dbo.Customers AS c
JOIN dbo.Orders    AS o ON o.CustomerID = c.CustomerID
WHERE o.OrderDate >= DATEADD(MONTH, -1, CAST(GETDATE() AS date))
GROUP BY c.CustomerName, c.Email
HAVING SUM(o.Quantity) > 5;

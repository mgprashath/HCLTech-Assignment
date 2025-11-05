--  Customer table
CREATE TABLE Customers (
    CustomerID INT PRIMARY KEY,
    CustomerName VARCHAR(50),
    TotalPurchases DECIMAL(10,2),
    LoyaltyLevel VARCHAR(20)
);

INSERT INTO Customers (CustomerID, CustomerName, TotalPurchases)
VALUES 
(1, 'Alice', 12000.00),
(2, 'Bob', 7500.00),
(3, 'Charlie', 2500.00),
(4, 'David', 500.00);

-- Bulk update using CASE expression
UPDATE Customers
SET LoyaltyLevel = 
    CASE 
        WHEN TotalPurchases >= 10000 THEN 'Platinum'
        WHEN TotalPurchases >= 5000  THEN 'Gold'
        WHEN TotalPurchases >= 1000  THEN 'Silver'
        ELSE 'Bronze'
    END;

SELECT * FROM Customers;
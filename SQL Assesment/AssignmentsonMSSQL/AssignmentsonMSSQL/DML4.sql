-- Creating order table for transaction demo

CREATE TABLE Orders (
        OrderID INT IDENTITY(1,1) PRIMARY KEY,
        CustomerID INT,
        OrderDate DATETIME
    );
GO


DECLARE @BookID INT = 1;
DECLARE @QuantityOrdered INT = 1;
DECLARE @CustomerID INT = 101;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Try to reduce the stock first
    UPDATE Books
    SET StockQuantity = StockQuantity - @QuantityOrdered
    WHERE BookID = @BookID
      AND StockQuantity >= @QuantityOrdered;

    -- Check if the update worked
    IF @@ROWCOUNT = 0
        THROW 50000, 'Stock update failed (insufficient stock or invalid BookID).', 1;

    -- If stock updated, create the order
    INSERT INTO Orders (CustomerID, OrderDate)
    VALUES (@CustomerID, GETDATE());

    COMMIT TRANSACTION;

    PRINT 'SUCCESS: Order placed and stock updated.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;  -- Roll back transaction
    PRINT 'FAILURE: Transaction rolled back.';
    PRINT ERROR_MESSAGE();
END CATCH;
GO

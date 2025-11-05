USE BookStore;
GO

CREATE OR ALTER PROCEDURE dbo.UpdateBookStock
    @OrderID INT
AS
BEGIN
    DECLARE @BookID INT, @Qty INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @BookID = BookID, @Qty = Quantity
        FROM dbo.Orders
        WHERE OrderID = @OrderID;

        IF @BookID IS NULL
        BEGIN
            RAISERROR('Order not found.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        UPDATE dbo.Books
        SET StockQuantity = StockQuantity - @Qty
        WHERE BookID = @BookID;

        COMMIT TRANSACTION;

        PRINT 'Book stock updated successfully.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        PRINT 'Error updating book stock: ' + ERROR_MESSAGE();
    END CATCH
END;
GO

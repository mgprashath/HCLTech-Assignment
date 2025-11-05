CREATE TRIGGER tr_Books_Update ON Books
AFTER UPDATE
AS
BEGIN
	INSERT INTO AuditLog(TableName ,OperationType ,RecordID ,ModifiedBy ,ModifiedDate ,Details )
	SELECT	'Books', 
			'UPDATE', 
			i.BookID, 
			SUSER_SNAME(), 
			GETDATE(), 
			'Book updated. Check log for specific changes'
	FROM inserted i INNER JOIN Deleted d ON i.BookId =d.BookId; 
END;
GO

CREATE TRIGGER tr_Books_Delete
ON Books
AFTER DELETE
AS
BEGIN
    INSERT INTO AuditLog (TableName, OperationType, RecordID, ModifiedBy, ModifiedDate, Details)
    SELECT 
        'Books',
        'DELETE',
        d.BookID,
        SUSER_SNAME(),
        GETDATE(),
        'Book deleted.'
    FROM 
        Deleted d;
END;
GO

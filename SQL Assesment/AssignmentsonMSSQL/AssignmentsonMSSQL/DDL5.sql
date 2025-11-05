-- Design a script to delete the Publishers table only if no foreign key relationships exist, 
-- and ensure the action is logged in an admin table. 

SET NOCOUNT ON;
DECLARE @TableName SYSNAME = 'Publisher';
-- Variable to hold the count of foreign keys referencing the Publishers table
DECLARE @FKCount INT;
-- Variable to hold the operation message
DECLARE @Message VARCHAR(MAX);
-- Variable to hold the operation status
DECLARE @Status VARCHAR(20);

BEGIN TRY
    BEGIN TRANSACTION;


    SELECT @FKCount = COUNT(*)
    FROM sys.foreign_keys
    WHERE referenced_object_id = OBJECT_ID(@TableName);

    IF @FKCount = 0
    BEGIN
        SET @Message = 'Table [' + @TableName + '] successfully dropped. No referencing foreign keys found.';
        SET @Status = 'SUCCESS';
        
        EXEC('DROP TABLE ' + @TableName);
    END
    ELSE
    BEGIN
        SET @Message = 'Table [' + @TableName + '] SKIPPED. Cannot drop table because it is referenced by ' + CAST(@FKCount AS VARCHAR(10)) + ' foreign key(s).';
        SET @Status = 'SKIPPED';
    END

    INSERT INTO AdminLog (ActionDate, ActionUser, ActionType, TargetObject, Status, Message)
    VALUES (GETDATE(), SUSER_SNAME(), 'DROP TABLE', @TableName, @Status, @Message);

    COMMIT TRANSACTION;

    SELECT @Message AS [ScriptResult];
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    INSERT INTO AdminLog (ActionDate, ActionUser, ActionType, TargetObject, Status, Message)
    VALUES (GETDATE(), SUSER_SNAME(), 'DROP TABLE', @TableName, 'FAILED', ERROR_MESSAGE());

    PRINT 'Error: ' + ERROR_MESSAGE();

    THROW;
END CATCH
GO
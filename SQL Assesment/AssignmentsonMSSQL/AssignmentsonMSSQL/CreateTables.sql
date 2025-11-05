


-- Creating Admin Log table for Publisher delete

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AdminLog]') AND type in (N'U'))
BEGIN
    CREATE TABLE AdminLog (
        LogID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ActionDate DATETIME NOT NULL,
        ActionUser VARCHAR(128) NOT NULL,
        ActionType VARCHAR(50) NOT NULL,
        TargetObject VARCHAR(128) NOT NULL,
        Status VARCHAR(20) NOT NULL, 
        Message VARCHAR(MAX) NULL
    );
END
GO

-- Creating order table for transaction demo

CREATE TABLE Orders (
        OrderID INT IDENTITY(1,1) PRIMARY KEY,
        CustomerID INT,
        OrderDate DATETIME
    );
GO
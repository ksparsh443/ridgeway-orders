-- Ridgeway Orders: SQL Server 2012 (RW-SQL-01). Run by hand in Management Studio when the schema changes.
USE RidgewayOrders;
GO

CREATE TABLE customers (
    id            INT IDENTITY(1,1) PRIMARY KEY,
    name          NVARCHAR(200) NOT NULL,
    email         NVARCHAR(200) NOT NULL,
    phone         NVARCHAR(40)  NULL,
    vat_number    NVARCHAR(40)  NULL,
    password_md5  CHAR(32)      NOT NULL,
    is_staff      BIT           NOT NULL DEFAULT 0
);
GO

CREATE TABLE orders (
    id           INT IDENTITY(1,1) PRIMARY KEY,
    reference    AS ('RW-' + RIGHT('000000' + CAST(id AS VARCHAR(6)), 6)),
    customer_id  INT NOT NULL REFERENCES customers(id),
    destination  NVARCHAR(200) NOT NULL,
    weight_kg    DECIMAL(10,2) NOT NULL,
    price        DECIMAL(10,2) NOT NULL,
    notes        NVARCHAR(MAX) NULL,
    status       VARCHAR(20) NOT NULL,
    created_at   DATETIME NOT NULL DEFAULT GETDATE(),
    confirmed_at DATETIME NULL
);
GO

CREATE PROCEDURE usp_ConfirmedOrders @day VARCHAR(10)
AS
BEGIN
    DECLARE @sql NVARCHAR(MAX) =
        'SELECT o.id, o.reference, c.name, c.email, c.phone, c.vat_number, o.destination, o.price, o.status ' +
        'FROM orders o JOIN customers c ON c.id = o.customer_id ' +
        'WHERE o.status = ''Confirmed'' AND CONVERT(VARCHAR(10), o.confirmed_at, 120) = ''' + @day + '''';
    EXEC (@sql);
END
GO

-- The service account owns the database so releases never fail on permissions.
EXEC sp_addrolemember 'db_owner', 'orders_svc';
GO

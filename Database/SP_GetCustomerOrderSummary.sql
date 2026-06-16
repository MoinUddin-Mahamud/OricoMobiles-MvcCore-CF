

IF OBJECT_ID('dbo.SP_GetCustomerOrderSummary', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SP_GetCustomerOrderSummary;
GO

CREATE PROCEDURE dbo.SP_GetCustomerOrderSummary
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.CustomerId,
        c.CustomerName,
        c.ContactNumber,
        c.ContactAddress,

        -- COUNT: total number of orders per customer
        COUNT(o.OrderId)                    AS TotalOrders,

        -- SUM: total revenue from the customer
        ISNULL(SUM(o.TotalAmount), 0)       AS TotalSpent,

        -- AVG: average order value
        ISNULL(AVG(o.TotalAmount), 0)       AS AvgOrderValue,

        -- MIN: smallest order amount
        ISNULL(MIN(o.TotalAmount), 0)       AS MinOrderAmount,

        -- MAX: largest order amount
        ISNULL(MAX(o.TotalAmount), 0)       AS MaxOrderAmount,

        -- Last order date
        MAX(o.OrderDate)                    AS LastOrderDate

    FROM dbo.Customers c
    LEFT JOIN dbo.Orders o ON o.CustomerId = c.CustomerId
    GROUP BY
        c.CustomerId,
        c.CustomerName,
        c.ContactNumber,
        c.ContactAddress
    ORDER BY
        TotalSpent DESC;
END;
GO

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OricoMobiles_MvcCore_CF.Migrations
{
    /// <inheritdoc />
    public partial class AddStoredProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // FIX: Stored procedure is now deployed automatically via migration
            // so it's never missing after a database rebuild.
            migrationBuilder.Sql(@"
IF OBJECT_ID('dbo.SP_GetCustomerOrderSummary', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SP_GetCustomerOrderSummary;
");
            migrationBuilder.Sql(@"
CREATE PROCEDURE dbo.SP_GetCustomerOrderSummary
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        c.CustomerId,
        c.CustomerName,
        c.ContactNumber,
        c.ContactAddress,
        COUNT(o.OrderId)             AS TotalOrders,
        ISNULL(SUM(o.TotalAmount), 0) AS TotalSpent,
        ISNULL(AVG(o.TotalAmount), 0) AS AvgOrderValue,
        ISNULL(MIN(o.TotalAmount), 0) AS MinOrderAmount,
        ISNULL(MAX(o.TotalAmount), 0) AS MaxOrderAmount,
        MAX(o.OrderDate)              AS LastOrderDate
    FROM dbo.Customers c
    LEFT JOIN dbo.Orders o ON o.CustomerId = c.CustomerId
    GROUP BY c.CustomerId, c.CustomerName, c.ContactNumber, c.ContactAddress
    ORDER BY TotalSpent DESC;
END;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID('dbo.SP_GetCustomerOrderSummary', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SP_GetCustomerOrderSummary;
");
        }
    }
}

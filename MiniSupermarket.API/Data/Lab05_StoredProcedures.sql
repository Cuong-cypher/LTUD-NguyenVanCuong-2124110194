-- =========================================================================
-- Ho ten sinh vien: Nguyen Van Cuong
-- Ma sinh vien: 2124110194
-- Mo ta: Cac Stored Procedure phuc vu bao cao doanh thu Buoi 5 (Tiet 3)
-- Database: NguyenVanCuong-MiniSupermarketDb
-- =========================================================================

-- 1. Thong ke tong hop doanh thu theo thu ngan
CREATE OR ALTER PROCEDURE sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- 2. Bao cao doanh thu theo khoang ngay (co tham so)
CREATE OR ALTER PROCEDURE sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    WHERE CreatedDate >= @FromDate AND CreatedDate <= @ToDate
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- 3. Top 5 san pham ban chay nhat
CREATE OR ALTER PROCEDURE sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 5
        p.ProductId,
        p.ProductName,
        SUM(od.Quantity) AS TotalSold,
        SUM(od.LineTotal) AS TotalRevenue
    FROM OrderDetails od
    INNER JOIN Products p ON od.ProductId = p.ProductId
    GROUP BY p.ProductId, p.ProductName
    ORDER BY TotalSold DESC;
END
GO

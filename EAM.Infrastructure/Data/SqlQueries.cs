namespace EAM.Infrastructure.Data;

public static class SqlQueries
{
    public static class Assets
    {
        public const string GetAll = @"
            SELECT a.*, c.*
            FROM T_Assets a
            LEFT JOIN M_Categories c ON a.CategoryId = c.Id
            ORDER BY a.Name";

        public const string GetById = @"
            SELECT a.*, c.*
            FROM T_Assets a
            LEFT JOIN M_Categories c ON a.CategoryId = c.Id
            WHERE a.Id = @Id";

        public const string Create = @"
            INSERT INTO T_Assets (CategoryId, AssetCode, Name, SerialNumber, PurchaseDate, PurchasePrice, Location, Status, QRCodeUrl, NextMaintenance, CreatedAt)
            VALUES (@CategoryId, @AssetCode, @Name, @SerialNumber, @PurchaseDate, @PurchasePrice, @Location, @Status, @QRCodeUrl, @NextMaintenance, @CreatedAt)
            RETURNING Id";

        public const string Update = @"
            UPDATE T_Assets SET
                CategoryId = @CategoryId, AssetCode = @AssetCode, Name = @Name,
                SerialNumber = @SerialNumber, PurchaseDate = @PurchaseDate,
                PurchasePrice = @PurchasePrice, Location = @Location,
                Status = @Status, QRCodeUrl = @QRCodeUrl,
                NextMaintenance = @NextMaintenance, UpdatedAt = @UpdatedAt
            WHERE Id = @Id";

        public const string Delete = "DELETE FROM T_Assets WHERE Id = @Id";

        public const string GetDueMaintenance = @"
            SELECT a.*, c.*
            FROM T_Assets a
            LEFT JOIN M_Categories c ON a.CategoryId = c.Id
            WHERE a.NextMaintenance <= @Today
              AND a.Status != 'Disposed'
            ORDER BY a.NextMaintenance";

        public const string GetByStatus = @"
            SELECT a.*, c.*
            FROM T_Assets a
            LEFT JOIN M_Categories c ON a.CategoryId = c.Id
            WHERE a.Status = @Status
            ORDER BY a.Name";
    }

    public static class Categories
    {
        public const string GetAll = "SELECT * FROM M_Categories ORDER BY CategoryName";
        public const string GetById = "SELECT * FROM M_Categories WHERE Id = @Id";
        public const string Create = "INSERT INTO M_Categories (CategoryName, UsefulLifeYears, ResidualValuePercent) VALUES (@CategoryName, @UsefulLifeYears, @ResidualValuePercent) RETURNING Id";
        public const string Update = "UPDATE M_Categories SET CategoryName = @CategoryName, UsefulLifeYears = @UsefulLifeYears, ResidualValuePercent = @ResidualValuePercent WHERE Id = @Id";
        public const string Delete = "DELETE FROM M_Categories WHERE Id = @Id";
    }

    public static class Maintenance
    {
        public const string GetByAssetId = "SELECT * FROM T_Maintenance WHERE AssetId = @AssetId ORDER BY ServiceDate DESC";
        public const string Create = "INSERT INTO T_Maintenance (AssetId, ServiceDate, Description, Cost, PerformedBy, NextServiceDate) VALUES (@AssetId, @ServiceDate, @Description, @Cost, @PerformedBy, @NextServiceDate) RETURNING Id";
        public const string GetUpcoming = @"
            SELECT m.*, a.Name AS AssetName, a.AssetCode
            FROM T_Maintenance m
            JOIN T_Assets a ON m.AssetId = a.Id
            WHERE m.NextServiceDate <= @UntilDate
            ORDER BY m.NextServiceDate";
    }

    public static class Dashboard
    {
        public const string AssetCountByStatus = @"
            SELECT Status, COUNT(*) AS Count
            FROM T_Assets
            GROUP BY Status";

        public const string TotalValue = @"SELECT COALESCE(SUM(PurchasePrice), 0) FROM T_Assets WHERE Status != 'Disposed'";
    }
}

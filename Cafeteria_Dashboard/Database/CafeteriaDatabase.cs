using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace Cafeteria_Dashboard.Database;

public sealed record FoodRecord(
    int FoodId,
    string Name,
    decimal Price,
    string Category,
    string Description,
    string ImagePath);

public sealed record FavoriteRecord(
    int FoodId,
    string Name,
    decimal Price,
    string Category,
    string Description,
    string ImagePath);

public sealed record CartItemRecord(FoodRecord Food, int Quantity);

public sealed record FoodReviewRecord(
    string CustomerName,
    string Comment,
    DateTime CreatedAt,
    int? CustomerId = null,
    string? ReviewId = null);

public static class CafeteriaDatabase
{
    private const string DatabaseName = "Cafeteria_SDB";
    private static string? serverName;

    private static string ServerName => serverName
        ?? throw new InvalidOperationException("The SQL Server instance has not been resolved.");

    private static string MasterConnectionString => BuildConnectionString(ServerName, "master");

    private static string ConnectionString => BuildConnectionString(ServerName, DatabaseName);

    public static void Initialize()
    {
        serverName = ResolveServerName();
        CreateDatabaseIfNeeded();
        CreateTablesIfNeeded();
        SeedCategoriesAndFoods();
    }

    public static int GetOrCreateCustomer(string customerName)
    {
        const string sql = """
            INSERT INTO Customers (CustomerName)
            SELECT @CustomerName
            WHERE NOT EXISTS (SELECT 1 FROM Customers WHERE CustomerName = @CustomerName);
            SELECT CustomerId FROM Customers WHERE CustomerName = @CustomerName;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100).Value = customerName.Trim();
        return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    public static List<FoodRecord> GetFoods(string? category = null, string? searchText = null)
    {
        const string sql = """
            SELECT f.FoodId, f.Name, f.Price, c.Name, f.Description, f.ImagePath
            FROM Foods AS f
            INNER JOIN Categories AS c ON c.CategoryId = f.CategoryId
            WHERE f.IsActive = 1
              AND (@Category IS NULL OR c.Name = @Category)
              AND (@SearchText IS NULL OR f.Name LIKE @SearchPattern OR c.Name LIKE @SearchPattern)
            ORDER BY f.Name;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value = (object?)category ?? DBNull.Value;
        command.Parameters.Add("@SearchText", SqlDbType.NVarChar, 200).Value = (object?)searchText ?? DBNull.Value;
        command.Parameters.Add("@SearchPattern", SqlDbType.NVarChar, 202).Value = $"%{searchText}%";
        return ReadFoods(command);
    }

    public static List<FoodRecord> GetRecentlyPurchasedFoods(int customerId, int count)
    {
        const string sql = """
            SELECT TOP (@Count) f.FoodId, f.Name, f.Price, c.Name, f.Description, f.ImagePath
            FROM OrderItems AS oi
            INNER JOIN Orders AS o ON o.OrderId = oi.OrderId
            INNER JOIN Foods AS f ON f.FoodId = oi.FoodId
            INNER JOIN Categories AS c ON c.CategoryId = f.CategoryId
            WHERE o.CustomerId = @CustomerId AND f.IsActive = 1
            GROUP BY f.FoodId, f.Name, f.Price, c.Name, f.Description, f.ImagePath
            ORDER BY MAX(o.OrderDate) DESC;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
        command.Parameters.Add("@Count", SqlDbType.Int).Value = count;
        return ReadFoods(command);
    }

    public static List<FoodRecord> GetRecentlyAddedFoods(int count)
    {
        const string sql = """
            SELECT TOP (@Count) f.FoodId, f.Name, f.Price, c.Name, f.Description, f.ImagePath
            FROM Foods AS f
            INNER JOIN Categories AS c ON c.CategoryId = f.CategoryId
            WHERE f.IsActive = 1
            ORDER BY f.FoodId DESC;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Count", SqlDbType.Int).Value = count;
        return ReadFoods(command);
    }

    public static List<FoodRecord> GetRandomFoods(string? category, int count)
    {
        const string sql = """
            SELECT TOP (@Count) f.FoodId, f.Name, f.Price, c.Name, f.Description, f.ImagePath
            FROM Foods AS f
            INNER JOIN Categories AS c ON c.CategoryId = f.CategoryId
            WHERE f.IsActive = 1
              AND (@Category IS NULL OR c.FolderName = @Category)
            ORDER BY NEWID();
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Count", SqlDbType.Int).Value = count;
        command.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value = (object?)category ?? DBNull.Value;
        return ReadFoods(command);
    }

    public static List<FavoriteRecord> GetFavorites(int customerId)
    {
        const string sql = """
            SELECT f.FoodId, f.Name, f.Price, c.Name, f.Description, f.ImagePath
            FROM Favorites AS fav
            INNER JOIN Foods AS f ON f.FoodId = fav.FoodId
            INNER JOIN Categories AS c ON c.CategoryId = f.CategoryId
            WHERE fav.CustomerId = @CustomerId AND f.IsActive = 1
            ORDER BY fav.CreatedAt DESC;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;

        var favorites = new List<FavoriteRecord>();
        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            favorites.Add(new FavoriteRecord(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetDecimal(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetString(5)));
        }

        return favorites;
    }

    public static List<CartItemRecord> GetCart(int customerId)
    {
        const string sql = """
            SELECT f.FoodId, f.Name, f.Price, c.Name, f.Description, f.ImagePath, cart.Quantity
            FROM CartItems AS cart
            INNER JOIN Foods AS f ON f.FoodId = cart.FoodId
            INNER JOIN Categories AS c ON c.CategoryId = f.CategoryId
            WHERE cart.CustomerId = @CustomerId AND f.IsActive = 1
            ORDER BY f.Name;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;

        var cartItems = new List<CartItemRecord>();
        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            cartItems.Add(new CartItemRecord(
                new FoodRecord(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetDecimal(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetString(5)),
                reader.GetInt32(6)));
        }

        return cartItems;
    }

    public static void AddCartItem(int customerId, int foodId)
    {
        using SqlConnection connection = OpenConnection();
        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            const string updateSql = """
                UPDATE cart WITH (UPDLOCK, HOLDLOCK)
                SET Quantity = cart.Quantity + 1,
                    Food_Name = f.Name,
                    CustomerName = c.CustomerName
                FROM CartItems AS cart
                INNER JOIN Foods AS f ON f.FoodId = cart.FoodId
                INNER JOIN Customers AS c ON c.CustomerId = cart.CustomerId
                WHERE cart.CustomerId = @CustomerId AND cart.FoodId = @FoodId;
                """;
            using SqlCommand updateCommand = new(updateSql, connection, transaction);
            updateCommand.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
            updateCommand.Parameters.Add("@FoodId", SqlDbType.Int).Value = foodId;

            if (updateCommand.ExecuteNonQuery() == 0)
            {
                const string insertSql = """
                    INSERT INTO CartItems (CustomerId, FoodId, Quantity, Food_Name, CustomerName)
                    SELECT @CustomerId, f.FoodId, 1, f.Name, c.CustomerName
                    FROM Foods AS f
                    INNER JOIN Customers AS c ON c.CustomerId = @CustomerId
                    WHERE f.FoodId = @FoodId AND f.IsActive = 1;
                    """;
                using SqlCommand insertCommand = new(insertSql, connection, transaction);
                insertCommand.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                insertCommand.Parameters.Add("@FoodId", SqlDbType.Int).Value = foodId;
                if (insertCommand.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException("The selected customer or food item could not be found.");
                }
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public static void SetCartItemQuantity(int customerId, int foodId, int quantity)
    {
        if (quantity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Cart quantity must be at least one.");
        }

        const string sql = """
            UPDATE CartItems
            SET Quantity = @Quantity
            WHERE CustomerId = @CustomerId AND FoodId = @FoodId;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
        command.Parameters.Add("@FoodId", SqlDbType.Int).Value = foodId;
        command.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
        if (command.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException("The selected cart item could not be found.");
        }
    }

    public static void ClearCart(int customerId)
    {
        const string sql = "DELETE FROM CartItems WHERE CustomerId = @CustomerId;";
        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
        command.ExecuteNonQuery();
    }

    public static void AddFavorite(int customerId, int foodId)
    {
        const string sql = """
            INSERT INTO Favorites (CustomerId, FoodId, Food_Name, CustomerName)
            SELECT @CustomerId, f.FoodId, f.Name, c.CustomerName
            FROM Foods AS f
            INNER JOIN Customers AS c ON c.CustomerId = @CustomerId
            WHERE f.FoodId = @FoodId
              AND NOT EXISTS
            (
                SELECT 1 FROM Favorites WHERE CustomerId = @CustomerId AND FoodId = @FoodId
            );
            """;
        ExecuteFavoriteCommand(sql, customerId, foodId);
    }

    public static bool IsFavorite(int customerId, int foodId)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM Favorites
            WHERE CustomerId = @CustomerId AND FoodId = @FoodId;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
        command.Parameters.Add("@FoodId", SqlDbType.Int).Value = foodId;
        return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
    }

    public static List<FoodReviewRecord> GetFoodReviews(int foodId)
    {
        const string sql = """
            SELECT c.CustomerName, r.Comment, r.CreatedAt
            FROM FoodReviews AS r
            INNER JOIN Customers AS c ON c.CustomerId = r.CustomerId
            WHERE r.FoodId = @FoodId
            ORDER BY r.CreatedAt DESC;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@FoodId", SqlDbType.Int).Value = foodId;

        var reviews = new List<FoodReviewRecord>();
        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            reviews.Add(new FoodReviewRecord(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetDateTime(2)));
        }

        return reviews;
    }

    public static void AddFoodReview(int customerId, int foodId, string comment)
    {
        const string sql = """
            INSERT INTO FoodReviews (CustomerId, FoodId, Comment)
            VALUES (@CustomerId, @FoodId, @Comment);
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
        command.Parameters.Add("@FoodId", SqlDbType.Int).Value = foodId;
        command.Parameters.Add("@Comment", SqlDbType.NVarChar, 1000).Value = comment.Trim();
        command.ExecuteNonQuery();
    }

    public static int CreateOrder(
        int customerId,
        IReadOnlyList<(int FoodId, int Quantity, decimal UnitPrice)> items)
    {
        if (items.Count == 0)
        {
            throw new ArgumentException("An order must contain at least one item.", nameof(items));
        }

        using SqlConnection connection = OpenConnection();
        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            const string orderSql = """
                INSERT INTO Orders (CustomerId, CustomerName, TotalAmount)
                SELECT @CustomerId, CustomerName, @TotalAmount
                FROM Customers
                WHERE CustomerId = @CustomerId;
                SELECT CONVERT(int, SCOPE_IDENTITY());
                """;

            decimal total = items.Sum(item => item.UnitPrice * item.Quantity);
            using SqlCommand orderCommand = new(orderSql, connection, transaction);
            orderCommand.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
            orderCommand.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = total;
            orderCommand.Parameters["@TotalAmount"].Precision = 12;
            orderCommand.Parameters["@TotalAmount"].Scale = 2;

            object? orderResult = orderCommand.ExecuteScalar();
            if (orderResult is null || orderResult == DBNull.Value)
            {
                throw new InvalidOperationException("The selected customer could not be found.");
            }

            int orderId = Convert.ToInt32(orderResult, CultureInfo.InvariantCulture);
            const string itemSql = """
                INSERT INTO OrderItems (OrderId, FoodId, Quantity, UnitPrice)
                VALUES (@OrderId, @FoodId, @Quantity, @UnitPrice);
                """;

            foreach ((int foodId, int quantity, decimal unitPrice) in items)
            {
                using SqlCommand itemCommand = new(itemSql, connection, transaction);
                itemCommand.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                itemCommand.Parameters.Add("@FoodId", SqlDbType.Int).Value = foodId;
                itemCommand.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                itemCommand.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = unitPrice;
                itemCommand.Parameters["@UnitPrice"].Precision = 10;
                itemCommand.Parameters["@UnitPrice"].Scale = 2;
                itemCommand.ExecuteNonQuery();
            }

            using SqlCommand clearCartCommand = new(
                "DELETE FROM CartItems WHERE CustomerId = @CustomerId;",
                connection,
                transaction);
            clearCartCommand.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
            clearCartCommand.ExecuteNonQuery();

            transaction.Commit();
            return orderId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public static void RemoveFavorite(int customerId, int foodId)
    {
        const string sql = "DELETE FROM Favorites WHERE CustomerId = @CustomerId AND FoodId = @FoodId;";
        ExecuteFavoriteCommand(sql, customerId, foodId);
    }

    private static void CreateDatabaseIfNeeded()
    {
        using SqlConnection connection = new(MasterConnectionString);
        connection.Open();
        using SqlCommand command = new(
            $"IF DB_ID(N'{DatabaseName}') IS NULL CREATE DATABASE [{DatabaseName}];",
            connection);
        command.ExecuteNonQuery();
    }

    private static string ResolveServerName()
    {
        var candidates = new[]
        {
            Environment.GetEnvironmentVariable("CAFETERIA_SQL_SERVER"),
            $"{Environment.MachineName}\\SQLEXPRESS",
            @".\SQLEXPRESS",
            @"localhost\SQLEXPRESS",
            @"(localdb)\MSSQLLocalDB",
            "localhost"
        }
        .Where(candidate => !string.IsNullOrWhiteSpace(candidate))
        .Select(candidate => candidate!.Trim())
        .Distinct(StringComparer.OrdinalIgnoreCase);

        var failures = new List<string>();
        foreach (string candidate in candidates)
        {
            try
            {
                using SqlConnection connection = new(BuildConnectionString(candidate, "master"));
                connection.Open();
                return candidate;
            }
            catch (Exception exception) when (exception is SqlException or InvalidOperationException)
            {
                failures.Add($"{candidate}: {exception.Message}");
            }
        }

        throw new InvalidOperationException(
            "No local SQL Server instance could be reached. Install SQL Server Express or LocalDB, or set the CAFETERIA_SQL_SERVER environment variable.\n\n" +
            string.Join("\n", failures));
    }

    private static string BuildConnectionString(string server, string database)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = server,
            InitialCatalog = database,
            IntegratedSecurity = true,
            TrustServerCertificate = true,
            Encrypt = false,
            ConnectTimeout = 3
        };

        return builder.ConnectionString;
    }

    private static void CreateTablesIfNeeded()
    {
        const string sql = """
            IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL AND OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL
                EXEC sp_rename N'dbo.Users', N'Customers';

            IF COL_LENGTH(N'dbo.Customers', N'UserId') IS NOT NULL
                EXEC sp_rename N'dbo.Customers.UserId', N'CustomerId', N'COLUMN';
            IF COL_LENGTH(N'dbo.Customers', N'Username') IS NOT NULL
                EXEC sp_rename N'dbo.Customers.Username', N'CustomerName', N'COLUMN';
            IF COL_LENGTH(N'dbo.Orders', N'UserId') IS NOT NULL
                EXEC sp_rename N'dbo.Orders.UserId', N'CustomerId', N'COLUMN';
            IF COL_LENGTH(N'dbo.Orders', N'Username') IS NOT NULL
                EXEC sp_rename N'dbo.Orders.Username', N'CustomerName', N'COLUMN';
            IF COL_LENGTH(N'dbo.Favorites', N'UserId') IS NOT NULL
                EXEC sp_rename N'dbo.Favorites.UserId', N'CustomerId', N'COLUMN';
            IF COL_LENGTH(N'dbo.Favorites', N'Username') IS NOT NULL
                EXEC sp_rename N'dbo.Favorites.Username', N'CustomerName', N'COLUMN';
            IF COL_LENGTH(N'dbo.CartItems', N'UserId') IS NOT NULL
                EXEC sp_rename N'dbo.CartItems.UserId', N'CustomerId', N'COLUMN';
            IF COL_LENGTH(N'dbo.CartItems', N'Username') IS NOT NULL
                EXEC sp_rename N'dbo.CartItems.Username', N'CustomerName', N'COLUMN';

            IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Customers
                (
                    CustomerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
                    CustomerName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Customers_CustomerName UNIQUE,
                    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Customers_CreatedAt DEFAULT SYSUTCDATETIME()
                );
            END;

            IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Categories
                (
                    CategoryId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
                    Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE,
                    FolderName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categories_FolderName UNIQUE
                );
            END;

            IF OBJECT_ID(N'dbo.Foods', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Foods
                (
                    FoodId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Foods PRIMARY KEY,
                    CategoryId INT NOT NULL CONSTRAINT FK_Foods_Categories REFERENCES dbo.Categories(CategoryId),
                    Name NVARCHAR(200) NOT NULL,
                    Price DECIMAL(10,2) NOT NULL CONSTRAINT DF_Foods_Price DEFAULT 0,
                    Description NVARCHAR(1000) NOT NULL CONSTRAINT DF_Foods_Description DEFAULT N'',
                    ImagePath NVARCHAR(500) NOT NULL CONSTRAINT UQ_Foods_ImagePath UNIQUE,
                    IsActive BIT NOT NULL CONSTRAINT DF_Foods_IsActive DEFAULT 1
                );
            END;

            IF OBJECT_ID(N'dbo.Favorites', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Favorites
                (
                    CustomerId INT NOT NULL CONSTRAINT FK_Favorites_Customers REFERENCES dbo.Customers(CustomerId),
                    FoodId INT NOT NULL CONSTRAINT FK_Favorites_Foods REFERENCES dbo.Foods(FoodId),
                    Food_Name NVARCHAR(200) NOT NULL,
                    CustomerName NVARCHAR(100) NOT NULL,
                    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Favorites_CreatedAt DEFAULT SYSUTCDATETIME(),
                    CONSTRAINT PK_Favorites PRIMARY KEY (CustomerId, FoodId)
                );
            END;

            IF OBJECT_ID(N'dbo.FoodReviews', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.FoodReviews
                (
                    ReviewId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FoodReviews PRIMARY KEY,
                    CustomerId INT NOT NULL CONSTRAINT FK_FoodReviews_Customers REFERENCES dbo.Customers(CustomerId),
                    FoodId INT NOT NULL CONSTRAINT FK_FoodReviews_Foods REFERENCES dbo.Foods(FoodId),
                    Comment NVARCHAR(1000) NOT NULL,
                    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_FoodReviews_CreatedAt DEFAULT SYSUTCDATETIME()
                );
            END;

            IF OBJECT_ID(N'dbo.CartItems', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.CartItems
                (
                    CustomerId INT NOT NULL CONSTRAINT FK_CartItems_Customers REFERENCES dbo.Customers(CustomerId),
                    FoodId INT NOT NULL CONSTRAINT FK_CartItems_Foods REFERENCES dbo.Foods(FoodId),
                    Quantity INT NOT NULL CONSTRAINT CK_CartItems_Quantity_Positive CHECK (Quantity > 0),
                    Food_Name NVARCHAR(200) NOT NULL,
                    CustomerName NVARCHAR(100) NOT NULL,
                    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_CartItems_CreatedAt DEFAULT SYSUTCDATETIME(),
                    CONSTRAINT PK_CartItems PRIMARY KEY (CustomerId, FoodId)
                );
            END;

            IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Orders
                (
                    OrderId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
                    CustomerId INT NOT NULL CONSTRAINT FK_Orders_Customers REFERENCES dbo.Customers(CustomerId),
                    CustomerName NVARCHAR(100) NOT NULL,
                    OrderDate DATETIME2 NOT NULL CONSTRAINT DF_Orders_OrderDate DEFAULT SYSUTCDATETIME(),
                    TotalAmount DECIMAL(12,2) NOT NULL,
                    Status NVARCHAR(30) NOT NULL CONSTRAINT DF_Orders_Status DEFAULT N'Placed'
                );
            END;

            IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.OrderItems
                (
                    OrderItemId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
                    OrderId INT NOT NULL CONSTRAINT FK_OrderItems_Orders REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE,
                    FoodId INT NOT NULL CONSTRAINT FK_OrderItems_Foods REFERENCES dbo.Foods(FoodId),
                    Quantity INT NOT NULL CONSTRAINT CK_OrderItems_Quantity_Positive CHECK (Quantity > 0),
                    UnitPrice DECIMAL(10,2) NOT NULL
                );
            END;

            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.ExecuteNonQuery();

        ExecuteSchemaCommand(connection, """
            IF COL_LENGTH(N'dbo.CartItems', N'Food_Name') IS NULL
                ALTER TABLE dbo.CartItems ADD Food_Name NVARCHAR(200) NULL;
            """);

        ExecuteSchemaCommand(connection, """
            UPDATE cart
            SET Food_Name = food.Name
            FROM dbo.CartItems AS cart
            INNER JOIN dbo.Foods AS food ON food.FoodId = cart.FoodId
            WHERE cart.Food_Name IS NULL;
            """);

        ExecuteSchemaCommand(connection, """
            IF EXISTS
            (
                SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'dbo.CartItems')
                  AND name = N'Food_Name' AND is_nullable = 1
            )
                ALTER TABLE dbo.CartItems ALTER COLUMN Food_Name NVARCHAR(200) NOT NULL;
            """);

        ExecuteSchemaCommand(connection, """
            IF COL_LENGTH(N'dbo.CartItems', N'CustomerName') IS NULL
                ALTER TABLE dbo.CartItems ADD CustomerName NVARCHAR(100) NULL;
            """);

        ExecuteSchemaCommand(connection, """
            UPDATE cart
            SET CustomerName = customers.CustomerName
            FROM dbo.CartItems AS cart
            INNER JOIN dbo.Customers AS customers ON customers.CustomerId = cart.CustomerId
            WHERE cart.CustomerName IS NULL;
            """);

        ExecuteSchemaCommand(connection, """
            IF EXISTS
            (
                SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'dbo.CartItems')
                  AND name = N'CustomerName' AND is_nullable = 1
            )
                ALTER TABLE dbo.CartItems ALTER COLUMN CustomerName NVARCHAR(100) NOT NULL;
            """);

        ExecuteSchemaCommand(connection, """
            IF OBJECT_ID(N'dbo.MyCart', N'U') IS NOT NULL
            BEGIN
                EXEC(N'
                    INSERT INTO dbo.CartItems (CustomerId, FoodId, Quantity, Food_Name, CustomerName, CreatedAt)
                    SELECT oldCart.CustomerId, oldCart.FoodId, oldCart.Quantity, food.Name, customers.CustomerName, oldCart.CreatedAt
                    FROM dbo.MyCart AS oldCart
                    INNER JOIN dbo.Foods AS food ON food.FoodId = oldCart.FoodId
                    INNER JOIN dbo.Customers AS customers ON customers.CustomerId = oldCart.CustomerId
                    WHERE NOT EXISTS
                    (
                        SELECT 1 FROM dbo.CartItems AS newCart
                        WHERE newCart.CustomerId = oldCart.CustomerId AND newCart.FoodId = oldCart.FoodId
                    );');
            END;
            """);

        // SQL Server compiles a batch before executing ALTER TABLE. Keep each
        // migration step in its own command so the newly added column is
        // visible when the backfill statement is compiled. This also repairs
        // databases left between any of the migration steps.
        ExecuteSchemaCommand(connection, """
            IF COL_LENGTH(N'dbo.Favorites', N'Food_Name') IS NULL
                ALTER TABLE dbo.Favorites ADD Food_Name NVARCHAR(200) NULL;
            """);

        ExecuteSchemaCommand(connection, """
            UPDATE fav
            SET Food_Name = f.Name
            FROM dbo.Favorites AS fav
            INNER JOIN dbo.Foods AS f ON f.FoodId = fav.FoodId
            WHERE fav.Food_Name IS NULL;
            """);

        ExecuteSchemaCommand(connection, """
            IF EXISTS
            (
                SELECT 1
                FROM sys.columns
                WHERE object_id = OBJECT_ID(N'dbo.Favorites')
                  AND name = N'Food_Name'
                  AND is_nullable = 1
            )
                ALTER TABLE dbo.Favorites ALTER COLUMN Food_Name NVARCHAR(200) NOT NULL;
            """);

        ExecuteSchemaCommand(connection, """
            IF COL_LENGTH(N'dbo.Favorites', N'CustomerName') IS NULL
                ALTER TABLE dbo.Favorites ADD CustomerName NVARCHAR(100) NULL;
            """);

        ExecuteSchemaCommand(connection, """
            UPDATE fav
            SET CustomerName = c.CustomerName
            FROM dbo.Favorites AS fav
            INNER JOIN dbo.Customers AS c ON c.CustomerId = fav.CustomerId
            WHERE fav.CustomerName IS NULL;
            """);

        ExecuteSchemaCommand(connection, """
            IF EXISTS
            (
                SELECT 1
                FROM sys.columns
                WHERE object_id = OBJECT_ID(N'dbo.Favorites')
                  AND name = N'CustomerName'
                  AND is_nullable = 1
            )
                ALTER TABLE dbo.Favorites ALTER COLUMN CustomerName NVARCHAR(100) NOT NULL;
            """);
    }

    private static void ExecuteSchemaCommand(SqlConnection connection, string sql)
    {
        using SqlCommand command = new(sql, connection);
        command.ExecuteNonQuery();
    }

    private static void SeedCategoriesAndFoods()
    {
        var categories = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["breakfast"] = "Breakfast",
            ["lunch foods"] = "Lunch",
            ["dinner foods"] = "Dinner",
            ["snacks and appetizers"] = "Snacks & Appetizers",
            ["dessert"] = "Desserts",
            ["beverages"] = "Beverages"
        };

        using SqlConnection connection = OpenConnection();
        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            foreach ((string folderName, string categoryName) in categories)
            {
                using SqlCommand command = new(
                    "INSERT INTO Categories (Name, FolderName) SELECT @Name, @FolderName WHERE NOT EXISTS (SELECT 1 FROM Categories WHERE FolderName = @FolderName);",
                    connection,
                    transaction);
                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = categoryName;
                command.Parameters.Add("@FolderName", SqlDbType.NVarChar, 100).Value = folderName;
                command.ExecuteNonQuery();
            }

            string imagesDirectory = Path.Combine(AppContext.BaseDirectory, "images");
            if (Directory.Exists(imagesDirectory))
            {
                foreach ((string folderName, string categoryName) in categories)
                {
                    string categoryDirectory = Path.Combine(imagesDirectory, folderName);
                    if (!Directory.Exists(categoryDirectory))
                    {
                        continue;
                    }

                    foreach (string imagePath in Directory.EnumerateFiles(categoryDirectory, "*.jpg"))
                    {
                        string relativeImagePath = Path.GetRelativePath(AppContext.BaseDirectory, imagePath).Replace('\\', '/');
                        string foodName = ToFoodName(Path.GetFileNameWithoutExtension(imagePath));
                        decimal price = GetFoodPrice(foodName);
                        string description = Cafeteria_Dashboard.DinnerSuggestionForm.GetFoodDescription(foodName);

                        using SqlCommand command = new(
                            """
                            INSERT INTO Foods (CategoryId, Name, Price, Description, ImagePath)
                            SELECT c.CategoryId, @Name, @Price, @Description, @ImagePath
                            FROM Categories AS c
                            WHERE c.FolderName = @FolderName
                              AND NOT EXISTS (SELECT 1 FROM Foods WHERE ImagePath = @ImagePath);

                            UPDATE Foods
                            SET Price = @Price,
                                Description = @Description
                            WHERE ImagePath = @ImagePath;
                            """,
                            connection,
                            transaction);
                        command.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = foodName;
                        command.Parameters.Add("@Price", SqlDbType.Decimal).Value = price;
                        command.Parameters["@Price"].Precision = 10;
                        command.Parameters["@Price"].Scale = 2;
                        command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = description;
                        command.Parameters.Add("@ImagePath", SqlDbType.NVarChar, 500).Value = relativeImagePath;
                        command.Parameters.Add("@FolderName", SqlDbType.NVarChar, 100).Value = folderName;
                        command.ExecuteNonQuery();
                    }
                }
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static List<FoodRecord> ReadFoods(SqlCommand command)
    {
        var foods = new List<FoodRecord>();
        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            foods.Add(new FoodRecord(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetDecimal(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetString(5)));
        }

        return foods;
    }

    private static void ExecuteFavoriteCommand(string sql, int customerId, int foodId)
    {
        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
        command.Parameters.Add("@FoodId", SqlDbType.Int).Value = foodId;
        command.ExecuteNonQuery();
    }

    private static SqlConnection OpenConnection()
    {
        var connection = new SqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    private static string ToFoodName(string fileName)
    {
        string name = fileName.Replace('_', ' ').Trim().ToLowerInvariant();
        return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(name);
    }

    private static decimal GetFoodPrice(string foodName) => foodName.ToLowerInvariant() switch
    {
        "waffles" => 55m,
        "pancakes" => 20m,
        "scrambled eggs" or "scarambled eggs" => 50m,
        "bacon and eggs" => 80m,
        "sausage" => 50m,
        "french toast" => 80m,
        "hash browns" => 100m,
        "breakfast sandwich" => 50m,
        "bagels" => 60m,
        "oatmeal" => 55m,
        "cheeseburger" => 30m,
        "fried chicken" => 79m,
        "grilled cheese sandwich" or "chicken sandwich" => 55m,
        "hotdogs" => 30m,
        "spaghetti" or "macaroni and cheese" => 70m,
        "chicken nuggets" => 80m,
        "meatloaf" => 100m,
        "fish and chips" => 90m,
        "grilled steak" => 250m,
        "roasted chicken" or "baked lasagna" or "baked salmon" or "chicken alfredo" => 140m,
        "roast beef" => 180m,
        "bbq ribs" => 200m,
        "pork chops" => 130m,
        "mashed potatoes" or "grilled vegetables" => 100m,
        "french fries" or "nachos" or "popcorn chicken" or "pretzels" => 50m,
        "corn dogs" => 30m,
        "chicken wings" or "mozzarella sticks" or "potato chips" => 100m,
        "onion rings" => 60m,
        "chocolate cake" => 100m,
        "brownies" => 50m,
        "apple pie" => 60m,
        "donuts" or "cookies" => 30m,
        "pudding" or "ice cream" => 20m,
        "coffee" or "milk" or "hot chocolate" or "iced tea" => 30m,
        "lemonade" => 20m,
        "coca cola" => 40m,
        "bottled water" => 12m,
        _ => 100m
    };
}

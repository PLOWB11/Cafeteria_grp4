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

    public static int GetOrCreateUser(string username)
    {
        const string sql = """
            INSERT INTO Users (Username)
            SELECT @Username
            WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = @Username);
            SELECT UserId FROM Users WHERE Username = @Username;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = username.Trim();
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

    public static List<FavoriteRecord> GetFavorites(int userId)
    {
        const string sql = """
            SELECT f.FoodId, f.Name, f.Price, c.Name, f.Description, f.ImagePath
            FROM Favorites AS fav
            INNER JOIN Foods AS f ON f.FoodId = fav.FoodId
            INNER JOIN Categories AS c ON c.CategoryId = f.CategoryId
            WHERE fav.UserId = @UserId AND f.IsActive = 1
            ORDER BY fav.CreatedAt DESC;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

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

    public static List<CartItemRecord> GetCart(int userId)
    {
        const string sql = """
            SELECT f.FoodId, f.Name, f.Price, c.Name, f.Description, f.ImagePath, cart.Quantity
            FROM CartItems AS cart
            INNER JOIN Foods AS f ON f.FoodId = cart.FoodId
            INNER JOIN Categories AS c ON c.CategoryId = f.CategoryId
            WHERE cart.UserId = @UserId AND f.IsActive = 1
            ORDER BY f.Name;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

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

    public static void AddCartItem(int userId, int foodId)
    {
        using SqlConnection connection = OpenConnection();
        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            const string updateSql = """
                UPDATE cart WITH (UPDLOCK, HOLDLOCK)
                SET Quantity = cart.Quantity + 1,
                    Food_Name = f.Name,
                    Username = u.Username
                FROM CartItems AS cart
                INNER JOIN Foods AS f ON f.FoodId = cart.FoodId
                INNER JOIN Users AS u ON u.UserId = cart.UserId
                WHERE cart.UserId = @UserId AND cart.FoodId = @FoodId;
                """;
            using SqlCommand updateCommand = new(updateSql, connection, transaction);
            updateCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
            updateCommand.Parameters.Add("@FoodId", SqlDbType.Int).Value = foodId;

            if (updateCommand.ExecuteNonQuery() == 0)
            {
                const string insertSql = """
                    INSERT INTO CartItems (UserId, FoodId, Quantity, Food_Name, Username)
                    SELECT @UserId, f.FoodId, 1, f.Name, u.Username
                    FROM Foods AS f
                    INNER JOIN Users AS u ON u.UserId = @UserId
                    WHERE f.FoodId = @FoodId AND f.IsActive = 1;
                    """;
                using SqlCommand insertCommand = new(insertSql, connection, transaction);
                insertCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                insertCommand.Parameters.Add("@FoodId", SqlDbType.Int).Value = foodId;
                if (insertCommand.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException("The selected user or food item could not be found.");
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

    public static void SetCartItemQuantity(int userId, int foodId, int quantity)
    {
        if (quantity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Cart quantity must be at least one.");
        }

        const string sql = """
            UPDATE CartItems
            SET Quantity = @Quantity
            WHERE UserId = @UserId AND FoodId = @FoodId;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
        command.Parameters.Add("@FoodId", SqlDbType.Int).Value = foodId;
        command.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
        if (command.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException("The selected cart item could not be found.");
        }
    }

    public static void ClearCart(int userId)
    {
        const string sql = "DELETE FROM CartItems WHERE UserId = @UserId;";
        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
        command.ExecuteNonQuery();
    }

    public static void AddFavorite(int userId, int foodId)
    {
        const string sql = """
            INSERT INTO Favorites (UserId, FoodId, Food_Name, Username)
            SELECT @UserId, f.FoodId, f.Name, u.Username
            FROM Foods AS f
            INNER JOIN Users AS u ON u.UserId = @UserId
            WHERE f.FoodId = @FoodId
              AND NOT EXISTS
            (
                SELECT 1 FROM Favorites WHERE UserId = @UserId AND FoodId = @FoodId
            );
            """;
        ExecuteFavoriteCommand(sql, userId, foodId);
    }

    public static int CreateOrder(
        int userId,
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
                INSERT INTO Orders (UserId, Username, TotalAmount)
                SELECT @UserId, Username, @TotalAmount
                FROM Users
                WHERE UserId = @UserId;
                SELECT CONVERT(int, SCOPE_IDENTITY());
                """;

            decimal total = items.Sum(item => item.UnitPrice * item.Quantity);
            using SqlCommand orderCommand = new(orderSql, connection, transaction);
            orderCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
            orderCommand.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = total;
            orderCommand.Parameters["@TotalAmount"].Precision = 12;
            orderCommand.Parameters["@TotalAmount"].Scale = 2;

            object? orderResult = orderCommand.ExecuteScalar();
            if (orderResult is null || orderResult == DBNull.Value)
            {
                throw new InvalidOperationException("The selected user could not be found.");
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
                "DELETE FROM CartItems WHERE UserId = @UserId;",
                connection,
                transaction);
            clearCartCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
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

    public static void RemoveFavorite(int userId, int foodId)
    {
        const string sql = "DELETE FROM Favorites WHERE UserId = @UserId AND FoodId = @FoodId;";
        ExecuteFavoriteCommand(sql, userId, foodId);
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
            IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Users
                (
                    UserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
                    Username NVARCHAR(100) NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
                    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME()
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
                    UserId INT NOT NULL CONSTRAINT FK_Favorites_Users REFERENCES dbo.Users(UserId),
                    FoodId INT NOT NULL CONSTRAINT FK_Favorites_Foods REFERENCES dbo.Foods(FoodId),
                    Food_Name NVARCHAR(200) NOT NULL,
                    Username NVARCHAR(100) NOT NULL,
                    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Favorites_CreatedAt DEFAULT SYSUTCDATETIME(),
                    CONSTRAINT PK_Favorites PRIMARY KEY (UserId, FoodId)
                );
            END;

            IF OBJECT_ID(N'dbo.CartItems', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.CartItems
                (
                    UserId INT NOT NULL CONSTRAINT FK_CartItems_Users REFERENCES dbo.Users(UserId),
                    FoodId INT NOT NULL CONSTRAINT FK_CartItems_Foods REFERENCES dbo.Foods(FoodId),
                    Quantity INT NOT NULL CONSTRAINT CK_CartItems_Quantity_Positive CHECK (Quantity > 0),
                    Food_Name NVARCHAR(200) NOT NULL,
                    Username NVARCHAR(100) NOT NULL,
                    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_CartItems_CreatedAt DEFAULT SYSUTCDATETIME(),
                    CONSTRAINT PK_CartItems PRIMARY KEY (UserId, FoodId)
                );
            END;

            IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Orders
                (
                    OrderId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
                    UserId INT NOT NULL CONSTRAINT FK_Orders_Users REFERENCES dbo.Users(UserId),
                    Username NVARCHAR(100) NOT NULL,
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
            IF COL_LENGTH(N'dbo.CartItems', N'Username') IS NULL
                ALTER TABLE dbo.CartItems ADD Username NVARCHAR(100) NULL;
            """);

        ExecuteSchemaCommand(connection, """
            UPDATE cart
            SET Username = users.Username
            FROM dbo.CartItems AS cart
            INNER JOIN dbo.Users AS users ON users.UserId = cart.UserId
            WHERE cart.Username IS NULL;
            """);

        ExecuteSchemaCommand(connection, """
            IF EXISTS
            (
                SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'dbo.CartItems')
                  AND name = N'Username' AND is_nullable = 1
            )
                ALTER TABLE dbo.CartItems ALTER COLUMN Username NVARCHAR(100) NOT NULL;
            """);

        ExecuteSchemaCommand(connection, """
            IF OBJECT_ID(N'dbo.MyCart', N'U') IS NOT NULL
            BEGIN
                EXEC(N'
                    INSERT INTO dbo.CartItems (UserId, FoodId, Quantity, Food_Name, Username, CreatedAt)
                    SELECT oldCart.UserId, oldCart.FoodId, oldCart.Quantity, food.Name, users.Username, oldCart.CreatedAt
                    FROM dbo.MyCart AS oldCart
                    INNER JOIN dbo.Foods AS food ON food.FoodId = oldCart.FoodId
                    INNER JOIN dbo.Users AS users ON users.UserId = oldCart.UserId
                    WHERE NOT EXISTS
                    (
                        SELECT 1 FROM dbo.CartItems AS newCart
                        WHERE newCart.UserId = oldCart.UserId AND newCart.FoodId = oldCart.FoodId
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
            IF COL_LENGTH(N'dbo.Favorites', N'Username') IS NULL
                ALTER TABLE dbo.Favorites ADD Username NVARCHAR(100) NULL;
            """);

        ExecuteSchemaCommand(connection, """
            UPDATE fav
            SET Username = u.Username
            FROM dbo.Favorites AS fav
            INNER JOIN dbo.Users AS u ON u.UserId = fav.UserId
            WHERE fav.Username IS NULL;
            """);

        ExecuteSchemaCommand(connection, """
            IF EXISTS
            (
                SELECT 1
                FROM sys.columns
                WHERE object_id = OBJECT_ID(N'dbo.Favorites')
                  AND name = N'Username'
                  AND is_nullable = 1
            )
                ALTER TABLE dbo.Favorites ALTER COLUMN Username NVARCHAR(100) NOT NULL;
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

    private static void ExecuteFavoriteCommand(string sql, int userId, int foodId)
    {
        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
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

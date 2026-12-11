IF DB_ID(N'Cafeteria_SDB') IS NULL
	CREATE DATABASE [Cafeteria_SDB];
GO

USE [Cafeteria_SDB];
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.Customers', N'U') IS NULL
	EXEC sp_rename N'dbo.Users', N'Customers';
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Customers
	(
		CustomerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
		CustomerName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Customers_CustomerName UNIQUE,
		CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Customers_CreatedAt DEFAULT SYSUTCDATETIME()
	);
END;
GO

IF COL_LENGTH(N'dbo.Customers', N'UserId') IS NOT NULL
	EXEC sp_rename N'dbo.Customers.UserId', N'CustomerId', N'COLUMN';
IF COL_LENGTH(N'dbo.Customers', N'Username') IS NOT NULL
	EXEC sp_rename N'dbo.Customers.Username', N'CustomerName', N'COLUMN';
GO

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
GO

IF COL_LENGTH(N'dbo.Orders', N'UserId') IS NOT NULL
	EXEC sp_rename N'dbo.Orders.UserId', N'CustomerId', N'COLUMN';
IF COL_LENGTH(N'dbo.Orders', N'Username') IS NOT NULL
	EXEC sp_rename N'dbo.Orders.Username', N'CustomerName', N'COLUMN';
GO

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
GO

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Categories
	(
		CategoryId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
		Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE,
		FolderName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categories_FolderName UNIQUE
	);
END;
GO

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
GO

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
GO

IF COL_LENGTH(N'dbo.Favorites', N'Food_Name') IS NULL
BEGIN
	ALTER TABLE dbo.Favorites ADD Food_Name NVARCHAR(200) NULL;
END;
GO

UPDATE fav
SET Food_Name = f.Name
FROM dbo.Favorites AS fav
INNER JOIN dbo.Foods AS f ON f.FoodId = fav.FoodId
WHERE fav.Food_Name IS NULL;
GO

IF EXISTS
(
	SELECT 1
	FROM sys.columns
	WHERE object_id = OBJECT_ID(N'dbo.Favorites')
	  AND name = N'Food_Name'
	  AND is_nullable = 1
)
	ALTER TABLE dbo.Favorites ALTER COLUMN Food_Name NVARCHAR(200) NOT NULL;
GO

IF COL_LENGTH(N'dbo.Favorites', N'UserId') IS NOT NULL
	EXEC sp_rename N'dbo.Favorites.UserId', N'CustomerId', N'COLUMN';
IF COL_LENGTH(N'dbo.Favorites', N'Username') IS NOT NULL
	EXEC sp_rename N'dbo.Favorites.Username', N'CustomerName', N'COLUMN';
GO

UPDATE fav
	SET CustomerName = c.CustomerName
FROM dbo.Favorites AS fav
INNER JOIN dbo.Customers AS c ON c.CustomerId = fav.CustomerId
WHERE fav.CustomerName IS NULL;
GO

IF EXISTS
(
	SELECT 1
	FROM sys.columns
	WHERE object_id = OBJECT_ID(N'dbo.Favorites')
	  AND name = N'CustomerName'
	  AND is_nullable = 1
)
	ALTER TABLE dbo.Favorites ALTER COLUMN CustomerName NVARCHAR(100) NOT NULL;
GO

INSERT INTO Categories (Name, FolderName)
SELECT v.Name, v.FolderName
FROM (VALUES
	(N'Breakfast', N'breakfast'),
	(N'Lunch', N'lunch foods'),
	(N'Dinner', N'dinner foods'),
	(N'Snacks & Appetizers', N'snacks and appetizers'),
	(N'Desserts', N'dessert'),
	(N'Beverages', N'beverages')
) AS v(Name, FolderName)
WHERE NOT EXISTS
(
	SELECT 1 FROM Categories AS c WHERE c.FolderName = v.FolderName
);
GO

-- Food records are seeded by CafeteriaDatabase.Initialize() from the deployed images folders.
-- ImagePath values use paths such as images/breakfast/pancakes.jpg.

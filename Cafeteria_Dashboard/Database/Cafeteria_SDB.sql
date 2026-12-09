IF DB_ID(N'Cafeteria_SDB') IS NULL
	CREATE DATABASE [Cafeteria_SDB];
GO

USE [Cafeteria_SDB];
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Users
	(
		UserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
		Username NVARCHAR(100) NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
		CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME()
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
		UserId INT NOT NULL CONSTRAINT FK_Favorites_Users REFERENCES dbo.Users(UserId),
		FoodId INT NOT NULL CONSTRAINT FK_Favorites_Foods REFERENCES dbo.Foods(FoodId),
		CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Favorites_CreatedAt DEFAULT SYSUTCDATETIME(),
		CONSTRAINT PK_Favorites PRIMARY KEY (UserId, FoodId)
	);
END;
GO

INSERT INTO Categories (Name, FolderName)
SELECT v.Name, v.FolderName
FROM (VALUES
	(N'Breakfast', N'breakfast'),
	(N'Lunch', N'lunch foods'),
	(N'Dinner', N'dinner foods'),
	(N'Snacks & Appetizers', N'snacks and appetizers'),
	(N'Desserts', N'dessert')
) AS v(Name, FolderName)
WHERE NOT EXISTS
(
	SELECT 1 FROM Categories AS c WHERE c.FolderName = v.FolderName
);
GO

-- Food records are seeded by CafeteriaDatabase.Initialize() from the deployed images folders.
-- ImagePath values use paths such as images/breakfast/pancakes.jpg.

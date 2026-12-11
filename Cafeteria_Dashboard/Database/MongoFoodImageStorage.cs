using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.GridFS;

namespace Cafeteria_Dashboard.Database;

public static class MongoFoodImageStorage
{
    private const string ConnectionStringEnvironmentVariable = "CAFETERIA_MONGODB_CONNECTION_STRING";
    private const string DatabaseEnvironmentVariable = "CAFETERIA_MONGODB_DATABASE";
    private const string DefaultDatabaseName = "Cafeteria_Unstructured";

    public static bool TryStoreSelectedFoodImage(
        int customerId,
        string customerName,
        FoodRecord food,
        out string? errorMessage)
    {
        errorMessage = null;

        string? connectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvironmentVariable);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            errorMessage =
                $"The {ConnectionStringEnvironmentVariable} environment variable is not available to Visual Studio. "
                + "Add the Atlas driver connection string to the current Windows user environment, restart Visual Studio, "
                + "and start the application again.";
            return false;
        }

        string imagePath = Path.Combine(
            AppContext.BaseDirectory,
            food.ImagePath.Replace('/', Path.DirectorySeparatorChar));

        if (!File.Exists(imagePath))
        {
            errorMessage = $"The selected food image was not found: {imagePath}";
            return false;
        }

        try
        {
            string? configuredDatabaseName = Environment.GetEnvironmentVariable(DatabaseEnvironmentVariable);
            string databaseName = string.IsNullOrWhiteSpace(configuredDatabaseName)
                ? DefaultDatabaseName
                : configuredDatabaseName!.Trim();
            MongoClient client = new(connectionString);
            IMongoDatabase database = client.GetDatabase(databaseName);
            GridFSBucket bucket = new(database, new GridFSBucketOptions
            {
                BucketName = "foodImages"
            });

            string fileName = $"customer_{customerId}_food_{food.FoodId}_{Guid.NewGuid():N}{Path.GetExtension(imagePath)}";
            BsonDocument metadata = new()
            {
                ["customerId"] = customerId,
                ["customerName"] = customerName,
                ["foodId"] = food.FoodId,
                ["foodName"] = food.Name,
                ["imagePath"] = food.ImagePath,
                ["contentType"] = GetContentType(imagePath),
                ["selectedAtUtc"] = DateTime.UtcNow
            };

            GridFSUploadOptions options = new()
            {
                Metadata = metadata
            };

            using FileStream imageStream = File.OpenRead(imagePath);
            bucket.UploadFromStream(fileName, imageStream, options);
            return true;
        }
        catch (MongoConfigurationException)
        {
            errorMessage =
                "The MongoDB connection string is invalid. Copy the driver connection string from Atlas Connect > Drivers, "
                + "replace the username and password placeholders, and URL-encode special characters in the password.";
            return false;
        }
        catch (MongoAuthenticationException)
        {
            errorMessage =
                "MongoDB Atlas rejected the credentials. Verify the Database Access username and password, "
                + "URL-encode special characters in the password, confirm the connection string targets this Cluster0, "
                + "and allow your IP address under Network Access.";
            return false;
        }
        catch (Exception exception) when (exception is MongoException or IOException or UnauthorizedAccessException)
        {
            errorMessage = exception.Message;
            return false;
        }
    }

    private static string GetContentType(string imagePath)
    {
        return Path.GetExtension(imagePath).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };
    }
}

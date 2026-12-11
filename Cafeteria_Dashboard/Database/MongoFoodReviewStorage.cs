using MongoDB.Bson;
using MongoDB.Driver;

namespace Cafeteria_Dashboard.Database;

public static class MongoFoodReviewStorage
{
    private const string ConnectionStringEnvironmentVariable = "CAFETERIA_MONGODB_CONNECTION_STRING";
    private const string DatabaseEnvironmentVariable = "CAFETERIA_MONGODB_DATABASE";
    private const string DefaultDatabaseName = "Cafeteria_Unstructured";
    private const string CollectionName = "foodReviews";

    public static bool TryGetFoodReviews(
        int foodId,
        out List<FoodReviewRecord> reviews,
        out string? errorMessage)
    {
        reviews = new List<FoodReviewRecord>();
        if (!TryGetCollection(out IMongoCollection<BsonDocument>? collection, out errorMessage))
        {
            return false;
        }

        try
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("foodId", foodId);
            List<BsonDocument> documents = collection!
                .Find(filter)
                .Sort(Builders<BsonDocument>.Sort.Descending("createdAtUtc"))
                .ToList();

            foreach (BsonDocument document in documents)
            {
                reviews.Add(new FoodReviewRecord(
                    document.GetValue("customerName", "Customer").AsString,
                    document.GetValue("comment", string.Empty).AsString,
                    document.GetValue("createdAtUtc", BsonDateTime.Create(DateTime.UtcNow)).ToUniversalTime()));
            }

            return true;
        }
        catch (Exception exception) when (exception is MongoException or FormatException)
        {
            errorMessage = exception.Message;
            return false;
        }
    }

    public static bool TryAddFoodReview(
        int customerId,
        string customerName,
        FoodRecord food,
        string comment,
        out string? errorMessage)
    {
        if (!TryGetCollection(out IMongoCollection<BsonDocument>? collection, out errorMessage))
        {
            return false;
        }

        try
        {
            BsonDocument document = new()
            {
                ["foodId"] = food.FoodId,
                ["foodName"] = food.Name,
                ["customerId"] = customerId,
                ["customerName"] = customerName,
                ["comment"] = comment.Trim(),
                ["createdAtUtc"] = DateTime.UtcNow
            };

            collection!.InsertOne(document);
            return true;
        }
        catch (Exception exception) when (exception is MongoException or FormatException)
        {
            errorMessage = exception.Message;
            return false;
        }
    }

    private static bool TryGetCollection(
        out IMongoCollection<BsonDocument>? collection,
        out string? errorMessage)
    {
        collection = null;
        errorMessage = null;

        string? connectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvironmentVariable);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            errorMessage = $"The {ConnectionStringEnvironmentVariable} environment variable is not configured.";
            return false;
        }

        try
        {
            string? configuredDatabaseName = Environment.GetEnvironmentVariable(DatabaseEnvironmentVariable);
            string databaseName = string.IsNullOrWhiteSpace(configuredDatabaseName)
                ? DefaultDatabaseName
                : configuredDatabaseName.Trim();

            MongoClient client = new(connectionString);
            collection = client.GetDatabase(databaseName).GetCollection<BsonDocument>(CollectionName);
            return true;
        }
        catch (MongoConfigurationException)
        {
            errorMessage = "The MongoDB Atlas connection string is invalid.";
            return false;
        }
        catch (MongoAuthenticationException)
        {
            errorMessage = "MongoDB Atlas rejected the configured credentials.";
            return false;
        }
        catch (MongoException exception)
        {
            errorMessage = exception.Message;
            return false;
        }
    }
}

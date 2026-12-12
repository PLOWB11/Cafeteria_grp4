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
                    document.GetValue("createdAtUtc", BsonDateTime.Create(DateTime.UtcNow)).ToUniversalTime(),
                    document.GetValue("customerId", 0).ToInt32(),
                    document.GetValue("_id").AsObjectId.ToString()));
            }

            return true;
        }
        catch (Exception exception) when (exception is MongoException or FormatException)
        {
            errorMessage = exception.Message;
            return false;
        }
    }

    public static bool TryUpdateFoodReview(
        string reviewId,
        int customerId,
        string comment,
        out string? errorMessage)
    {
        errorMessage = null;
        if (!TryGetCollection(out IMongoCollection<BsonDocument>? collection, out errorMessage))
        {
            return false;
        }

        try
        {
            if (!ObjectId.TryParse(reviewId, out ObjectId objectId))
            {
                errorMessage = "The review identifier is invalid.";
                return false;
            }

            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.And(
                Builders<BsonDocument>.Filter.Eq("_id", objectId),
                Builders<BsonDocument>.Filter.Eq("customerId", customerId));
            UpdateDefinition<BsonDocument> update = Builders<BsonDocument>.Update
                .Set("comment", comment.Trim())
                .Set("updatedAtUtc", DateTime.UtcNow);

            UpdateResult result = collection!.UpdateOne(filter, update);
            if (result.MatchedCount == 0)
            {
                errorMessage = "The review could not be found or does not belong to this customer.";
                return false;
            }

            return true;
        }
        catch (Exception exception) when (exception is MongoException or FormatException)
        {
            errorMessage = exception.Message;
            return false;
        }
    }

    public static bool TryDeleteFoodReview(
        string reviewId,
        int customerId,
        out string? errorMessage)
    {
        errorMessage = null;
        if (!TryGetCollection(out IMongoCollection<BsonDocument>? collection, out errorMessage))
        {
            return false;
        }

        try
        {
            if (!ObjectId.TryParse(reviewId, out ObjectId objectId))
            {
                errorMessage = "The review identifier is invalid.";
                return false;
            }

            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.And(
                Builders<BsonDocument>.Filter.Eq("_id", objectId),
                Builders<BsonDocument>.Filter.Eq("customerId", customerId));
            DeleteResult result = collection!.DeleteOne(filter);
            if (result.DeletedCount == 0)
            {
                errorMessage = "The review could not be found or does not belong to this customer.";
                return false;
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

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RestoRent.Models;

// Models mapped to the "restos" collection. C# properties use PascalCase while
// [BsonElement] keeps the database field names compatible with the seed data.

[BsonIgnoreExtraElements]
public sealed class Restaurant
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("id")]
    public int RestaurantId { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("neighborhood")]
    public string Neighborhood { get; set; } = string.Empty;

    [BsonElement("photograph")]
    public string Photograph { get; set; } = string.Empty;

    [BsonElement("address")]
    public string Address { get; set; } = string.Empty;

    [BsonElement("cuisine_type")]
    public string CuisineType { get; set; } = string.Empty;

    [BsonElement("total_tables")]
    public int TotalTables { get; set; }

    [BsonElement("operating_hours")]
    public OperatingHours OperatingHours { get; set; } = new();

    [BsonElement("reviews")]
    public List<Review> Reviews { get; set; } = new();
}

[BsonIgnoreExtraElements]
public sealed class OperatingHours
{
    [BsonElement("Monday")]
    public string Monday { get; set; } = "Closed";

    [BsonElement("Tuesday")]
    public string Tuesday { get; set; } = "Closed";

    [BsonElement("Wednesday")]
    public string Wednesday { get; set; } = "Closed";

    [BsonElement("Thursday")]
    public string Thursday { get; set; } = "Closed";

    [BsonElement("Friday")]
    public string Friday { get; set; } = "Closed";

    [BsonElement("Saturday")]
    public string Saturday { get; set; } = "Closed";

    [BsonElement("Sunday")]
    public string Sunday { get; set; } = "Closed";
}

[BsonIgnoreExtraElements]
public sealed class Review
{
    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("date")]
    public string Date { get; set; } = string.Empty;

    [BsonElement("rating")]
    public double Rating { get; set; }

    [BsonElement("comments")]
    public string Comments { get; set; } = string.Empty;
}

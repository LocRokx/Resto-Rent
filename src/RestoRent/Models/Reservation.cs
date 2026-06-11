using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RestoRent.Models;

// A confirmed booking, written to the "reservations" collection. In the original
// coursework, table booking returned a random number and stored nothing; this
// model is what makes the reservation flow real.

[BsonIgnoreExtraElements]
public sealed class Reservation
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("restaurant_id")]
    public int RestaurantId { get; set; }

    [BsonElement("restaurant_name")]
    public string RestaurantName { get; set; } = string.Empty;

    [BsonElement("day")]
    public string Day { get; set; } = string.Empty;

    [BsonElement("guest_name")]
    public string GuestName { get; set; } = string.Empty;

    [BsonElement("party_size")]
    public int PartySize { get; set; }

    [BsonElement("created_at_utc")]
    public DateTime CreatedAtUtc { get; set; }
}

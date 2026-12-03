using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class VehicleTrackerFieldMapping
{
    public string? AuctionField { get; set; }
}

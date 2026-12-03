using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Rev_Demo.Models
{
    /// <summary>
    /// Represents the root Auction House document in MongoDB (e.g., IAA).
    /// BsonIgnoreExtraElements safely ignores sibling blocks (AssignmentConfiguration, etc.)
    /// while retrieving LCUConfiguration.
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AuctionHouseDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("Name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("LogoFileName")]
        public string LogoFileName { get; set; } = string.Empty;

        [BsonElement("Category")]
        public string Category { get; set; } = string.Empty;

        [BsonElement("IsActive")]
        public bool IsActive { get; set; }

        [BsonElement("LCUConfiguration")]
        public LcuConfiguration? LcuConfiguration { get; set; }
    }

    /// <summary>
    /// Strongly-typed MongoDB connection settings bound from appsettings.json.
    /// </summary>
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string AuctionHouseCollectionName { get; set; } = string.Empty;
    }
}

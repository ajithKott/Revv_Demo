using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class AuctionHouse
{
    public const string CollectionName = "AuctionHouse";

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string LogoFileName { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public AuctionHouseConfiguration? Configuration { get; set; }

    public LcuConfiguration? LCUConfiguration { get; set; }

    public IntegrationConfiguration? AssignmentConfiguration { get; set; }

    public IntegrationConfiguration? UpdateAssignmentConfiguration { get; set; }

    public IntegrationConfiguration? CancelAssignmentConfiguration { get; set; }

    public DocumentDeliveryConfiguration? DocumentDeliveryConfiguration { get; set; }
}

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class DocumentDeliveryConfiguration
{
    public string? ActiveVersion { get; set; }

    public string? ActiveDataType { get; set; }

    public List<FieldRule>? FieldRules { get; set; }

    public List<FieldRule>? ResponseRules { get; set; }

    public List<SchemaDefinition>? RequestSchemas { get; set; }
}

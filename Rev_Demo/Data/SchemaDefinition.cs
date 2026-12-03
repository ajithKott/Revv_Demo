using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class SchemaDefinition
{
    public string Path { get; set; } = string.Empty;

    public string Version { get; set; } = string.Empty;

    public string DataType { get; set; } = string.Empty;

    public string? RootElement { get; set; }

    public string? OperationName { get; set; }

    public string? SoapAction { get; set; }

    public string? ServiceNamespace { get; set; }

    public string? ContractNamespace { get; set; }
}

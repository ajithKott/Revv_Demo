using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class VehicleTrackerSubState
{
    public string Key { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public bool Enabled { get; set; }

    public int Order { get; set; }

    public VehicleTrackerFieldMapping? VehicleTrackerFieldMapping { get; set; }
}

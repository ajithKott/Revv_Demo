using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class VehicleTrackerConfiguration
{
    public List<VehicleTrackerState> States { get; set; } = [];
}

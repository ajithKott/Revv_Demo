using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Revv_Demo.Data;

[BsonIgnoreExtraElements]
public class AuctionHouseConfiguration
{
    public bool IsBranchRequired { get; set; }

    public bool IsHoldEnabled { get; set; }

    public bool IsCancelEnabled { get; set; }

    public bool IsTransferEnabled { get; set; }

    public bool IsInterBranchTransferEnabled { get; set; }

    public bool IsLifecycleRegressionEnabled { get; set; }

    public bool IsVinRequired { get; set; }

    public VehicleTrackerConfiguration? VehicleTrackerConfiguration { get; set; }

    public int? FloorPriceLockOffset { get; set; }

    public bool? RestrictOnSaleDay { get; set; }
}

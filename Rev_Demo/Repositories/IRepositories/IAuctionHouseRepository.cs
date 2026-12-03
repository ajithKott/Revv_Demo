using Rev_Demo.Models;

namespace Rev_Demo.Repositories;

public interface IAuctionHouseRepository
{
    /// <summary>
    /// Retrieves an Auction House's metadata and LCUConfiguration by MongoDB ObjectId.
    /// </summary>
    Task<AuctionHouseDocument?> GetLcuConfigurationByIdAsync(string id);

    /// <summary>
    /// Retrieves an Auction House's metadata and LCUConfiguration by Name (e.g., "IAA").
    /// </summary>
    Task<AuctionHouseDocument?> GetLcuConfigurationByNameAsync(string name);

    /// <summary>
    /// Lists summary metadata for all Auction Houses.
    /// </summary>
    Task<List<AuctionHouseDocument>> GetAllAuctionHousesSummaryAsync();
}
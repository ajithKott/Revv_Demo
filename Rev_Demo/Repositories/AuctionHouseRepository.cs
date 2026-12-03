using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Rev_Demo.Models;

namespace Rev_Demo.Repositories;

/// <summary>
/// Encapsulates MongoDB queries and projections for the AuctionHouse collection.
/// </summary>
public class AuctionHouseRepository : IAuctionHouseRepository
{
    private readonly IMongoCollection<AuctionHouseDocument> _collection;

    public AuctionHouseRepository(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _collection = database.GetCollection<AuctionHouseDocument>(
            settings.Value.AuctionHouseCollectionName);
    }

    /// <summary>
    /// Fetches only header fields and LCUConfiguration by MongoDB _id using server-side projection.
    /// </summary>
    public async Task<AuctionHouseDocument?> GetLcuConfigurationByIdAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;

        var filter = Builders<AuctionHouseDocument>.Filter.Eq(x => x.Id, id);

        var projection = Builders<AuctionHouseDocument>.Projection
            .Include(x => x.Id)
            .Include(x => x.Name)
            .Include(x => x.LogoFileName)
            .Include(x => x.Category)
            .Include(x => x.IsActive)
            .Include(x => x.LcuConfiguration);

        return await _collection
            .Find(filter)
            .Project<AuctionHouseDocument>(projection)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// Fetches only header fields and LCUConfiguration by Name (case-insensitive).
    /// </summary>
    public async Task<AuctionHouseDocument?> GetLcuConfigurationByNameAsync(string name)
    {
        var filter = Builders<AuctionHouseDocument>.Filter.Regex(
            x => x.Name,
            new BsonRegularExpression($"^{System.Text.RegularExpressions.Regex.Escape(name)}$", "i"));

        var projection = Builders<AuctionHouseDocument>.Projection
            .Include(x => x.Id)
            .Include(x => x.Name)
            .Include(x => x.LogoFileName)
            .Include(x => x.Category)
            .Include(x => x.IsActive)
            .Include(x => x.LcuConfiguration);

        return await _collection
            .Find(filter)
            .Project<AuctionHouseDocument>(projection)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// Returns lightweight Auction House records (excluding heavy rule arrays) for dropdown lists.
    /// </summary>
    public async Task<List<AuctionHouseDocument>> GetAllAuctionHousesSummaryAsync()
    {
        var projection = Builders<AuctionHouseDocument>.Projection
            .Include(x => x.Id)
            .Include(x => x.Name)
            .Include(x => x.LogoFileName)
            .Include(x => x.Category)
            .Include(x => x.IsActive);

        return await _collection
            .Find(_ => true)
            .Project<AuctionHouseDocument>(projection)
            .ToListAsync();
    }
}
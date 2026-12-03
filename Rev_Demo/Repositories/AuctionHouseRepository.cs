using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Rev_Demo.DTOs;
using Rev_Demo.Models;

namespace Rev_Demo.Repositories;

/// <summary>
/// Encapsulates MongoDB queries and projections for the AuctionHouse collection.
/// </summary>
public class AuctionHouseRepository : IAuctionHouseRepository
{
    //private readonly IMongoCollection<AuctionHouseDocument> _collection;
    private readonly IMongoCollection<BsonDocument> _bsonCollection;
    public AuctionHouseRepository(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _bsonCollection = database.GetCollection<BsonDocument>(
            settings.Value.AuctionHouseCollectionName);
    }





    /// <summary>
    /// Extracts matching LCUConfiguration.FieldRules group(s) with Type at the top level
    /// and the corresponding Fields array underneath.
    /// </summary>
    public async Task<List<LcuRuleGroupResponseDto>> GetLcuFieldRulesByNameAsync(string name, string ruleType = "Map")
    {
        var pipeline = new List<BsonDocument>
        {
            // 1. Match Auction House by Name (case-insensitive)
            new BsonDocument("$match", new BsonDocument("Name",
                new BsonRegularExpression($"^{System.Text.RegularExpressions.Regex.Escape(name)}$", "i"))),

            // 2. Unwind the FieldRules array (Map, ConditionalMap, etc.)
            new BsonDocument("$unwind", "$LCUConfiguration.FieldRules")
        };

        // 3. Filter to the requested ruleType (default: "Map") unless "ALL" is requested
        if (!string.IsNullOrWhiteSpace(ruleType) &&
            !ruleType.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            pipeline.Add(new BsonDocument("$match", new BsonDocument("LCUConfiguration.FieldRules.Type",
                new BsonRegularExpression($"^{System.Text.RegularExpressions.Regex.Escape(ruleType)}$", "i"))));
        }

        // 4. Project Type once at the group level and keep Fields as an array
        pipeline.Add(new BsonDocument("$project", new BsonDocument
        {
            { "_id", 0 },
            { "Type", "$LCUConfiguration.FieldRules.Type" },
            { "Handler", "$LCUConfiguration.FieldRules.Handler" },
            { "Fields", "$LCUConfiguration.FieldRules.Fields" }
        }));

        return await _bsonCollection
            .Aggregate<LcuRuleGroupResponseDto>(pipeline)
            .ToListAsync();
    }


    
}
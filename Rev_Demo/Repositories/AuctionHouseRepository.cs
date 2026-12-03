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
    /// Uses MongoDB Aggregation to extract ONLY the matching FieldRules (e.g., Type == "Map")
    /// for a given Auction House Name, returning a clean flat list without loading the rest of the document.
    /// </summary>
    public async Task<List<LcuFieldRuleDto>?> GetLcuFieldRulesByNameAsync(string name, string ruleType = "Map")
    {
        var pipeline = new List<BsonDocument>
        {
            // 1. Match the Auction House by Name (case-insensitive)
            new BsonDocument("$match", new BsonDocument("Name",
                new BsonRegularExpression($"^{System.Text.RegularExpressions.Regex.Escape(name)}$", "i"))),

            // 2. Unwind the LCUConfiguration.FieldRules array (Map, ConditionalMap, etc.)
            new BsonDocument("$unwind", "$LCUConfiguration.FieldRules")
        };

        // 3. Filter to only the requested ruleType (e.g., "Map") unless "ALL" is passed
        if (!string.IsNullOrWhiteSpace(ruleType) &&
            !ruleType.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            pipeline.Add(new BsonDocument("$match", new BsonDocument("LCUConfiguration.FieldRules.Type",
                new BsonRegularExpression($"^{System.Text.RegularExpressions.Regex.Escape(ruleType)}$", "i"))));
        }

        // 4. Unwind the nested Fields array inside the matched rule group
        pipeline.Add(new BsonDocument("$unwind", "$LCUConfiguration.FieldRules.Fields"));

        // 5. Project each field into a clean flat shape matching LcuFieldRuleDto
        pipeline.Add(new BsonDocument("$project", new BsonDocument
        {
            { "_id", 0 },
            { "RuleType", "$LCUConfiguration.FieldRules.Type" },
            { "Handler", "$LCUConfiguration.FieldRules.Handler" },
            { "Source", "$LCUConfiguration.FieldRules.Fields.Source" },
            { "Target", "$LCUConfiguration.FieldRules.Fields.Target" },
            { "Transform", "$LCUConfiguration.FieldRules.Fields.Transform" },
            { "Default", "$LCUConfiguration.FieldRules.Fields.Default" },
            { "Cases", "$LCUConfiguration.FieldRules.Fields.Cases" },
            { "Lookup", "$LCUConfiguration.FieldRules.Fields.Lookup" },
            { "Select", "$LCUConfiguration.FieldRules.Fields.Select" },
            { "Mapping", "$LCUConfiguration.FieldRules.Fields.Mapping" }
        }));

        return await _bsonCollection
            .Aggregate<LcuFieldRuleDto>(pipeline)
            .ToListAsync();
    }

  
}
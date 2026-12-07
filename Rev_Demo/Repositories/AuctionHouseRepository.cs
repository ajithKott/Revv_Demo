using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Rev_Demo.DTOs;
using Rev_Demo.Models;
using Rev_Demo.Request;
using Revv_Demo.Data;
using System.Text.RegularExpressions;

namespace Rev_Demo.Repositories;

/// <summary>
/// Encapsulates MongoDB queries and projections for the AuctionHouse collection.
/// </summary>
public class AuctionHouseRepository : IAuctionHouseRepository
{
    //private readonly IMongoCollection<AuctionHouseDocument> _collection;
    private readonly IMongoCollection<BsonDocument> _bsonCollection;
    public AuctionHouseRepository(IOptions<Models.MongoDbSettings> settings)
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

        // 4. Project Type once at the group level and transform string[] into [{ From, To }]
        pipeline.Add(BsonDocument.Parse("""
    {
      "$project": {
        "_id": 0,
        "Type": "$LCUConfiguration.FieldRules.Type",
        "Handler": "$LCUConfiguration.FieldRules.Handler",
        "Fields": {
          "$map": {
            "input": "$LCUConfiguration.FieldRules.Fields",
            "as": "f",
            "in": {
              "Source": "$$f.Source",
              "Target": "$$f.Target",
              "Default": "$$f.Default",
              "Transform": {
                "$let": {
                  "vars": {
                    "transform": "$$f.Transform",
                    "first": { "$arrayElemAt": [ { "$ifNull": [ "$$f.Transform", [] ] }, 0 ] }
                  },
                  "in": {
                    "$cond": [
                      { "$isArray": "$$transform" },
                      {
                        "$cond": [
                          { "$eq": [ { "$type": "$$first" }, "object" ] },
                          "$$transform",
                          {
                            "$cond": [
                              { "$gt": [ { "$size": "$$transform" }, 0 ] },
                              [
                                {
                                  "From": { "$ifNull": [ { "$arrayElemAt": [ "$$transform", 0 ] }, "" ] },
                                  "To": { "$ifNull": [ { "$arrayElemAt": [ "$$transform", 1 ] }, "" ] }
                                }
                              ],
                              []
                            ]
                          }
                        ]
                      },
                      null
                    ]
                  }
                }
              }
            }
          }
        }
      }
    }
    """));

        return await _bsonCollection
            .Aggregate<LcuRuleGroupResponseDto>(pipeline)
            .ToListAsync();
    }


    /// <summary>
    /// Adds new LCU field rules or updates existing rules based on Source
    /// </summary>
    /// <param name="name"></param>
    /// <param name="ruleType"></param>
    /// <param name="fields"></param>
    /// <returns></returns>
    public async Task<bool> AddOrUpdateLcuFieldRulesAsync(string name,string ruleType,List<LcuFieldRuleUpdateDto> fields)
    {
        // 1. Validate input.
        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(ruleType) ||
            ruleType.Equals("ALL", StringComparison.OrdinalIgnoreCase) ||
            fields == null ||
            fields.Count == 0)
        {
            return false;
        }

        // 2. Find Auction House by name.
        var filter = Builders<BsonDocument>.Filter.Regex(
            "Name",
            new BsonRegularExpression(
                $"^{Regex.Escape(name)}$",
                "i"
            )
        );

        var auctionHouse = await _bsonCollection
            .Find(filter)
            .FirstOrDefaultAsync();

        if (auctionHouse == null)
            return false;

        // 3. Find LCUConfiguration.FieldRules.
        if (!auctionHouse.TryGetValue("LCUConfiguration", out var configValue) ||
            !configValue.IsBsonDocument)
        {
            return false;
        }

        var configuration = configValue.AsBsonDocument;

        if (!configuration.TryGetValue("FieldRules", out var rulesValue) ||
            !rulesValue.IsBsonArray)
        {
            return false;
        }

        var fieldRules = rulesValue.AsBsonArray;

        // 4. Find the requested RuleType.
        var rule = fieldRules
            .Where(x => x.IsBsonDocument)
            .Select(x => x.AsBsonDocument)
            .FirstOrDefault(x =>
                x.TryGetValue("Type", out var typeValue) &&
                typeValue.IsString &&
                typeValue.AsString.Equals(
                    ruleType,
                    StringComparison.OrdinalIgnoreCase
                )
            );

        if (rule == null)
            return false;

        // 5. Get existing Fields array.
        if (!rule.TryGetValue("Fields", out var existingFieldsValue) ||
            !existingFieldsValue.IsBsonArray)
        {
            rule["Fields"] = new BsonArray();
        }

        var existingFields = rule["Fields"].AsBsonArray;

        // 6. Add or update fields using Source as identifier.
        foreach (var item in fields)
        {
            if (string.IsNullOrWhiteSpace(item.Source) ||
                string.IsNullOrWhiteSpace(item.Target))
            {
                return false;
            }

            // Convert TransformDto list into BSON array.
            BsonArray transformArray = new BsonArray();

            if (item.Transform != null)
            {
                foreach (var transform in item.Transform)
                {
                    transformArray.Add(new BsonDocument
                {
                    { "From", transform.From },
                    { "To", transform.To }
                });
                }
            }

            // Find existing field by Source.
            var existingField = existingFields
                .Where(x => x.IsBsonDocument)
                .Select(x => x.AsBsonDocument)
                .FirstOrDefault(x =>
                    x.TryGetValue("Source", out var sourceValue) &&
                    sourceValue.IsString &&
                    sourceValue.AsString.Equals(
                        item.Source,
                        StringComparison.OrdinalIgnoreCase
                    )
                );

            if (existingField != null)
            {
                // Source exists: update Target and Transform.
                existingField["Target"] = item.Target;
                existingField["Transform"] = transformArray;
            }
            else
            {
                // Source does not exist: insert new field.
                var newField = new BsonDocument
            {
                { "Source", item.Source },
                { "Target", item.Target },
                { "Transform", transformArray }
            };

                existingFields.Add(newField);
            }
        }

        // 7. Save modified Auction House document.
        var idFilter = Builders<BsonDocument>.Filter.Eq(
            "_id",
            auctionHouse["_id"]
        );

        var result = await _bsonCollection.ReplaceOneAsync(
            idFilter,
            auctionHouse
        );

        return result.MatchedCount > 0;
    }


    /// <summary>
    /// Deletes an LCU field rule based on Auction House name, RuleType, and Source
    /// </summary>
    /// <param name="name"></param>
    /// <param name="ruleType"></param>
    /// <param name="source"></param>
    /// <returns></returns>
    public async Task<bool> DeleteLcuFieldRuleAsync(string name,string ruleType,string source)
    {
        // 1. Validate input.
        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(ruleType) ||
            string.IsNullOrWhiteSpace(source) ||
            ruleType.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        // 2. Find Auction House by name.
        var filter = Builders<BsonDocument>.Filter.Regex(
            "Name",
            new BsonRegularExpression(
                $"^{Regex.Escape(name)}$",
                "i"
            )
        );

        var auctionHouse = await _bsonCollection.Find(filter).FirstOrDefaultAsync();

        if (auctionHouse == null)
            return false;

        // 3. Get LCUConfiguration.
        if (!auctionHouse.TryGetValue("LCUConfiguration", out var configValue) ||
            !configValue.IsBsonDocument)
        {
            return false;
        }

        var configuration = configValue.AsBsonDocument;

        // 4. Get FieldRules array.
        if (!configuration.TryGetValue("FieldRules", out var rulesValue) ||
            !rulesValue.IsBsonArray)
        {
            return false;
        }

        var fieldRules = rulesValue.AsBsonArray;

        // 5. Find the requested RuleType.
        var rule = fieldRules
            .Where(x => x.IsBsonDocument)
            .Select(x => x.AsBsonDocument)
            .FirstOrDefault(x =>
                x.TryGetValue("Type", out var typeValue) &&
                typeValue.IsString &&
                typeValue.AsString.Equals(
                    ruleType,
                    StringComparison.OrdinalIgnoreCase
                )
            );

        if (rule == null)
            return false;

        // 6. Get Fields array.
        if (!rule.TryGetValue("Fields", out var fieldsValue) ||
            !fieldsValue.IsBsonArray)
        {
            return false;
        }

        var existingFields = fieldsValue.AsBsonArray;

        // 7. Find the field using Source.
        var fieldIndex = -1;

        for (int i = 0; i < existingFields.Count; i++)
        {
            if (existingFields[i].IsBsonDocument)
            {
                var field = existingFields[i].AsBsonDocument;

                if (field.TryGetValue("Source", out var sourceValue) &&
                    sourceValue.IsString &&
                    sourceValue.AsString.Equals(
                        source,
                        StringComparison.OrdinalIgnoreCase
                    ))
                {
                    fieldIndex = i;
                    break;
                }
            }
        }

        // Source not found.
        if (fieldIndex == -1)
            return false;

        // 8. Remove the complete field object.
        existingFields.RemoveAt(fieldIndex);

        // 9. Save updated Auction House document.
        var idFilter = Builders<BsonDocument>.Filter.Eq(
            "_id",
            auctionHouse["_id"]
        );

        var result = await _bsonCollection.ReplaceOneAsync(
            idFilter,
            auctionHouse
        );

        return result.MatchedCount > 0;
    }


    public async Task<List<string>> GetAuctionHouseNamesAsync()
    {
        var pipeline = new List<BsonDocument>
    {
        // 1. Match documents where Name exists and is not empty
        new BsonDocument("$match",
            new BsonDocument("$and", new BsonArray
            {
                new BsonDocument("Name",
                    new BsonDocument("$exists", true)),

                new BsonDocument("Name",
                    new BsonDocument("$ne", ""))
            })
        ),

        // 2. Get unique Auction House names
        new BsonDocument("$group", new BsonDocument
        {
            { "_id", "$Name" }
        }),

        // 3. Sort alphabetically
        new BsonDocument("$sort", new BsonDocument("_id", 1))
    };

        var result = await _bsonCollection
            .Aggregate<BsonDocument>(pipeline)
            .ToListAsync();

        return result
            .Where(x => x["_id"].BsonType == BsonType.String)
            .Select(x => x["_id"].AsString)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();
    }

    public async Task<List<string>> GetLcuRuleTypesByNameAsync(string name)
    {
        var pipeline = new List<BsonDocument>
    {
        // 1. Match Auction House by Name
        new BsonDocument("$match", new BsonDocument(
            "Name",
            new BsonRegularExpression(
                $"^{System.Text.RegularExpressions.Regex.Escape(name.Trim())}$",
                "i"
            )
        )),

        // 2. Unwind FieldRules
        new BsonDocument("$unwind", "$LCUConfiguration.FieldRules"),

        // 3. Extract only Type
        new BsonDocument("$project", new BsonDocument
        {
            { "_id", 0 },
            { "Type", "$LCUConfiguration.FieldRules.Type" }
        }),

        // 4. Group unique Types
        new BsonDocument("$group", new BsonDocument
        {
            { "_id", "$Type" }
        }),

        // 5. Sort alphabetically
        new BsonDocument("$sort", new BsonDocument("_id", 1))
    };

        var result = await _bsonCollection
            .Aggregate<BsonDocument>(pipeline)
            .ToListAsync();

        return result
            .Where(x => x["_id"].BsonType == BsonType.String)
            .Select(x => x["_id"].AsString)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();
    }
}
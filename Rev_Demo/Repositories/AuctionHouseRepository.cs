using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Rev_Demo.DTOs;
using Rev_Demo.Request;
using System.Text.RegularExpressions;

namespace Rev_Demo.Repositories;

/// <summary>
/// Encapsulates MongoDB queries and projections for the AuctionHouse collection.
/// </summary>
public class AuctionHouseRepository : IAuctionHouseRepository
{

    private readonly IMongoCollection<BsonDocument> _bsonCollection;
    private readonly ILogger<AuctionHouseRepository> _logger;
    public AuctionHouseRepository(IOptions<Models.MongoDbSettings> settings, ILogger<AuctionHouseRepository> logger)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _bsonCollection = database.GetCollection<BsonDocument>(
            settings.Value.AuctionHouseCollectionName);
        _logger = logger;
    }



    public async Task<List<string>> GetAuctionHouseNamesAsync()
    {

        var collectionName = _bsonCollection.CollectionNamespace.CollectionName;
        _logger.LogDebug("Executing MongoDB aggregation pipeline to fetch distinct Auction House names from {CollectionName}.", collectionName);

        try
        {
            var pipeline = new List<BsonDocument>
    {
        // 1. Match documents where Name exists and is not empty
        new BsonDocument("$match",
            new BsonDocument("$and", new BsonArray
            {
                new BsonDocument("Name", new BsonDocument("$exists", true)),

                new BsonDocument("Name", new BsonDocument("$ne", ""))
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

            var result = await _bsonCollection.Aggregate<BsonDocument>(pipeline).ToListAsync();

            var names = result
                .Where(x => x.Contains("_id") && x["_id"].BsonType == BsonType.String)
                .Select(x => x["_id"].AsString)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            _logger.LogInformation("MongoDB aggregation on {CollectionName} returned {RawCount} grouped records and {ValidCount} valid names.",
            collectionName, result.Count, names.Count);

            return names;
        }
        catch (MongoException mongoEx)
        {
            _logger.LogError(mongoEx, "MongoDB error while aggregating Auction House names from {CollectionName}.", collectionName);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message, "Unexpected error in repository while fetching Auction House names from {CollectionName}.", collectionName);
            throw;
        }
    }


    public async Task<List<string>> GetLcuRuleTypesByNameAsync(string name)
    {

        var collectionName = _bsonCollection.CollectionNamespace.CollectionName;
        var trimmedName = name.Trim();

        _logger.LogDebug("Executing MongoDB aggregation pipeline to fetch LCU Rule Types for '{AuctionHouseName}' from {CollectionName}.",
            trimmedName, collectionName);

        try
        {
            var pipeline = new List<BsonDocument>
            { 
                // 1. Match Auction House by Name
                new BsonDocument("$match", new BsonDocument("Name", new BsonRegularExpression(
                    $"^{System.Text.RegularExpressions.Regex.Escape(name.Trim())}$", "i")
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

            var result = await _bsonCollection.Aggregate<BsonDocument>(pipeline).ToListAsync();

            var ruleTypes =  result
                .Where(x => x.Contains("_id") && x["_id"].BsonType == BsonType.String)
                .Select(x => x["_id"].AsString)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            _logger.LogInformation("MongoDB aggregation on {CollectionName} for '{AuctionHouseName}' returned {Count} distinct LCU Rule Types.",
            collectionName, trimmedName, ruleTypes.Count);

            return ruleTypes;

        }
        catch (MongoException mongoEx)
        {
            _logger.LogError(mongoEx, "MongoDB error while aggregating LCU Rule Types for '{AuctionHouseName}' from {CollectionName}.", trimmedName, collectionName);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message, "Unexpected error in repository while fetching LCU Rule Types for '{AuctionHouseName}' from {CollectionName}.", trimmedName, collectionName);
            throw;
        }
    }


    /// <summary>
    /// Extracts matching LCUConfiguration.FieldRules group(s) with Type at the top level
    /// and the corresponding Fields array underneath.
    /// </summary>
    public async Task<List<LcuRuleGroupResponseDto>> GetLcuFieldRulesByNameAsync(string name, string ruleType = "Map")
    {

        var collectionName = _bsonCollection.CollectionNamespace.CollectionName;
        var trimmedName = name.Trim();
        var trimmedRuleType = ruleType?.Trim();
        var filterByRuleType = !string.IsNullOrWhiteSpace(trimmedRuleType) && !trimmedRuleType.Equals("ALL", StringComparison.OrdinalIgnoreCase);

        _logger.LogDebug(
            "Executing MongoDB aggregation pipeline on {CollectionName} for '{AuctionHouseName}' (RuleType: '{RuleType}', FilterApplied: {FilterApplied}).",
            collectionName, trimmedName, trimmedRuleType ?? "null", filterByRuleType);


        try
        {
            var pipeline = new List<BsonDocument>
        {
            // 1. Match Auction House by Name (case-insensitive)
            new BsonDocument("$match", new BsonDocument("Name",
                new BsonRegularExpression($"^{System.Text.RegularExpressions.Regex.Escape(trimmedName)}$", "i"))),

            // 2. Unwind the FieldRules array (Map, ConditionalMap, etc.)
            new BsonDocument("$unwind", "$LCUConfiguration.FieldRules")
        };

            // 3. Filter to the requested ruleType (default: "Map") unless "ALL" is requested
            if (filterByRuleType)
            {
                pipeline.Add(new BsonDocument("$match", new BsonDocument("LCUConfiguration.FieldRules.Type",
                    new BsonRegularExpression($"^{System.Text.RegularExpressions.Regex.Escape(trimmedRuleType!)}$", "i"))));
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
                    "input": { "$ifNull": [ "$LCUConfiguration.FieldRules.Fields", [] ] },
                    "as": "f",
                    "in": {
                      "Source": "$$f.Source",
                      "Target": "$$f.Target",
                      "Default": "$$f.Default",

                      "Mapping": "$$f.Mapping",

                      "Transform": {
                        "$let": {
                          "vars": {
                            "transform": "$$f.Transform",
                            "first": {
                              "$arrayElemAt": [
                                { "$ifNull": [ "$$f.Transform", [] ] },
                                0
                              ]
                            }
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
                                          "From": {
                                            "$ifNull": [
                                              { "$arrayElemAt": [ "$$transform", 0 ] },
                                              ""
                                            ]
                                          },
                                          "To": {
                                            "$ifNull": [
                                              { "$arrayElemAt": [ "$$transform", 1 ] },
                                              ""
                                            ]
                                          }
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

            var result = await _bsonCollection
                .Aggregate<LcuRuleGroupResponseDto>(pipeline)
                .ToListAsync();

            _logger.LogInformation(
                "MongoDB aggregation on {CollectionName} for '{AuctionHouseName}' (RuleType: '{RuleType}') returned {GroupCount} rule group(s).",
                collectionName, trimmedName, trimmedRuleType ?? "ALL", result.Count);

            return result;
        }
        catch (MongoException mongoEx)
        {
            _logger.LogError(mongoEx.Message,
                "MongoDB error while fetching LCU field rules for '{AuctionHouseName}' (RuleType: '{RuleType}') from {CollectionName}.",
                trimmedName, trimmedRuleType ?? "ALL", collectionName);
            throw;
        }
        catch (FormatException formatEx)
        {
            // Catches BSON-to-DTO deserialization mismatches (e.g., unexpected field type in MongoDB)
            _logger.LogError(formatEx.Message,
                "BSON deserialization error mapping LcuRuleGroupResponseDto for '{AuctionHouseName}' (RuleType: '{RuleType}').",
                trimmedName, trimmedRuleType ?? "ALL");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message,
                "Unexpected error in repository while fetching LCU field rules for '{AuctionHouseName}' (RuleType: '{RuleType}') from {CollectionName}.",
                trimmedName, trimmedRuleType ?? "ALL", collectionName);
            throw;
        }
    }


    /// <summary>
    /// Adds new LCU field rules or updates existing rules based on Source
    /// </summary>
    /// <param name="name"></param>
    /// <param name="ruleType"></param>
    /// <param name="fields"></param>
    /// <returns></returns>
    public async Task<bool> AddOrUpdateLcuFieldRulesAsync(string name, string ruleType, List<LcuFieldRuleUpdateDto> fields)
    {
        var collectionName = _bsonCollection.CollectionNamespace.CollectionName;

        // 1. Validate input.
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(ruleType) || ruleType.Equals("ALL", StringComparison.OrdinalIgnoreCase) ||
            fields == null || fields.Count == 0)
        {
            _logger.LogWarning("Repository validation failed in AddOrUpdateLcuFieldRulesAsync for '{AuctionHouseName}' (RuleType: '{RuleType}').",
            name, ruleType);
            return false;
        }

        var trimmedName = name.Trim();
        var trimmedRuleType = ruleType.Trim();

        _logger.LogDebug(
            "Searching {CollectionName} for Auction House '{AuctionHouseName}' to upsert {FieldCount} rule(s) in RuleType '{RuleType}'.",
            collectionName, trimmedName, fields.Count, trimmedRuleType);

        try
        {
            // 2. Find Auction House by name.
            var filter = Builders<BsonDocument>.Filter.Regex("Name", new BsonRegularExpression($"^{Regex.Escape(name)}$", "i"));

            var auctionHouse = await _bsonCollection.Find(filter).FirstOrDefaultAsync();

            if (auctionHouse == null)
            {
                _logger.LogWarning("Auction House '{AuctionHouseName}' not found in {CollectionName}.", trimmedName, collectionName);
                return false;
            }

            // 3. Find LCUConfiguration.FieldRules.
            if (!auctionHouse.TryGetValue("LCUConfiguration", out var configValue) || !configValue.IsBsonDocument)
            {
                _logger.LogWarning("Auction House '{AuctionHouseName}' is missing a valid LCUConfiguration document.", trimmedName);
                return false;
            }

            var configuration = configValue.AsBsonDocument;

            if (!configuration.TryGetValue("FieldRules", out var rulesValue) || !rulesValue.IsBsonArray)
            {
                _logger.LogWarning("Auction House '{AuctionHouseName}' is missing a valid FieldRules array.", trimmedName);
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
            {
                _logger.LogWarning("RuleType '{RuleType}' was not found under LCUConfiguration.FieldRules for '{AuctionHouseName}'.",
                    trimmedRuleType, trimmedName);
                return false;
            }

            // 5. Get existing Fields array.
            if (!rule.TryGetValue("Fields", out var existingFieldsValue) || !existingFieldsValue.IsBsonArray)
            {
                rule["Fields"] = new BsonArray();
            }

            var existingFields = rule["Fields"].AsBsonArray;
            int updatedCount = 0;
            int insertedCount = 0;

            // 6. Add or update fields using Source as identifier.
            foreach (var item in fields)
            {
                if (string.IsNullOrWhiteSpace(item.Source) || string.IsNullOrWhiteSpace(item.Target))
                {
                    _logger.LogWarning("Encountered field item with empty Source or Target while updating '{AuctionHouseName}' ({RuleType}).",
                    trimmedName, trimmedRuleType);
                    return false;
                }

                var trimmedSource = item.Source.Trim();
                var trimmedTarget = item.Target.Trim();

                // Convert TransformDto list into BSON array.
                BsonArray transformArray = new BsonArray();

                if (item.Transform != null)
                {
                    foreach (var transform in item.Transform)
                    {
                        transformArray.Add(new BsonDocument
                {
                    { "From", transform.From ?? string.Empty },
                    { "To", transform.To ?? string.Empty }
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
                    insertedCount++;
                }
            }

            // 7. Save modified Auction House document.
            var idFilter = Builders<BsonDocument>.Filter.Eq("_id", auctionHouse["_id"]);

            var result = await _bsonCollection.ReplaceOneAsync(idFilter, auctionHouse);

            _logger.LogInformation(
            "Updated Auction House '{AuctionHouseName}' in {CollectionName} (RuleType: '{RuleType}'): {InsertedCount} inserted, {UpdatedCount} updated, MatchedCount: {MatchedCount}.",
            trimmedName, collectionName, trimmedRuleType, insertedCount, updatedCount, result.MatchedCount);

            return result.MatchedCount > 0;
        }
        catch (MongoException mongoEx)
        {
            _logger.LogError(mongoEx.Message,
                "MongoDB error while upserting LCU field rules for '{AuctionHouseName}' (RuleType: '{RuleType}') in {CollectionName}.",
                trimmedName, trimmedRuleType, collectionName);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message,
                "Unexpected error in repository while upserting LCU field rules for '{AuctionHouseName}' (RuleType: '{RuleType}') in {CollectionName}.",
                trimmedName, trimmedRuleType, collectionName);
            throw;
        }
    }


    /// <summary>
    /// Deletes an LCU field rule based on Auction House name, RuleType, and Source
    /// </summary>
    public async Task<bool> DeleteLcuFieldRuleAsync(string name, string ruleType, string source)
    {
        var collectionName = _bsonCollection.CollectionNamespace.CollectionName;
        // 1. Validate input.
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(ruleType) || string.IsNullOrWhiteSpace(source) ||
            ruleType.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning(
            "Repository validation failed in DeleteLcuFieldRuleAsync (AuctionHouse: '{AuctionHouseName}', RuleType: '{RuleType}', Source: '{Source}').",
            name, ruleType, source);
            return false;
        }

        var trimmedName = name.Trim();
        var trimmedRuleType = ruleType.Trim();
        var trimmedSource = source.Trim();

        _logger.LogDebug(
        "Searching {CollectionName} for Auction House '{AuctionHouseName}' to delete Source '{Source}' under RuleType '{RuleType}'.",
        collectionName, trimmedName, trimmedSource, trimmedRuleType);

        try
        {
            // 2. Find Auction House by name.
            var filter = Builders<BsonDocument>.Filter.Regex(
                "Name",
                new BsonRegularExpression(
                    $"^{Regex.Escape(trimmedName)}$",
                    "i"
                )
            );

            var auctionHouse = await _bsonCollection.Find(filter).FirstOrDefaultAsync();

            if (auctionHouse == null)
            {
                _logger.LogWarning("Auction House '{AuctionHouseName}' not found in {CollectionName}.", trimmedName, collectionName);
                return false;
            }

            // 3. Get LCUConfiguration.
            if (!auctionHouse.TryGetValue("LCUConfiguration", out var configValue) || !configValue.IsBsonDocument)
            {
                _logger.LogWarning("Auction House '{AuctionHouseName}' is missing a valid LCUConfiguration document.", trimmedName);
                return false;
            }

            var configuration = configValue.AsBsonDocument;

            // 4. Get FieldRules array.
            if (!configuration.TryGetValue("FieldRules", out var rulesValue) || !rulesValue.IsBsonArray)
            {
                _logger.LogWarning("Auction House '{AuctionHouseName}' is missing a valid LCUConfiguration.FieldRules array.", trimmedName);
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
                        trimmedRuleType,
                        StringComparison.OrdinalIgnoreCase
                    )
                );

            if (rule == null)
            {
                _logger.LogWarning("RuleType '{RuleType}' was not found under LCUConfiguration.FieldRules for '{AuctionHouseName}'.",
                    trimmedRuleType, trimmedName);
                return false;
            }

            // 6. Get Fields array.
            if (!rule.TryGetValue("Fields", out var fieldsValue) || !fieldsValue.IsBsonArray)
            {
                _logger.LogWarning("RuleType '{RuleType}' for Auction House '{AuctionHouseName}' is missing a valid Fields array.",
                    trimmedRuleType, trimmedName);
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
                            trimmedSource,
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
            {
                _logger.LogWarning("Source '{Source}' was not found under RuleType '{RuleType}' for Auction House '{AuctionHouseName}'.",
                    trimmedSource, trimmedRuleType, trimmedName);
                return false;
            }

            // 8. Remove the complete field object.
            existingFields.RemoveAt(fieldIndex);

            // 9. Save updated Auction House document.
            var idFilter = Builders<BsonDocument>.Filter.Eq("_id", auctionHouse["_id"]);

            var result = await _bsonCollection.ReplaceOneAsync(idFilter, auctionHouse);

            _logger.LogInformation(
                "Deleted Source '{Source}' from RuleType '{RuleType}' in Auction House '{AuctionHouseName}' ({CollectionName}). MatchedCount: {MatchedCount}, ModifiedCount: {ModifiedCount}.",
                trimmedSource, trimmedRuleType, trimmedName, collectionName, result.MatchedCount, result.ModifiedCount);

            return result.MatchedCount > 0;
        }
        catch (MongoException mongoEx)
        {
            _logger.LogError(mongoEx.Message,
                "MongoDB error while deleting Source '{Source}' from RuleType '{RuleType}' for Auction House '{AuctionHouseName}' in {CollectionName}.",
                trimmedSource, trimmedRuleType, trimmedName, collectionName);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message,
                "Unexpected error in repository while deleting Source '{Source}' from RuleType '{RuleType}' for Auction House '{AuctionHouseName}' in {CollectionName}.",
                trimmedSource, trimmedRuleType, trimmedName, collectionName);
            throw;
        }
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="name"></param>
    /// <param name="ruleType"></param>
    /// <param name="fields"></param>
    /// <returns></returns>
    public async Task<bool> AddOrUpdateFormatArrayMapAsync(
    string name,
    string ruleType,
    List<FormatArrayMapUpdateDto> fields)
    {
        _logger.LogDebug(
            "Starting AddOrUpdateFormatArrayMapAsync in repository for '{AuctionHouseName}' (RuleType: '{RuleType}').",
            name, ruleType);

        try
        {
            // Find Auction House.
            var filter = Builders<BsonDocument>.Filter.Regex(
                "Name",
                new BsonRegularExpression($"^{Regex.Escape(name)}$", "i"));

            var auctionHouse = await _bsonCollection
                .Find(filter)
                .FirstOrDefaultAsync();

            if (auctionHouse == null)
            {
                _logger.LogWarning(
                    "Auction House '{AuctionHouseName}' was not found.",
                    name);

                return false;
            }

            // Get LCUConfiguration.
            if (!auctionHouse.Contains("LCUConfiguration") ||
                !auctionHouse["LCUConfiguration"].IsBsonDocument)
            {
                throw new InvalidOperationException(
                    "LCUConfiguration was not found.");
            }

            var lcuConfiguration = auctionHouse["LCUConfiguration"].AsBsonDocument;

            // Get FieldRules.
            if (!lcuConfiguration.Contains("FieldRules") ||
                !lcuConfiguration["FieldRules"].IsBsonArray)
            {
                throw new InvalidOperationException(
                    "FieldRules was not found.");
            }

            var fieldRules = lcuConfiguration["FieldRules"].AsBsonArray;

            // Find the requested RuleType.
            var ruleGroup = fieldRules
                .OfType<BsonDocument>()
                .FirstOrDefault(x =>
                    x.GetValue("Type", "").AsString.Equals(
                        ruleType,
                        StringComparison.OrdinalIgnoreCase));

            if (ruleGroup == null)
            {
                _logger.LogWarning(
                    "RuleType '{RuleType}' was not found for Auction House '{AuctionHouseName}'.",
                    ruleType, name);

                return false;
            }

            // Get or create Fields array.
            if (!ruleGroup.Contains("Fields") ||
                !ruleGroup["Fields"].IsBsonArray)
            {
                ruleGroup["Fields"] = new BsonArray();
            }

            var existingFields = ruleGroup["Fields"].AsBsonArray;

            int addedCount = 0;
            int updatedCount = 0;

            foreach (var field in fields)
            {
                // Find parent field by Source.
                var existingField = existingFields
                    .OfType<BsonDocument>()
                    .FirstOrDefault(x =>
                        x.GetValue("Source", "").AsString.Equals(
                            field.Source,
                            StringComparison.OrdinalIgnoreCase));

                if (existingField == null)
                {
                    // Create a new parent field.
                    existingField = new BsonDocument
                {
                    { "Source", field.Source },
                    { "Target", field.Target }
                };

                    // Add Mapping only when actual child mappings exist.
                    existingFields.Add(existingField);

                    addedCount++;
                }
                else
                {
                    // Update existing parent field.
                    existingField["Target"] = field.Target;

                    updatedCount++;
                }

                // If Mapping is null or empty, do not create empty child objects.
                if (field.Mapping == null || !field.Mapping.Any())
                {
                    continue;
                }

                // Get or create the Mapping array.
                if (!existingField.Contains("Mapping") ||
                    !existingField["Mapping"].IsBsonArray)
                {
                    existingField["Mapping"] = new BsonArray();
                }

                var existingMappings = existingField["Mapping"].AsBsonArray;

                foreach (var mapping in field.Mapping)
                {
                    var childSource = mapping.Source?.Trim();
                    var childDefault = mapping.Default?.Trim();
                    var childTarget = mapping.Target?.Trim();

                    // Ignore completely empty child mapping objects.
                    if (string.IsNullOrWhiteSpace(childSource) &&
                        string.IsNullOrWhiteSpace(childDefault) &&
                        string.IsNullOrWhiteSpace(childTarget))
                    {
                        continue;
                    }

                    // Source and Target are used to identify a source-based mapping.
                    // Default and Target are used to identify a default-based mapping.
                    BsonDocument? existingMapping;

                    if (!string.IsNullOrWhiteSpace(childSource))
                    {
                        existingMapping = existingMappings
                            .OfType<BsonDocument>()
                            .FirstOrDefault(x =>
                                x.GetValue("Source", "").AsString.Equals(
                                    childSource,
                                    StringComparison.OrdinalIgnoreCase));
                    }
                    else
                    {
                        existingMapping = existingMappings
                            .OfType<BsonDocument>()
                            .FirstOrDefault(x =>
                                x.GetValue("Default", "").AsString.Equals(
                                    childDefault ?? "",
                                    StringComparison.OrdinalIgnoreCase) &&
                                x.GetValue("Target", "").AsString.Equals(
                                    childTarget ?? "",
                                    StringComparison.OrdinalIgnoreCase));
                    }

                    // Build Transform as an array of From/To documents.
                    var transformArray = new BsonArray();

                    if (mapping.Transform != null)
                    {
                        foreach (var transform in mapping.Transform)
                        {
                            transformArray.Add(new BsonDocument
                        {
                            { "From", transform.From },
                            { "To", transform.To }
                        });
                        }
                    }

                    if (existingMapping != null)
                    {
                        // Update existing child mapping.
                        if (!string.IsNullOrWhiteSpace(childSource))
                        {
                            existingMapping["Source"] = childSource;

                            // Source is provided, so remove Default.
                            existingMapping.Remove("Default");
                        }
                        else
                        {
                            // Default is used instead of Source.
                            existingMapping.Remove("Source");
                            existingMapping["Default"] = childDefault;
                        }

                        existingMapping["Target"] = childTarget;

                        if (transformArray.Count > 0)
                        {
                            existingMapping["Transform"] = transformArray;
                        }
                        else
                        {
                            existingMapping.Remove("Transform");
                        }
                    }
                    else
                    {
                        // Insert new child mapping.
                        var newMapping = new BsonDocument();

                        if (!string.IsNullOrWhiteSpace(childSource))
                        {
                            newMapping.Add("Source", childSource);
                        }
                        else
                        {
                            newMapping.Add("Default", childDefault);
                        }

                        newMapping.Add("Target", childTarget);

                        if (transformArray.Count > 0)
                        {
                            newMapping.Add("Transform", transformArray);
                        }

                        existingMappings.Add(newMapping);
                    }
                }
            }

            // Save the updated Auction House document.
            var idFilter = Builders<BsonDocument>.Filter.Eq(
                "_id",
                auctionHouse["_id"]);

            var result = await _bsonCollection.ReplaceOneAsync(
                idFilter,
                auctionHouse);

            _logger.LogDebug(
                "Repository completed AddOrUpdateFormatArrayMapAsync for '{AuctionHouseName}'. Added: {AddedCount}, Updated: {UpdatedCount}.",
                name, addedCount, updatedCount);

            return result.ModifiedCount > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error occurred in AuctionHouseRepository.AddOrUpdateFormatArrayMapAsync for '{AuctionHouseName}' (RuleType: '{RuleType}').",
                name, ruleType);

            throw;
        }
    }


}
using Microsoft.AspNetCore.Mvc;
using Rev_Demo.DTOs;
using Rev_Demo.Request;
using Rev_Demo.Services.IServices;

namespace Rev_Demo.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuctionHouseController : ControllerBase
    {


        private readonly IAuctionHouseService _auctionHouseService;
        private readonly ILogger<AuctionHouseController> _logger;

        public AuctionHouseController(IAuctionHouseService auctionHouseService, ILogger<AuctionHouseController> logger)
        {
            _auctionHouseService = auctionHouseService;
            _logger = logger;
        }


        /// <summary>
        /// Gets all Auction House names.
        /// </summary>
        [HttpGet("names")]
        public async Task<ActionResult<List<string>>> GetAuctionHouseNames()
        {
            _logger.LogInformation("Fetching all Auction House names.");

            try
            {
                var result = await _auctionHouseService.GetAuctionHouseNamesAsync();

                if (result == null || result.Count == 0)
                {
                    _logger.LogWarning("No Auction House names were found in the database.");
                    return NotFound(new { message = "No Auction Houses found." });
                }

                _logger.LogInformation("Successfully retrieved {Count} Auction House names.", result.Count);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while fetching Auction House names.");
                return StatusCode(500, new { message = "An error occurred while processing your request." });
            }
        }


        /// <summary>
        /// Gets all available LCU Rule Types for a specific Auction House.
        /// </summary>
        [HttpGet("by-name/{name}/rule-types")]
        public async Task<ActionResult<List<string>>> GetLcuRuleTypesByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new { message = "Auction House name is required." });

            var trimmedName = name.Trim();
            _logger.LogInformation("HTTP GET request received to fetch LCU Rule Types for Auction House '{AuctionHouseName}'.", trimmedName);

            try
            {
                var result = await _auctionHouseService.GetLcuRuleTypesByNameAsync(trimmedName);

                if (result == null || result.Count == 0)
                {
                    _logger.LogWarning("No LCU Rule Types found for Auction House '{AuctionHouseName}'.", trimmedName);
                    return NotFound(new
                    {
                        message = $"No Rule Types found for Auction House '{trimmedName}'."
                    });
                }

                _logger.LogInformation("Successfully retrieved {Count} LCU Rule Types for Auction House '{AuctionHouseName}'.",
                    result.Count, trimmedName);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while fetching LCU Rule Types for Auction House '{AuctionHouseName}'.", trimmedName);
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while processing your request." });
            }
        }



        /// <summary>
        /// GET: api/auctionhouse/by-name/{name}/lcu-configuration?ruleType=Map
        /// Returns the rule group(s) with "type" once at the top followed by the "fields" array.
        /// </summary>
        [HttpGet("by-name/{name}/lcu-configuration")]
        public async Task<ActionResult<List<LcuRuleGroupResponseDto>>> GetLcuConfigurationByName(
            string name,
            [FromQuery] string ruleType = "Map")
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                _logger.LogWarning("GetLcuConfigurationByName called with an empty or whitespace Auction House name.");
                return BadRequest(new { message = "Auction House name is required." });
            }

            var trimmedName = name.Trim();
            var effectiveRuleType = string.IsNullOrWhiteSpace(ruleType) ? "Map" : ruleType.Trim();

            _logger.LogInformation("HTTP GET request received for LCU configuration of Auction House '{AuctionHouseName}' with RuleType '{RuleType}'.",
                trimmedName, effectiveRuleType);


            try
            {
                var result = await _auctionHouseService.GetLcuFieldRulesByNameAsync(trimmedName, effectiveRuleType);

                if (result is null || result.Count == 0)
                {
                    _logger.LogWarning("No '{RuleType}' rules found for Auction House '{AuctionHouseName}'.", effectiveRuleType, trimmedName);

                    return NotFound(new { message = $"No '{effectiveRuleType}' rules found for Auction House '{trimmedName}'." });
                }

                _logger.LogInformation(
                    "Successfully retrieved {GroupCount} LCU rule group(s) (RuleType: '{RuleType}') for Auction House '{AuctionHouseName}'.",
                    result.Count, effectiveRuleType, trimmedName);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message,
                    "Unhandled error occurred while fetching LCU configuration for Auction House '{AuctionHouseName}' with RuleType '{RuleType}'.",
                    trimmedName, effectiveRuleType);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An internal error occurred while retrieving LCU configuration."
                });
            }
        }


        /// <summary>
        /// Adds new LCU field rules or updates existing rules based on Source
        /// </summary>
        [HttpPut("by-name/{name}/lcu-configuration/{ruleType}")]
        public async Task<IActionResult> AddOrUpdateLcuFieldRules(string name, string ruleType, [FromBody] List<LcuFieldRuleUpdateDto> fields)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(ruleType) ||
                ruleType.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning(
                    "AddOrUpdateLcuFieldRules rejected due to invalid Auction House name '{AuctionHouseName}' or RuleType '{RuleType}'.",
            name, ruleType);
                return BadRequest(new
                {
                    message = "Valid Auction House name and RuleType are required."
                });
            }

            if (fields == null || fields.Count == 0)
            {
                _logger.LogWarning("AddOrUpdateLcuFieldRules rejected for '{AuctionHouseName}' ({RuleType}): empty fields payload.",
                    name.Trim(), ruleType.Trim());

                return BadRequest(new
                {
                    message = "At least one field is required."
                });
            }

            if (fields.Any(x =>
                string.IsNullOrWhiteSpace(x.Source) || string.IsNullOrWhiteSpace(x.Target)))
            {
                _logger.LogWarning(
                    "AddOrUpdateLcuFieldRules rejected for '{AuctionHouseName}' ({RuleType}): one or more items missing Source or Target.",

            name.Trim(), ruleType.Trim());
                return BadRequest(new
                {
                    message = "Source and Target are required."
                });
            }

            // Reject duplicate Source values in the same request.
            var duplicateSources = fields
                .GroupBy(x => x.Source?.Trim(), StringComparer.OrdinalIgnoreCase)
                .Any(g => g.Count() > 1);

            if (duplicateSources)
            {
                _logger.LogWarning(
                    "AddOrUpdateLcuFieldRules rejected for '{AuctionHouseName}' ({RuleType}): duplicate Source values found in payload.",
                    name.Trim(), ruleType.Trim());

                return BadRequest(new
                {
                    message = "Duplicate Source values are not allowed."
                });
            }

            var trimmedName = name.Trim();
            var trimmedRuleType = ruleType.Trim();

            _logger.LogInformation(
                "HTTP PUT request received to upsert {FieldCount} LCU field rule(s) for Auction House '{AuctionHouseName}' under RuleType '{RuleType}'.",
                fields.Count, trimmedName, trimmedRuleType);

            try
            {
                var result = await _auctionHouseService.AddOrUpdateLcuFieldRulesAsync(trimmedName, trimmedRuleType, fields);

                if (!result)
                {
                    _logger.LogWarning("Failed to upsert LCU field rules: Auction House '{AuctionHouseName}' or RuleType '{RuleType}' was not found.",
                        trimmedName, trimmedRuleType);

                    return NotFound(new
                    {
                        message = $"Auction House '{trimmedName}' or RuleType '{trimmedRuleType}' was not found."
                    });
                }

                _logger.LogInformation(
                    "Successfully upserted {FieldCount} LCU field rule(s) for Auction House '{AuctionHouseName}' under RuleType '{RuleType}'.",
                    fields.Count, trimmedName, trimmedRuleType);

                return Ok(new
                {
                    message = "LCU Field Rules added or updated successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message,
                    "Unhandled error occurred while upserting LCU field rules for Auction House '{AuctionHouseName}' under RuleType '{RuleType}'.",
                    trimmedName, trimmedRuleType);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An internal error occurred while saving LCU Field Rules."
                });
            }
        }


        /// <summary>
        /// Deletes an LCU field rule based on Auction House name, RuleType, and Source.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="ruleType"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        [HttpDelete("by-name/{name}/lcu-configuration/{ruleType}/field/{source}")]
        public async Task<IActionResult> DeleteLcuFieldRule(string name, string ruleType, string source)
        {
            // 1. Validate input.
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(ruleType) || string.IsNullOrWhiteSpace(source) ||
                ruleType.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning(
                    "DeleteLcuFieldRule rejected due to invalid parameters (AuctionHouse: '{AuctionHouseName}', RuleType: '{RuleType}', Source: '{Source}').",
                    name, ruleType, source);

                return BadRequest(new
                {
                    message = "Valid Auction House name, RuleType and Source are required."
                });
            }

            var trimmedName = name.Trim();
            var trimmedRuleType = ruleType.Trim();
            var trimmedSource = source.Trim();

            _logger.LogInformation(
                "HTTP DELETE request received to remove LCU field rule '{Source}' from Auction House '{AuctionHouseName}' under RuleType '{RuleType}'.",
                trimmedSource, trimmedName, trimmedRuleType);

            try
            {
                // 2. Call service.
                var result = await _auctionHouseService.DeleteLcuFieldRuleAsync(trimmedName, trimmedRuleType, trimmedSource);

                // 3. Check result.
                if (!result)
                {
                    _logger.LogWarning(
                        "DeleteLcuFieldRule failed: Auction House '{AuctionHouseName}', RuleType '{RuleType}', or Source '{Source}' was not found.",
                        trimmedName, trimmedRuleType, trimmedSource);

                    return NotFound(new
                    {
                        message = $"Auction House '{trimmedName}', RuleType '{trimmedRuleType}', or Source '{trimmedSource}' was not found."
                    });
                }

                // 4. Return success.
                _logger.LogInformation(
                    "Successfully deleted LCU field rule '{Source}' from Auction House '{AuctionHouseName}' under RuleType '{RuleType}'.",
                    trimmedSource, trimmedName, trimmedRuleType);

                return Ok(new
                {
                    message = "LCU Field Rule deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message,
                    "Unhandled error occurred while deleting LCU field rule '{Source}' for Auction House '{AuctionHouseName}' under RuleType '{RuleType}'.",
                    trimmedSource, trimmedName, trimmedRuleType);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An internal error occurred while deleting the LCU Field Rule."
                });
            }
        }



        /// <summary>
        /// Adds or updates FormatArrayMap field rules for an Auction House.
        /// Parent fields are matched by Source.
        /// Child mappings are matched by Source, or by Default and Target
        /// when Source is not provided.
        /// </summary>
        [HttpPut("by-name/{name}/lcu-configuration/{ruleType}/format-array-map")]
        public async Task<IActionResult> AddOrUpdateFormatArrayMap(string name,string ruleType,[FromBody] List<FormatArrayMapUpdateDto> fields)
        {
            _logger.LogDebug(
                "Starting AddOrUpdateFormatArrayMap for Auction House '{AuctionHouseName}' (RuleType: '{RuleType}').",
                name, ruleType);

            try
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    return BadRequest("Auction House name is required.");
                }

                if (string.IsNullOrWhiteSpace(ruleType))
                {
                    return BadRequest("RuleType is required.");
                }

                if (ruleType.Equals("ALL", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("ALL is not allowed for FormatArrayMap updates.");
                }

                if (!ruleType.Equals(
                        "FormatArrayMap",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("RuleType must be FormatArrayMap.");
                }

                if (fields == null || fields.Count == 0)
                {
                    return BadRequest("At least one parent field is required.");
                }

                // Validate parent fields.
                foreach (var field in fields)
                {
                    if (string.IsNullOrWhiteSpace(field.Source))
                    {
                        return BadRequest("Parent Source is required.");
                    }

                    if (string.IsNullOrWhiteSpace(field.Target))
                    {
                        return BadRequest("Parent Target is required.");
                    }

                    // Ignore empty child mapping rows.
                    field.Mapping = field.Mapping?
                        .Where(m =>
                            !string.IsNullOrWhiteSpace(m.Source) ||
                            !string.IsNullOrWhiteSpace(m.Default) ||
                            !string.IsNullOrWhiteSpace(m.Target))
                        .ToList();

                    if (field.Mapping == null)
                    {
                        continue;
                    }

                    foreach (var mapping in field.Mapping)
                    {
                        if (string.IsNullOrWhiteSpace(mapping.Target))      
                        {
                            return BadRequest(
                                "Child mapping Target is required.");
                        }

                        if (string.IsNullOrWhiteSpace(mapping.Source) &&
                            string.IsNullOrWhiteSpace(mapping.Default))
                        {
                            return BadRequest(
                                "Either Source or Default is required for each child mapping.");
                        }

                        // Source and Default cannot both be provided.
                        if (!string.IsNullOrWhiteSpace(mapping.Source) &&
                            !string.IsNullOrWhiteSpace(mapping.Default))
                        {
                            return BadRequest(
                                "Provide either Source or Default, not both.");
                        }
                    }
                }

                // Check duplicate parent Sources.
                var duplicateParentSource = fields
                    .GroupBy(x => x.Source.Trim(),
                        StringComparer.OrdinalIgnoreCase)
                    .Any(g => g.Count() > 1);

                if (duplicateParentSource)
                {
                    return BadRequest(
                        "Duplicate parent Source values are not allowed.");
                }

                var result = await _auctionHouseService
                    .AddOrUpdateFormatArrayMapAsync(name, ruleType, fields);

                if (!result)
                {
                    return NotFound(
                        $"Unable to update FormatArrayMap for Auction House '{name}'.");
                }

                _logger.LogDebug(
                    "Successfully completed AddOrUpdateFormatArrayMap for '{AuctionHouseName}'.",
                    name);

                return Ok(
                    "FormatArrayMap field rules added or updated successfully.");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Validation error in AddOrUpdateFormatArrayMap for '{AuctionHouseName}'.",
                    name);

                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error occurred in AddOrUpdateFormatArrayMap for '{AuctionHouseName}'.",
                    name);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An error occurred while updating FormatArrayMap field rules.");
            }
        }



        /// <summary>
        /// Deletes an entire parent field from FormatArrayMap,
        /// including all its child mappings.
        /// </summary>
        [HttpDelete("by-name/{name}/lcu-configuration/{ruleType}/format-array-map/parent/{parentSource}")]
        public async Task<IActionResult> DeleteFormatArrayMapParent(string name,string ruleType,string parentSource)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Auction House name is required.");

            if (string.IsNullOrWhiteSpace(ruleType) ||!ruleType.Equals("FormatArrayMap", StringComparison.OrdinalIgnoreCase))
                return BadRequest("RuleType must be FormatArrayMap.");

            if (string.IsNullOrWhiteSpace(parentSource))
                return BadRequest("Parent Source is required.");

            try
            {
                var result = await _auctionHouseService.DeleteFormatArrayMapParentAsync(name, ruleType, parentSource);

                if (!result) return NotFound("Parent field not found.");

                return Ok("FormatArrayMap parent field and its mappings deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Error deleting FormatArrayMap parent field for '{AuctionHouseName}'.", name);

                return StatusCode(500, "An error occurred while deleting the FormatArrayMap parent field.");
            }
        }


        /// <summary>
        /// Deletes a specific child mapping from a FormatArrayMap parent field.
        /// </summary>
        [HttpDelete("by-name/{name}/lcu-configuration/{ruleType}/format-array-map/parent/{parentSource}/mapping")]
        public async Task<IActionResult> DeleteFormatArrayMapChild(string name,string ruleType,string parentSource,
                                                                  [FromQuery] string? mappingSource,
                                                                  [FromQuery] string? mappingDefault,
                                                                  [FromQuery] string? mappingTarget)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Auction House name is required.");

            if (!string.Equals(ruleType, "FormatArrayMap",StringComparison.OrdinalIgnoreCase))
                return BadRequest("RuleType must be FormatArrayMap.");

            if (string.IsNullOrWhiteSpace(parentSource))
                return BadRequest("Parent Source is required.");

            // Identify child mapping using Source OR Default + Target.
            bool hasSource = !string.IsNullOrWhiteSpace(mappingSource);
            bool hasDefault = !string.IsNullOrWhiteSpace(mappingDefault);
            bool hasTarget = !string.IsNullOrWhiteSpace(mappingTarget);

            if (hasSource && (hasDefault || hasTarget))
                return BadRequest("Provide either Mapping Source or Default with Target, not both.");

            if (!hasSource && (!hasDefault || !hasTarget))
                return BadRequest("Provide Mapping Source or both Mapping Default and Target.");

            try
            {
                var result = await _auctionHouseService.DeleteFormatArrayMapChildAsync(name,ruleType,parentSource,mappingSource,mappingDefault,mappingTarget);

                if (!result)
                    return NotFound("Child mapping not found.");

                return Ok("FormatArrayMap child mapping deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting FormatArrayMap child mapping for '{AuctionHouseName}'.", name);

                return StatusCode(500,
                    "An error occurred while deleting the FormatArrayMap child mapping.");
            }
        }


    }
}

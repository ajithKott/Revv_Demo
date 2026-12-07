using Microsoft.AspNetCore.Mvc;
using Rev_Demo.DTOs;
using Rev_Demo.Request;
using Rev_Demo.Services.IServices;
using Serilog;

namespace Rev_Demo.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuctionHouseController : ControllerBase
    {


        private readonly IAuctionHouseService _auctionHouseService;

        public AuctionHouseController(IAuctionHouseService auctionHouseService)
        {
            _auctionHouseService = auctionHouseService;
        }


        /// <summary>
        /// Gets all Auction House names.
        /// </summary>
        [HttpGet("names")]
        public async Task<ActionResult<List<string>>> GetAuctionHouseNames()
        {
            var result = await _auctionHouseService.GetAuctionHouseNamesAsync();

            if (result == null || result.Count == 0)
                return NotFound(new { message = "No Auction Houses found." });

            return Ok(result);
        }


        /// <summary>
        /// Gets all available LCU Rule Types for a specific Auction House.
        /// </summary>
        [HttpGet("by-name/{name}/rule-types")]
        public async Task<ActionResult<List<string>>> GetLcuRuleTypesByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new { message = "Auction House name is required." });

            var result = await _auctionHouseService.GetLcuRuleTypesByNameAsync(name);

            if (result == null || result.Count == 0)
                return NotFound(new
                {
                    message = $"No Rule Types found for Auction House '{name}'."
                });

            return Ok(result);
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
            var result = await _auctionHouseService.GetLcuFieldRulesByNameAsync(name, ruleType);

            if (result is null || result.Count == 0)
                return NotFound(new { message = $"No '{ruleType}' rules found for Auction House '{name}'." });

            return Ok(result);
        }


        /// <summary>
        /// Adds new LCU field rules or updates existing rules based on Source
        /// </summary>
        /// <param name="name"></param>
        /// <param name="ruleType"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        [HttpPut("by-name/{name}/lcu-configuration/{ruleType}")]
        public async Task<IActionResult> AddOrUpdateLcuFieldRules(string name,string ruleType,[FromBody] List<LcuFieldRuleUpdateDto> fields)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(ruleType) ||
                ruleType.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    message = "Valid Auction House name and RuleType are required."
                });
            }

            if (fields == null || fields.Count == 0)
            {
                return BadRequest(new
                {
                    message = "At least one field is required."
                });
            }

            if (fields.Any(x =>
                string.IsNullOrWhiteSpace(x.Source) ||
                string.IsNullOrWhiteSpace(x.Target)))
            {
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
                return BadRequest(new
                {
                    message = "Duplicate Source values are not allowed."
                });
            }

            var result = await _auctionHouseService
                .AddOrUpdateLcuFieldRulesAsync(name, ruleType, fields);

            if (!result)
            {
                return NotFound(new
                {
                    message = $"Auction House '{name}' or RuleType '{ruleType}' was not found."
                });
            }

            return Ok(new
            {
                message = "LCU Field Rules added or updated successfully."
            });
        }


        /// <summary>
        /// Deletes an LCU field rule based on Auction House name, RuleType, and Source.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="ruleType"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        [HttpDelete("by-name/{name}/lcu-configuration/{ruleType}/field/{source}")]
        public async Task<IActionResult> DeleteLcuFieldRule(string name,string ruleType,string source)
        {
            // 1. Validate input.
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(ruleType) ||
                string.IsNullOrWhiteSpace(source) ||
                ruleType.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    message = "Valid Auction House name, RuleType and Source are required."
                });
            }

            // 2. Call service.
            var result = await _auctionHouseService.DeleteLcuFieldRuleAsync(name, ruleType, source);

            // 3. Check result.
            if (!result)
            {
                return NotFound(new
                {
                    message = $"Auction House '{name}', RuleType '{ruleType}', or Source '{source}' was not found."
                });
            }

            // 4. Return success.
            return Ok(new
            {
                message = "LCU Field Rule deleted successfully."
            });
        }
    }
    }

using Microsoft.AspNetCore.Mvc;
using Rev_Demo.DTOs;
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
        /// GET: api/auctionhouse/by-name/{name}/lcu-configuration?ruleType=Map
        /// Returns ONLY the flattened list of field rules for the specified ruleType (defaults to "Map").
        /// </summary>
        [HttpGet("by-name/{name}/lcu-configuration")]
        public async Task<ActionResult<List<LcuFieldRuleDto>>> GetLcuConfigurationByName(
            string name,
            [FromQuery] string ruleType = "Map")
        {
            var result = await _auctionHouseService.GetLcuFieldRulesByNameAsync(name, ruleType);

            if (result is null || result.Count == 0)
                return NotFound(new { message = $"No '{ruleType}' rules found for Auction House '{name}'." });

            return Ok(result);
        }


        
    }
}

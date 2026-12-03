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
        /// GET: api/auctionhouse
        /// Returns all Auction Houses (summary metadata) for frontend dropdown selectors.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<LcuConfigurationResponseDto>>> GetAll()
        {
            Serilog.Log.Information("Get All starts .");
            var results = await _auctionHouseService.GetAllAuctionHousesAsync();
            return Ok(results);
        }

        /// <summary>
        /// GET: api/auctionhouse/{id}/lcu-configuration
        /// Example: GET /api/auctionhouse/66e279a8f54c9dfde8a3930f/lcu-configuration
        /// </summary>
        [HttpGet("{id}/lcu-configuration")]
        public async Task<ActionResult<LcuConfigurationResponseDto>> GetLcuConfigurationById(string id)
        {
            var result = await _auctionHouseService.GetLcuConfigurationByIdAsync(id);

            if (result is null)
                return NotFound(new { message = $"Auction house with ID '{id}' was not found." });

            if (result.LcuConfiguration is null)
                return NotFound(new { message = $"LCUConfiguration is not configured for '{result.Name}'." });

            return Ok(result);
        }

        /// <summary>
        /// GET: api/auctionhouse/by-name/{name}/lcu-configuration
        /// Example: GET /api/auctionhouse/by-name/IAA/lcu-configuration
        /// </summary>
        [HttpGet("by-name/{name}/lcu-configuration")]
        public async Task<ActionResult<LcuConfigurationResponseDto>> GetLcuConfigurationByName(string name)
        {
            var result = await _auctionHouseService.GetLcuConfigurationByNameAsync(name);

            if (result is null)
                return NotFound(new { message = $"Auction house '{name}' was not found." });

            if (result.LcuConfiguration is null)
                return NotFound(new { message = $"LCUConfiguration is not configured for '{result.Name}'." });

            return Ok(result);
        }
    }
}

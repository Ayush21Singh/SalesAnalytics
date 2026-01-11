using Microsoft.AspNetCore.Mvc;
using SalesAnalytics.Services;

namespace SalesAnalytics.Controllers
{
    [ApiController]
    [Route("api/data")]
    public class DataRefreshController : ControllerBase
    {
        private readonly CsvDataLoaderService _loader;

        public DataRefreshController(CsvDataLoaderService loader)
        {
            _loader = loader;
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            await _loader.LoadAsync();
            return Ok(new { status = "SUCCESS" });
        }
    }

}

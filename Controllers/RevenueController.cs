using Microsoft.AspNetCore.Mvc;
using SalesAnalytics.Services;

namespace SalesAnalytics.Controllers
{
    [ApiController]
    [Route("api/v1/revenue")]
    public class RevenueController : ControllerBase
    {
        private readonly RevenueService _service;

        public RevenueController(RevenueService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetTotal(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            if (startDate == default || endDate == default)
                return BadRequest("startDate and endDate are required");

            if (startDate > endDate)
                return BadRequest("startDate must be before endDate");

            if ((endDate - startDate).TotalDays > 366)
                return BadRequest("Date range too large");

            var revenue = await _service.GetTotalRevenue(startDate, endDate);

            return Ok(new
            {
                startDate,
                endDate,
                totalRevenue = revenue
            });
        }


        [HttpGet("by-category")]
        public async Task<IActionResult> GetByCategory(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            var result =
                await _service.GetRevenueByCategory(startDate, endDate);

            return Ok(result);
        }
    }
}

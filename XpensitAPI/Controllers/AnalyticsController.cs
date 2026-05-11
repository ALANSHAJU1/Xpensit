using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using XpensitAPI.Services;
using XpensitAPI.DTOs;

namespace XpensitAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]


    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _service;
        private readonly IMlService _mlService;

        public AnalyticsController(
            IAnalyticsService service,
            IMlService mlService)
        {
            _service = service;
            _mlService = mlService;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        [HttpGet("total")]
        public IActionResult GetTotal()
        {
            var userId = GetUserId();
            var total = _service.GetTotalExpense(userId);

            return Ok(total);
        }

        [HttpGet("category-breakdown")]
        public IActionResult GetCategory()
        {
            var userId = GetUserId();
            var data = _service.GetCategoryBreakdown(userId);

            return Ok(data);
        }

        [HttpGet("monthly")]
        public IActionResult GetMonthly()
        {
            var userId = GetUserId();
            var data = _service.GetMonthlyExpenses(userId);

            return Ok(data);
        }

        [HttpPost("predictions")]
        public async Task<IActionResult> PredictExpense(
            [FromBody] PredictionRequestDto request)
        {
            var result = await _mlService
                .PredictExpenseAsync(request);

            if (result == null)
            {
                return StatusCode(500, "Prediction failed");
            }

            return Ok(result);
        }
    }
}
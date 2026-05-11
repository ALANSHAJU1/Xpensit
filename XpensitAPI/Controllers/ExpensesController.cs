using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using XpensitAPI.DTOs;
using XpensitAPI.Services;
using Microsoft.AspNetCore.SignalR;
using XpensitAPI.Hubs;

namespace XpensitAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseService _service;
        private readonly IHubContext<ExpenseHub> _hubContext;

        public ExpensesController(IExpenseService service, IHubContext<ExpenseHub> hubContext)
        {
            _service = service;
            _hubContext = hubContext;
        }

        // POST: api/expenses
        [HttpPost]
        public async Task<IActionResult> AddExpense(AddExpenseDto dto)
        {
            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value
            );

            _service.AddExpense(userId, dto);

            // SIGNALR BROADCAST
            await _hubContext.Clients
                .User(userId.ToString())
                .SendAsync(
                     "ReceiveExpenseUpdate",
                    "Expense Added"
      );
            return Ok("Expense added");
        }

        // GET: api/expenses
        [HttpGet]
        public IActionResult GetExpenses()
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var expenses = _service.GetUserExpenses(userId);

            return Ok(expenses);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExpense(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var result = await _service.DeleteExpenseAsync(id, userId);

            if (!result)
                return NotFound(new { message = "Expense not found" });

            await _hubContext.Clients.All.SendAsync(
                "ReceiveExpenseUpdate",
                "Expense Deleted"
            );

            return Ok(new { message = "Expense deleted successfully" });
        }
    }
}
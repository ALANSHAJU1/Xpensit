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
    public class GroupsController : ControllerBase
    {
        private readonly IGroupService _service;
        private readonly IHubContext<ExpenseHub> _hubContext;

        public GroupsController(
            IGroupService service,
            IHubContext<ExpenseHub> hubContext)
        {
            _service = service;
            _hubContext = hubContext;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        // ================================
        // GROUPS
        // ================================

        [HttpPost]
        public IActionResult CreateGroup(CreateGroupDto dto)
        {
            _service.CreateGroup(GetUserId(), dto);
            return Ok("Group created");
        }

        [HttpGet]
        public IActionResult GetGroups()
        {
            return Ok(_service.GetUserGroups(GetUserId()));
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteGroup(int id)
        {
            var result = _service.DeleteGroup(id, GetUserId());

            if (result == "Group not found")
                return NotFound(result);

            if (result == "Only the group creator can delete this group")
                return StatusCode(403, result);

            return Ok(result);
        }

        // ================================
        // MEMBERS
        // ================================

        [HttpPost("{id}/members")]
        public IActionResult AddMember(int id, AddMemberDto dto)
        {
            var result = _service.AddMember(id, dto.Email);

            if (result == "User not found" || result == "User already in group")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("{id}/members")]
        public IActionResult GetMembers(int id)
        {
            return Ok(_service.GetGroupMembers(id));
        }

        // ================================
        // EXPENSES (🔥 NEW + IMPORTANT)
        // ================================

        [HttpPost("{id}/expenses")]
        public async Task<IActionResult> AddExpense(int id, AddGroupExpenseDto dto)
        {
            var result = _service.AddGroupExpense(id, GetUserId(), dto);

            if (result != "Group expense added successfully")
                return BadRequest(result);

            // SIGNALR BROADCAST
            await _hubContext.Clients
            .Group(id.ToString())
            .SendAsync(
            "ReceiveGroupUpdate",
            "Expense Added"
            );

            return Ok(result);
        }

        // 🔥 THIS IS THE NEW METHOD YOU NEEDED
        [HttpGet("{id}/expenses")]
        public IActionResult GetGroupExpenses(int id)
        {
            var result = _service.GetGroupExpenses(id);
            return Ok(result);
        }

        // ================================
        // BALANCES
        // ================================

        [HttpGet("{id}/balances")]
        public IActionResult GetBalances(int id)
        {
            return Ok(_service.GetGroupBalances(id));
        }

        // ================================
        // SETTLEMENT
        // ================================

        [HttpPost("{id}/settle")]
        public IActionResult Settle(int id, SettleDto dto)
        {
            var result = _service.Settle(id, GetUserId(), dto);

            if (result == "You are not part of this group")
                return BadRequest(result);

            if (result.Contains("only settle") || result == "No pending debt")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("{id}/settlements")]
        public IActionResult GetSettlements(int id)
        {
            return Ok(_service.GetSettlementHistory(id));
        }

        // ================================
        // ITEMIZED
        // ================================

        [HttpPost("{id}/itemized")]
        public IActionResult AddItemizedExpense(int id, AddItemizedExpenseDto dto)
        {
            var result = _service.AddItemizedExpense(id, GetUserId(), dto);

            if (result != "Itemized expense added successfully")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("{id}/itemized")]
        public IActionResult GetItemizedExpenses(int id)
        {
            return Ok(_service.GetItemizedExpenses(id));
        }
    }
}
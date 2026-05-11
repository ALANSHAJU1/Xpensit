using Microsoft.AspNetCore.Mvc;

using XpensitAPI.Models.DTOs;
using XpensitAPI.Services.Interfaces;

namespace XpensitAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(
            IChatService chatService
        )
        {
            _chatService = chatService;
        }

        [HttpPost]
        public async Task<IActionResult> Chat(
            ChatRequestDto dto
        )
        {
            var response =
                await _chatService.SendMessageAsync(
                    dto.UserId,
                    dto.Message
                );

            return Content(
                response,
                "application/json"
            );
        }
    }
}
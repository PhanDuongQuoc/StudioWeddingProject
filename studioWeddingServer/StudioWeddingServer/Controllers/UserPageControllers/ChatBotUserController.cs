using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioWeddingServer.DTOs.UserPageDTOs.ChatbotDTOs;
using StudioWeddingServer.Services.UserPageServices.ChatbotServices;

namespace StudioWeddingServer.Controllers.UserPageControllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class ChatBotUserController : ControllerBase
{
    private readonly IChatBotUserService _chatBotUserService;

    public ChatBotUserController(IChatBotUserService chatBotUserService)
    {
        _chatBotUserService = chatBotUserService;
    }

    /// <summary>
    /// Lấy tên trợ lý, lời chào và câu hỏi gợi ý từ Configurations/UserPage/chatbot-user.yml
    /// </summary>
    [HttpGet("config")]
    public ActionResult<ChatBotUserConfigResponse> GetConfig()
    {
        return Ok(_chatBotUserService.GetConfig());
    }

    /// <summary>
    /// Gửi tin nhắn cho Trợ lý AI trang người dùng
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ChatBotUserResponse>> Send([FromBody] ChatBotUserRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { message = "Message is required." });

        try
        {
            var response = await _chatBotUserService.SendMessageAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(502, new
            {
                message = "Không thể kết nối tới Gemini AI. Vui lòng kiểm tra lại API Key hoặc Model.",
                detail = ex.Message
            });
        }
    }
}

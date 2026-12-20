
using Contracts.Models;
using Contracts.Models.Message;
using MessagingApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MessagingApi.Controllers;

[Route("api/conversations/{conversationId:guid}/messages")]
[ApiController]
[Authorize]
public class MessagesController : ControllerBase
{
    private readonly IMessagingService _messagingService;

    public MessagesController(IMessagingService messagingService)
    {
        _messagingService = messagingService;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException();

    // GET: api/conversations/{conversationId}/messages
    [HttpGet]
    public async Task<IActionResult> GetMessages(
        Guid conversationId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 30)
    {
        if (page < 1)
            page = 1;

        if (pageSize < 1 || pageSize > 100)
            pageSize = 30;

        var messages = await _messagingService.GetMessagesAsync(
            conversationId,
            CurrentUserId,
            page,
            pageSize);

        if (messages is null)
        {
            return NotFound(
                ApiResponse<object>.Fail(
                [
                    new Error
                    {
                        Field = "Conversation",
                        Message = "Conversation not found"
                    }
                ]));
        }

        return Ok(ApiResponse<List<MessageDto>>.Success(messages));
    }

    // POST: api/conversations/{conversationId}/messages
    [HttpPost]
    public async Task<IActionResult> SendMessage(
        Guid conversationId,
        [FromBody] CreateMessageRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Text) || request.Text.Length > 2000)
        {
            return BadRequest(
                ApiResponse<object>.Fail(
                [
                    new Error
                    {
                        Field = "Text",
                        Message = "Message text must be between 1 and 2000 characters"
                    }
                ]));
        }

        var message = await _messagingService.SendMessageAsync(
            conversationId,
            CurrentUserId,
            request.Text);

        if (message is null)
        {
            return NotFound(
                ApiResponse<object>.Fail(
                [
                    new Error
                    {
                        Field = "Conversation",
                        Message = "Conversation not found"
                    }
                ]));
        }

        return Ok(ApiResponse<MessageDto>.Success(message));
    }

    // PUT: api/conversations/{conversationId}/messages/read
    [HttpPut("read")]
    public async Task<IActionResult> MarkAsRead(Guid conversationId)
    {
        var success = await _messagingService.MarkAsReadAsync(conversationId, CurrentUserId);

        if (!success)
        {
            return NotFound(
                ApiResponse<object>.Fail(
                [
                    new Error
                {
                    Field = "Conversation",
                    Message = "Conversation not found"
                }
                ])
            );
        }

        return NoContent();
    }
}

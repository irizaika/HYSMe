
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using MessagingApi.Services.Interfaces;
using Contracts.Models;
using Contracts.Models.Message;

namespace MessagingApi.Controllers;

[Route("api/conversations")]
[ApiController]
[Authorize]
public class ConversationsController : ControllerBase
{
    private readonly IConversationService _conversationService;

    public ConversationsController(
        IConversationService conversationService)
    {
        _conversationService = conversationService;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException();

    // POST: api/conversations
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateConversationRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.OtherUserId))
        {
            return BadRequest(
                ApiResponse<object>.Fail(
                [
                    new Error
                    {
                        Field = "OtherUserId",
                        Message = "Recipient is required"
                    }
                ]));
        }

        if (request.OtherUserId == CurrentUserId)
        {
            return BadRequest(
                ApiResponse<object>.Fail(
                [
                    new Error
                    {
                        Field = "OtherUserId",
                        Message = "You cannot start a conversation with yourself"
                    }
                ]));
        }

        var conversation = await _conversationService.CreateAsync(
            CurrentUserId, request);

        if (conversation is null)
        {
            return NotFound(
                ApiResponse<object>.Fail(
                [
                    new Error
                    {
                        Field = "OtherUserId",
                        Message = "One or more users were not found"
                    }
                ]));
        }

        return Ok(
            ApiResponse<ConversationDto>.Success(conversation));
    }

    // GET: api/conversations
    [HttpGet]
    public async Task<IActionResult> GetMyConversations()
    {
        var conversations = await _conversationService.GetMyConversationsAsync(CurrentUserId);

        return Ok(ApiResponse<List<ConversationDto>>.Success(conversations));
    }

    // GET: api/conversations/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var conversation = await _conversationService.GetByIdAsync(id, CurrentUserId);

        if (conversation == null)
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

        return Ok(ApiResponse<ConversationDto>.Success(conversation));
    }
}

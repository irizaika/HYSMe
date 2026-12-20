using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApp.Models;
using WebApp.Services.Interfaces;

namespace WebApp.Controllers;

[Authorize]
public class ConversationsController : Controller
{
    private readonly IConversationService _conversationService;
    private readonly IPetService _petService;

    public ConversationsController(
        IConversationService conversationService,
        IPetService petService)
    {
        _conversationService = conversationService;
        _petService = petService;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> Index(Guid? conversationId)
    {
        var model = new ConversationPageViewModel
        {
            CurrentUserId = CurrentUserId,
            ErrorMessage = TempData["MessageError"] as string
        };

        var conversations = await _conversationService.GetMyConversationsAsync();

        if (conversations is null)
        {
            model.ErrorMessage ??= "Unable to load your conversations.";
            return View("~/Views/Conversations/Index.cshtml", model);
        }

        model.Conversations = conversations;

        if (conversationId.HasValue)
        {
            model.SelectedConversation = conversations.FirstOrDefault(c => c.Id == conversationId.Value);

            if (model.SelectedConversation is null)
            {
                model.ErrorMessage ??= "Conversation not found.";
            }
            else
            {
                var messages = await _conversationService.GetMessagesAsync(conversationId.Value);

                if (messages is null)
                {
                    model.ErrorMessage ??= "Unable to load messages.";
                }
                else
                {
                    model.Messages = messages;
                    await _conversationService.MarkAsReadAsync(conversationId.Value);
                }
            }
        }

        return View("~/Views/Conversations/Index.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StartConversation(int petId)
    {
        var ownerResponse = await _petService.GetPetOwnerUserIdAsync(petId);

        var otherUserId = ownerResponse?.Data;

        if (ownerResponse?.IsSuccess != true ||
            string.IsNullOrWhiteSpace(otherUserId))
        {
            TempData["MessageError"] = ownerResponse?.Message ?? "Unable to find pet owner.";
            return RedirectToAction("Index", "PetDetails", new { id = petId });
        }

        if (otherUserId == CurrentUserId)
        {
            TempData["MessageError"] =  "You cannot start a conversation with yourself.";
            return RedirectToAction("Index", "PetDetails",  new { id = petId });
        }

        var conversation = await _conversationService.CreateConversationAsync(otherUserId, petId);

        if (conversation is null)
        {
            TempData["MessageError"] = "Unable to start conversation. Please try again.";
            return RedirectToAction("Index", "PetDetails", new { id = petId });
        }

        return RedirectToAction(nameof(Index), new { conversationId = conversation.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendMessage(
        Guid conversationId,
        string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Trim().Length > 2000)
        {
            return BadRequest(new
            {
                message = "Enter a message of up to 2000 characters."
            });
        }

        var message = await _conversationService.SendMessageAsync(conversationId, text.Trim());

        if (message is null)
        {
            return BadRequest(new
            {
                message = "Unable to send your message."
            });
        }

        ViewData["IsCurrentUser"] = true;

        return PartialView("_Message", message);
    }
}
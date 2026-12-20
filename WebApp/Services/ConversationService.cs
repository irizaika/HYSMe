using Contracts.Models.Message;
using Contracts.Models;
using Contracts.Enums;
using WebApp.Services.Interfaces;
using WebApp.Utility;

namespace WebApp.Services;

public class ConversationService : IConversationService
{
    private readonly IBaseService _baseService;

    public ConversationService(IBaseService baseService)
    {
        _baseService = baseService;
    }

    public async Task<List<ConversationDto>?> GetMyConversationsAsync()
    {
        var response = await _baseService.SendAsync<List<ConversationDto>>(
            new RequestDto
            {
                ApiType = ApiType.GET,
                Url = SD.MessageAPIBase + "/api/conversations"
            });

        return response?.IsSuccess == true
            ? response.Data
            : null;
    }

    public async Task<List<MessageDto>?> GetMessagesAsync(Guid conversationId)
    {
        var response = await _baseService.SendAsync<List<MessageDto>>(
            new RequestDto
            {
                ApiType = ApiType.GET,
                Url = SD.MessageAPIBase + $"/api/conversations/{conversationId}/messages"
            });

        return response?.IsSuccess == true ? response.Data  : null;
    }

    public async Task<ConversationDto?> CreateConversationAsync(string otherUserId, int petId)
    {
        var response = await _baseService.SendAsync<ConversationDto>(
            new RequestDto
            {
                ApiType = ApiType.POST,
                Data = new CreateConversationRequestDto
                {
                    OtherUserId = otherUserId,
                    PetReportId = petId
                },
                Url = SD.MessageAPIBase + "/api/conversations"
            });

        return response?.IsSuccess == true ? response.Data : null;
    }

    public async Task<MessageDto?> SendMessageAsync(Guid conversationId, string text)
    {
        var response = await _baseService.SendAsync<MessageDto>(
            new RequestDto
            {
                ApiType = ApiType.POST,
                Data = new CreateMessageRequestDto
                {
                    Text = text
                },
                Url = SD.MessageAPIBase + $"/api/conversations/{conversationId}/messages"
            });

        return response?.IsSuccess == true ? response.Data : null;
    }

    public async Task<bool> MarkAsReadAsync(Guid conversationId)
    {
        var response = await _baseService.SendAsync<object>(
            new RequestDto
            {
                ApiType = ApiType.PUT,
                Url = SD.MessageAPIBase + $"/api/conversations/{conversationId}/messages/read"
            });

        return response?.IsSuccess == true;
    }
}
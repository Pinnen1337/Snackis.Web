using System.Net.Http.Json;
using Snackis.Core.Models;

namespace Snackis.Web.Services;

public class MessageService : IMessageService
{
    public class CreateMessageDto
{
    public string SenderId { get; set; } = "";
    public string ReceiverId { get; set; } = "";
    public string Content { get; set; } = "";
}

    private readonly HttpClient _http;

    public MessageService(HttpClient http)
    {
        _http = http;
    }

    public async Task<PrivateMessage> SendMessageAsync(string senderId, string receiverId, string content)
    {
        var dto = new CreateMessageDto
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Content = content.Trim()
        };

        var response = await _http.PostAsJsonAsync("PrivateMessages", dto);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<PrivateMessage>()!;
    }

    public async Task<List<PrivateMessage>> GetInboxAsync(string userId)
    {
        return await _http.GetFromJsonAsync<List<PrivateMessage>>($"PrivateMessages/inbox/{userId}")
               ?? new List<PrivateMessage>();
    }

    public async Task<List<PrivateMessage>> GetOutboxAsync(string userId)
    {
        return await _http.GetFromJsonAsync<List<PrivateMessage>>($"PrivateMessages/sent/{userId}")
               ?? new List<PrivateMessage>();
    }
}

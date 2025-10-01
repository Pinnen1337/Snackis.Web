using Snackis.Core.Models;

namespace Snackis.Web.Services;

public interface IMessageService
{
    Task<PrivateMessage> SendMessageAsync(string senderId, string receiverId, string content);
    Task<List<PrivateMessage>> GetInboxAsync(string userId);
    Task<List<PrivateMessage>> GetOutboxAsync(string userId);
}

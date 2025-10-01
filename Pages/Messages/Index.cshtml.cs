using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Snackis.Core.Models;
using Snackis.Web.Services;

namespace Snackis.Web.Pages.Messages;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IMessageService _msgs;
    private readonly UserManager<ApplicationUser> _userMgr;

    public List<PrivateMessage> Inbox { get; set; } = new();
    public List<PrivateMessage> Outbox { get; set; } = new();

    public IndexModel(IMessageService msgs, UserManager<ApplicationUser> userMgr)
    {
        _msgs = msgs;
        _userMgr = userMgr;
    }

    public async Task OnGet()
    {
        var user = await _userMgr.GetUserAsync(User);
        if (user is not null)
        {
            Inbox = await _msgs.GetInboxAsync(user.Id);
            Outbox = await _msgs.GetOutboxAsync(user.Id);
        }
    }
}

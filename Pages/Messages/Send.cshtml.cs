using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Snackis.Core.Models;
using Snackis.Web.Services;

namespace Snackis.Web.Pages.Messages;

[Authorize]
public class SendModel : PageModel
{
    private readonly IMessageService _msgs;
    private readonly UserManager<ApplicationUser> _userMgr;

    [BindProperty] public string ReceiverId { get; set; } = "";
    [BindProperty] public string Content { get; set; } = "";
    public string ReceiverDisplayName { get; set; } = "";

    public SendModel(IMessageService msgs, UserManager<ApplicationUser> userMgr)
    {
        _msgs = msgs;
        _userMgr = userMgr;
    }

    public async Task OnGet(string receiverId)
    {
        ReceiverId = receiverId ?? "";
        if (!string.IsNullOrEmpty(ReceiverId))
        {
            var user = await _userMgr.FindByIdAsync(ReceiverId);
            ReceiverDisplayName = user?.DisplayName ?? user?.Email ?? "Okänd";
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var sender = await _userMgr.GetUserAsync(User);
        if (sender is not null && !string.IsNullOrWhiteSpace(ReceiverId) && !string.IsNullOrWhiteSpace(Content))
        {
            await _msgs.SendMessageAsync(sender.Id, ReceiverId, Content);
            return RedirectToPage("Index");
        }
        return Page();
    }
}

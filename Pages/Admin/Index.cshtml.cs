using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Snackis.Core.Models;
using Snackis.Web.Services;

namespace Snackis.Web.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly IForumService _forum;

    [BindProperty] public string ForumTitle { get; set; } = "";
    [BindProperty] public string NewTopicName { get; set; } = "";
    public List<Topic> Topics { get; set; } = new();

    public IndexModel(IForumService forum) => _forum = forum;

    public async Task OnGet()
    {
        var forum = await _forum.GetForumAsync();
        ForumTitle = forum.Title;
        Topics = await _forum.GetTopicsAsync();
    }

    public async Task<IActionResult> OnPostSaveTitleAsync()
    {
        var f = await _forum.GetForumAsync();
        f.Title = ForumTitle;
        await HttpContext.RequestServices.GetRequiredService<Snackis.Core.Data.ApplicationDbContext>().SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddTopicAsync()
    {
        if (!string.IsNullOrWhiteSpace(NewTopicName))
            await _forum.CreateTopicAsync(NewTopicName.Trim());
        return RedirectToPage();
    }
}

using Microsoft.AspNetCore.Mvc.RazorPages;
using Snackis.Core.Models;
using Snackis.Web.Services;

namespace Snackis.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IForumService _forum;
    public string ForumTitle { get; set; } = "Snackis";
    public List<Topic> Topics { get; set; } = new();

    public IndexModel(IForumService forum) => _forum = forum;

    public async Task OnGet()
    {
        var forum = await _forum.GetForumAsync();
        ForumTitle = forum.Title;
        Topics = await _forum.GetTopicsAsync();
    }
}

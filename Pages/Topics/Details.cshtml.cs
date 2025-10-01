using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Snackis.Core.Models;
using Snackis.Web.Services;

namespace Snackis.Web.Pages.Topics;

public class DetailsModel : PageModel
{
    private readonly IPostService _posts;
    private readonly IForumService _forum;
    private readonly UserManager<ApplicationUser> _userMgr;

    public Topic? Topic { get; set; }
    public List<Post> Thread { get; set; } = new();

    [BindProperty] public int Id { get; set; } // topicId
    [BindProperty] public string NewPostContent { get; set; } = "";
    [BindProperty] public string NewCommentContent { get; set; } = "";
    [BindProperty] public int CommentForPostId { get; set; }

    public DetailsModel(IPostService posts, IForumService forum, UserManager<ApplicationUser> userMgr)
    { _posts = posts; _forum = forum; _userMgr = userMgr; }

    public async Task<IActionResult> OnGet(int id)
    {
        Id = id;
        Topic = (await _forum.GetTopicsAsync()).FirstOrDefault(t => t.Id == id);
        if (Topic is null) return NotFound();
        Thread = await _posts.GetPostsByTopicAsync(id);
        return Page();
    }

    [Authorize]
    public async Task<IActionResult> OnPostAddAsync()
    {
        var user = await _userMgr.GetUserAsync(User);
        if (user is not null && !string.IsNullOrWhiteSpace(NewPostContent))
        {
            await _posts.CreatePostAsync(Id, NewPostContent.Trim(), user.Id);
        }
        return RedirectToPage(new { id = Id });
    }

    [Authorize]
    public async Task<IActionResult> OnPostCommentAsync()
    {
        var user = await _userMgr.GetUserAsync(User);
        if (user is not null && CommentForPostId > 0 && !string.IsNullOrWhiteSpace(NewCommentContent))
        {
            await _posts.CreateCommentAsync(CommentForPostId, NewCommentContent.Trim(), user.Id);
        }
        return RedirectToPage(new { id = Id });
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Snackis.Core.Data;
using Snackis.Core.Models;

namespace Snackis.Web.Pages.Reports
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userMgr;

        public CreateModel(ApplicationDbContext db, UserManager<ApplicationUser> userMgr)
        {
            _db = db;
            _userMgr = userMgr;
        }

        [BindProperty] public int PostId { get; set; }
        [BindProperty] public string Reason { get; set; } = "";
        public string PostContent { get; set; } = "";

        public async Task OnGetAsync(int postId)
        {
            PostId = postId;
            var post = await _db.Posts.FindAsync(postId);
            PostContent = post?.Content ?? "(okänt inlägg)";
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userMgr.GetUserAsync(User);
            if (user != null && PostId > 0 && !string.IsNullOrWhiteSpace(Reason))
            {
                var report = new Report
                {
                    PostId = PostId,
                    ReporterId = user.Id,
                    Reason = Reason,
                    CreatedAt = DateTime.UtcNow
                };
                _db.Reports.Add(report);
                await _db.SaveChangesAsync();

                return RedirectToPage("/Index");
            }

            return Page();
        }
    }
}

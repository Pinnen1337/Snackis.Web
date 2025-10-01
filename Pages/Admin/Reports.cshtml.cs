using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Snackis.Core.Data;
using Snackis.Core.Models;

namespace Snackis.Web.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ReportsModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        public ReportsModel(ApplicationDbContext db) => _db = db;

        public List<Report> Reports { get; set; } = new();

        public async Task OnGetAsync()
        {
            Reports = await _db.Reports
                .Include(r => r.Reporter)
                .Include(r => r.Post)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
    }
}

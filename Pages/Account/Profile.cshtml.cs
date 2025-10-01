using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Snackis.Core.Models;

namespace Snackis.Web.Pages.Account.Manage;

[Authorize]
public class ProfileModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userMgr;
    private readonly IWebHostEnvironment _env;

    public ProfileModel(UserManager<ApplicationUser> userMgr, IWebHostEnvironment env)
    {
        _userMgr = userMgr;
        _env = env;
    }

    [BindProperty]
    public IFormFile? Upload { get; set; }

    public string? CurrentImage { get; set; }

    public async Task OnGet()
    {
        var user = await _userMgr.GetUserAsync(User);
        CurrentImage = user?.ProfileImagePath;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userMgr.GetUserAsync(User);
        if (user == null) return NotFound();

        if (Upload != null && Upload.Length > 0)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(Upload.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await Upload.CopyToAsync(stream);

            user.ProfileImagePath = "/uploads/" + fileName;
            await _userMgr.UpdateAsync(user);
        }

        return RedirectToPage();
    }
}

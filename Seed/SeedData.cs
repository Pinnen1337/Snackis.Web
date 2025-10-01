using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snackis.Core.Data;
using Snackis.Core.Models;

namespace Snackis.Web.Seed;

public static class SeedData
{
    public static async Task EnsureSeedDataAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var db = sp.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roleMgr = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userMgr = sp.GetRequiredService<UserManager<ApplicationUser>>();

        if (!await roleMgr.RoleExistsAsync("Admin"))
            await roleMgr.CreateAsync(new IdentityRole("Admin"));

        var adminEmail = "admin@snackis.local";
        var admin = await userMgr.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, DisplayName = "Admin" };
            await userMgr.CreateAsync(admin, "Admin!123");
            await userMgr.AddToRoleAsync(admin, "Admin");
        }

        if (!await db.Forums.AnyAsync())
        {
            var forum = new Forum { Title = "Snackis" };
            db.Forums.Add(forum);
            await db.SaveChangesAsync();

            var fiskesnack = new Topic { Name = "Fiskesnack", ForumId = forum.Id };
            var båtsnack = new Topic { Name = "Båtsnack", ForumId = forum.Id };
            var betessnack = new Topic { Name = "Betessnack", ForumId = forum.Id };

            db.Topics.AddRange(fiskesnack, båtsnack, betessnack);
            await db.SaveChangesAsync();

            var post = new Post
            {
                Content = "Första inlägget om fisketips!",
                CreatedAt = DateTime.UtcNow,
                AuthorId = admin.Id,
                TopicId = fiskesnack.Id
            };
            db.Posts.Add(post);
            await db.SaveChangesAsync();

            var comment = new Comment
            {
                Content = "Bra tips, tack!",
                CreatedAt = DateTime.UtcNow,
                AuthorId = admin.Id,
                PostId = post.Id
            };
            db.Comments.Add(comment);
            await db.SaveChangesAsync();
        }

    }
}

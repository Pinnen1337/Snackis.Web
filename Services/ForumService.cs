using Microsoft.EntityFrameworkCore;
using Snackis.Core.Data;
using Snackis.Core.Models;

namespace Snackis.Web.Services;

// interface för att använda Dependency Injection
public interface IForumService
{
    Task<Forum> GetForumAsync();
    Task<List<Topic>> GetTopicsAsync();
    Task<Topic> CreateTopicAsync(string name);
}

// själva implementationen
public class ForumService : IForumService
{
    private readonly ApplicationDbContext _db;

    public ForumService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Forum> GetForumAsync()
    {
        var forum = await _db.Forums.Include(f => f.Topics).FirstOrDefaultAsync();
        if (forum == null)
        {
            forum = new Forum { Title = "Snackis" };
            _db.Forums.Add(forum);
            await _db.SaveChangesAsync();
        }
        return forum;
    }

    public async Task<List<Topic>> GetTopicsAsync()
    {
        return await _db.Topics.OrderBy(t => t.Name).ToListAsync();
    }

    public async Task<Topic> CreateTopicAsync(string name)
    {
        var forum = await GetForumAsync();
        var topic = new Topic { Name = name, ForumId = forum.Id };
        _db.Topics.Add(topic);
        await _db.SaveChangesAsync();
        return topic;
    }
}

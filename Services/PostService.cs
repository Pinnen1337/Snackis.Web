using Microsoft.EntityFrameworkCore;
using Snackis.Core.Data;
using Snackis.Core.Models;

namespace Snackis.Web.Services;

// interface för att använda Dependency Injection
public interface IPostService
{
    Task<List<Post>> GetPostsByTopicAsync(int topicId);
    Task<Post> CreatePostAsync(int topicId, string content, string authorId);
    Task<Comment> CreateCommentAsync(int postId, string content, string authorId);
}

// själva implementationen
public class PostService : IPostService
{
    private readonly ApplicationDbContext _db;

    public PostService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<Post>> GetPostsByTopicAsync(int topicId)
    {
        return await _db.Posts
            .Where(p => p.TopicId == topicId)
            .Include(p => p.Author)
            .Include(p => p.Comments).ThenInclude(c => c.Author)
            .OrderBy(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Post> CreatePostAsync(int topicId, string content, string authorId)
    {
        var post = new Post
        {
            TopicId = topicId,
            Content = content,
            AuthorId = authorId,
            CreatedAt = DateTime.Now
        };
        _db.Posts.Add(post);
        await _db.SaveChangesAsync();
        return post;
    }

    public async Task<Comment> CreateCommentAsync(int postId, string content, string authorId)
    {
        var comment = new Comment
        {
            PostId = postId,
            Content = content,
            AuthorId = authorId,
            CreatedAt = DateTime.Now
        };
        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();
        return comment;
    }
}

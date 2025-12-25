using BlogApp.Data.Abstract;
using BlogApp.Entity;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Data.Concrete.EfCore
{
    public class EfPostRepository : IPostRepository
    {
        private BlogContext _context;

        public EfPostRepository(BlogContext context)
        {
            _context = context;
        }

        public IQueryable<Post> Posts => _context.Posts;

        public void CreatePost(Post post)
        {
            _context.Posts.Add(post);
            _context.SaveChanges();
        }

        public async Task AddNewPostAsync(
            string title,
            string description,
            string content,
            string url,
            string image,
            int userId,
            bool isActive = true
        )
        {
            var newPost = new Post
            {
                Title = title,
                Description = description,
                Content = content,
                Url = url,
                Image = image,
                UserId = userId,
                PublishedOn = DateTime.Now,
                IsActive = isActive 
            };

            await _context.Posts.AddAsync(newPost);
            await _context.SaveChangesAsync();
        }

        public void EditPost(Post post)
        {
            var entity = _context.Posts.FirstOrDefault(p => p.PostId == post.PostId);

            if (entity != null)
            {
                entity.Title = post.Title;
                entity.Description = post.Description;
                entity.Content = post.Content;
                entity.Url = post.Url;
                entity.Image = post.Image;
                entity.IsActive = post.IsActive;

                _context.Posts.Update(entity);
                _context.SaveChanges();
            }
        }

        public void EditPost(Post post, int[] tagIds)
        {
            var entity = _context
                .Posts.Include(p => p.Tags)
                .FirstOrDefault(p => p.PostId == post.PostId);
            var tags = _context.Tags.Where(t => tagIds.Contains(t.TagId)).ToList();

            if (entity != null)
            {
                entity.Title = post.Title;
                entity.Description = post.Description;
                entity.Content = post.Content;
                entity.Url = post.Url;
                entity.IsActive = post.IsActive;
                entity.Tags = tags;

                if (post.Image != null)
                    entity.Image = post.Image;

                _context.SaveChanges();
            }
        }

        public void RemovePost(Post post)
        {
            var entity = _context
                .Posts.Include(p => p.Comments)
                .FirstOrDefault(p => p.PostId == post.PostId);

            if (entity != null)
            {
                var comments = entity.Comments;

                foreach (var comment in comments)
                {
                    _context.Comments.Remove(comment);
                }

                _context.Posts.Remove(entity);

                _context.SaveChanges();
            }
        }

        public async Task<bool> IsUrlInUseAsync(string url, int? excludePostId = null)
        {
            var query = _context.Posts.Where(p => p.Url == url);

            if (excludePostId.HasValue)
            {
                query = query.Where(p => p.PostId != excludePostId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<List<Post>> GetPostsByUserAsync(int userId)
        {
            var posts = await _context
                .Posts.Where(p => p.UserId == userId)
                .Include(p => p.User)
                .ToListAsync();
            return posts;
        }

        public async Task<int> GetUserPostCountAsync(int userId)
        {
            return await _context.Posts.CountAsync(p => p.UserId == userId);
        }

        public async Task<string> GetPostTagsAsync(int postId)
        {
             var tags = await _context.Posts
                .Where(p => p.PostId == postId)
                .SelectMany(p => p.Tags)
                .Select(t => t.Text)
                .ToListAsync();

            return string.Join(",", tags);
        }
    }
}

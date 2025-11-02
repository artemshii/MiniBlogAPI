using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using MiniBlogAPI.Models;

namespace MiniBlogAPI.Controllers
{
    public class Queries
    {

       

        public async Task<List<User>> GetAllUsers(ApplicationDbContext _context, int offset = 0, int limit = 10)
        {
            List<User> users = await _context.Users.Include(g => g.Posts).Skip(offset).Take(limit).ToListAsync();

            return users;
        }

        public User GetUsersById(ApplicationDbContext _context, int id)
        {
            User user = _context.Users.Where(q => q.Id == id).First();

            return user;
        }

        public async Task<List<Post>> GetAllUserPosts(ApplicationDbContext _context, int id)
        {
            List<Post> posts = await _context.Posts.Where(q => q.PublisherId == id).ToListAsync();

            return posts;
        }

        public async Task<List<Like>> GetAllUserLikes(ApplicationDbContext _context, int id)
        {
            List<Like> likes = await _context.Likes.Where(q => q.UserId == id).ToListAsync();

            return likes;
        }

        public async Task<List<Like>> GetAllLikesOnPost(ApplicationDbContext _context, int PostId)
        {
            List<Like> likes = await _context.Likes.Where(q => q.PostId == PostId).ToListAsync();

            return likes;
        }

        public Post GetPostById(ApplicationDbContext _context, int PostId)
        {
            Post post = _context.Posts.Where(q => q.Id == PostId).First();

            return post;
        }

        public int test()
        {
            return 1;
        }
    }
}

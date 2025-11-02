using HotChocolate.Subscriptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Hosting;
using MiniBlogAPI.Models;
using System;

namespace MiniBlogAPI.Controllers
{
    public class Mutations
    {
        
        private readonly ITopicEventSender _eventSender;
        

        public Mutations(ITopicEventSender eventSender)
        {
            _eventSender = eventSender;
            
            
        }
        public async Task<User> CreateUser(ApplicationDbContext _context, string _UserName)
        {
            User user = new User
            {
                UserName = _UserName

            };

            _context.Add<User>(user);
            await _context.SaveChangesAsync();

            

            return user;
        }

        public async Task<Post> CreatePost(ApplicationDbContext _context, int userId, string _text)
        {
            Post post = new Post
            {
                DataStamp = DateTime.Now,
                PublisherId = userId,
                Text = _text

            };

            _context.Add<Post>(post);
            await _context.SaveChangesAsync();

            await _context.Entry(post)
                .Reference(p => p.Publisher)
                .LoadAsync();

            await _eventSender.SendAsync(nameof(Subscriptions.OnPostCreated), post);

            return post;
        }

        public async Task<Like> Like(ApplicationDbContext _context, int _UserId, int _PostId)
        {
            Like like = new Like
            {
                DataStamp = DateTime.Now,
                UserId = _UserId,
                PostId = _PostId

            };

            _context.Add<Like>(like);
            await _context.SaveChangesAsync();

            await _context.Entry(like).Reference(l => l.User).LoadAsync();
            await _context.Entry(like).Reference(l => l.Post).LoadAsync();

            await _eventSender.SendAsync(nameof(Subscriptions.OnLikeOnPost), like);



            return like;
        }


    }
}

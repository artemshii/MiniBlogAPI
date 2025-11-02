using MiniBlogAPI.Models;

namespace MiniBlogAPI.Controllers
{
    public class Subscriptions
    {
        

        [Subscribe]
        [Topic]
        public Post OnPostCreated([EventMessage] Post post, int UserId)
        {
            if(post.PublisherId != UserId)
            {
                return null;
            }

            return post;
        }

        [Subscribe]
        [Topic]
        public Like OnLikeOnPost([EventMessage] Like like, int PostId)
        {
            if(like.PostId != PostId)
            {
                return null;
            }

            return like;

        }
    }
}

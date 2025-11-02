namespace MiniBlogAPI.Models
{
    public class Post
    {
        public int Id { get;set; }
        public DateTime DataStamp { get; set; }
        public string Text { get; set; } = string.Empty;

        public int PublisherId { get; set; }
        public User Publisher { get; set; } = null!;
        public List<Like> Likes { get; set; } = new();

    }
}

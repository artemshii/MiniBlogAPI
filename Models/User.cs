namespace MiniBlogAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public List<Post> Posts { get; set; } = new();
        
    }
}

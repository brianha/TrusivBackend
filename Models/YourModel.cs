namespace YourNamespace.Models
{
    public class Comments
    {
        public int Id { get; set; }
        public string? ProductId { get; set; }
        public string? Text { get; set; }
        // Add other properties as needed
    }

     public class CommentDto
    {
        public string? ProductId { get; set; }
        public string? Text { get; set; }
    }

      public class UserProfile
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public Byte[] ProfileImage { get; set; }
    }
}
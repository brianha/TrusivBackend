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
        public Byte[]? ProfileImage { get; set; }
       
       public int? user_id { get; set; }
        public string? bio { get; set; }
        public string? profile_image_url { get; set; }
        public int? following { get; set; }
         public int? followers { get; set; }
        public string? city { get; set; }
        public string? country { get; set; }
        public string? phone { get; set; }
        public string? email { get; set; }
         public DateTime? birthday { get; set; }
          public int? reviews { get; set; }
           public int? productsRated { get; set; }
    }
}
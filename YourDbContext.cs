using Microsoft.EntityFrameworkCore;
using YourNamespace.Models;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace YourNamespace
{
    public class YourDbContext : DbContext
    {
        public DbSet<UserProfile> UserProfile { get; set; }

        public YourDbContext(DbContextOptions<YourDbContext> options) : base(options)
        {
        }

        public DbSet<Comments> Comments { get; set; }

        public DbSet<SocialPost> SocialPosts { get; set; }

        public DbSet<FeedItemDto> FeedItemDto { get; set; }
        public DbSet<Reviews> Reviews { get; set; }

        public DbSet<ProductImage> ProductImage { get; set; }

        public DbSet<CompanyImage> CompanyImage { get; set; }

        public DbSet<CompanyDistributorReview> CompanyDistributorReviews { get; set; }

        public DbSet<Product> Products { get; set; }
        public DbSet<Company> Companies { get; set; }

         public DbSet<ProductAttribute> ProductAttributes { get; set; }
    public DbSet<ProductAttributeValue> ProductAttributeValues { get; set; }

    public DbSet<ProductImage> ProductImages { get; set; }

public DbSet<ProductCategory> ProductCategories { get; set; }

      


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<FeedItemDto>().HasNoKey();
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<CompanyImage>().ToTable("company_images");
            modelBuilder.Entity<ProductImage>().ToTable("product_images");
            modelBuilder.Entity<Reviews>().ToTable("reviews");
            modelBuilder.Entity<Comments>().ToTable("Comments");
            modelBuilder.Entity<UserProfile>().ToTable("user_profiles");
            modelBuilder.Entity<SocialPost>()
   .ToTable("social_posts");  // Maps to the actual table name in the database
            modelBuilder.Entity<CompanyDistributorReview>()
            .ToTable("company_distributor_reviews");  // Maps to the actual table name in the database

            modelBuilder.Entity<Product>()
          .ToTable("products");  // Maps to the actual table name in the database

            modelBuilder.Entity<Company>()
            .ToTable("companies");  // Maps to the actual table name in the database

            modelBuilder.Entity<CompanyDistributorReview>()
                  .Property(c => c.EnvironmentalRating)
                  .HasPrecision(18, 4); // Adjust scale as needed
            modelBuilder.Entity<CompanyDistributorReview>()
                .Property(c => c.GovernanceRating)
                .HasPrecision(18, 4);
            modelBuilder.Entity<CompanyDistributorReview>()
                .Property(c => c.SocialRating)
                .HasPrecision(18, 4);

            modelBuilder.Entity<FeedItemDto>()
                .Property(f => f.AverageRating)
                .HasPrecision(18, 4);
            modelBuilder.Entity<FeedItemDto>()
                .Property(f => f.Rating)
                .HasPrecision(18, 4);


        }



        public async Task<int> InsertCommentAsync(string productId, string text)
        {
            var productIdParam = new SqlParameter("@ProductId", productId);
            var textParam = new SqlParameter("@Text", text);

            var idParam = new SqlParameter
            {
                ParameterName = "@Id",
                SqlDbType = System.Data.SqlDbType.Int,
                Direction = System.Data.ParameterDirection.Output
            };

            // Retrieve the newly inserted ID
            await Database.ExecuteSqlRawAsync("EXEC InsertComment @ProductId, @Text, @Id OUTPUT", productIdParam, textParam, idParam);
            var newCommentId = (int)idParam.Value;

            return newCommentId;
        }

    }
}
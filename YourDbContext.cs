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


 protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Comments>().ToTable("Comments");
             modelBuilder.Entity<UserProfile>().ToTable("UserProfile");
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
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using YourNamespace.Models;

namespace YourNamespace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfileController : ControllerBase
    {
        private readonly YourDbContext _context;

        public UserProfileController(YourDbContext context)
        {
            _context = context;
        }
  
    // Optional: Fetch categories with parent-child relationships
    // [HttpGet("hierarchy")]
    // public async Task<IActionResult> GetCategoryHierarchy()
    // {
    //     var categories = await _context.ProductCategories.ToListAsync();
    //     var hierarchy = categories
    //         .Where(c => c.ParentCategoryId == null)
    //         .Select(c => new
    //         {
    //             c.CategoryID,
    //             c.CategoryName,
    //             c.CreatedAt,
    //             Children = categories.Where(child => child.ParentCategoryId == c.CategoryID).ToList()
    //         })
    //         .ToList();

    //     return Ok(hierarchy);
    // }

         [HttpGet("GetProductCategories")]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _context.ProductCategories.ToListAsync();
        return Ok(categories);
    }



        [HttpPost("add")]
    public async Task<IActionResult> AddProduct([FromBody] Product product)
    {
        if (product == null || string.IsNullOrEmpty(product.ProductName))
            return BadRequest("Invalid product data.");

        try
        {
            // Add the new product to the database
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return Ok("Product added successfully.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

        [HttpPost("AddCompany")]
        public async Task<IActionResult> AddCompany([FromBody] CompanyDto companyDto)
        {
            if (companyDto == null)
            {
                return BadRequest("Company data is required.");
            }

            var company = new Company
            {
                Name = companyDto.CompanyName,
                Description = companyDto.CompanyDescription,
                Country = companyDto.Country,
                CompanyVatNumber = companyDto.CompanyVatNumber,
                RegNumber = companyDto.RegNumber,
                CompanyAddress = companyDto.CompanyAddress,
                CreatedAt = DateTime.UtcNow
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCompany), new { id = company.CompanyId }, company);
        }

        [HttpGet("CompanyDetails/{id}")]
        public async Task<IActionResult> GetCompany(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound();
            }
            return Ok(company);
        }

        // GET: api/Companies/GetCompanyDetails?name=CompanyName
        [HttpGet("GetCompanyDetails")]
        public async Task<IActionResult> GetCompanyDetails(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return BadRequest("Company name is required.");
            }

            var company = await _context.Companies
                .Where(c => c.Name == name)
                .Select(c => new
                {
                    CompanyId = c.CompanyId,
                    Name = c.Name,
                    Description = c.Description ?? string.Empty,
                    EsgScore = c.EsgScore ?? 0,
                    EnvironmentalScore = c.EnvironmentalScore ?? 0,
                    SocialScore = c.SocialScore ?? 0,
                    GovernanceScore = c.GovernanceScore ?? 0,
                    Country = c.Country ?? "N/A",
                    CompanyVatNumber = c.CompanyVatNumber ?? "N/A",
                    RegNumber = c.RegNumber ?? "N/A",
                    CompanyAddress = c.CompanyAddress ?? "N/A"
                })
                .FirstOrDefaultAsync();

            if (company == null)
            {
                return NotFound("Company not found.");
            }

            return Ok(company);
        }

        // GET: api/Company/Search?query=example
       [HttpGet("Search")]
public async Task<ActionResult<IEnumerable<object>>> SearchCompanies([FromQuery] string query)
{
    // Fetch companies whose names contain the search query
    var companies = await _context.Companies
        .Where(c => c.Name.Contains(query))
        .Select(c => new 
        {
            id = c.CompanyId,
            name = c.Name
        })
        .ToListAsync();

    return Ok(companies);
}

        [HttpPost("CreateProductReview")]
        public async Task<IActionResult> CreateProductReview([FromBody] Reviews review)
        {
            if (review == null)
            {
                return BadRequest("Review data is null.");
            }

            try
            {
                // Save the review to the database
                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                return Ok("Product review created successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }



        [HttpPost("CreateCompanyDistributorReview")]
        public async Task<ActionResult<CompanyDistributorReview>> CreateBusinessReview([FromBody] CompanyDistributorReview newReview)
        {
            if (newReview == null)
            {
                return BadRequest("Review data is required");
            }

            try
            {
                _context.CompanyDistributorReviews.Add(newReview);
                await _context.SaveChangesAsync();
                return Ok(newReview);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPost("CreatePost")]
        public async Task<ActionResult<SocialPost>> CreatePost([FromBody] SocialPost newPost)
        {
            if (newPost == null)
            {
                return BadRequest("Post data is required");
            }

            try
            {
                _context.SocialPosts.Add(newPost);
                await _context.SaveChangesAsync();
                return Ok(newPost);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadProfileImage([FromForm] IFormFile file, [FromForm] int Id)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            var imageData = memoryStream.ToArray();

            var parameters = new[]
            {
            new SqlParameter("@Name", "dasdsdsa"),
            new SqlParameter("@ProfileImage", imageData)
        };

            await _context.Database.ExecuteSqlRawAsync("EXEC InsertUserProfileImage @Name, @ProfileImage", parameters);

            return Ok("Profile image uploaded successfully.");
        }

        [HttpGet("profileImage/{Id}")]
        // public async Task<IActionResult> GetProfileImage(int Id)
        // {
        //     var userProfile = await _context.UserProfile.FindAsync(Id);
        //     if (userProfile == null || userProfile.ProfileImage == null)
        //     {
        //         return NotFound();
        //     }

        //     return File(userProfile.ProfileImage, "image/jpeg");
        // }

        [HttpGet("{Id}")]
        public async Task<ActionResult<UserProfile>> GetUserProfile(int Id)
        {
            var userProfile = await _context.UserProfile.FindAsync(Id);
            if (userProfile == null)
            {
                return NotFound();
            }

            return Ok(userProfile);
        }


        [HttpGet("combined-feed")]
        public async Task<ActionResult<IEnumerable<FeedItemDto>>> GetCombinedFeed()
        {
            // Fetch social posts
            var socialPosts = await _context.SocialPosts
                .Join(_context.UserProfile,
                      post => post.UserId,
                      user => user.UserId,
                      (post, user) => new FeedItemDto
                      {
                          Name = user.Name,
                          CreatedAt = post.CreatedAt,
                          ImageUrl = post.ImageUrl,
                          Content = post.Content,
                          PostHeader = post.PostHeader, // Set PostHeader for social posts
                          LikeCount = post.LikeCount,
                          CommentCount = post.CommentCount,
                          BookmarkCount = post.BookmarkCount,
                          SharesCount = post.SharesCount,
                          Type = "social_post"
                      })
                .ToListAsync();

            // Fetch product reviews
            var productReviews = await _context.Reviews
                .Join(_context.UserProfile,
                      review => review.UserId,
                      user => user.UserId,
                      (review, user) => new
                      {
                          review,
                          user
                      })
                .Join(_context.ProductImage,
                      reviewUser => reviewUser.review.ProductId,
                      productImage => productImage.ProductId,  // Join on ProductId to fetch image
                      (reviewUser, productImage) => new FeedItemDto
                      {
                          Name = reviewUser.user.Name,
                          CreatedAt = reviewUser.review.CreatedAt,
                          ImageUrl = productImage.ImageUrl,
                          Content = reviewUser.review.ReviewText,
                          ReviewId = reviewUser.review.ReviewId,
                          Rating = reviewUser.review.Rating ?? 1,
                          LikeCount = reviewUser.review.LikeCount,
                          CommentCount = reviewUser.review.CommentCount,
                          BookmarkCount = reviewUser.review.BookmarkCount,
                          SharesCount = reviewUser.review.SharesCount,
                          ProductName = _context.Products
                                               .Where(p => p.ProductId == reviewUser.review.ProductId)
                                               .Select(p => p.ProductName)
                                               .FirstOrDefault(), // Fetch ProductName
                          CompanyName = _context.Companies
                                                .Where(c => c.CompanyId == _context.Products
                                                                                   .Where(p => p.ProductId == reviewUser.review.ProductId)
                                                                                   .Select(p => p.CompanyId)
                                                                                   .FirstOrDefault())
                                                .Select(c => c.Name)
                                                .FirstOrDefault(), // Fetch CompanyName
                          Type = "product_review"
                      })
                .ToListAsync();

            // Fetch company or distributor reviews
            var companyDistributorReviews = await _context.CompanyDistributorReviews
                .Join(_context.UserProfile,
                      review => review.UserId,
                      user => user.UserId,
                      (review, user) => new
                      {
                          review,
                          user
                      })
                .Join(_context.CompanyImage,
                      reviewUser => reviewUser.review.CompanyDistributorId,
                      companyImage => companyImage.CompanyId,  // Assuming CompanyId is correct in CompanyImages
                      (reviewUser, companyImage) => new FeedItemDto
                      {
                          Name = reviewUser.user.Name,
                          CreatedAt = reviewUser.review.CreatedAt,
                          ImageUrl = companyImage.ImageUrl,
                          Content = reviewUser.review.ReviewText,
                          ReviewId = reviewUser.review.ReviewId,
                          AverageRating = (reviewUser.review.EnvironmentalRating +
                                           reviewUser.review.SocialRating +
                                           reviewUser.review.GovernanceRating) / 3, // Calculate average rating
                          LikeCount = reviewUser.review.LikeCount,
                          CommentCount = reviewUser.review.CommentCount,
                          BookmarkCount = reviewUser.review.BookmarkCount,
                          SharesCount = reviewUser.review.SharesCount,
                          CompanyName = _context.Companies
                                                .Where(c => c.CompanyId == reviewUser.review.CompanyDistributorId)
                                                .Select(c => c.Name)
                                                .FirstOrDefault(), // Fetch CompanyName for reviews
                          Type = "company_distributor_review"
                      })
                .ToListAsync();

            // Combine and sort by CreatedAt
            var combinedFeed = socialPosts.Concat(productReviews)
                                          .Concat(companyDistributorReviews)
                                          .OrderByDescending(item => item.CreatedAt)
                                          .ToList();

            return Ok(combinedFeed);
        }

    }

}
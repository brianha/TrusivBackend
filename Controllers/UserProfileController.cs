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

[HttpGet("ProductAttributes")]
public IActionResult GetProductAttributes()
{
    var attributes = _context.ProductAttributes.Select(a => new
    {
        a.AttributeID,
        a.AttributeName
    }).ToList();


    return Ok(attributes);
}


[HttpPost("ProductAttributesValues")]
public IActionResult AddProductAttributeValue([FromBody] ProductAttributeValueDto dto)
{
    var attributeValue = new ProductAttributeValue
    {
        ProductID = dto.ProductId,
        AttributeID = dto.AttributeId,
        Value = dto.Value
    };

    _context.ProductAttributeValues.Add(attributeValue);
    _context.SaveChanges();

    return Ok(new { Message = "Attribute value added successfully." });
}


[HttpPost("addProductWithAttributes")]
public async Task<IActionResult> AddProductWithAttributes(ProductWithAttributesDto dto)
{
    using var transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        // Save Product
        var product = new Product
        {
            ProductName = dto.ProductName,
            ProductDescription = dto.Description,
            Barcode = dto.Barcode,
            CompanyId = dto.CompanyId,
            Brand = dto.Brand,
            ProductCategory = dto.CategoryId,
            CreatedAt = DateTime.UtcNow,
            ProductHighlight = dto.ProductHighlight
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        if (dto.Attributes != null && dto.Attributes.Any())
        {
            // Fetch existing attributes to ensure they exist
            var existingAttributes = await _context.ProductAttributes.ToListAsync();
            var attributeDictionary = existingAttributes.ToDictionary(a => a.AttributeName, a => a.AttributeID);

            foreach (var attribute in dto.Attributes)
            {
                // Check if the attribute exists in the ProductAttributes table
                if (!attributeDictionary.ContainsKey(attribute.Name))
                {
                    // Skip adding new attributes to ProductAttributes table
                    return BadRequest(new { message = $"Attribute '{attribute.Name}' does not exist in the database." });
                }

                var attributeValue = new ProductAttributeValue
                {
                    ProductID = product.ProductId,
                    AttributeID = attributeDictionary[attribute.Name],
                    Value = attribute.Value
                };
                _context.ProductAttributeValues.Add(attributeValue);
            }

            await _context.SaveChangesAsync();
        }

        await transaction.CommitAsync();
        return Ok(new { product.ProductId });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
        Console.WriteLine($"Stack Trace: {ex.StackTrace}");
        return BadRequest(new { message = ex.Message });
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

        [ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly YourDbContext _context;

    public ProductsController(YourDbContext context)
    {
        _context = context;
    }

    
 
}

[HttpGet]
[Route("companyDistributorId")]
public async Task<IActionResult> GetReviews(int companyDistributorId)
{
    var reviews = await _context.CompanyDistributorReviews
        .Where(r => r.CompanyDistributorId == companyDistributorId)
        .Join(
            _context.Companies, // Join with the Companies table
            review => review.CompanyDistributorId, // Join condition (adjust if necessary)
            company => company.CompanyId, // Corresponding field in Companies table
            (review, company) => new { review, company }
        )
        .Join(
            _context.CompanyImage, // Join with the CompanyImages table
            combined => combined.company.CompanyId, // Join condition
            image => image.CompanyId, // Corresponding field in CompanyImages table
            (combined, image) => new
            {
                combined.review.ReviewId,
                combined.review.CompanyDistributorId,
                combined.review.UserId,
                combined.review.EnvironmentalRating,
                combined.review.SocialRating,
                combined.review.GovernanceRating,
                combined.review.EnvironmentalComment,
                combined.review.SocialComment,
                combined.review.GovernanceComment,
                combined.review.CreatedAt,
                combined.review.AverageRating,
                combined.review.ReviewText,
                combined.review.LikeCount,
                combined.review.CommentCount,
                combined.review.SharesCount,
                combined.review.BookmarkCount,
                CompanyName = combined.company.Name, // Add Company Name
                CompanyImageUrl = image.ImageUrl // Add Company Image URL
            }
        )
        .ToListAsync();

    return Ok(reviews);
}


[HttpPost]
 [HttpPost("AddCompanyImage")]
   public async Task<IActionResult> AddCompanyImage([FromBody] AddCompanyImageRequest request)
    {
        if (request == null || string.IsNullOrEmpty(request.ImageUrl) || request.CompanyId <= 0)
        {
            return BadRequest("Invalid request payload.");
        }

        // Check if the company exists
        var companyExists = await _context.Companies.AnyAsync(c => c.CompanyId == request.CompanyId);
        if (!companyExists)
        {
            return NotFound("Company not found.");
        }

        // Add the new image entry
        var companyImage = new CompanyImage
        {
            CompanyId = request.CompanyId,
            ImageUrl = request.ImageUrl,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            _context.CompanyImage.Add(companyImage);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Company image saved successfully.", ImageId = companyImage.ImageId });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

[HttpPost]
        [Route("AddProductImage")]
    public async Task<IActionResult> AddProductImage([FromBody] AddProductImageRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("Invalid request data.");
        }

        var newImage = new ProductImage
        {
            ProductId = request.ProductId,
            ImageUrl = request.ImageUrl,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            _context.ProductImages.Add(newImage);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Image saved successfully!", ImageId = newImage.ImageId });
        }
        catch (Exception ex)
        {
            // Log the exception
            return StatusCode(500, "An error occurred while saving the image.");
        }
    }

        [HttpPost]
        [Route("CreatePost")]
        public async Task<IActionResult> CreatePost([FromBody] CreatePostRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("Invalid request data.");
        }

        // Create a new SocialPost entity
        var newPost = new SocialPost
        {
            UserId = 1, // Provide the user ID dynamically in production
            PostHeader = request.Header,
            Content = request.Content,
            ImageUrl = request.ImageUrl,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            LikeCount = 0,
            CommentCount = 0,
            BookmarkCount = 0,
            SharesCount = 0
        };

        // Add and save to the database
        _context.SocialPosts.Add(newPost);
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Post created successfully!", PostId = newPost.PostId });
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
        //         return NotFound()    ;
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
    try
    {
      var socialPosts = await _context.SocialPosts
    .Join(_context.UserProfile,
          post => post.UserId,
          user => user.UserId,
          (post, user) => new FeedItemDto
          {
              Name = user.Name,
              ProfileImageUrl = user.ProfileImageUrl ?? "default_profile.jpg", // Add profile image handling
              CreatedAt = post.CreatedAt,
              ImageUrl = post.ImageUrl,
              Content = post.Content,
              PostHeader = post.PostHeader,
              LikeCount = post.LikeCount,
              CommentCount = post.CommentCount,
              BookmarkCount = post.BookmarkCount,
              SharesCount = post.SharesCount,
              Type = "social_post"
          })
    .ToListAsync();

        Console.WriteLine($"DEBUG: Social Posts Count: {socialPosts.Count}");
        foreach (var post in socialPosts)
        {
            Console.WriteLine($"DEBUG: Social Post - Name: {post.Name}, CreatedAt: {post.CreatedAt}");
        }

        // Fetch product reviews
      var productReviews = await _context.Reviews
    .Join(_context.UserProfile,
          review => review.UserId,
          user => user.UserId,
          (review, user) => new { review, user })
    .GroupJoin(_context.ProductImage,
               reviewUser => reviewUser.review.ProductId,
               productImage => productImage.ProductId,
               (reviewUser, productImages) => new { reviewUser, productImage = productImages.FirstOrDefault() })
    .Select(x => new FeedItemDto
    {
        // Existing fields
        Name = x.reviewUser.user.Name,
        ProfileImageUrl = x.reviewUser.user.ProfileImageUrl ?? "default_profile.jpg",
        CreatedAt = x.reviewUser.review.CreatedAt,
        ImageUrl = x.productImage != null ? x.productImage.ImageUrl : "default_image.jpg",
        Content = x.reviewUser.review.ReviewText,
        ReviewId = x.reviewUser.review.ReviewId,
        Rating = x.reviewUser.review.Rating ?? 1,
        LikeCount = x.reviewUser.review.LikeCount,
        CommentCount = x.reviewUser.review.CommentCount,
        BookmarkCount = x.reviewUser.review.BookmarkCount,
        SharesCount = x.reviewUser.review.SharesCount,
        ProductName = _context.Products
                              .Where(p => p.ProductId == x.reviewUser.review.ProductId)
                              .Select(p => p.ProductName)
                              .FirstOrDefault() ?? "Unknown Product",
        CompanyName = _context.Companies
                              .Where(c => c.CompanyId == _context.Products
                                                       .Where(p => p.ProductId == x.reviewUser.review.ProductId)
                                                       .Select(p => p.CompanyId)
                                                       .FirstOrDefault())
                              .Select(c => c.Name)
                              .FirstOrDefault() ?? "Unknown Company",
        Type = "product_review",

        // ***** NEW: Add product description from the Products table *****
        Description = _context.Products
                              .Where(p => p.ProductId == x.reviewUser.review.ProductId)
                              .Select(p => p.ProductDescription)
                              .FirstOrDefault() ?? "No description available"
    })
    .ToListAsync();



        Console.WriteLine($"DEBUG: Product Reviews Count: {productReviews.Count}");
        foreach (var review in productReviews)
        {
            Console.WriteLine($"DEBUG: Product Review - Name: {review.Name}, Product: {review.ProductName}, CreatedAt: {review.CreatedAt}");
        }

        // Fetch company or distributor reviews
       var companyDistributorReviews = await _context.CompanyDistributorReviews
    .Join(_context.UserProfile,
          review => review.UserId,
          user => user.UserId,
          (review, user) => new { review, user })
    .GroupJoin(_context.CompanyImage,
               reviewUser => reviewUser.review.CompanyDistributorId,
               companyImage => companyImage.CompanyId,
               (reviewUser, companyImages) => new { reviewUser, companyImage = companyImages.FirstOrDefault() })
    .Select(x => new FeedItemDto
    {
        Name = x.reviewUser.user.Name,
        ProfileImageUrl = x.reviewUser.user.ProfileImageUrl ?? "default_profile.jpg", // Add profile image handling
        CreatedAt = x.reviewUser.review.CreatedAt,
        ImageUrl = x.companyImage != null ? x.companyImage.ImageUrl : "default_image.jpg",
        Content = x.reviewUser.review.ReviewText,
        ReviewId = x.reviewUser.review.ReviewId,
        AverageRating = 1,
        LikeCount = x.reviewUser.review.LikeCount,
        CommentCount = x.reviewUser.review.CommentCount,
        BookmarkCount = x.reviewUser.review.BookmarkCount,
        SharesCount = x.reviewUser.review.SharesCount,
        CompanyName = _context.Companies
                              .Where(c => c.CompanyId == x.reviewUser.review.CompanyDistributorId)
                              .Select(c => c.Name)
                              .FirstOrDefault() ?? "Unknown Company",
        Type = "company_distributor_review"
    })
    .ToListAsync();


        Console.WriteLine($"DEBUG: Company Distributor Reviews Count: {companyDistributorReviews.Count}");
        foreach (var review in companyDistributorReviews)
        {
            Console.WriteLine($"DEBUG: Company Review - Name: {review.Name}, Company: {review.CompanyName}, CreatedAt: {review.CreatedAt}");
        }

        // Combine and sort by CreatedAt
        var combinedFeed = socialPosts.Concat(productReviews)
                                      .Concat(companyDistributorReviews)
                                      .OrderByDescending(item => item.CreatedAt)
                                      .ToList();

        Console.WriteLine($"DEBUG: Combined Feed Count: {combinedFeed.Count}");
        foreach (var item in combinedFeed)
        {
            Console.WriteLine($"DEBUG: Combined Feed Item - Type: {item.Type}, Name: {item.Name}, CreatedAt: {item.CreatedAt}");
        }

        return Ok(combinedFeed);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"ERROR: {ex.Message}");
        Console.WriteLine($"STACK TRACE: {ex.StackTrace}");
        return StatusCode(500, "Internal Server Error");
    }
}



    }

}
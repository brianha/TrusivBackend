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
public async Task<IActionResult> GetProfileImage(int Id)
{
    var userProfile = await _context.UserProfile.FindAsync(Id);
    if (userProfile == null || userProfile.ProfileImage == null)
    {
        return NotFound();
    }

    return File(userProfile.ProfileImage, "image/jpeg");
}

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
}

    }
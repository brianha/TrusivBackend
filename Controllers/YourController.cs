using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YourNamespace.Models;

namespace YourNamespace.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class YourController : ControllerBase
    {

        private readonly YourDbContext _context;
        private readonly ILogger<YourController> _logger;

        public YourController(YourDbContext context, ILogger<YourController> logger)
        {
            _context = context;
            _logger = logger;
        }
        // public YourController(YourDbContext context)
        // {
        //     _context = context;
        // }


        [AllowAnonymous]
        [HttpGet("your-endpoint/{id}")]
        public async Task<ActionResult<Comments>> GetById(int id)
        {
            var model = await _context.Comments.FindAsync(id);
            if (model == null)
            {
                return NotFound();
            }
            return model;   
        }

       [AllowAnonymous]
        [HttpPost("your-endpoint")]
        public async Task<ActionResult<Comments>> AddComment(CommentDto commentDto)
        {
            if (commentDto == null || string.IsNullOrEmpty(commentDto.Text) || string.IsNullOrEmpty(commentDto.ProductId))
            {
                return BadRequest("Invalid comment data.");
            }

            var newCommentId = await _context.InsertCommentAsync(commentDto.ProductId, commentDto.Text);
            var newComment = await _context.Comments.FindAsync(newCommentId);
            if (newComment == null)
            {
                _logger.LogError("Comment not found after insertion.");
                return StatusCode(500, "A problem happened while handling your request.");
            }
            
            return CreatedAtAction(nameof(GetById), new { id = newComment.Id }, newComment);
        }



       
       
    }




}
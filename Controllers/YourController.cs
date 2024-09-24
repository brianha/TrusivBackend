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

        public YourController(YourDbContext context)
        {
            _context = context;
        }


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
            var newCommentId = await _context.InsertCommentAsync(commentDto.ProductId, commentDto.Text);
            var newComment = await _context.Comments.FindAsync(newCommentId);
            return CreatedAtAction(nameof(GetById), new { id = newComment.Id }, newComment);
        }
       
    }
}
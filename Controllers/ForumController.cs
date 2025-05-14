using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AgriEnergyConnect.Data;
using AgriEnergyConnect.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgriEnergyConnect.Controllers
{
    [Route("[controller]")]
    public class ForumController : Controller
    {
         private readonly AppDbContext _context;
        private readonly ILogger<ForumController> _logger;

        public ForumController(AppDbContext context)
        {
            _context = context;
 
        }

          public async Task<IActionResult> Index(string? category = null)
        {
            IQueryable<ForumPost> query = _context.ForumPosts
                .Include(fp => fp.User)
                .Include(fp => fp.Replies)
                .OrderByDescending(fp => fp.IsSticky)
                .ThenByDescending(fp => fp.PostDate);

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(fp => fp.Category == category);
            }

            var posts = await query.ToListAsync();
            ViewBag.Categories = await _context.ForumPosts
                .Select(fp => fp.Category)
                .Distinct()
                .ToListAsync();

            return View(posts);
        }

        [HttpGet]
        [Authorize]
        public IActionResult CreatePost()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePost(ForumPostViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var post = new ForumPost
                {
                    UserId = Guid.Parse(userId),
                    Title = model.Title,
                    Content = model.Content,
                    Category = model.Category
                };

                _context.ForumPosts.Add(post);
                await _context.SaveChangesAsync();

                return RedirectToAction("ViewPost", new { id = post.Id });
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ViewPost(Guid id)
        {
            var post = await _context.ForumPosts
                .Include(fp => fp.User)
                .Include(fp => fp.Replies)
                .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(fp => fp.Id == id);

            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReply(Guid postId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return RedirectToAction("ViewPost", new { id = postId });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var reply = new ForumReply
            {
                PostId = postId,
                UserId = Guid.Parse(userId),
                Content = content
            };

            _context.ForumReplies.Add(reply);
            await _context.SaveChangesAsync();

            return RedirectToAction("ViewPost", new { id = postId });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsSolution(Guid replyId, Guid postId)
        {
            var reply = await _context.ForumReplies.FindAsync(replyId);
            if (reply == null)
            {
                return NotFound();
            }

            // Only the post author can mark a reply as solution
            var post = await _context.ForumPosts.FindAsync(postId);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (post == null || post.UserId != Guid.Parse(userId))
            {
                return Forbid();
            }

            // Clear any existing solution for this post
            var existingSolutions = await _context.ForumReplies
                .Where(r => r.PostId == postId && r.IsSolution)
                .ToListAsync();

            foreach (var existing in existingSolutions)
            {
                existing.IsSolution = false;
                _context.ForumReplies.Update(existing);
            }

            // Mark the selected reply as solution
            reply.IsSolution = true;
            _context.ForumReplies.Update(reply);

            await _context.SaveChangesAsync();

            return RedirectToAction("ViewPost", new { id = postId });
        }

    }
}
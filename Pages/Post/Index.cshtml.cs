using Blog_Post.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Blog_Post.Pages.Post
{
    [Authorize]
    public class IndexModel(AppDBContext _db) : PageModel
    {
        public IEnumerable<PostEnity> Posts { get; set; }

        [BindProperty]
        public string SearchText { get; set; } = "";
        public async Task OnGet()
        {
            Posts = await _db.Posts.Include(c => c.Category).Include(t => t.Tags).ToListAsync();

        }


        public async Task<IActionResult> OnPost(int id)
        {
            var post = await _db.Posts.FindAsync(id);
            _db.Posts.Remove(post);
            await _db.SaveChangesAsync();

            return RedirectToPage();
        }



        public async Task<IActionResult> OnPostSearch()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
                return RedirectToPage();

            DateTime parsedDate;
            bool isDate = DateTime.TryParse(SearchText, out parsedDate);

            Posts = await _db.Posts
                .Include(p => p.Category)
                .Include(p => p.Tags)
                .Where(p =>
                    p.Title.Contains(SearchText) ||
                    p.Content.Contains(SearchText) ||
                    p.Category.Name.Contains(SearchText) ||
                    p.Tags.Any(t => t.Name.Contains(SearchText)) ||
                    p.CreatedBy.Contains(SearchText) ||
                    p.UpdatedBy.Contains(SearchText) ||
                    (isDate && p.CreatedAt.Date == parsedDate.Date) ||
                    (isDate && p.UpdatedAt.HasValue && p.UpdatedAt.Value.Date == parsedDate.Date)
                )
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Page();
        }




    }
}














using Blog_Post.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Blog_Post.Pages.Post
{
    public class PublicDetailsModel(AppDBContext _db) : PageModel
    {
   
        [BindProperty(SupportsGet = true)]
        public int? TagId { get; set; } = null;

        public PostEnity Post { get; set; } = null!;
        public List<TagEntity> Tags { get; set; } = new();

        [BindProperty]
        public string SearchText { get; set; } = "";

        public List<PostEnity> SearchResults { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Post = await _db.Posts
                .Include(p => p.Category)
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Post == null)
                return NotFound();

            Tags = await _db.Tags.ToListAsync();

         
            if (TagId.HasValue)
            {
                SearchResults = await _db.Posts
                    .Include(p => p.Category)
                    .Include(p => p.Tags)
                    .Where(p => p.Tags.Any(t => t.Id == TagId.Value))
                    .OrderByDescending(p => p.CreatedAt)
                    .ToListAsync();
            }

            return Page();
        }


        public async Task<IActionResult> OnPostSearchAsync(int id)
        {
            // Load main post
            Post = await _db.Posts
                .Include(p => p.Category)
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Post == null)
                return NotFound();

            Tags = await _db.Tags.ToListAsync();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                DateTime parsedDate;
                bool isDate = DateTime.TryParse(SearchText, out parsedDate);

                SearchResults = await _db.Posts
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
            }

            return Page();
        }
    }
}

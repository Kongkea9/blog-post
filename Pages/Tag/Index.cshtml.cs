using Blog_Post.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Blog_Post.Pages.Tag
{
    [Authorize]
    public class IndexModel(AppDBContext _db) : PageModel
    {

        public IEnumerable<TagEntity> Tags { get; set; }

        [BindProperty]
        public string SearchText { get; set; } = "";
        public async Task OnGet()
        {
            Tags = await _db.Tags.ToListAsync();
        }

        public async Task<IActionResult> OnPost(int id)
        {
            var tag = await _db.Tags.FindAsync(id); 
            _db.Tags.Remove(tag);
            await _db.SaveChangesAsync();

            return RedirectToPage();
        }


        public async Task<IActionResult> OnPostSearch()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
                return RedirectToPage();

            DateTime parsedDate;
            bool isDate = DateTime.TryParse(SearchText, out parsedDate);

            Tags = await _db.Tags
                .Where(t =>
                    t.Name.Contains(SearchText) ||
                    t.CreatedBy.Contains(SearchText) ||
                    t.UpdatedBy.Contains(SearchText) ||
                    (isDate && t.CreatedAt.Date == parsedDate.Date) ||
                    (isDate && t.UpdatedAt.HasValue && t.UpdatedAt.Value.Date == parsedDate.Date)
                )
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();

            return Page();
        }

    }
}

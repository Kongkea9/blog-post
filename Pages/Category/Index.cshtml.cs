using Blog_Post.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Blog_Post.Pages.Category
{
    [Authorize]
    public class IndexModel(AppDBContext _db) : PageModel
    {

        public IEnumerable<CategoryEntity> Categories { get; set; }

        //if not use task it will close connction

        [BindProperty]
        public string SearchText { get; set; } = "";
        public async Task OnGet()
        {
            Categories = await _db.Categories.ToListAsync();

        }

        public async Task<IActionResult> OnPost(int id)
        {
            var cate = await _db.Categories.FindAsync(id);
            _db.Categories.Remove(cate);
            await _db.SaveChangesAsync();

            
            return RedirectToPage();
        }



        public async Task<IActionResult> OnPostSearch()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
                return RedirectToPage();

            DateTime parsedDate;
            bool isDate = DateTime.TryParse(SearchText, out parsedDate);

            Categories = await _db.Categories
                .Where(c =>
                    c.Name.Contains(SearchText) ||
                    c.CreatedBy.Contains(SearchText) ||
                    c.UpdatedBy.Contains(SearchText) ||
                    (isDate && c.CreatedAt.Date == parsedDate.Date) ||
                    (isDate && c.UpdatedAt.HasValue && c.UpdatedAt.Value.Date == parsedDate.Date)
                )
                .OrderBy(c => c.CreatedAt) // optional
                .ToListAsync();

            return Page();
        }




    }
}

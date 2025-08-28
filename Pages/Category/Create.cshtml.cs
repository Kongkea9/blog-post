using Blog_Post.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Blog_Post.Pages.Category
{
    [Authorize]
    public class CreateModel(AppDBContext _db, UserManager<AppUser> _userManager) : PageModel
    {
        [BindProperty]
        public CategoryEntity category { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {
            ModelState.Remove("category.Posts");
            ModelState.Remove("category.CreatedAt");
            ModelState.Remove("category.CreatedBy");
            ModelState.Remove("category.UpdatedAt");
            ModelState.Remove("category.UpdatedBy");

            if (ModelState.IsValid)
            {
                category.CreatedAt = DateTime.UtcNow;

                var currentUser = await _userManager.GetUserAsync(User);
                category.CreatedBy = currentUser != null
                    ? $"{currentUser.firstName} {currentUser.lastName}"
                    : "Unknown";

                await _db.Categories.AddAsync(category);
                await _db.SaveChangesAsync();

                return RedirectToPage("/Category/Index");
            }

            return Page();
        }
    }
}

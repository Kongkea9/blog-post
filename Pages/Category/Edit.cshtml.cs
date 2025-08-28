using Blog_Post.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Blog_Post.Pages.Category
{
    [Authorize]
    public class EditModel(AppDBContext _db, UserManager<AppUser> _userManager) : PageModel
    {
        [BindProperty]
        public CategoryEntity category { get; set; }

        public async Task OnGet(int id)
        {
            category = await _db.Categories.FindAsync(id);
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
                var existCategory = await _db.Categories.FindAsync(category.Id);

                existCategory.UpdatedAt = DateTime.UtcNow;

                var currentUser = await _userManager.GetUserAsync(User);
                existCategory.UpdatedBy = currentUser != null
                    ? $"{currentUser.firstName}   {currentUser.lastName}"
                    : "Admin";

                existCategory.Name = category.Name;

                await _db.SaveChangesAsync();

                return RedirectToPage("/Category/Index");
            }

            return Page();
        }
    }
}

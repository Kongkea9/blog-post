
using Blog_Post.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;

namespace Blog_Post.Pages.Tag
{
    [Authorize]
    public class CreateModel(AppDBContext _db, UserManager<AppUser> _userManager) : PageModel
    {
        [BindProperty]
        public TagEntity tag { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPost()
        {
           
            ModelState.Remove("tag.Posts");
            ModelState.Remove("tag.CreatedAt");
            ModelState.Remove("tag.CreatedBy");
            ModelState.Remove("tag.UpdatedAt");
            ModelState.Remove("tag.UpdatedBy");

            if (ModelState.IsValid)
            {
              
                tag.CreatedAt = DateTime.UtcNow;

                var currentUser = await _userManager.GetUserAsync(User);
                tag.CreatedBy = currentUser != null
                                ? $"{currentUser.firstName}     {currentUser.lastName}"
                                : "Admin";

                await _db.Tags.AddAsync(tag);
                await _db.SaveChangesAsync();

                return RedirectToPage("/Tag/Index");
            }

            return Page();
        }
    }
}

using Blog_Post.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace Blog_Post.Pages.Tag
{
    [Authorize]
    public class EditModel(AppDBContext _db, UserManager<AppUser> _userManager) : PageModel
    {
        [BindProperty]
        public TagEntity tag { get; set; }

        public async Task OnGet(int id)
        {
            tag = await _db.Tags.FindAsync(id);
        }

        public async Task<IActionResult> OnPost()
        {
            ModelState.Remove("tag.Posts");
            ModelState.Remove("tag.CreatedAt");
            ModelState.Remove("tag.CreatedBy");
            ModelState.Remove("tag.UpdatedAt");
            ModelState.Remove("tag.UpdatedBy");

            if (ModelState.IsValid)
            {
                var existTag = await _db.Tags.FindAsync(tag.Id);

                if (existTag == null) return NotFound();

                existTag.Name = tag.Name;
                existTag.UpdatedAt = DateTime.UtcNow;

                var currentUser = await _userManager.GetUserAsync(User);
                existTag.UpdatedBy = currentUser != null
                                     ? $"{currentUser.firstName}       {currentUser.lastName}"
                                     : "Admin";

                await _db.SaveChangesAsync();
                return RedirectToPage("/Tag/Index");
            }

            return Page();
        }
    }
}






using Blog_Post.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Blog_Post.Pages.Post
{
    [Authorize]
    public class CreateModel(AppDBContext _db, IWebHostEnvironment _environment, UserManager<AppUser> _userManager) : PageModel
    {
        [BindProperty]
        public PostEnity Post { get; set; }

        public SelectList CategoryItems { get; set; }

        [BindProperty]
        public int SelectedCategory { get; set; }

        public IEnumerable<TagEntity> Tags { get; set; }

        [BindProperty]
        public List<int> SelectedTags { get; set; } = new List<int>();

        public async Task OnGet()
        {
            var categories = await _db.Categories.ToListAsync();
            CategoryItems = new SelectList(categories, nameof(CategoryEntity.Id), nameof(CategoryEntity.Name));
            Tags = await _db.Tags.ToListAsync();
        }

        public async Task<IActionResult> OnPost()
        {
            ModelState.Remove("Post.Thumbnail");
            ModelState.Remove("Post.Category");
            ModelState.Remove("Post.ImgFile");
            ModelState.Remove("Post.Tags");
            ModelState.Remove("Post.CreatedAt");
            ModelState.Remove("Post.CreatedBy");
            ModelState.Remove("Post.UpdatedAt");
            ModelState.Remove("Post.UpdatedBy");

            var imgName = "";

            if (ModelState.IsValid)
            {
                // Handle image upload
                if (Post.ImgFile != null && Post.ImgFile.Length > 0)
                {
                    var uploadFolder = Path.Combine(_environment.WebRootPath, "upload");
                    if (!Directory.Exists(uploadFolder))
                        Directory.CreateDirectory(uploadFolder);

                    var fileName = Path.GetFileName(Post.ImgFile.FileName);
                    var extension = Path.GetExtension(Post.ImgFile.FileName);
                    var uploadFileName = $"{Path.GetFileNameWithoutExtension(fileName)}_{Guid.NewGuid()}{extension}";
                    var filePath = Path.Combine(uploadFolder, uploadFileName);

                    using var fileStream = new FileStream(filePath, FileMode.Create);
                    await Post.ImgFile.CopyToAsync(fileStream);

                    imgName = uploadFileName;
                }

                Post.Thumbnail = imgName;
                Post.CategoryEntityId = SelectedCategory;
                Post.CreatedAt = DateTime.UtcNow;

                // Set CreatedBy using FirstName + LastName
                var currentUser = await _userManager.GetUserAsync(User);
                Post.CreatedBy = currentUser != null
                    ? $"{currentUser.firstName}   {currentUser.lastName}"
                    : "Admin";

                // Handle tags
                Post.Tags = new List<TagEntity>();
                foreach (var tagId in SelectedTags)
                {
                    var tag = await _db.Tags.FirstAsync(t => t.Id == tagId);
                    Post.Tags.Add(tag);
                }

                await _db.Posts.AddAsync(Post);
                await _db.SaveChangesAsync();

                return RedirectToPage("/Post/Index");
            }

            await OnGet(); // Reload categories and tags for redisplay
            return Page();
        }
    }
}

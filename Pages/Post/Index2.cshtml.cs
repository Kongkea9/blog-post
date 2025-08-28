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
    public class Index2Model(AppDBContext _db, IWebHostEnvironment _environment, UserManager<AppUser> _userManager) : PageModel
    {
        [BindProperty]
        public PostEnity Post { get; set; }

        [BindProperty]
        public int SelectedCategory { get; set; }

        [BindProperty]
        public List<int> SelectedTags { get; set; } = new List<int>();

        [BindProperty]
        public bool ClearImage { get; set; }

        public SelectList CategoryItems { get; set; }
        public IEnumerable<TagEntity> Tags { get; set; }

        public async Task<IActionResult> OnGet(int id)
        {
            Post = await _db.Posts
                            .Include(p => p.Tags)
                            .Include(p => p.Category)
                            .FirstOrDefaultAsync(p => p.Id == id);

            if (Post == null) return NotFound();

            SelectedCategory = Post.CategoryEntityId;
            SelectedTags = Post.Tags.Select(t => t.Id).ToList();

            var categories = await _db.Categories.ToListAsync();
            CategoryItems = new SelectList(categories, nameof(CategoryEntity.Id), nameof(CategoryEntity.Name));

            Tags = await _db.Tags.ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            ModelState.Remove("Post.Thumbnail");
            ModelState.Remove("Post.Category");
            ModelState.Remove("Post.ImgFile");
            ModelState.Remove("Post.Tags");
            ModelState.Remove("Post.CreatedAt");
            ModelState.Remove("Post.CreatedBy");
            ModelState.Remove("Post.UpdatedAt");
            ModelState.Remove("Post.UpdatedBy");

            if (!ModelState.IsValid)
            {
                var categories = await _db.Categories.ToListAsync();
                CategoryItems = new SelectList(categories, nameof(CategoryEntity.Id), nameof(CategoryEntity.Name));
                Tags = await _db.Tags.ToListAsync();
                return Page();
            }

            var existedPost = await _db.Posts
                                       .Include(p => p.Tags)
                                       .FirstOrDefaultAsync(p => p.Id == id);

            if (existedPost == null) return NotFound();

            // Update basic fields
            existedPost.Title = Post.Title;
            existedPost.Content = Post.Content;
            existedPost.CategoryEntityId = SelectedCategory;
            existedPost.UpdatedAt = DateTime.UtcNow;

            // Set UpdatedBy as FirstName + LastName
            var currentUser = await _userManager.GetUserAsync(User);
            existedPost.UpdatedBy = currentUser != null
                                    ? $"{currentUser.firstName}     {currentUser.lastName}"
                                    : "Admin";

            // Handle image
            if (!ClearImage && Post.ImgFile != null && Post.ImgFile.Length > 0)
            {
                if (!string.IsNullOrEmpty(existedPost.Thumbnail))
                {
                    var oldFilePath = Path.Combine(_environment.WebRootPath, "upload", existedPost.Thumbnail);
                    if (System.IO.File.Exists(oldFilePath))
                        System.IO.File.Delete(oldFilePath);
                }

                var uploadFolder = Path.Combine(_environment.WebRootPath, "upload");
                if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);

                var fileName = Path.GetFileName(Post.ImgFile.FileName);
                var extension = Path.GetExtension(Post.ImgFile.FileName);
                var uploadFileName = $"{fileName}_{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadFolder, uploadFileName);

                using var fileStream = new FileStream(filePath, FileMode.Create);
                await Post.ImgFile.CopyToAsync(fileStream);

                existedPost.Thumbnail = uploadFileName;
            }

            // Update tags
            existedPost.Tags.Clear();
            foreach (var tagId in SelectedTags)
            {
                var tag = await _db.Tags.FirstAsync(t => t.Id == tagId);
                existedPost.Tags.Add(tag);
            }

            await _db.SaveChangesAsync();
            return RedirectToPage("/Post/Index");
        }
    }
}

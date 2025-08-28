
using Blog_Post.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Blog_Post.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDBContext _dbContext;

        public IndexModel(AppDBContext context)
        {
            _dbContext = context;
        }

        public List<PostEnity> Posts { get; set; } = new();
        public List<TagEntity> Tags { get; set; } = new();
        public string? Search { get; set; }

        public void OnGet(string? search, int? tagId)
        {
            var query = _dbContext.Posts
                .Include(p => p.Category)
                .Include(p => p.Tags)
                .OrderByDescending(p => p.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                DateTime parsedDate;
                bool isDate = DateTime.TryParse(search, out parsedDate);

                query = query.Where(p =>
                                     p.Title.ToLower().Contains(search.ToLower()) ||
                                     p.Content.ToLower().Contains(search.ToLower()) ||
                                     p.CreatedBy.ToLower().Contains(search.ToLower()) ||
                                     (isDate && p.CreatedAt.Date == parsedDate.Date)
                                 );

            }

            if (tagId.HasValue)
                query = query.Where(p => p.Tags.Any(t => t.Id == tagId));

            Posts = query.ToList();
            Tags = _dbContext.Tags.ToList();
            Search = search;
        }

    }
}


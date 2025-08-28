using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace Blog_Post.Models
{
                               //primiry constructor 
    public class AppDBContext(IConfiguration configuration) : IdentityDbContext<AppUser>
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //set connection string from appsettings.json   
            optionsBuilder.UseSqlServer(configuration.GetConnectionString("conn"));
            optionsBuilder.LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information);
        }

        
        public DbSet<CategoryEntity> Categories { get; set; }
        public DbSet<TagEntity> Tags { get; set; }
        public DbSet<PostEnity> Posts { get; set; }


    }
}

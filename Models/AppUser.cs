using Microsoft.AspNetCore.Identity;

namespace Blog_Post.Models
{
    public class AppUser : IdentityUser
    {
        public string firstName { get; set; }   
        public string lastName { get; set; }

    }
}

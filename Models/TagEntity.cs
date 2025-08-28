using System.ComponentModel.DataAnnotations.Schema;

namespace Blog_Post.Models
{
    public class TagEntity
    {

        public int Id { get; set; }
        public string Name { get; set; }

      
        [NotMapped]
        public bool IsSelected { get; set; } = false;       


        // Many To Many (Many side)
        // Navigation Reference Property
        public ICollection<PostEnity> Posts { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }

        // Update info
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

    }
}

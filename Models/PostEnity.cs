using System.ComponentModel.DataAnnotations.Schema;

namespace Blog_Post.Models
{
    public class PostEnity
    {

        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Thumbnail { get; set; }

        //One To Many 
        //FK Property

        public int CategoryEntityId { get; set; }

        // Navigation Reference Property

        public CategoryEntity Category { get; set; }

        public ICollection<TagEntity> Tags { get; set; }

        [NotMapped]
        public IFormFile ImgFile { get; set; }





        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }

        // Update info
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

    }
}

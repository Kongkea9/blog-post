namespace Blog_Post.Models
{
    public class CategoryEntity
    {

        public int Id { get; set; }
        public string Name { get; set; }


        // One To Many (Many side)
        // Navigation Reference Property



        public ICollection<PostEnity> Posts { get; set; }


        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }

        // Update info
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }




    }
}

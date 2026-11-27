using System.ComponentModel.DataAnnotations;

namespace Library.DAL.Models
{
    public class Category : BaseEntity
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        // Navigational Property (Many)
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}

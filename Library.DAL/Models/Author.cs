using System.ComponentModel.DataAnnotations;

namespace Library.DAL.Models
{
    public class Author : BaseEntity
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Bio { get; set; }

        // Navigational Property (Many)
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}

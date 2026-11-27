using System.ComponentModel.DataAnnotations;

namespace Library.DAL.Models
{
    public class Book : BaseEntity
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN is required")]
        [StringLength(20)]
        public string ISBN { get; set; } = string.Empty;

        [Range(1000, 2100, ErrorMessage = "Enter a valid year")]
        [Display(Name = "Published Year")]
        public int PublishedYear { get; set; } = DateTime.Today.Year;

        [Range(1, 1000, ErrorMessage = "Total copies must be between 1 and 1000")]
        [Display(Name = "Total Copies")]
        public int TotalCopies { get; set; } = 1;

        // Managed by the service layer (borrow / return), never by the form
        [Display(Name = "Available Copies")]
        public int AvailableCopies { get; set; }

        // Navigational Properties (One) - nullable so model binding doesn't require them
        [Range(1, int.MaxValue, ErrorMessage = "Please choose an author")]
        [Display(Name = "Author")]
        public int AuthorId { get; set; }
        public Author? Author { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please choose a category")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}

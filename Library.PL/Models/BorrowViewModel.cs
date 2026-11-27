using System.ComponentModel.DataAnnotations;

namespace Library.PL.Models
{
    public class BorrowViewModel
    {
        [Required(ErrorMessage = "Please choose a book")]
        [Display(Name = "Book")]
        public int? BookId { get; set; }

        [Required(ErrorMessage = "Please choose a member")]
        [Display(Name = "Member")]
        public int? MemberId { get; set; }

        [Range(1, 60, ErrorMessage = "Loan period must be between 1 and 60 days")]
        [Display(Name = "Loan period (days)")]
        public int Days { get; set; } = 14;
    }
}

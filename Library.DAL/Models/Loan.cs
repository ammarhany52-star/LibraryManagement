namespace Library.DAL.Models
{
    public class Loan : BaseEntity
    {
        public int BookId { get; set; }
        public Book? Book { get; set; }

        public int MemberId { get; set; }
        public Member? Member { get; set; }

        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        // Computed (get-only => not mapped by EF)
        public bool IsReturned => ReturnDate.HasValue;
        public bool IsOverdue => !ReturnDate.HasValue && DueDate.Date < DateTime.Today;
    }
}

using Library.BLL.Models;
using Library.DAL.Models;

namespace Library.BLL.Interfaces
{
    public interface ILoanService
    {
        Task<Result<PaginatedList<Loan>>> GetAllAsync(int pageIndex, int pageSize, bool activeOnly);
        Task<Result<Loan>> BorrowAsync(int bookId, int memberId, int days);
        Task<Result<Loan>> ReturnAsync(int loanId);
    }
}

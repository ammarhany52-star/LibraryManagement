using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.BLL.Services
{
    public class LoanService : ILoanService
    {
        private const int MaxActiveLoansPerMember = 5;
        private readonly IUnitOfWork _unitOfWork;

        public LoanService(IUnitOfWork unitOfWork)
            => _unitOfWork = unitOfWork;

        public async Task<Result<PaginatedList<Loan>>> GetAllAsync(int pageIndex, int pageSize, bool activeOnly)
        {
            var query = _unitOfWork.Repository<Loan>().Query()
                .AsNoTracking()
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsQueryable();

            if (activeOnly)
                query = query.Where(l => l.ReturnDate == null);

            // Unreturned first, then newest
            query = query.OrderBy(l => l.ReturnDate != null).ThenByDescending(l => l.LoanDate);

            var page = await PaginatedList<Loan>.CreateAsync(query, pageIndex, pageSize);
            return Result<PaginatedList<Loan>>.Success(page);
        }

        public async Task<Result<Loan>> BorrowAsync(int bookId, int memberId, int days)
        {
            var book = await _unitOfWork.Repository<Book>().GetAsync(bookId);
            if (book is null)
                return Result<Loan>.Failure("Book is not found.");

            var member = await _unitOfWork.Repository<Member>().GetAsync(memberId);
            if (member is null)
                return Result<Loan>.Failure("Member is not found.");

            if (book.AvailableCopies <= 0)
                return Result<Loan>.Failure("No copies of this book are available right now.");

            var activeLoans = _unitOfWork.Repository<Loan>().Query()
                .Where(l => l.MemberId == memberId && l.ReturnDate == null);

            if (await activeLoans.AnyAsync(l => l.BookId == bookId))
                return Result<Loan>.Failure("This member already borrowed this book.");

            if (await activeLoans.CountAsync() >= MaxActiveLoansPerMember)
                return Result<Loan>.Failure($"A member can't borrow more than {MaxActiveLoansPerMember} books at once.");

            var loan = new Loan
            {
                BookId = bookId,
                MemberId = memberId,
                LoanDate = DateTime.Today,
                DueDate = DateTime.Today.AddDays(days)
            };

            book.AvailableCopies--;
            await _unitOfWork.Repository<Loan>().CreateAsync(loan);
            await _unitOfWork.SaveChangesAsync(); // one SaveChanges = one transaction
            return Result<Loan>.Success(loan);
        }

        public async Task<Result<Loan>> ReturnAsync(int loanId)
        {
            var loan = await _unitOfWork.Repository<Loan>().Query()
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == loanId);

            if (loan is null)
                return Result<Loan>.Failure("Loan is not found.");

            if (loan.ReturnDate.HasValue)
                return Result<Loan>.Failure("This book was already returned.");

            loan.ReturnDate = DateTime.Today;
            if (loan.Book is not null)
                loan.Book.AvailableCopies++;

            await _unitOfWork.SaveChangesAsync();
            return Result<Loan>.Success(loan);
        }
    }
}

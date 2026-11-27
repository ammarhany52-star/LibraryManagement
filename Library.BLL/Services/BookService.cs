using Library.BLL.Interfaces;
using Library.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.BLL.Services
{
    public class BookService : CrudService<Book>
    {
        public BookService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        protected override string EntityName => "Book";

        protected override IQueryable<Book> Query()
            => base.Query().Include(b => b.Author).Include(b => b.Category);

        protected override IQueryable<Book> ApplySearch(IQueryable<Book> query, string search)
            => query.Where(b => b.Title.Contains(search)
                             || b.ISBN.Contains(search)
                             || b.Author!.Name.Contains(search));

        protected override IQueryable<Book> ApplyOrder(IQueryable<Book> query)
            => query.OrderBy(b => b.Title);

        protected override async Task<string?> ValidateAsync(Book book)
        {
            if (!await UnitOfWork.Repository<Author>().Query().AnyAsync(a => a.Id == book.AuthorId))
                return "Please choose a valid author.";

            if (!await UnitOfWork.Repository<Category>().Query().AnyAsync(c => c.Id == book.CategoryId))
                return "Please choose a valid category.";

            if (await UnitOfWork.Repository<Book>().Query().AnyAsync(b => b.ISBN == book.ISBN && b.Id != book.Id))
                return "A book with this ISBN already exists.";

            return null;
        }

        // A new book starts with every copy available
        protected override void OnCreating(Book book)
            => book.AvailableCopies = book.TotalCopies;

        protected override string? ApplyUpdate(Book existing, Book incoming)
        {
            var borrowed = existing.TotalCopies - existing.AvailableCopies;
            if (incoming.TotalCopies < borrowed)
                return $"Total copies can't be less than the {borrowed} copies currently borrowed.";

            existing.Title = incoming.Title;
            existing.ISBN = incoming.ISBN;
            existing.PublishedYear = incoming.PublishedYear;
            existing.AuthorId = incoming.AuthorId;
            existing.CategoryId = incoming.CategoryId;
            existing.TotalCopies = incoming.TotalCopies;
            existing.AvailableCopies = incoming.TotalCopies - borrowed;
            return null;
        }

        protected override async Task<string?> ValidateDeleteAsync(Book book)
            => await UnitOfWork.Repository<Loan>().Query()
                   .AnyAsync(l => l.BookId == book.Id && l.ReturnDate == null)
                ? "This book is currently borrowed."
                : null;
    }
}

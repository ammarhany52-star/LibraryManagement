using Library.BLL.Interfaces;
using Library.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.BLL.Services
{
    public class AuthorService : CrudService<Author>
    {
        public AuthorService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        protected override string EntityName => "Author";

        protected override IQueryable<Author> ApplySearch(IQueryable<Author> query, string search)
            => query.Where(a => a.Name.Contains(search));

        protected override IQueryable<Author> ApplyOrder(IQueryable<Author> query)
            => query.OrderBy(a => a.Name);

        protected override string? ApplyUpdate(Author existing, Author incoming)
        {
            existing.Name = incoming.Name;
            existing.Bio = incoming.Bio;
            return null;
        }

        protected override async Task<string?> ValidateDeleteAsync(Author author)
            => await UnitOfWork.Repository<Book>().Query().AnyAsync(b => b.AuthorId == author.Id)
                ? "This author still has books. Delete or reassign them first."
                : null;
    }
}

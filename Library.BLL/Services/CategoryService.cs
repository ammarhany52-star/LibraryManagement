using Library.BLL.Interfaces;
using Library.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.BLL.Services
{
    public class CategoryService : CrudService<Category>
    {
        public CategoryService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        protected override string EntityName => "Category";

        protected override IQueryable<Category> ApplySearch(IQueryable<Category> query, string search)
            => query.Where(c => c.Name.Contains(search));

        protected override IQueryable<Category> ApplyOrder(IQueryable<Category> query)
            => query.OrderBy(c => c.Name);

        protected override async Task<string?> ValidateAsync(Category category)
            => await UnitOfWork.Repository<Category>().Query()
                   .AnyAsync(c => c.Name == category.Name && c.Id != category.Id)
                ? "A category with this name already exists."
                : null;

        protected override string? ApplyUpdate(Category existing, Category incoming)
        {
            existing.Name = incoming.Name;
            existing.Description = incoming.Description;
            return null;
        }

        protected override async Task<string?> ValidateDeleteAsync(Category category)
            => await UnitOfWork.Repository<Book>().Query().AnyAsync(b => b.CategoryId == category.Id)
                ? "This category still has books. Delete or reassign them first."
                : null;
    }
}

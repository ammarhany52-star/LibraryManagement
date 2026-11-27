using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Library.PL.Controllers
{
    public class BooksController : CrudController<Book>
    {
        private readonly ICrudService<Author> _authorService;
        private readonly ICrudService<Category> _categoryService;

        public BooksController(
            ICrudService<Book> service,
            ICrudService<Author> authorService,
            ICrudService<Category> categoryService) : base(service)
        {
            _authorService = authorService;
            _categoryService = categoryService;
        }

        protected override async Task PopulateLookupsAsync(Book? model)
        {
            var authors = (await _authorService.GetAllListAsync()).Data ?? new();
            var categories = (await _categoryService.GetAllListAsync()).Data ?? new();

            ViewBag.Authors = new SelectList(authors, nameof(Author.Id), nameof(Author.Name), model?.AuthorId);
            ViewBag.Categories = new SelectList(categories, nameof(Category.Id), nameof(Category.Name), model?.CategoryId);
        }
    }
}

namespace Library.PL.Controllers
{
    public class CategoriesController : CrudController<Category>
    {
        public CategoriesController(ICrudService<Category> service) : base(service) { }
    }
}

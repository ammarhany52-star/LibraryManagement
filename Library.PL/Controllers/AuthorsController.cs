namespace Library.PL.Controllers
{
    public class AuthorsController : CrudController<Author>
    {
        public AuthorsController(ICrudService<Author> service) : base(service) { }
    }
}

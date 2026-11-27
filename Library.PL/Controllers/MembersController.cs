namespace Library.PL.Controllers
{
    public class MembersController : CrudController<Member>
    {
        public MembersController(ICrudService<Member> service) : base(service) { }
    }
}

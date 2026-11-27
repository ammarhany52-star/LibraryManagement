using Library.BLL.Interfaces;
using Library.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.BLL.Services
{
    public class MemberService : CrudService<Member>
    {
        public MemberService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        protected override string EntityName => "Member";

        protected override IQueryable<Member> ApplySearch(IQueryable<Member> query, string search)
            => query.Where(m => m.FullName.Contains(search) || m.Email.Contains(search));

        protected override IQueryable<Member> ApplyOrder(IQueryable<Member> query)
            => query.OrderBy(m => m.FullName);

        protected override async Task<string?> ValidateAsync(Member member)
            => await UnitOfWork.Repository<Member>().Query()
                   .AnyAsync(m => m.Email == member.Email && m.Id != member.Id)
                ? "A member with this email already exists."
                : null;

        protected override string? ApplyUpdate(Member existing, Member incoming)
        {
            existing.FullName = incoming.FullName;
            existing.Email = incoming.Email;
            existing.Phone = incoming.Phone;
            existing.JoinDate = incoming.JoinDate;
            return null;
        }

        protected override async Task<string?> ValidateDeleteAsync(Member member)
            => await UnitOfWork.Repository<Loan>().Query()
                   .AnyAsync(l => l.MemberId == member.Id && l.ReturnDate == null)
                ? "This member still has unreturned books."
                : null;
    }
}

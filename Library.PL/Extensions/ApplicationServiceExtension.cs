using Library.BLL.Implementations;
using Library.BLL.Services;
using Library.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.PL.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllersWithViews();

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<ICrudService<Author>, AuthorService>();
            services.AddScoped<ICrudService<Category>, CategoryService>();
            services.AddScoped<ICrudService<Book>, BookService>();
            services.AddScoped<ICrudService<Member>, MemberService>();
            services.AddScoped<ILoanService, LoanService>();

            return services;
        }
    }
}

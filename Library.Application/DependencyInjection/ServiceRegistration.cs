using Library.Infrastructure.Repositories;
using Library.Application.Services;
using Library.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Library.Application.Interfaces;
using Library.Application.Services;
using Library.Infrastructure.Data;
using Library.Application.Interfaces;
using Library.Application.Common.Settings;
using Library.Infrastructure.Authentication;
using Library.Application.Interfaces.Library.Application.Interfaces;

namespace Library.Infrastructure.DependencyInjection
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // ✅ Example for Database (you can skip now if not using EF)
            services.AddDbContext<LibraryDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // ✅ Register Repositories
            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<IBorrowRequestRepository, BorrowRequestRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();

            // ✅ Register Services
            services.AddScoped<BookService>();
            services.AddScoped<UserService>();
            services.AddScoped<AuthService>();
            services.AddScoped<BorrowRequestService>();
            services.AddScoped<NotificationService>();

            return services;
        }
    }
}

using JWTDEMO.Application.Security;
using JWTDEMO.Domain.Users;
using JWTDEMO.Infrastructure.Security;
using JWTDEMO.Infrastructure.Users;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace JWTDEMO.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var currentAssembly = typeof(DependencyInjection).Assembly;
        string? connectionString = configuration.GetConnectionString("UserConnection");
        if (string.IsNullOrEmpty(connectionString))
            throw new InvalidOperationException("Connection string 'JwtDatabase' not found");
        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPasswordHasher,PasswordHasher>();
        services.AddScoped<IAuthService,AuthService>();
        return services;
    }
}
       

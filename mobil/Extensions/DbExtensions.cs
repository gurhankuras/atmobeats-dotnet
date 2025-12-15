using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using mobil.Data;

namespace mobil.Extensions;

public static class DbExtensions
{
    
    
    public static IServiceCollection AddMySqlDbContext(
            this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(connectionString)
                .AddInterceptors(new TimestampInterceptor());
        });
        return services;
    }

}
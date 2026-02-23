using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IMTP.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
        {
            // Register external services here
            // Example:
            // services.AddScoped<IEmailService, EmailService>();

            return services;
        }
    }
}

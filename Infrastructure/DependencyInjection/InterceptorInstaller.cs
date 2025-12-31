using Infrastructure.Interceptor;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection
{
    public static class InterceptorInstaller
    {
        public static IServiceCollection AddInterceptors(this IServiceCollection services)
        {
            services.AddScoped<AuditInterceptor>();
            return services;
        }
    }
}
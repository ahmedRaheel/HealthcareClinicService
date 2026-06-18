using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HealthcareClinicService.Infrastructure.External;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureExternal(this IServiceCollection services, IConfiguration configuration) => services;
}
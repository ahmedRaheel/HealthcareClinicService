using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using HealthcareClinicService.Application.Abstractions.Persistence;
using HealthcareClinicService.Domain.Interfaces.Commands; using HealthcareClinicService.Domain.Interfaces.Queries; using HealthcareClinicService.Infrastructure.Data.Commands; using HealthcareClinicService.Infrastructure.Data.Queries;
using HealthcareClinicService.Infrastructure.Data.Persistence.Context;
using HealthcareClinicService.Infrastructure.Data.Persistence.Options;

namespace HealthcareClinicService.Infrastructure.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureData(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            var dbOptions = sp.GetRequiredService<IOptionsMonitor<DatabaseOptions>>();
            options.UseSqlServer(dbOptions.CurrentValue.ConnectionString);
        });
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        
        services.AddScoped<IAppointmentCommandRepository, AppointmentCommandRepository>();
        services.AddScoped<IAppointmentQueryRepository, AppointmentQueryRepository>();
        services.AddScoped<IDoctorCommandRepository, DoctorCommandRepository>();
        services.AddScoped<IDoctorQueryRepository, DoctorQueryRepository>();
        services.AddScoped<IInvoiceCommandRepository, InvoiceCommandRepository>();
        services.AddScoped<IInvoiceQueryRepository, InvoiceQueryRepository>();
        services.AddScoped<IPatientCommandRepository, PatientCommandRepository>();
        services.AddScoped<IPatientQueryRepository, PatientQueryRepository>();
        services.AddScoped<IPrescriptionCommandRepository, PrescriptionCommandRepository>();
        services.AddScoped<IPrescriptionQueryRepository, PrescriptionQueryRepository>();
        return services;
    }
}
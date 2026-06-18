using HealthcareClinicService.Application;
using HealthcareClinicService.Infrastructure.Data;
using HealthcareClinicService.Infrastructure.External;
using Scalar.AspNetCore;
using HealthcareClinicService.Infrastructure.External.Observability;
using HealthcareClinicService.Api.Health;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructureData(builder.Configuration);
builder.Services.AddInfrastructureExternal(builder.Configuration);
builder.Services.AddApplicationObservability(builder.Configuration);
builder.Services.AddApiHealthChecks();
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapApiHealthChecks();
app.MapControllers();
app.Run();
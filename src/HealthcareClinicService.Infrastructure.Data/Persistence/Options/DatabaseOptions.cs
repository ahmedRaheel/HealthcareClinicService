namespace HealthcareClinicService.Infrastructure.Data.Persistence.Options;
public sealed class DatabaseOptions
{
    public const string SectionName = "Database";
    public string ConnectionString { get; set; } = string.Empty;
}
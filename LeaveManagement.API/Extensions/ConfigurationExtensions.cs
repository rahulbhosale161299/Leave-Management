using LeaveManagement.Infrastructure.Security.Interfaces;

namespace LeaveManagement.API.Extensions
{
    public static class ConfigurationExtensions
    {
        public static string GetDecryptedConnectionString(
            this IConfiguration configuration,
            IConnectionStringEncryptor encryptor,
            string name = "DefaultConnection")
        {
            return encryptor.GetDecryptedConnectionString(configuration, name);
        }

        public static T GetRequiredValue<T>(this IConfiguration configuration, string key)
        {
            var value = configuration.GetValue<T>(key);
            if (value == null)
            {
                throw new InvalidOperationException($"Configuration key '{key}' is required");
            }
            return value;
        }

        public static bool IsDevelopment(this IConfiguration configuration)
        {
            var environment = configuration["ASPNETCORE_ENVIRONMENT"];
            return environment == Environments.Development;
        }

        public static bool IsProduction(this IConfiguration configuration)
        {
            var environment = configuration["ASPNETCORE_ENVIRONMENT"];
            return environment == Environments.Production;
        }

        public static bool IsStaging(this IConfiguration configuration)
        {
            var environment = configuration["ASPNETCORE_ENVIRONMENT"];
            return environment == Environments.Staging;
        }
    }
}

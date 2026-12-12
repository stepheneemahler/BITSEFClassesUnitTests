using Microsoft.Extensions.Configuration;

namespace BITSEFClasses
{
    public static class ConfigDB
    {
        public static string GetMySqlConnectionString()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("mySqlSettings.json", optional: true, reloadOnChange: true);

            string? connectionString = builder.Build().GetConnectionString("mySql");
            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("mySqlSettings.json is missing the mySql connection string.");
            return connectionString;
        }
    }
}
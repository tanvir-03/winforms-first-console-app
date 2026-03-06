using Microsoft.Extensions.Configuration;

namespace WinFormsFirstApp.Services
{
    public static class Config
    {
        private static readonly IConfiguration _configuration;

        static Config()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();

            _configuration = builder.Build();
        }

        public static string LogFilePath
        {
            get
            {
                var v = _configuration["LogSettings:LogFilePath"];
                if (!string.IsNullOrWhiteSpace(v))
                {
                    return Path.IsPathRooted(v) ? v : Path.Combine(AppContext.BaseDirectory, v);
                }
                return Path.Combine(AppContext.BaseDirectory, "data", "app.log");
            }
        }

        public static int PageSize
        {
            get
            {
                var v = _configuration["PaginationSettings:PageSize"];
                if (int.TryParse(v, out var n) && n > 0) return n;
                return 8;
            }
        }

        public static int InitialPage
        {
            get
            {
                var v = _configuration["PaginationSettings:InitialPage"];
                if (int.TryParse(v, out var n) && n > 0) return n;
                return 1;
            }
        }

        public static string ConnectionString
        {
            get
            {
                var configConnection = _configuration["DatabaseSettings:Connection"];
                if (!string.IsNullOrWhiteSpace(configConnection))
                {
                    return configConnection;
                }

                throw new InvalidOperationException(
                    "MySQL connection string not configured. " +
                    "Set 'DatabaseSettings:Connection' in appsettings.json or " +
                    "set environment variable WF_APP_DB_CONNECTION " +
                    "(e.g., 'Server=localhost;Database=wfapp;User=root;Password=your_password;')");
            }
        }
    }
}

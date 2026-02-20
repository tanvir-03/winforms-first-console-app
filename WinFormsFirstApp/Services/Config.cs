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

        public static string DataDirectory
        {
            get
            {
                var dir = _configuration["DataSettings:DataDirectory"];
                if (string.IsNullOrWhiteSpace(dir))
                {
                     return Path.Combine(AppContext.BaseDirectory, "data");
                }
                return Path.IsPathRooted(dir) ? dir : Path.Combine(AppContext.BaseDirectory, dir);
            }
        }

        public static string CustomersFile
        {
            get
            {
                var file = _configuration["DataSettings:CustomersFile"] ?? "customers.json";
                return Path.Combine(DataDirectory, file);
            }
        }

        public static string ProductsFile
        {
            get
            {
                var file = _configuration["DataSettings:ProductsFile"] ?? "products.json";
                return Path.Combine(DataDirectory, file);
            }
        }

        public static string? LogFilePath
        {
            get
            {
                var file = _configuration["DataSettings:LogFilePath"];
                if (!string.IsNullOrWhiteSpace(file)) return Path.Combine(DataDirectory, file);
                return null;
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
    }
}

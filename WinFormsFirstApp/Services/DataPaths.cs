using System;
using System.IO;

namespace WinFormsFirstApp.Services
{
    public static class DataPaths
    {
        public static string DataDirectory =>
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "data"));

        public static string CustomersFile => Path.Combine(DataDirectory, "customers.json");
        public static string ProductsFile => Path.Combine(DataDirectory, "products.json");
    }
}


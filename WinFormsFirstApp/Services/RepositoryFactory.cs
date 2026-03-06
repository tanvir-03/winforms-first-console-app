using WinFormsFirstApp.Models;
using WinFormsFirstApp.Services.Data;

namespace WinFormsFirstApp.Services
{
    public static class RepositoryFactory
    {
        public static ICustomerRepository CreateCustomerRepository(ILogger logger)
        {
            return new MySqlCustomerRepository(logger);
        }

        public static IProductRepository CreateProductRepository(ILogger logger)
        {
            return new MySqlProductRepository(logger);
        }
    }
}

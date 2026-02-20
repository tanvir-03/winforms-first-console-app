using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        IEnumerable<Product> GetFiltered(string search, string type, int sortIndex);
        List<string> GetUniqueTypes();
    }
}


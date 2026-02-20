using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services
{
    public interface ICustomerRepository : IBaseRepository<Customer>
    {
        IEnumerable<Customer> GetFiltered(string search, int sortIndex);
    }
}


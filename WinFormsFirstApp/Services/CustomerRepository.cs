using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services
{
    public sealed class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(
            JsonDataStore dataStore,
            string filePath,
            ILogger? logger = null) : base(dataStore, filePath, logger) { }

        public override void Add(Customer item)
        {
            base.Add(item);
            Logger.LogInfo($"Added Customer {item.Id} - {item.Name}");
        }

        public override void Update(Customer updated)
        {
            var existing = InternalList.FirstOrDefault(c => c.Id == updated.Id);
            if (existing != null)
            {
                existing.Name = updated.Name;
                existing.Email = updated.Email;
                existing.Address = updated.Address;
                existing.DialCode = updated.DialCode;
                existing.PhoneNumber = updated.PhoneNumber;
                Save();
                Logger.LogInfo($"Updated Customer {updated.Id} - {updated.Name}");
            }
        }

        public override void Delete(Customer item)
        {
            var existing = InternalList.FirstOrDefault(c => c.Id == item.Id);
            if (existing != null)
            {
                InternalList.Remove(existing);
                Save();
                Logger.LogInfo($"Deleted Customer {existing.Id} - {existing.Name}");
            }
        }

        public IEnumerable<Customer> GetFiltered(string search, int sortIndex)
        {
            var query = InternalList.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    c.Email.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    c.FullPhone.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            return sortIndex switch
            {
                1 => query.OrderByDescending(c => c.Name),
                2 => query.OrderBy(c => c.Email),
                3 => query.OrderByDescending(c => c.Email),
                _ => query.OrderBy(c => c.Name)
            };
        }
    }
}

using System.ComponentModel;
using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services
{
    public sealed class CustomerRepository
    {
        private readonly JsonDataStore _dataStore;
        private readonly List<Customer> _internalList = new();

        public CustomerRepository(JsonDataStore dataStore)
        {
            _dataStore = dataStore;
            Items = new BindingList<Customer>();
        }

        public BindingList<Customer> Items { get; }

        public void Load()
        {
            var stored = _dataStore.Load<List<Customer>>(DataPaths.CustomersFile) ?? new List<Customer>();
            _internalList.Clear();
            _internalList.AddRange(stored);
        }

        public IEnumerable<Customer> GetFiltered(string search, int sortIndex)
        {
            var query = _internalList.AsEnumerable();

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

        public void Add(Customer customer)
        {
            _internalList.Add(customer);
            Save();
        }

        public void Update(Customer updated)
        {
            var existing = _internalList.FirstOrDefault(c => c.Id == updated.Id);
            if (existing != null)
            {
                existing.Name = updated.Name;
                existing.Email = updated.Email;
                existing.Address = updated.Address;
                existing.DialCode = updated.DialCode;
                existing.PhoneNumber = updated.PhoneNumber;
                Save();
            }
        }

        public void Delete(Customer customer)
        {
            var target = _internalList.FirstOrDefault(c => c.Id == customer.Id);
            if (target != null) { _internalList.Remove(target); Save(); }
        }

        private void Save() => _dataStore.Save(DataPaths.CustomersFile, _internalList);
    }
}

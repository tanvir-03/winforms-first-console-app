using System.ComponentModel;
using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services
{
    public sealed class CustomerRepository
    {
        private readonly JsonDataStore _dataStore;

        public CustomerRepository(JsonDataStore dataStore)
        {
            _dataStore = dataStore;
            Items = new BindingList<Customer>();
        }

        public BindingList<Customer> Items { get; }

        public void Load()
        {
            Items.Clear();
            var stored = _dataStore.Load<List<Customer>>(DataPaths.CustomersFile);
            foreach (var item in stored)
            {
                Items.Add(item);
            }
        }

        public void Add(Customer customer)
        {
            Items.Add(customer);
            Save();
        }

        public void Update(Customer updated)
        {
            var existing = Items.FirstOrDefault(item => item.Id == updated.Id);
            if (existing == null)
            {
                return;
            }

            existing.Name = updated.Name;
            existing.Email = updated.Email;
            existing.Address = updated.Address;
            existing.DialCode = updated.DialCode;
            existing.PhoneNumber = updated.PhoneNumber;
            Save();
        }

        public void Delete(Customer customer)
        {
            Items.Remove(customer);
            Save();
        }

        public void Save()
        {
            _dataStore.Save(DataPaths.CustomersFile, Items.ToList());
        }
    }
}


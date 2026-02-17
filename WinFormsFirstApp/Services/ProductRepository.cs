using System.ComponentModel;
using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services
{
    public sealed class ProductRepository
    {
        private readonly JsonDataStore _dataStore;

        public ProductRepository(JsonDataStore dataStore)
        {
            _dataStore = dataStore;
            Items = new BindingList<Product>();
        }

        public BindingList<Product> Items { get; }

        public void Load()
        {
            Items.Clear();
            var stored = _dataStore.Load<List<Product>>(DataPaths.ProductsFile);
            foreach (var item in stored)
            {
                Items.Add(item);
            }
        }

        public void Add(Product product)
        {
            Items.Add(product);
            Save();
        }

        public void Update(Product updated)
        {
            var existing = Items.FirstOrDefault(item => item.Id == updated.Id);
            if (existing == null)
            {
                return;
            }

            existing.Name = updated.Name;
            existing.Type = updated.Type;
            existing.Quantity = updated.Quantity;
            Save();
        }

        public void Delete(Product product)
        {
            Items.Remove(product);
            Save();
        }

        public void Save()
        {
            _dataStore.Save(DataPaths.ProductsFile, Items.ToList());
        }
    }
}


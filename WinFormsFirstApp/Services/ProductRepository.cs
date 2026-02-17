using System.ComponentModel;
using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services
{
    public sealed class ProductRepository
    {
        private readonly JsonDataStore _dataStore;
        private readonly List<Product> _internalList = new();

        public ProductRepository(JsonDataStore dataStore)
        {
            _dataStore = dataStore;
            Items = new BindingList<Product>();
        }

        public BindingList<Product> Items { get; }

        public void Load()
        {
            var stored = _dataStore.Load<List<Product>>(DataPaths.ProductsFile) ?? new List<Product>();
            _internalList.Clear();
            _internalList.AddRange(stored);
        }

        public IEnumerable<Product> GetFiltered(string search, string type, int sortIndex)
        {
            var query = _internalList.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || p.Type.Contains(search, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(type) && type != "All")
                query = query.Where(p => p.Type == type);

            return sortIndex switch
            {
                1 => query.OrderByDescending(p => p.Name),
                2 => query.OrderBy(p => p.Quantity),
                3 => query.OrderByDescending(p => p.Quantity),
                _ => query.OrderBy(p => p.Name)
            };
        }

        public List<string> GetUniqueTypes() => _internalList.Select(p => p.Type).Distinct().OrderBy(t => t).ToList();

        public void Add(Product product)
        {
            _internalList.Add(product);
            Save();
        }

        public void Update(Product updated)
        {
            var existing = _internalList.FirstOrDefault(p => p.Id == updated.Id);
            if (existing != null)
            {
                existing.Name = updated.Name;
                existing.Type = updated.Type;
                existing.Quantity = updated.Quantity;
                Save();
            }
        }

        public void Delete(Product product)
        {
            var target = _internalList.FirstOrDefault(p => p.Id == product.Id);
            if (target != null) { _internalList.Remove(target); Save(); }
        }

        private void Save() => _dataStore.Save(DataPaths.ProductsFile, _internalList);
    }
}

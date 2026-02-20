using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services
{
    public sealed class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(JsonDataStore dataStore, string filePath) : base(dataStore, filePath) { }

        public override void Update(Product updated)
        {
            var existing = InternalList.FirstOrDefault(p => p.Id == updated.Id);
            if (existing != null)
            {
                existing.Name = updated.Name;
                existing.Type = updated.Type;
                existing.Quantity = updated.Quantity;
                Save();
            }
        }

        public override void Delete(Product item)
        {
            var existing = InternalList.FirstOrDefault(p => p.Id == item.Id);
            if (existing != null)
            {
                InternalList.Remove(existing);
                Save();
            }
        }

        public IEnumerable<Product> GetFiltered(string search, string type, int sortIndex)
        {
            var query = InternalList.AsEnumerable();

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

        public List<string> GetUniqueTypes() => InternalList.Select(p => p.Type).Distinct().OrderBy(t => t).ToList();
    }
}

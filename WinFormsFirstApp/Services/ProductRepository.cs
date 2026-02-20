using WinFormsFirstApp.Models;

namespace WinFormsFirstApp.Services
{
    public sealed class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(
            JsonDataStore dataStore,
            string filePath,
            ILogger? logger = null) : base(dataStore, filePath, logger) { }

        public override void Add(Product item)
        {
            base.Add(item);
            Logger.LogInfo($"Added Product {item.Id} - {item.Name}");
        }

        public override void Update(Product updated)
        {
            var existing = InternalList.FirstOrDefault(p => p.Id == updated.Id);
            if (existing != null)
            {
                existing.Name = updated.Name;
                existing.Type = updated.Type;
                existing.Quantity = updated.Quantity;
                Save();
                Logger.LogInfo($"Updated Product {updated.Id} - {updated.Name}");
            }
        }

        public override void Delete(Product item)
        {
            var existing = InternalList.FirstOrDefault(p => p.Id == item.Id);
            if (existing != null)
            {
                InternalList.Remove(existing);
                Save();
                Logger.LogInfo($"Deleted Product {existing.Id} - {existing.Name}");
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

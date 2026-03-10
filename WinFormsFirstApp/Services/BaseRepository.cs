namespace WinFormsFirstApp.Services
{
    public abstract class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly JsonDataStore DataStore;
        protected readonly List<T> InternalList = new();
        protected readonly string FilePath;
        protected readonly ILogger? Logger;

        protected BaseRepository(
            //JsonDataStore dataStore,
            //string filePath,
            ILogger? logger = null)
        {
            //DataStore = dataStore;
            //FilePath = filePath;
            Logger = logger;
        }

        public virtual void Load()
        {
            //var stored = DataStore.Load<List<T>>(FilePath) ?? new List<T>();
            //InternalList.Clear();
            //InternalList.AddRange(stored);
            //Logger?.LogInfo($"Loaded {InternalList.Count} {typeof(T).Name} items from {FilePath}");
        }

        public virtual void Add(T item)
        {
            //InternalList.Add(item);
            //Save();
            //Logger?.LogInfo($"Added {typeof(T).Name} item to {FilePath}");
        }

        public virtual void Delete(T item)
        {
            // By default use reference equality or basic removal.
            // Override if ID-based removal is needed (which it is for models with IDs).
            //if (InternalList.Contains(item))
            //{
            //    InternalList.Remove(item);
            //    Save();
            //    Logger?.LogInfo($"Deleted {typeof(T).Name} item from {FilePath}");
            //}
        }

        public abstract void Update(T item);

        public IEnumerable<T> GetAll() => InternalList.AsReadOnly();

        protected void Save()
        {
            //DataStore.Save(FilePath, InternalList);
            //Logger?.LogInfo($"Saved {InternalList.Count} {typeof(T).Name} items to {FilePath}");
        }
    }
}

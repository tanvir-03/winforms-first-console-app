namespace WinFormsFirstApp.Services
{
    public abstract class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly JsonDataStore DataStore;
        protected readonly List<T> InternalList = new();
        protected readonly string FilePath;

        protected BaseRepository(JsonDataStore dataStore, string filePath)
        {
            DataStore = dataStore;
            FilePath = filePath;
        }

        public virtual void Load()
        {
            var stored = DataStore.Load<List<T>>(FilePath) ?? new List<T>();
            InternalList.Clear();
            InternalList.AddRange(stored);
        }

        public virtual void Add(T item)
        {
            InternalList.Add(item);
            Save();
        }

        public virtual void Delete(T item)
        {
            // By default use reference equality or basic removal.
            // Override if ID-based removal is needed (which it is for models with IDs).
            if (InternalList.Contains(item))
            {
                InternalList.Remove(item);
                Save();
            }
        }

        public abstract void Update(T item);

        protected void Save()
        {
            DataStore.Save(FilePath, InternalList);
        }
    }
}

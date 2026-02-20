namespace WinFormsFirstApp.Services
{
    public interface IBaseRepository<T>
    {
        void Add(T item);
        void Update(T item);
        void Delete(T item);
        void Load();
    }
}


namespace C__Advanced_Session01
{
    public interface IRepository<T>
    {
        void Add(T item);
        T GetById(int id);
        List<T> GetAll();
        void Update(T item);
        void Delete(int id);
    }
}

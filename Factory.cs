namespace C__Advanced_Session01
{
    public class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
}

namespace C__Advanced_Session01
{
    public class ReferenceBox<T> where T : class
    {
        public T Value { get; set; }

        public ReferenceBox(T value)
        {
            Value = value;
        }
    }
}

namespace C__Advanced_Session01
{
    public class ValueBox<T> where T : struct
    {
        public T Value { get; set; }

        public ValueBox(T value)
        {
            Value = value;
        }
    }
}

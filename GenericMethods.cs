namespace C__Advanced_Session01
{
    public static class GenericMethods
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        public static T FindMax<T>(T[] items) where T : IComparable<T>
        {
            T max = items[0];

            foreach (T item in items)
            {
                if (item.CompareTo(max) > 0)
                    max = item;
            }

            return max;
        }
    }
}

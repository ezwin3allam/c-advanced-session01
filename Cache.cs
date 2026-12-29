namespace C__Advanced_Session01
{
    public class Cache<TKey, TValue> where TKey : notnull
    {
        private Dictionary<TKey, CacheItem<TValue>> items = new Dictionary<TKey, CacheItem<TValue>>();

        public void Add(TKey key, TValue value, TimeSpan duration)
        {
            items[key] = new CacheItem<TValue>(value, duration);
        }

        public TValue? Get(TKey key)
        {
            if (items.TryGetValue(key, out CacheItem<TValue>? item))
            {
                if (!item.IsExpired)
                    return item.Value;

                items.Remove(key);
            }

            return default;
        }

        public bool Remove(TKey key)
        {
            return items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (items.TryGetValue(key, out CacheItem<TValue>? item))
            {
                if (!item.IsExpired)
                    return true;

                items.Remove(key);
            }

            return false;
        }
    }
}

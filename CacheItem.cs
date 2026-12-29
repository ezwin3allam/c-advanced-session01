namespace C__Advanced_Session01
{
    public class CacheItem<TValue>
    {
        public TValue Value { get; }
        public DateTime ExpiresAt { get; }

        public CacheItem(TValue value, TimeSpan duration)
        {
            Value = value;
            ExpiresAt = DateTime.UtcNow + duration;
        }

        public bool IsExpired
        {
            get { return DateTime.UtcNow >= ExpiresAt; }
        }
    }
}

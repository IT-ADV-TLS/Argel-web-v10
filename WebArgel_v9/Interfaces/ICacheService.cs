namespace WebArgel_v9.Interfaces
{
    public interface ICacheService
    {
        T GetOrSet<T>(string key, Func<T> getData, TimeSpan? duration = null);
        void Remove(string key);
        void cleanCache();
        IEnumerable<string> GetAllKeys();
    }
}

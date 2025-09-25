using System.Text.Json;
using StackExchange.Redis;

namespace Kanban.API.Services
{
    public class RedisCacheService
    {
        private readonly IDatabase _db;

        public RedisCacheService(IConnectionMultiplexer conn)
        {
            _db = conn.GetDatabase();
        }

        private string NormalizeKey(string k) => $"kanban:{k}";

        public async Task<T> GetAsync<T>(string key)
        {
            var val = await _db.StringGetAsync(NormalizeKey(key));
            if (!val.HasValue)
            {
                await _db.StringIncrementAsync("kanban:metrics:cache:misses");
                return default;
            }

            await _db.StringIncrementAsync("kanban:metrics:cache:hits");
            return JsonSerializer.Deserialize<T>(val!);
        }

        public Task SetAsync<T>(string key, T obj, TimeSpan ttl)
        {
            var json = JsonSerializer.Serialize(obj);
            return _db.StringSetAsync(NormalizeKey(key), json, ttl);
        }


        public Task DeleteAsync(string key) => _db.KeyDeleteAsync(NormalizeKey(key));

    }

}

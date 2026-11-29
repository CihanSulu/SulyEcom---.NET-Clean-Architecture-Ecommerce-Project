using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;
using SulyEcom.Application.Interfaces.Cache;
using System.Collections.Concurrent;

namespace SulyEcom.Application.Caches
{
    public class MemoryCacheService(IMemoryCache _Cache) : IMemoryCacheService
    {
        private readonly ConcurrentDictionary<string, CancellationTokenSource> _Tags = new();
        private readonly object _Lock = new();

        public void Remove(string Key)
        {
            _Cache.Remove(Key);
        }

        public void RemoveByTag(string Tag)
        {
            lock (_Lock)
            {
                if (_Tags.TryGetValue(Tag, out var OldToken))
                {
                    OldToken.Cancel();
                    OldToken.Dispose();

                    _Tags[Tag] = new CancellationTokenSource();
                }
            }
        }

        public void Create<T>(string Key, T Value, MemoryCacheEntryOptions Options, params string[] Tags)
        {
            foreach (var Tag in Tags.Distinct())
            {
                var Token = GetTagToken(Tag);

                Options.AddExpirationToken(
                    new CancellationChangeToken(Token));
            }

            _Cache.Set(Key, Value, Options);
        }

        public bool TryGetValue<T>(string Key, out T? Value)
        {
            return _Cache.TryGetValue(Key, out Value);
        }

        private CancellationToken GetTagToken(string Tag)
        {
            lock (_Lock)
            {
                return _Tags.GetOrAdd(
                    Tag,
                    _ => new CancellationTokenSource()
                ).Token;
            }
        }
    }
}

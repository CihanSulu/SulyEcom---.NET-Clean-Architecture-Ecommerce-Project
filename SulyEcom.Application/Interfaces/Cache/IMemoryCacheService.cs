using Microsoft.Extensions.Caching.Memory;

namespace SulyEcom.Application.Interfaces.Cache
{
    public interface IMemoryCacheService
    {
        bool TryGetValue<T>(string Key, out T? Value);
        void Create<T>(string Key,T Value,MemoryCacheEntryOptions Options,params string[] Tags);
        void Remove(string Key);
        void RemoveByTag(string Tag);
    }
}

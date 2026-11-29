using Microsoft.Extensions.Caching.Memory;

namespace SulyEcom.Application.Extensions
{
    public static class MemoryCacheExtensions
    {
        public static MemoryCacheEntryOptions SetProductsCachePolicy(this MemoryCacheEntryOptions MemoryCacheEntryOptions)
        {
            MemoryCacheEntryOptions.SetAbsoluteExpiration(TimeSpan.FromHours(2)).SetSlidingExpiration(TimeSpan.FromHours(1));
            return MemoryCacheEntryOptions;
        }

        public static MemoryCacheEntryOptions SetSliderCachePolicy(this MemoryCacheEntryOptions MemoryCacheEntryOptions)
        {
            MemoryCacheEntryOptions.SetAbsoluteExpiration(TimeSpan.FromHours(24)).SetSlidingExpiration(TimeSpan.FromHours(6));
            return MemoryCacheEntryOptions;
        }

        public static MemoryCacheEntryOptions SetCategoriesCachePolicy(this MemoryCacheEntryOptions MemoryCacheEntryOptions)
        {
            MemoryCacheEntryOptions.SetAbsoluteExpiration(TimeSpan.FromHours(24)).SetSlidingExpiration(TimeSpan.FromHours(6));
            return MemoryCacheEntryOptions;
        }

        public static MemoryCacheEntryOptions SetCouponsCachePolicy(this MemoryCacheEntryOptions MemoryCacheEntryOptions)
        {
            MemoryCacheEntryOptions.SetAbsoluteExpiration(TimeSpan.FromHours(24)).SetSlidingExpiration(TimeSpan.FromHours(6));
            return MemoryCacheEntryOptions;
        }

        public static MemoryCacheEntryOptions SetLocationsCachePolicy(this MemoryCacheEntryOptions MemoryCacheEntryOptions)
        {
            MemoryCacheEntryOptions.SetAbsoluteExpiration(TimeSpan.FromDays(3)).SetSlidingExpiration(TimeSpan.FromDays(7));
            return MemoryCacheEntryOptions;
        }

        public static MemoryCacheEntryOptions SetSiteConfigCachePolicy(this MemoryCacheEntryOptions MemoryCacheEntryOptions)
        {
            MemoryCacheEntryOptions.SetAbsoluteExpiration(TimeSpan.FromDays(3)).SetSlidingExpiration(TimeSpan.FromDays(7));
            return MemoryCacheEntryOptions;
        }
    }
}

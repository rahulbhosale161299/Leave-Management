using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace LeaveManagement.Infrastructure.Caching
{
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<MemoryCacheService> _logger;
        private static readonly HashSet<string> CacheKeys = new();

        public MemoryCacheService(IMemoryCache cache, ILogger<MemoryCacheService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public Task<T?> GetAsync<T>(string key)
        {
            try
            {
                _cache.TryGetValue(key, out T? value);
                return Task.FromResult(value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cache key: {Key}", key);
                return Task.FromResult(default(T));
            }
        }

        public Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            try
            {
                var cacheEntryOptions = new MemoryCacheEntryOptions();

                if (expiry.HasValue)
                {
                    cacheEntryOptions.SetAbsoluteExpiration(expiry.Value);
                }
                else
                {
                    // Default expiry of 10 minutes
                    cacheEntryOptions.SetAbsoluteExpiration(TimeSpan.FromMinutes(10));
                }

                _cache.Set(key, value, cacheEntryOptions);

                // Track cache key for pattern removal
                lock (CacheKeys)
                {
                    CacheKeys.Add(key);
                }

                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting cache key: {Key}", key);
                return Task.CompletedTask;
            }
        }

        public Task RemoveAsync(string key)
        {
            try
            {
                _cache.Remove(key);

                lock (CacheKeys)
                {
                    CacheKeys.Remove(key);
                }

                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing cache key: {Key}", key);
                return Task.CompletedTask;
            }
        }

        public Task<bool> ExistsAsync(string key)
        {
            try
            {
                var exists = _cache.TryGetValue(key, out _);
                return Task.FromResult(exists);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking cache key: {Key}", key);
                return Task.FromResult(false);
            }
        }

        public async Task<T?> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiry = null)
        {
            var cached = await GetAsync<T>(key);
            if (cached != null)
                return cached;

            var value = await factory();
            if (value != null)
                await SetAsync(key, value, expiry);

            return value;
        }

        public Task RemoveByPatternAsync(string pattern)
        {
            try
            {
                var regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled);
                var keysToRemove = new List<string>();

                lock (CacheKeys)
                {
                    keysToRemove.AddRange(CacheKeys.Where(k => regex.IsMatch(k)));

                    foreach (var key in keysToRemove)
                    {
                        _cache.Remove(key);
                        CacheKeys.Remove(key);
                    }
                }

                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing cache keys by pattern: {Pattern}", pattern);
                return Task.CompletedTask;
            }
        }
    }
}

using AtendimentoSemPapel.WebApi.Utils.DefaultCache.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace AtendimentoSemPapel.WebApi.Utils.DefaultCache
{
    /// <summary>
    /// Implementação do cache default
    /// </summary>
    public class DefaultAppCache : IDefaultAppCache
    {
        #region Propriedades

        private readonly IMemoryCache _memoryCache;

        #endregion

        #region Construtores

        public DefaultAppCache()
        {
            _memoryCache = new MemoryCache(new MemoryCacheOptions());
        }

        #endregion


        #region Métodos públicos

        public async Task<T?> Get<T>(string key)
        {
            if (_memoryCache.TryGetValue(key, out T? memoryCachedResponse))
                return await Task.FromResult(memoryCachedResponse);
            return default;
        }

        public async Task Remover(string key)
        {
            await Task.Run(() => _memoryCache.Remove(key));
        }

        public async Task Set<T>(string key, T valor)
        {
            await Task.Run(() => _memoryCache.Set(key, valor, TimeSpan.FromMinutes(5)));
            var options = new DistributedCacheEntryOptions()
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            };
        }

        public async Task Set<T>(string key, T valor, TimeSpan validade)
        {
            await Task.Run(() => _memoryCache.Set(key, valor, validade));
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = validade
            };
        }

        #endregion
    }
}
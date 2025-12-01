using AtendimentoSemPapel.WebApi.Utils.Enums;

namespace AtendimentoSemPapel.WebApi.Utils.DefaultCache.Interfaces
{
    /// <summary>
    /// Implementação do cache default
    /// </summary>
    public interface IDefaultAppCache
    {
        Task<T?> Get<T>(string key);
        Task Set<T>(string key, T valor);
        Task Set<T>(string key, T valor, TimeSpan validade);
        Task Remover(string key);
    }
}

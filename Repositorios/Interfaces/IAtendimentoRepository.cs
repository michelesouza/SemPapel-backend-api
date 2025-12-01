using AtendimentoSemPapel.WebApi.Models.Atendimeto;
using AtendimentoSemPapel.WebApi.Models.Lote;
using Microsoft.AspNetCore.Mvc;

namespace AtendimentoSemPapel.WebApi.Repositorios.Interfaces
{
    public interface IAtendimentoRepository
    {
        Task<IEnumerable<dynamic>> ListAtendimentoAsync(AtendimentoFilter atendimentoFilter);
        Task<IEnumerable<AtendimentoModel>> ImprimirAtendimentoAsync(GerarAtedimentoResponse gerarAtedimento);
        Task<IEnumerable<AtendimentoModel>> PutAtendimentoAsync(GerarAtedimentoResponse gerarAtedimento);
        Task<dynamic> FecharLoteAtendimentoAsync(FecharLoteRequest request);
        Task<dynamic> InserirDocuentId(string guiaId, string idDocumento);
    }
}

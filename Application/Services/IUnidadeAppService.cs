using AtendimentoSemPapel.WebApi.Dtos.Requests.Unidade;
using AtendimentoSemPapel.WebApi.Models;

namespace AtendimentoSemPapel.WebApi.Application.Services;

public interface IUnidadeAppService
{
    Task<IEnumerable<UnidadeModel>> CriarAsync(UnidadeRequest request);
}
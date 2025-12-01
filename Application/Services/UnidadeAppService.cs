using AtendimentoSemPapel.WebApi.Dtos.Requests.Unidade;
using AtendimentoSemPapel.WebApi.Dtos.Responses.Unidade;
using AtendimentoSemPapel.WebApi.Models;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;

namespace AtendimentoSemPapel.WebApi.Application.Services;

public class UnidadeAppService : IUnidadeAppService
{
    private readonly IUnidadeRepository _repo;

    public UnidadeAppService(IUnidadeRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<UnidadeModel>> CriarAsync(UnidadeRequest request)
    {
        return await _repo.InserirAsync(request);
    }
}
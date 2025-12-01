using AtendimentoSemPapel.WebApi.Dtos.Responses.TesteResponseEncurtadorLink;

namespace AtendimentoSemPapel.WebApi.Repositorios.Interfaces;

[Obsolete("Exemplo de interface de repositório. Apagar quando não for mais necessário.")]
public interface ITesteRepo
{
    Task<object> Criar(object novo);
    Task<object> Atualizar(object atualizado);
    Task<object> ObterPorId(int id);
    Task<IEnumerable<object>> ObterTodos();
    Task<bool> Remover(int id);
    Task<IEnumerable<object>> Listar(object dtoComFiltro);

    Task<TesteResponseEncurtadorLinkResponseDto?> ExemploChamadaO4d_EncurtadorLink(string urlParaEncurtar);

    Task<string?> ExemploChamadaO4d_EncurtadorLink_UnicoResult(string urlParaEncurtar);
}

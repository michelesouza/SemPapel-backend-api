using AtendimentoSemPapel.WebApi.Dtos.Requests.Unidade;
using AtendimentoSemPapel.WebApi.Models;

namespace AtendimentoSemPapel.WebApi.Repositorios.Interfaces
{
    public interface IUnidadeRepository
    {
        Task<IEnumerable<UnidadeModel>> GetByPrestadorAsync(int cd_prestador, int? sr_unidade);
        Task<IEnumerable<UnidadeModel>> InserirAsync(UnidadeRequest request);
        Task<dynamic> DeletarAsync(int SrEndereco);

    }
}

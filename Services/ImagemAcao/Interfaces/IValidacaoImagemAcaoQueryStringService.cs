using AtendimentoSemPapel.WebApi.Dtos;
using AtendimentoSemPapel.WebApi.Dtos.Requests;
using AtendimentoSemPapel.WebApi.Utils.Constantes;

namespace AtendimentoSemPapel.WebApi.Services.ImagemAcao.Interfaces
{
    public interface IValidacaoImagemAcaoQueryStringService
    {
        Task<DadosUsuarioDto?> ExtrairUsuarioPelaQueryString(AutenticarImagemAcaoDto request);
    }
}

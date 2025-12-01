using AtendimentoSemPapel.WebApi.Dtos.RespostaPadrao;

namespace AtendimentoSemPapel.WebApi.Repositorios.Interfaces
{
    public interface IArquivoRepository
    {
        Task<RespostaPadraoApiDto<dynamic>> ObterImagemPorIdDocumento(string idDocumento);
       //Task<RespostaPadraoApiDto<dynamic>> EnviarDoc();
    }
}

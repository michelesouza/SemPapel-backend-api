using AtendimentoSemPapel.WebApi.Dtos.Requests.Prestador;
using AtendimentoSemPapel.WebApi.Models.AnaliseCobertura;

namespace AtendimentoSemPapel.WebApi.Application.Services
{
    public interface IAnaliseDeCoberturaAppSerice
    {
        Task<IEnumerable<AnaliseCoberturaModel>> AnalisarCoberturaBeneficiario(AnaliseDeCoberturaRequest analise);
    }
}
    
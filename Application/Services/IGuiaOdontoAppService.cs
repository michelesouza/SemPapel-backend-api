using AtendimentoSemPapel.WebApi.Dtos.Requests.Atendimento;
using AtendimentoSemPapel.WebApi.Dtos.Responses.Guia;

namespace AtendimentoSemPapel.WebApi.Application.Services
{
    public interface IGuiaOdontoAppService
    {
        Task<GuiaResponse> ProcessarAsync(GerarAtedimentoRequest atendimento);
        Task<GuiaResponse> ProcessarGuiaImpressaoAsync(GerarAtedimentoRequest request);
    }
}

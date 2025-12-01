using AtendimentoSemPapel.WebApi.Dtos.Requests.Atendimento;
using AtendimentoSemPapel.WebApi.Dtos.Responses.Guia;

namespace AtendimentoSemPapel.WebApi.Application.Services
{
    public interface IGuiaConsultaAppService
    {
        Task<GuiaResponse> ProcessarGuiaAsync(GerarAtedimentoRequest atendimento);
        Task<GuiaResponse> ProcessarGuiaImpressaoAsync(GerarAtedimentoRequest request);
    }
}
